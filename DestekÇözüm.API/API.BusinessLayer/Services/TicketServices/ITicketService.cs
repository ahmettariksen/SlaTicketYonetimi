using DestekCozum.API.API.BusinessLayer.DTO.AssignTicket;
using DestekCozum.API.API.BusinessLayer.DTO.Ticket;

namespace DestekCozum.API.API.BusinessLayer.Services.TicketServices
{
    public interface ITicketService
    {

        // Geri dönüş tipi olarak TicketDTO entitisini verdik, neden "CreateTicketDTO, AssinTicketDTO ve UpdateTicketDTO" entitilerini vermedik sorusunun cevabı:
        // TicketDTO bir çıktı (output) dır diğerleri bir girdi (input) dir. Bu nedenle postmandan veri girişi olduğu zaman sonucu görmek isterdiz statüsü , atanan kişisi, update tarihi vs. ama biz TicketDTO entitisini vermeseydik onun yerine CreateTicketDTO entitisini verseydik sonuç olarak o entiti içindeki property leri görecektik o da bize metodumuzun doğru çalışıp çalışmadığı yada doğru sonucu göstermeyecekti.
        Task<TicketResponseDTO> CreateTicketAsync(CreateTicketDTO createTicketDto, int customerId);
        Task<TicketResponseDTO> AssignTicketAsync(int ticketId, AssignTicketDTO assignTicketDto, int changedById);
        Task<TicketResponseDTO> UpdateTicketAsync(int ticketId, UpdateTicketDTO updateStatusDTO, int changedById);
    }
}
