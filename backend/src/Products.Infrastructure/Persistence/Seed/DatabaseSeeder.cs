using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Products.Application.Interfaces;
using Products.Domain.Entities;
using Products.Infrastructure.Persistence;

namespace Products.Infrastructure.Persistence.Seed;

public sealed class DatabaseSeeder(
    AppDbContext dbContext,
    IPasswordService passwordService,
    ILogger<DatabaseSeeder> logger)
{
    private static readonly Guid AdminId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (!await dbContext.ApplicationUsers.AnyAsync(user => user.Email == "admin@products.local", cancellationToken))
        {
            var adminShell = new ApplicationUser(AdminId, "Jane Doe", "admin@products.local", "pending", "Administrator", "JD", new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
            var admin = new ApplicationUser(AdminId, "Jane Doe", "admin@products.local", passwordService.HashPassword(adminShell, "Admin123!"), "Administrator", "JD", new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
            await dbContext.ApplicationUsers.AddAsync(admin, cancellationToken);
            logger.LogInformation("Seeded development administrator {Email}", admin.Email);
        }

        if (!await dbContext.Products.AnyAsync(cancellationToken))
        {
            await dbContext.Products.AddRangeAsync(CreateProducts(), cancellationToken);
            logger.LogInformation("Seeded development product catalogue");
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static IReadOnlyList<Product> CreateProducts()
    {
        var start = new DateTime(2026, 1, 5, 9, 0, 0, DateTimeKind.Utc);
        return
        [
            Product.Create("Aurora Wireless Headphones", "ELE-PUR-1001", "Purple", "Electronics", "Noise-cancelling headphones with soft-touch controls.", 129.99m, 24, true, start.AddDays(1), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000001")),
            Product.Create("Focus Mechanical Keyboard", "GAM-BLK-1002", "Black", "Gaming", "Compact keyboard with tactile switches and programmable lighting.", 89.50m, 16, true, start.AddDays(2), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000002")),
            Product.Create("Studio Desk Lamp", "OFF-WHT-1003", "White", "Office", "Adjustable LED lamp with warm and cool temperature modes.", 42.25m, 32, true, start.AddDays(3), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000003")),
            Product.Create("Pulse Fitness Band", "FIT-BLU-1004", "Blue", "Fitness", "Water-resistant band with heart-rate and sleep tracking.", 59.99m, 8, true, start.AddDays(4), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000004")),
            Product.Create("Metro Ceramic Mug", "HOM-GRN-1005", "Green", "Home", "Matte ceramic mug designed for daily office coffee rituals.", 14.99m, 41, true, start.AddDays(5), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000005")),
            Product.Create("Vector USB-C Hub", "ACC-GRY-1006", "Grey", "Accessories", "Seven-port aluminium USB-C hub for modern workstations.", 49.95m, 11, true, start.AddDays(6), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000006")),
            Product.Create("Nova Gaming Mouse", "GAM-RED-1007", "Red", "Gaming", "Lightweight optical mouse with adjustable DPI.", 39.99m, 4, true, start.AddDays(7), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000007")),
            Product.Create("Cloud Storage Bins", "HOM-YEL-1008", "Yellow", "Home", "Stackable storage bins for shelves and cabinets.", 24.00m, 0, true, start.AddDays(8), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000008")),
            Product.Create("Orbit Webcam", "ELE-BLK-1009", "Black", "Electronics", "1080p webcam with privacy shutter and dual microphones.", 74.95m, 18, true, start.AddDays(9), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000009")),
            Product.Create("Everyday Notebook Set", "OFF-PUR-1010", "Purple", "Office", "Three-pack of dotted notebooks with durable covers.", 18.75m, 56, true, start.AddDays(10), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000010")),
            Product.Create("Balance Yoga Mat", "FIT-GRN-1011", "Green", "Fitness", "Non-slip mat with carrying strap.", 35.00m, 22, true, start.AddDays(11), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000011")),
            Product.Create("Arc Monitor Stand", "OFF-GRY-1012", "Grey", "Office", "Steel monitor riser with accessory storage beneath.", 64.00m, 7, true, start.AddDays(12), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000012")),
            Product.Create("Echo Bluetooth Speaker", "ELE-BLU-1013", "Blue", "Electronics", "Portable speaker with balanced sound and 14-hour battery.", 69.99m, 13, true, start.AddDays(13), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000013")),
            Product.Create("Pro Controller Dock", "GAM-WHT-1014", "White", "Gaming", "Dual charging dock for wireless controllers.", 29.99m, 6, true, start.AddDays(14), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000014")),
            Product.Create("Cable Organizer Kit", "ACC-PUR-1015", "Purple", "Accessories", "Reusable clips, sleeves and ties for clean desks.", 16.50m, 28, true, start.AddDays(15), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000015")),
            Product.Create("Horizon Wall Clock", "HOM-WHT-1016", "White", "Home", "Silent wall clock with minimalist numerals.", 31.25m, 15, true, start.AddDays(16), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000016")),
            Product.Create("Sprint Water Bottle", "FIT-RED-1017", "Red", "Fitness", "Insulated stainless bottle with flip lid.", 22.95m, 37, true, start.AddDays(17), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000017")),
            Product.Create("Precision Stylus", "ACC-BLK-1018", "Black", "Accessories", "Rechargeable stylus for tablets and sketches.", 55.00m, 5, true, start.AddDays(18), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000018")),
            Product.Create("Calm Throw Blanket", "HOM-GRY-1019", "Grey", "Home", "Soft woven blanket for sofas and reading corners.", 48.00m, 9, false, start.AddDays(19), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000019")),
            Product.Create("Signal Router AX", "ELE-YEL-1020", "Yellow", "Electronics", "Dual-band router for small team offices.", 119.00m, 12, true, start.AddDays(20), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000020")),
            Product.Create("Task Chair Cushion", "OFF-BLU-1021", "Blue", "Office", "Ergonomic seat cushion for long desk sessions.", 27.99m, 21, true, start.AddDays(21), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000021")),
            Product.Create("Grip Strength Trainer", "FIT-BLK-1022", "Black", "Fitness", "Adjustable resistance trainer for daily strength work.", 19.95m, 0, true, start.AddDays(22), Guid.Parse("aaaaaaaa-0000-0000-0000-000000000022"))
        ];
    }
}
