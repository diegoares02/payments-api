using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Payments.Domain.Entities;

namespace Payments.Infrastructure.Data
{
    public class PaymentsDbContext : DbContext
    {
        public DbSet<Payment> Payments { get; set; }

        public PaymentsDbContext(DbContextOptions<PaymentsDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.HasIndex(p => p.ExternalOperationId).IsUnique();

                entity.Property(p => p.Status)
                      .HasConversion<string>();

                entity.Property(p => p.Amount)
                      .HasColumnType("decimal(18, 2)");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
