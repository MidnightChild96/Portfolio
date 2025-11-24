using Microsoft.EntityFrameworkCore;
using PopsicleFactoryAPI.Domain.Models;
using PopsicleFactoryAPI.Persistence.Constants;

namespace PopsicleFactoryAPI.Persistence.EF;

public class PopsicleFactoryAPIDbContext : DbContext
{
    public DbSet<Popsicle> Popsicles => Set<Popsicle>();
    public DbSet<Brand> Brands => Set<Brand>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var dbPath = Path.Combine(AppContext.BaseDirectory, PersistenceConstants.Database.DefaultSqliteFileName);
            optionsBuilder.UseSqlite($"Data Source={dbPath}", o =>
                o.MigrationsAssembly(typeof(PopsicleFactoryAPIDbContext).Assembly.FullName));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Brand>(b =>
        {
            b.ToTable(PersistenceConstants.Tables.Brand);
            b.HasKey(br => br.Id);
            b.Property(br => br.Name).IsRequired().HasMaxLength(100);
            b.Property(br => br.Country).IsRequired().HasMaxLength(100);
            b.Property(br => br.EstablishedYear).IsRequired();
            b.Property(br => br.IsDeleted).IsRequired();
            b.Property(br => br.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            b.HasMany(br => br.Popsicles)
             .WithOne(p => p.Brand)
             .HasForeignKey(p => p.BrandId)
             .OnDelete(DeleteBehavior.Restrict);

            //Test Data
            b.HasData(
                new Brand(Guid.Parse("10000000-0000-0000-0000-000000000001"), "Arctic Chill", "USA", 1998, false),
                new Brand(Guid.Parse("10000000-0000-0000-0000-000000000002"), "SunBurst Naturals", "Canada", 2005, false),
                new Brand(Guid.Parse("10000000-0000-0000-0000-000000000003"), "TropiCool Creations", "Brazil", 2012, false),
                new Brand(Guid.Parse("10000000-0000-0000-0000-000000000004"), "Glacier Peak Treats", "Iceland", 1991, false),
                new Brand(Guid.Parse("10000000-0000-0000-0000-000000000005"), "Velvet Freeze Co", "France", 1984, false),
                new Brand(Guid.Parse("10000000-0000-0000-0000-000000000006"), "Royal Fruit Labs", "UK", 1976, false),
                new Brand(Guid.Parse("10000000-0000-0000-0000-000000000007"), "Emerald Orchard", "Ireland", 2009, false),
                new Brand(Guid.Parse("10000000-0000-0000-0000-000000000008"), "Coastal Mist", "Australia", 2015, false),
                new Brand(Guid.Parse("10000000-0000-0000-0000-000000000009"), "Golden Grove", "Spain", 1994, false),
                new Brand(Guid.Parse("10000000-0000-0000-0000-000000000010"), "Crimson Craft", "Italy", 1988, false),
                new Brand(Guid.Parse("10000000-0000-0000-0000-000000000011"), "Frosted Heritage", "Sweden", 1972, false),
                new Brand(Guid.Parse("10000000-0000-0000-0000-000000000012"), "Zen Citrus Collective", "Japan", 2003, false),
                new Brand(Guid.Parse("10000000-0000-0000-0000-000000000013"), "Cascade Orchard", "USA", 2011, false),
                new Brand(Guid.Parse("10000000-0000-0000-0000-000000000014"), "Summit Fusion", "Switzerland", 1999, false),
                new Brand(Guid.Parse("10000000-0000-0000-0000-000000000015"), "Polar Essence", "Norway", 1982, false)
            );
        });

        modelBuilder.Entity<Popsicle>(b =>
        {
            b.ToTable(PersistenceConstants.Tables.Popsicle);
            b.HasKey(p => p.Id);

            b.Property(p => p.Type).IsRequired().HasMaxLength(100);
            b.Property(p => p.Name).IsRequired().HasMaxLength(100);
            b.Property(p => p.Flavor).IsRequired().HasMaxLength(100);
            b.Property(p => p.Calories).IsRequired().HasDefaultValue(0);
            b.Property(p => p.Quantity).IsRequired().HasDefaultValue(0);
            b.Property(p => p.IsSeasonal).IsRequired();
            b.Property(p => p.IsDeleted).IsRequired();
            b.Property(p => p.Price)
                .IsRequired()
                .HasDefaultValue(0f)
                .HasConversion(v => (float)Math.Round(v, 2), v => v);
            b.Property(p => p.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            b.Property(p => p.BrandId).IsRequired();
            b.HasIndex(p => p.BrandId);

            b.HasIndex(p => p.Type);
            b.HasIndex(p => p.Name);
            b.HasIndex(p => p.Flavor);
            b.HasIndex(p => new { p.Type, p.Name, p.Flavor });

            //Test Data
            b.HasData(
                new Popsicle(Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "classic", "Classic Cherry", "Cherry", 80, 100, false, false, 1.95f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000001") },
                new Popsicle(Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "summer", "Summer Mango", "Mango", 95, 120, true, false, 2.55f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000002") },
                new Popsicle(Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"), "tropical", "Tropical Pineapple", "Pineapple", 90, 90, true, true, 2.49f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000003") },
                new Popsicle(Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"), "classic", "Classic Orange", "Orange", 85, 150, false, false, 2.05f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000001") },
                new Popsicle(Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), "classic", "Classic Grape", "Grape", 88, 75, false, false, 2.09f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000001") },
                new Popsicle(Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"), "summer", "Summer Watermelon", "Watermelon", 70, 35, true, false, 2.35f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000002") },
                new Popsicle(Guid.Parse("11111111-1111-1111-1111-111111111111"), "protein", "Strawberry Banana Burst", "Strawberry Banana", 110, 210, false, false, 2.89f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000004") },
                new Popsicle(Guid.Parse("22222222-2222-2222-2222-222222222222"), "lowcal", "Lemon Zest", "Lemon", 60, 100, false, false, 1.65f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000005") },
                new Popsicle(Guid.Parse("33333333-3333-3333-3333-333333333333"), "dessert", "Chocolate Fudge Delight", "Chocolate Fudge", 140, 300, false, false, 3.45f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000006") },
                new Popsicle(Guid.Parse("44444444-4444-4444-4444-444444444444"), "dessert", "Vanilla Bean Dream", "Vanilla Bean", 130, 260, false, false, 3.25f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000006") },
                new Popsicle(Guid.Parse("55555555-5555-5555-5555-555555555555"), "holiday", "Peppermint Twist", "Peppermint", 100, 180, true, true, 3.10f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000007") },
                new Popsicle(Guid.Parse("66666666-6666-6666-6666-666666666666"), "holiday", "Eggnog Delight", "Eggnog", 150, 320, true, false, 3.75f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000007") },
                new Popsicle(Guid.Parse("77777777-7777-7777-7777-777777777777"), "summer", "Coconut Dream", "Coconut", 105, 120, true, false, 2.70f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000008") },
                new Popsicle(Guid.Parse("88888888-8888-8888-8888-888888888888"), "tropical", "Passionfruit Bliss", "Passionfruit", 92, 245, true, false, 2.58f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000003") },
                new Popsicle(Guid.Parse("99999999-9999-9999-9999-999999999999"), "tropical", "Guava Paradise", "Guava", 98, 500, true, false, 2.62f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000003") },
                new Popsicle(Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeffffffff"), "botanical", "Lavender Honey Fusion", "Lavender Honey", 200, 115, false, false, 2.95f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000009") },
                new Popsicle(Guid.Parse("bbbbbbbb-cccc-dddd-eeee-ffffaaaaaaaa"), "botanical", "Rose Lychee Delight", "Rose Lychee", 110, 175, false, false, 2.88f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000009") },
                new Popsicle(Guid.Parse("cccccccc-dddd-eeee-ffff-aaaaaaaabbbb"), "kids", "Rainbow Swirl Surprise", "Rainbow Swirl", 75, 360, false, false, 1.85f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000010") },
                new Popsicle(Guid.Parse("dddddddd-eeee-ffff-aaaa-bbbbcccccccc"), "energy", "Acai Berry Boost", "Acai Berry", 125, 420, false, false, 3.05f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000011") },
                new Popsicle(Guid.Parse("eeeeeeee-ffff-aaaa-bbbb-ccccdddddddd"), "energy", "Green Tea Citrus Splash", "Green Tea Citrus", 95, 680, false, false, 2.40f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000011") },
                new Popsicle(Guid.Parse("ffffffff-eeee-dddd-cccc-bbbb11111111"), "spicy", "Chili Mango Tango", "Chili Mango", 100, 10, true, false, 2.95f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000012") },
                new Popsicle(Guid.Parse("11111111-2222-3333-4444-555555555555"), "vegan", "Almond Coconut Bliss", "Almond Coconut", 90, 0, false, false, 2.55f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000013") },
                new Popsicle(Guid.Parse("22222222-3333-4444-5555-666666666666"), "gourmet", "Salted Caramel Indulgence", "Salted Caramel", 145, 260, false, false, 3.55f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000014") },
                new Popsicle(Guid.Parse("33333333-4444-5555-6666-777777777777"), "gourmet", "Matcha Latte Love", "Matcha Latte", 120, 700, false, false, 3.15f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000014") },
                new Popsicle(Guid.Parse("44444444-5555-6666-7777-888888888888"), "refresh", "Cucumber Lime Cooler", "Cucumber Lime", 55, 320, true, false, 2.20f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000015") },
                new Popsicle(Guid.Parse("55555555-6666-7777-8888-999999999999"), "lowcal", "Blood Orange Burst", "Blood Orange", 65, 444, false, false, 1.70f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000005") },
                new Popsicle(Guid.Parse("66666666-7777-8888-9999-000000000000"), "tropical", "Dragonfruit Dream", "Dragonfruit", 102, 132, true, false, 2.75f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000003") },
                new Popsicle(Guid.Parse("77777777-8888-9999-0000-111111111111"), "protein", "Mocha Coffee Crisp", "Mocha Coffee", 125, 245, false, false, 3.10f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000004") },
                new Popsicle(Guid.Parse("88888888-9999-0000-1111-222222222222"), "dessert", "Banana Split Bliss", "Banana Split", 150, 500, false, false, 3.60f) { BrandId = Guid.Parse("10000000-0000-0000-0000-000000000006") }
            );
        });
    }
}