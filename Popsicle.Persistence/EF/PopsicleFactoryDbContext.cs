using Microsoft.EntityFrameworkCore;
using PopsicleFactoryAPI.Domain.Models;
using PopsicleFactoryAPI.Persistence.Constants;

namespace PopsicleFactoryAPI.Persistence.EF;

public class PopsicleFactoryDbContext : DbContext
{
    public DbSet<Popsicle> Popsicles => Set<Popsicle>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var dbPath = Path.Combine(AppContext.BaseDirectory, PersistenceConstants.Database.DefaultSqliteFileName);
            optionsBuilder.UseSqlite($"Data Source={dbPath}", o =>
                o.MigrationsAssembly(typeof(PopsicleFactoryDbContext).Assembly.FullName));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Popsicle>(b =>
        {
            b.ToTable(PersistenceConstants.Tables.Popsicles);
            b.HasKey(p => p.Id);

            b.Property(p => p.Type).IsRequired().HasMaxLength(100);
            b.Property(p => p.Name).IsRequired().HasMaxLength(100);
            b.Property(p => p.Flavor).IsRequired().HasMaxLength(100);
            b.Property(p => p.Calories).IsRequired();
            b.Property(p => p.IsSeasonal).IsRequired();
            b.Property(p => p.IsDeleted).IsRequired();

            b.Property(p => p.Price)
                .IsRequired()
                .HasDefaultValue(0f)
                .HasConversion(
                    v => (float)Math.Round(v, 2),
                    v => v);                      

            b.Property(p => p.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            b.HasIndex(p => p.Type);
            b.HasIndex(p => p.Name);
            b.HasIndex(p => p.Flavor);
            b.HasIndex(p => new { p.Type, p.Name, p.Flavor });

            b.HasQueryFilter(p => !p.IsDeleted);

            //test data
            b.HasData(
                new Popsicle(Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "classic", "Classic Cherry", "Cherry", 80, false, price: 1.95f),
                new Popsicle(Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "summer", "Summer Mango", "Mango", 95, true, price: 2.55f),
                new Popsicle(Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"), "tropical", "Tropical Pineapple", "Pineapple", 90, true, price: 2.49f),
                new Popsicle(Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"), "classic", "Classic Orange", "Orange", 85, false, price: 2.05f),
                new Popsicle(Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), "classic", "Classic Grape", "Grape", 88, false, price: 2.09f),
                new Popsicle(Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"), "summer", "Summer Watermelon", "Watermelon", 70, true, price: 2.35f),
                new Popsicle(Guid.Parse("11111111-1111-1111-1111-111111111111"), "protein", "Strawberry Banana Burst", "Strawberry Banana", 110, false, price: 2.89f),
                new Popsicle(Guid.Parse("22222222-2222-2222-2222-222222222222"), "lowcal", "Lemon Zest", "Lemon", 60, false, price: 1.65f),
                new Popsicle(Guid.Parse("33333333-3333-3333-3333-333333333333"), "dessert", "Chocolate Fudge Delight", "Chocolate Fudge", 140, false, price: 3.45f),
                new Popsicle(Guid.Parse("44444444-4444-4444-4444-444444444444"), "dessert", "Vanilla Bean Dream", "Vanilla Bean", 130, false, price: 3.25f),
                new Popsicle(Guid.Parse("55555555-5555-5555-5555-555555555555"), "holiday", "Peppermint Twist", "Peppermint", 100, true, price: 3.10f),
                new Popsicle(Guid.Parse("66666666-6666-6666-6666-666666666666"), "holiday", "Eggnog Delight", "Eggnog", 150, true, price: 3.75f),
                new Popsicle(Guid.Parse("77777777-7777-7777-7777-777777777777"), "summer", "Coconut Dream", "Coconut", 105, true, price: 2.70f),
                new Popsicle(Guid.Parse("88888888-8888-8888-8888-888888888888"), "tropical", "Passionfruit Bliss", "Passionfruit", 92, true, price: 2.58f),
                new Popsicle(Guid.Parse("99999999-9999-9999-9999-999999999999"), "tropical", "Guava Paradise", "Guava", 98, true, price: 2.62f),
                new Popsicle(Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeffffffff"), "botanical", "Lavender Honey Fusion", "Lavender Honey", 115, false, price: 2.95f),
                new Popsicle(Guid.Parse("bbbbbbbb-cccc-dddd-eeee-ffffaaaaaaaa"), "botanical", "Rose Lychee Delight", "Rose Lychee", 110, false, price: 2.88f),
                new Popsicle(Guid.Parse("cccccccc-dddd-eeee-ffff-aaaaaaaabbbb"), "kids", "Rainbow Swirl Surprise", "Rainbow Swirl", 75, false, price: 1.85f),
                new Popsicle(Guid.Parse("dddddddd-eeee-ffff-aaaa-bbbbcccccccc"), "energy", "Acai Berry Boost", "Acai Berry", 125, false, price: 3.05f),
                new Popsicle(Guid.Parse("eeeeeeee-ffff-aaaa-bbbb-ccccdddddddd"), "energy", "Green Tea Citrus Splash", "Green Tea Citrus", 95, false, price: 2.40f),
                new Popsicle(Guid.Parse("ffffffff-eeee-dddd-cccc-bbbb11111111"), "spicy", "Chili Mango Tango", "Chili Mango", 100, true, price: 2.95f),
                new Popsicle(Guid.Parse("11111111-2222-3333-4444-555555555555"), "vegan", "Almond Coconut Bliss", "Almond Coconut", 90, false, price: 2.55f),
                new Popsicle(Guid.Parse("22222222-3333-4444-5555-666666666666"), "gourmet", "Salted Caramel Indulgence", "Salted Caramel", 145, false, price: 3.55f),
                new Popsicle(Guid.Parse("33333333-4444-5555-6666-777777777777"), "gourmet", "Matcha Latte Love", "Matcha Latte", 120, false, price: 3.15f),
                new Popsicle(Guid.Parse("44444444-5555-6666-7777-888888888888"), "refresh", "Cucumber Lime Cooler", "Cucumber Lime", 55, true, price: 2.20f),
                new Popsicle(Guid.Parse("55555555-6666-7777-8888-999999999999"), "lowcal", "Blood Orange Burst", "Blood Orange", 65, false, price: 1.70f),
                new Popsicle(Guid.Parse("66666666-7777-8888-9999-000000000000"), "tropical", "Dragonfruit Dream", "Dragonfruit", 102, true, price: 2.75f),
                new Popsicle(Guid.Parse("77777777-8888-9999-0000-111111111111"), "protein", "Mocha Coffee Crisp", "Mocha Coffee", 125, false, price: 3.10f),
                new Popsicle(Guid.Parse("88888888-9999-0000-1111-222222222222"), "dessert", "Banana Split Bliss", "Banana Split", 150, false, price: 3.60f)
            );
        });
    }
}