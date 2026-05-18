using Bogus;
using Domain;

namespace Infrastructure
{
    public static class DBInitializer
    {
        public static async Task seedData(AppDbContext context)
        {
            if (context.WarehouseZones.Any()) return;
            Faker<WarehouseZone> warehouseZoneFaker = new Faker<WarehouseZone>()
                .RuleFor(a => a.Name, f => f.Lorem.Sentence(3).TrimEnd('.'))
                .RuleFor(a => a.Code, f => f.Random.AlphaNumeric(10).ToUpper())
                .RuleFor(a => a.Description, f => f.Lorem.Paragraph())
                .RuleFor(a => a.Capacity, f => f.Random.Int(1, 100))
                .RuleFor(a => a.IsActive, f => f.Random.Bool())
                .RuleFor(a => a.CreatedAt, f => f.Date.Past())
                .RuleFor(a => a.UpdatedAt, f => f.Date.Recent());

            List<WarehouseZone> warehouseZones = warehouseZoneFaker.Generate(100);
          
            await context.WarehouseZones.AddRangeAsync(warehouseZones);
            await context.SaveChangesAsync();
        }
    }
}
