using Application.WarehouseZones.Commands;
using Application.WarehouseZones.DTOs;
using AutoMapper;
using Domain;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Application.Tests
{
    public class AddWarehouseZoneHandlerTests
    {
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        private IMapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new Application.Core.MappingProfiles());
            }, NullLoggerFactory.Instance);
            return config.CreateMapper();
        }

        [Fact]
        public async Task Handle_Should_ReturnSuccess_When_DataIsValid()
        {
            var dbContext = GetInMemoryDbContext();
            var mapper = GetMapper();
            var handler = new AddWarehouseZone.Handler(dbContext, mapper);
            var warehouse = new Warehouse
            {
                Id = Guid.NewGuid(),
                Name = "Main Warehouse",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Address = "123 Warehouse St."
            };
            dbContext.Warehouses.Add(warehouse);
            await dbContext.SaveChangesAsync();

            var dto = new WarehouseZoneDto
            {
                Code = "ZONE-A",
                Name = "Main Storage",
                Capacity = 100,
                WarehouseId = warehouse.Id
            };
            var command = new AddWarehouseZone.Command(dto);

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result.isSuccess);
            Assert.NotNull(result.Value); // Має повернути ID у вигляді рядка

            // Перевіряємо, чи дійсно зона збереглася в базі
            var zoneInDb = await dbContext.WarehouseZones.FirstOrDefaultAsync(z => z.Code == "ZONE-A");
            Assert.NotNull(zoneInDb);
            Assert.Equal("Main Storage", zoneInDb.Name);
            Assert.True(zoneInDb.IsActive);
        }

        [Fact]
        public async Task Handle_Should_ReturnFailure_When_CodeAlreadyExists()
        {
            // 1. ARRANGE (Підготовка)
            var dbContext = GetInMemoryDbContext();

            var warehouse = new Warehouse
            {
                Id = Guid.NewGuid(),
                Name = "Second Warehouse",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Address = "125 Warehouse St."
            };
            dbContext.Warehouses.Add(warehouse);
            await dbContext.SaveChangesAsync();
            // Штучно додаємо зону в базу, щоб зімітувати конфлікт кодів
            dbContext.WarehouseZones.Add(new WarehouseZone
            {
                Id = warehouse.Id,
                Code = "ZONE-A",
                Name = "Old Storage",
                Capacity = 50,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
            await dbContext.SaveChangesAsync();

            var mapper = GetMapper();
            var handler = new AddWarehouseZone.Handler(dbContext, mapper);

            // Намагаємося створити НОВУ зону з ТИМ САМИМ кодом "ZONE-A"
            var dto = new WarehouseZoneDto { Code = "ZONE-A", Name = "New Storage", Capacity = 200, WarehouseId = warehouse.Id };
            var command = new AddWarehouseZone.Command(dto);

            // 2. ACT (Дія)
            var result = await handler.Handle(command, CancellationToken.None);

            // 3. ASSERT (Перевірка)
            Assert.False(result.isSuccess); // Має бути помилка
            Assert.Equal("Zone with this code already exists", result.Error);
        }
    }
}
