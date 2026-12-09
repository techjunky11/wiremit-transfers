using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Reflection.Emit;
using Wiremit.Api.Models;

namespace Wiremit.Api.Data;

public sealed class WiremitDbContext : DbContext
{
    public WiremitDbContext(DbContextOptions<WiremitDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Recipient> Recipients => Set<Recipient>();
    public DbSet<Transfer> Transfers => Set<Transfer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("customers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FullName).HasColumnName("full_name").HasMaxLength(150).IsRequired();
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(255).IsRequired();
            entity.Property(e => e.PhoneNumber).HasColumnName("phone_number").HasMaxLength(30).IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<Recipient>(entity =>
        {
            entity.ToTable("recipients");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id").IsRequired();
            entity.Property(e => e.FullName).HasColumnName("full_name").HasMaxLength(150).IsRequired();
            entity.Property(e => e.AccountNumber).HasColumnName("account_number").HasMaxLength(100).IsRequired();
            entity.Property(e => e.CountryCode).HasColumnName("country_code").HasMaxLength(2).IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();

            entity.HasOne(e => e.Customer)
                .WithMany(c => c.Recipients)
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Transfer>(entity =>
        {
            entity.ToTable("transfers", t =>
            {
                t.HasCheckConstraint(
                    "CK_transfers_status",
                    "status IN ('PENDING', 'PAID', 'FAILED', 'CANCELLED')");
            });

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id").IsRequired();
            entity.Property(e => e.RecipientId).HasColumnName("recipient_id").IsRequired();

            // Store decimal as invariant string in SQLite to preserve exact 2-decimal precision
            entity.Property(e => e.Amount)
                .HasColumnName("amount")
                .HasConversion(
                    v => v.ToString("0.00", CultureInfo.InvariantCulture),
                    v => decimal.Parse(v, CultureInfo.InvariantCulture))
                .IsRequired();

            entity.Property(e => e.Fee)
                .HasColumnName("fee")
                .HasConversion(
                    v => v.ToString("0.00", CultureInfo.InvariantCulture),
                    v => decimal.Parse(v, CultureInfo.InvariantCulture))
                .IsRequired();

            entity.Property(e => e.Total)
                .HasColumnName("total")
                .HasConversion(
                    v => v.ToString("0.00", CultureInfo.InvariantCulture),
                    v => decimal.Parse(v, CultureInfo.InvariantCulture))
                .IsRequired();

            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();

            entity.HasOne(e => e.Customer)
                .WithMany(c => c.Transfers)
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Recipient)
                .WithMany(r => r.Transfers)
                .HasForeignKey(e => e.RecipientId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}