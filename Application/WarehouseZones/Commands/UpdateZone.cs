using Application.Core;
using Application.WarehouseZones.DTOs;
using AutoMapper;
using Domain;
using Infrastructure;
using MediatR;

namespace Application.WarehouseZones.Commands
{
    public class UpdateZone
    {
        public class Command : IRequest<Result<string>>
        {
            public Guid Id { get; set; }
            public WarehouseZoneDto WarehouseZoneDto { get; set; }
            public Command(Guid id, WarehouseZoneDto warehouseZoneDto)
            {
                Id = id;
                WarehouseZoneDto = warehouseZoneDto;
            }   
        }

        public class Handler(AppDbContext appDbContext, IMapper mapper) : IRequestHandler<Command, Result<string>>
        {
            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                WarehouseZone? warehouseZone = await appDbContext.WarehouseZones.FindAsync(new object[] { request.Id }, cancellationToken);
                if (warehouseZone == null) 
                {
                    return Result<string>.Failure("Warehouse zone not found", 404);
                }
                string originalCode = warehouseZone.Code;
                mapper.Map(request.WarehouseZoneDto, warehouseZone);
                warehouseZone.Code = originalCode;
                warehouseZone.UpdatedAt = DateTime.UtcNow;
                bool result = await appDbContext.SaveChangesAsync(cancellationToken) > 0;
                if (!result)
                {
                    return Result<string>.Failure("Failed to update warehouse zone", 400);
                }
                return Result<string>.Success(warehouseZone.Id.ToString());
            }
        }
    }
}
