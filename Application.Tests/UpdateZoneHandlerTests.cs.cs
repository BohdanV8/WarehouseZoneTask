using Application.WarehouseZones.Commands;
using Application.WarehouseZones.DTOs;
using AutoMapper;
using Domain;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Tests
{
    public class UpdateZoneHandlerTests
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
            var config = new AutoMapper.MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new Application.Core.MappingProfiles());
            }, NullLoggerFactory.Instance);

            return config.CreateMapper();
        }

        [Fact]
        public async Task Handle_Should_UpdateOnlyProvidedFields_When_PartialUpdate()
        {
            var dbContext = GetInMemoryDbContext();
            var zoneId = Guid.NewGuid();

            dbContext.WarehouseZones.Add(new WarehouseZone
            {
                Id = zoneId,
                Code = "ZONE-UPDATE",
                Name = "Original Name",
                Description = "Original Description",
                Capacity = 50,
                IsActive = true
            });
            await dbContext.SaveChangesAsync();

            var mapper = GetMapper();
            var handler = new UpdateZone.Handler(dbContext, mapper);

            var updateDto = new UpdateWarehouseZoneDto
            {
                Capacity = 150
            };

            var command = new UpdateZone.Command(zoneId, updateDto);

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result.isSuccess);

            var updatedZone = await dbContext.WarehouseZones.FindAsync(zoneId);

            Assert.NotNull(updatedZone);
            Assert.Equal(150, updatedZone.Capacity);
            Assert.Equal("Original Name", updatedZone.Name);
            Assert.Equal("Original Description", updatedZone.Description);
        }

        [Fact]
        public async Task Handle_Should_ReturnFailure_When_ZoneDoesNotExist()
        {
            var dbContext = GetInMemoryDbContext();
            var mapper = GetMapper();
            var handler = new UpdateZone.Handler(dbContext, mapper);

            var randomId = Guid.NewGuid();
            var updateDto = new UpdateWarehouseZoneDto { Name = "New Name" };

            var command = new UpdateZone.Command(randomId, updateDto);

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.False(result.isSuccess);
             Assert.Equal("Warehouse zone not found", result.Error);
        }
    }
}
