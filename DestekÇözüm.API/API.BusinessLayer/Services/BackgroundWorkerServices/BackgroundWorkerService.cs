using DestekCozum.API.API.DataAccessLayer.GenericRepository;
using DestekCozum.API.API.DataAccessLayer.UnitOfWork;
using DestekCozum.API.Model;
using Microsoft.EntityFrameworkCore;

namespace DestekCozum.API.API.BusinessLayer.Services.BackgroundWorkerServices
{
    public class BackgroundWorkerService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<BackgroundWorkerService> _logger;

        private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(1);

        public BackgroundWorkerService(IServiceProvider serviceProvider, ILogger<BackgroundWorkerService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("SLA İhlal Kontrol Servisi başlatıldı.");

            // Uygulama durdurulmadığı sürece bu döngü dönecek
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.LogInformation("SLA ihlalleri taranıyor...");

                    // 1. Singleton içinde Scoped servis kullanabilmek için scope oluşturuyoruz
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        // 2. Scope içerisinden Repository ve UnitOfWork bağımlılıklarını çözümlüyoruz
                        var ticketRepository = scope.ServiceProvider.GetRequiredService
                            <IGenericRepository<Ticket>>();
                        var ticketHistory = scope.ServiceProvider.GetRequiredService
                            <IGenericRepository<TicketHistory>>();
                        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                        var now = DateTime.Now;

                        // 3. SLA süresi dolmuş, hala çözülmemiş (Resolved veya Closed olmayan) ve henüz "İhlal Edildi" olarak işaretlenmemiş biletleri buluyoruz
                        var breachedTickets = await ticketRepository.GetAll().Where(t => t.SlaDestekSuresi < now
                        && t.Status != "Resolved"
                        && t.Status != "Closed"
                        && t.SlaGeriDonus == false).ToListAsync(stoppingToken);

                        if (breachedTickets.Any())
                        {
                            _logger.LogWarning($"{breachedTickets.Count} adet bilette SLA ihlali tespit edildi! Güncelleniyor...");

                            foreach (var ticket in breachedTickets)
                            {
                                ticket.SlaGeriDonus = true;
                                ticket.UpdatedAt = now;
                                ticketRepository.Update(ticket);

                                // Bilet geçmişine (Log) otomatik ihlal kaydı düşüyoruz
                                var history = new TicketHistory
                                {
                                    TicketId = ticket.Id,
                                    SlaSonDurum = $"Sistem tarafından otomatik SLA İhlali (SLA Breach) tescil edildi. Çözüm süresi doldu.",
                                    ChangedById = null
                                };
                                await ticketHistory.CreateAsync(history);
                            }
                            await unitOfWork.SaveChangesAsync();
                            _logger.LogInformation("SLA ihlal durumları başarıyla güncellendi.");
                        }
                        else
                        {
                            _logger.LogInformation("SLA ihlali yapan herhangi bir bilet bulunamadı.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SLA ihlalleri taranırken bir hata oluştu.");
                }
                // Belirlediğimiz süre boyunca servisi uyutuyoruz (örneğin 1 dakika)
                await Task.Delay(_checkInterval, stoppingToken);
            }
            _logger.LogInformation("SLA İhlal Kontrol Servisi durduruldu.");
        }
    }
}
