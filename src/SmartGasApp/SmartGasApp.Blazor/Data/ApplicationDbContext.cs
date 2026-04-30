using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace SmartGasApp.Blazor.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Address> Addresses { get; set; } = null!;
        public DbSet<GasMeter> GasMeters { get; set; } = null!;
        public DbSet<Reading> Readings { get; set; } = null!;
        public DbSet<Invoice> Invoices { get; set; } = null!;
        public DbSet<Notification> Notifications { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Address>()
                .HasOne(a => a.Customer)
                .WithMany(u => u.Addresses)
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<GasMeter>()
                .HasOne(g => g.Customer)
                .WithMany(u => u.GasMeters)
                .HasForeignKey(g => g.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<GasMeter>()
                .HasOne(g => g.Address)
                .WithMany(a => a.GasMeters)
                .HasForeignKey(g => g.AddressId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Reading>()
                .HasOne(r => r.GasMeter)
                .WithMany(g => g.Readings)
                .HasForeignKey(r => r.GasMeterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Reading>()
                .HasOne(r => r.Submitter)
                .WithMany(u => u.SubmittedReadings)
                .HasForeignKey(r => r.SubmitterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Invoice>()
                .HasOne(i => i.Reading)
                .WithOne(r => r.Invoice)
                .HasForeignKey<Invoice>(i => i.ReadingId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Invoice>()
                .HasOne(i => i.GasMeter)
                .WithMany(g => g.Invoices)
                .HasForeignKey(i => i.GasMeterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Notification>()
                .HasOne(n => n.Customer)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Notification>()
                .HasOne(n => n.RelatedReading)
                .WithMany(r => r.Notifications)
                .HasForeignKey(n => n.RelatedReadingId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
