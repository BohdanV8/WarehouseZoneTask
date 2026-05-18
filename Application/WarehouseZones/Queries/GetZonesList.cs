using Application.Core;
using Application.WarehouseZones.DTOs;
using AutoMapper;
using Domain;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Application.WarehouseZones.Queries
{
    public class GetZonesList
    {
        public class Query(ZoneParams zoneParams) : IRequest<Result<PageList<WarehouseZoneDto>>>
        {
            public ZoneParams ZoneParams { get; set; } = zoneParams;
        }

        public class Handler : IRequestHandler<Query, Result<PageList<WarehouseZoneDto>>>
        {
            private readonly IMapper _mapper;
            private readonly AppDbContext _appDbContext;
            public Handler(IMapper mapper, AppDbContext appDbContext)
            {
                _mapper = mapper;
                _appDbContext = appDbContext;
            }
            public async Task<Result<PageList<WarehouseZoneDto>>> Handle(Query request, CancellationToken cancellationToken)
            {
                var query = _appDbContext.WarehouseZones.AsQueryable();

                if (!string.IsNullOrEmpty(request.ZoneParams.SearchTerm))
                {
                    string? search = request.ZoneParams.SearchTerm.ToLower();
                    query = query.Where(a => a.Name.ToLower().Contains(search) || a.Code.ToLower().Contains(search));
                }

                if(request.ZoneParams.IsActive != null)
                {
                    query = query.Where(a => a.IsActive == request.ZoneParams.IsActive);
                }

                int count = await query.CountAsync(cancellationToken);

                List<WarehouseZone> zones = await query
                    .Skip((request.ZoneParams.PageNumber - 1) * request.ZoneParams.PageSize)
                    .Take(request.ZoneParams.PageSize)
                    .ToListAsync(cancellationToken);

                List<WarehouseZoneDto> mappedZones = _mapper.Map<List<WarehouseZoneDto>>(zones);

                PageList<WarehouseZoneDto> pageList = new PageList<WarehouseZoneDto>(mappedZones, count, request.ZoneParams.PageNumber, request.ZoneParams.PageSize);

                return Result<PageList<WarehouseZoneDto>>.Success(pageList);
            }
        }
    }
}
