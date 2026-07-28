using DestekCozum.API.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DestekCozum.API.API.DataAccessLayer.Context
{
    public class Configurations :
       IEntityTypeConfiguration<SlaPolicy>,
       IEntityTypeConfiguration<Ticket>,
       IEntityTypeConfiguration<TicketHistory>,
       IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<SlaPolicy> builder)
        {
            builder.ToTable("SlaPolicies");

            builder.Property(x => x.Name)
                .IsRequired();
            builder.Property(x => x.Priority)
                .IsRequired();

            builder.HasMany(x => x.Tickets)
                .WithOne(x => x.SlaPolicy)
                .HasForeignKey(x => x.SlaPolicyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(new SlaPolicy
            {
                Id = 1,
                Name = "Kritik SLA Politikası",
                Priority = "Critical",
                ResolutionTimeInHours = 2, // 2 saat içerisinde kesin çözüm
                ResponseTimeInHours = 1, // 1 saat içerisinde ilk dönüş
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });

            builder.HasData(new SlaPolicy
            {
                Id = 2,
                Name = "Yüksek SLA Politikası",
                Priority = "High",
                ResolutionTimeInHours = 8,
                ResponseTimeInHours = 2,
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });

            builder.HasData(new SlaPolicy
            {
                Id = 3,
                Name = "Orta SLA Politikası",
                Priority = "Medium",
                ResolutionTimeInHours = 24,
                ResponseTimeInHours = 4,
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });

            builder.HasData(new SlaPolicy
            {
                Id = 4,
                Name = "Düşük SLA Politikası",
                Priority = "Low",
                ResolutionTimeInHours = 48,
                ResponseTimeInHours = 8,
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
        }
        public void Configure(EntityTypeBuilder<Ticket> builder)
        {
            builder.ToTable("Tickets");

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(x => x.Description)
                .IsRequired();
            builder.Property(x => x.Priority)
                .IsRequired()
                .HasMaxLength(20);
            builder.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(10);


            builder.HasMany(x => x.Histories)
                .WithOne(x => x.Ticket)
                .HasForeignKey(x => x.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.User)
                .WithMany(x => x.OpenedTickets)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.AtananTemsilci)
                .WithMany(x => x.TemsilciTickets)
                .HasForeignKey(x => x.AtananTemsilciId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        public void Configure(EntityTypeBuilder<TicketHistory> builder)
        {
            builder.ToTable("TicketHistories");

            builder.Property(x => x.SlaSonDurum)
                .IsRequired();

            builder.HasOne(x => x.ChangedBy)
                .WithMany()
                .HasForeignKey(x => x.ChangedById)
                .OnDelete(DeleteBehavior.Restrict);
        }

        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.Property(x => x.FirstName)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(x => x.LastName)
                .IsRequired()
                .HasMaxLength(50);
            builder.HasIndex(x => x.EmailAddress)
                .IsUnique();
            builder.Property(x => x.EmailAddress)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(x => x.PassWordHash)
                .IsRequired();
            builder.Property(x => x.Role)
                .IsRequired()
                .HasMaxLength(20);
        }
    }
}
