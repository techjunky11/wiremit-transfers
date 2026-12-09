using Wiremit.Api.Models;

namespace Wiremit.Api.Data;

public static class DbSeeder
{
    public static void SeedIfEmpty(WiremitDbContext db)
    {
        db.Database.EnsureCreated();

        if (db.Customers.Any())
        {
            return;
        }

        DateTime now = DateTime.UtcNow;

        var c1 = new Customer { Id = 1, FullName = "Tendai Moyo", Email = "tendai.moyo@example.co.zw", PhoneNumber = "+263771234567", CreatedAt = now.AddDays(-60) };
        var c2 = new Customer { Id = 2, FullName = "Rumbidzai Chikwanda", Email = "rumbi.chikwanda@example.co.zw", PhoneNumber = "+263772345678", CreatedAt = now.AddDays(-45) };
        var c3 = new Customer { Id = 3, FullName = "Farai Ndlovu", Email = "farai.ndlovu@example.co.zw", PhoneNumber = "+263773456789", CreatedAt = now.AddDays(-30) };
        var c4 = new Customer { Id = 4, FullName = "Chipo Mutasa", Email = "chipo.mutasa@example.co.zw", PhoneNumber = "+263774567890", CreatedAt = now.AddDays(-5) };

        db.Customers.AddRange(c1, c2, c3, c4);

        var r1 = new Recipient { Id = 1, CustomerId = 1, FullName = "Tariro Moyo", AccountNumber = "ZW-ECO-0779001122", CountryCode = "ZW", CreatedAt = now.AddDays(-55) };
        var r2 = new Recipient { Id = 2, CustomerId = 1, FullName = "Blessing Gumbo", AccountNumber = "ZW-CBZ-0011223344", CountryCode = "ZW", CreatedAt = now.AddDays(-40) };
        var r3 = new Recipient { Id = 3, CustomerId = 2, FullName = "Nyasha Chikwanda", AccountNumber = "ZW-INN-0788112233", CountryCode = "ZW", CreatedAt = now.AddDays(-40) };
        var r4 = new Recipient { Id = 4, CustomerId = 3, FullName = "Kudzai Ndlovu", AccountNumber = "ZW-FBC-5566778899", CountryCode = "ZW", CreatedAt = now.AddDays(-25) };

        db.Recipients.AddRange(r1, r2, r3, r4);

        db.Transfers.AddRange(
            new Transfer { Id = 1, CustomerId = 1, RecipientId = 1, Amount = 100.00m, Fee = 3.00m, Total = 103.00m, Status = "PAID", CreatedAt = now.AddDays(-1) },
            new Transfer { Id = 2, CustomerId = 1, RecipientId = 2, Amount = 50.00m, Fee = 2.00m, Total = 52.00m, Status = "PENDING", CreatedAt = now.AddHours(-2) },
            new Transfer { Id = 3, CustomerId = 2, RecipientId = 3, Amount = 250.00m, Fee = 7.50m, Total = 257.50m, Status = "CANCELLED", CreatedAt = now }
        );

        db.SaveChanges();
    }
}