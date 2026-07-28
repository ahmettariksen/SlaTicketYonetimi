using DestekCozum.API.Model;
using Microsoft.EntityFrameworkCore;

namespace DestekCozum.API.API.DataAccessLayer.Context
{
    public class AppDestekDB : DbContext
    {
        public AppDestekDB(DbContextOptions<AppDestekDB> options) : base(options)
        {

        }

        //Tablolarım
        public DbSet<SlaPolicy> SlaPolicies => Set<SlaPolicy>();
        public DbSet<Ticket> Tickets => Set<Ticket>();
        public DbSet<TicketHistory> TicketHistories => Set<TicketHistory>();
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDestekDB).Assembly);
        }
    }
}
