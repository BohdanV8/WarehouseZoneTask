using Application.Core;
using Application.WarehouseZones.DTOs;
using AutoMapper;
using Infrastructure;
using MediatR;
using Domain;
using Microsoft.EntityFrameworkCore;
namespace Application.WarehouseZones.Commands
{
    public class AddWarehouseZone
    {
        public class Command : IRequest<Result<string>>
        {
            public WarehouseZoneDto CreateWarehouseZoneDto { get; set; }
            public Command(WarehouseZoneDto createWarehouseZoneDto)
            {
                CreateWarehouseZoneDto = createWarehouseZoneDto;
            }
        }

        public class Handler(AppDbContext appDbContext, IMapper mapper) : IRequestHandler<Command, Result<string>>
        {
            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                bool warehouseExists = await appDbContext.Warehouses.AnyAsync(w => w.Id == request.CreateWarehouseZoneDto.WarehouseId, cancellationToken);
                if (!warehouseExists)
                {
                    return Result<string>.Failure("Warehouse not found", 404);
                }

                bool codeExists = await appDbContext.WarehouseZones.AnyAsync(z => z.Code == request.CreateWarehouseZoneDto.Code, cancellationToken);

                if (codeExists)
                {
                    return Result<string>.Failure("Zone with this code already exists", 400);
                }
                WarehouseZone warehouseZone = mapper.Map<WarehouseZone>(request.CreateWarehouseZoneDto);
                warehouseZone.CreatedAt = DateTime.UtcNow;
                warehouseZone.UpdatedAt = DateTime.UtcNow;
                warehouseZone.IsActive = true;
                appDbContext.WarehouseZones.Add(warehouseZone);
              
                bool result = await appDbContext.SaveChangesAsync(cancellationToken) > 0;
                if (!result)
                {
                    return Result<string>.Failure("Failed to create warehouse zone", 500);
                }
                return Result<string>.Success(warehouseZone.Id.ToString());
            }
        }
    }
}
