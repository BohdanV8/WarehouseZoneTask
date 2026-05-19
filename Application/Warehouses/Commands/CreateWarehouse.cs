using Application.Core;
using Application.WarehouseZones.DTOs;
using AutoMapper;
using Domain;
using Infrastructure;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Warehouses.Commands
{
    public class CreateWarehouse
    {
        public class Command(CreateWarehouseDto warehouse) : IRequest<Result<string>>
        {
            public CreateWarehouseDto Warehouse { get; set; } = warehouse;
        }

        public class Handler(AppDbContext _appDbContext, IMapper _mapper) : IRequestHandler<Command, Result<string>>
        {
            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                Warehouse warehouse = _mapper.Map<Warehouse>(request.Warehouse);
                warehouse.CreatedAt = DateTime.UtcNow;
                warehouse.UpdatedAt = DateTime.UtcNow;
                _appDbContext.Warehouses.Add(warehouse);
                bool result = await _appDbContext.SaveChangesAsync(cancellationToken) > 0;
                if (!result) return Result<string>.Failure("Failed to create warehouse", 500);
                return Result<string>.Success(warehouse.Id.ToString());
            }
        }
    }
}
