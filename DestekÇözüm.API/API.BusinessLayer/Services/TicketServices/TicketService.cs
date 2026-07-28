using DestekCozum.API.API.BusinessLayer.DTO.AssignTicket;
using DestekCozum.API.API.BusinessLayer.DTO.Ticket;
using DestekCozum.API.API.DataAccessLayer.Context;
using DestekCozum.API.API.DataAccessLayer.GenericRepository;
using DestekCozum.API.API.DataAccessLayer.UnitOfWork;
using DestekCozum.API.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Errors.Model;
using System;
using Volo.Abp;

namespace DestekCozum.API.API.BusinessLayer.Services.TicketServices
{
    public class TicketService : ITicketService
    {
        private readonly IGenericRepository<Ticket> _ticketRepository;
        private readonly IGenericRepository<SlaPolicy> _slaPolicyRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<TicketHistory> _ticketHistoryRepository;
        private readonly AppDestekDB _context;

        public TicketService(IGenericRepository<Ticket> ticketRepository, IGenericRepository<SlaPolicy> slaPolicyRepository, IUnitOfWork unitOfWork, IGenericRepository<TicketHistory> ticketHistoryRepository, AppDestekDB context)
        {
            _ticketRepository = ticketRepository;
            _slaPolicyRepository = slaPolicyRepository;
            _unitOfWork = unitOfWork;
            _ticketHistoryRepository = ticketHistoryRepository;
            _context = context;
        }
        public async Task<TicketResponseDTO> AssignTicketAsync(int ticketId, AssignTicketDTO assignTicketDto, int changedById)
        {
            var assignedUser = await _context.Users.FindAsync(assignTicketDto.AgentId);
            if(assignedUser==null)
                throw new NotFoundException("Atanmak istenen kullanıcı bulunamadı.");

            if (!string.Equals(assignedUser.Role, "Agent", StringComparison.OrdinalIgnoreCase)&&
                !string.Equals(assignedUser.Role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                throw new BusinessException("Bir bilet sadece Destek Temsilcisine (Agent) veya (Admin) atanabilir.");
            }

            var ticket = await _ticketRepository.GetByIdAsync(ticketId);
            if (ticket == null)
                throw new Exception("Bilet bulunamadı");

            // Atama yapıldığında durumu otomatik "InProgress" yapalım (SaaS standartlarında en yaygın akıştır)
            var oldAgentId = ticket.AtananTemsilciId;
            ticket.AtananTemsilciId = assignTicketDto.AgentId;
            ticket.Status = "InProgress";
            ticket.SlaGeriDonus = true;
            ticket.UpdatedAt = DateTime.UtcNow;
            _ticketRepository.Update(ticket);

            // Tarihçe kaydı oluşturuyoruz
            var history = new TicketHistory
            {
                TicketId = ticket.Id,
                SlaSonDurum = $"Bilet Agent ID: {assignTicketDto.AgentId} kullanıcısına atandı. Durum otomatik olarak 'InProgress' yapıldı.",
                ChangedById = changedById
            };
            await _ticketHistoryRepository.CreateAsync(history);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(ticket);
        }
        // Clean Code: Tekrar eden map işlemlerini tek bir metoda topladık
        private TicketResponseDTO MapToDto(Ticket ticket)
        {
            return new TicketResponseDTO
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Priority = ticket.Priority,
                Status = ticket.Status,
                SlaDeadline = ticket.SlaDestekSuresi,
                IsSlaBreached = ticket.SlaGeriDonus,
                CustomerId = ticket.UserId,
                AssignedAgentId = ticket.AtananTemsilciId,
                SlaPolicyId = ticket.SlaPolicyId,
                CreatedAt = ticket.CreatedAt,
            };
        }

        public async Task<TicketResponseDTO> CreateTicketAsync(CreateTicketDTO createTicketDto, int customerId)
        {
            // 1. Adım: Biletin öncelik durumuna uyan SLA politikasını veritabanından çekelim
            var slaPolicy = await _slaPolicyRepository.GetAll().FirstOrDefaultAsync(x => x.Priority == createTicketDto.Priority && x.IsActive);
            if (slaPolicy == null)
            {
                // Eğer uyan bir politika bulamazsak varsayılan olarak "Orta (Medium)" politikayı seçelim
                slaPolicy = await _slaPolicyRepository.GetAll().FirstOrDefaultAsync(x => x.Priority == "Medium");
            }
            if (slaPolicy == null)
                throw new Exception("Sistemde geçerli bir SLA politikası tanımlanmamış.");

            // 2. Adım: SLA Deadline (Son çözüm tarihi) hesaplayalım
            var creationTime = DateTime.UtcNow;
            var deadLine = creationTime.AddHours(slaPolicy.ResolutionTimeInHours);

            // 3. Adım: Yeni Ticket entity'sini oluşturalım
            var newTicket = new Ticket
            {
                Title = createTicketDto.Title,
                Description = createTicketDto.Description,
                Priority = createTicketDto.Priority,
                Status = "New",
                UserId = customerId,
                AtananTemsilciId=null,
                SlaPolicyId = slaPolicy.Id,
                SlaDestekSuresi = deadLine,
                SlaGeriDonus = false,
            };

            // 4. Adım: Veritabanına kaydedelim
            await _ticketRepository.CreateAsync(newTicket);
            await _unitOfWork.SaveChangesAsync();

            // 5. Adım: Oluşturulan bileti DTO olarak geri dönelim
            return MapToDto(newTicket);
        }

        public async Task<TicketResponseDTO> UpdateTicketAsync(int ticketId, UpdateTicketDTO updateStatusDTO, int changedById)
        {
            var ticket = await _ticketRepository.GetAll().FirstOrDefaultAsync(x => x.Id == ticketId);
            if (ticket == null)
                throw new Exception("Bilet bulunamadı.");

            var oldStatus = ticket.Status;
            ticket.Status = updateStatusDTO.Status;
            ticket.UpdatedAt = DateTime.UtcNow;

            var history = new TicketHistory
            {
                TicketId = ticketId,
                SlaSonDurum = $"Bilet durumu '{oldStatus}' değerinden '{updateStatusDTO.Status}' değerine güncellendi.",
                ChangedById = changedById,
            };

            await _ticketHistoryRepository.CreateAsync(history);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(ticket);
        }
    }
}
