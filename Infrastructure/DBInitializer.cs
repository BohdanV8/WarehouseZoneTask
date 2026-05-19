using Bogus;
using Domain;

namespace Infrastructure
{
    public static class DBInitializer
    {
        public static async Task seedData(AppDbContext context)
        {
            int codeCounter = 1;
            if (context.Warehouses.Any()) return;
            Faker<Warehouse> warehouseFaker = new Faker<Warehouse>()
                .RuleFor(a => a.Id, f => Guid.NewGuid())
                .RuleFor(a => a.Name, f => f.Company.CompanyName())
                .RuleFor(a => a.Address, f => f.Address.FullAddress())
                .RuleFor(a => a.CreatedAt, f => f.Date.Past())
                .RuleFor(a => a.UpdatedAt, f => f.Date.Recent());

            List<Warehouse> warehouses = warehouseFaker.Generate(10);
            await context.Warehouses.AddRangeAsync(warehouses);
            Guid[] warehouseIds = warehouses.Select(w => w.Id).ToArray();
            Faker<WarehouseZone> warehouseZoneFaker = new Faker<WarehouseZone>()
                .RuleFor(a => a.Id, f => Guid.NewGuid())
                .RuleFor(a => a.Name, f => f.Lorem.Sentence(3).TrimEnd('.'))
                .RuleFor(a => a.Code, f => $"ZONE-{codeCounter++:D3}")
                .RuleFor(a => a.Description, f => f.Lorem.Paragraph())
                .RuleFor(a => a.Capacity, f => f.Random.Int(1, 100))
                .RuleFor(a => a.IsActive, f => f.Random.Bool())
                .RuleFor(a => a.CreatedAt, f => f.Date.Past())
                .RuleFor(a => a.UpdatedAt, f => f.Date.Recent())
                .RuleFor(a => a.WarehouseId, f => f.PickRandom(warehouseIds));

            List<WarehouseZone> warehouseZones = warehouseZoneFaker.Generate(100);
          
            await context.WarehouseZones.AddRangeAsync(warehouseZones);
            await context.SaveChangesAsync();
        }
    }
}
