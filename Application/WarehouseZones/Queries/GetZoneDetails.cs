using Application.Core;
using Application.WarehouseZones.DTOs;
using AutoMapper;
using Domain;
using Infrastructure;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.WarehouseZones.Queries
{
    public class GetZoneDetails
    {
        public class Query : IRequest<Result<WarehouseZoneDto>>
        {
            public Query(Guid id) { this.Id = id; }
            public Guid Id { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<WarehouseZoneDto>>
        {
            private readonly AppDbContext _appDbContext;
            private readonly IMapper _mapper;
            public Handler(AppDbContext appDbContext, IMapper mapper)
            {
                _appDbContext = appDbContext;
                _mapper = mapper;
            }

            public async Task<Result<WarehouseZoneDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                WarehouseZone? warehouseZone = await _appDbContext.WarehouseZones.FindAsync(new object[] { request.Id }, cancellationToken);
                if (warehouseZone == null)
                {
                    return Result<WarehouseZoneDto>.Failure("Warehouse zone not found", 404);
                }
                WarehouseZoneDto warehouseZoneDto = _mapper.Map<WarehouseZoneDto>(warehouseZone);
                return Result<WarehouseZoneDto>.Success(warehouseZoneDto);
            }
        }
    }
}
