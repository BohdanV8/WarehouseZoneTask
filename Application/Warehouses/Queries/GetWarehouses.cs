using Application.Core;
using Application.WarehouseZones.DTOs;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Warehouses.Queries
{
    public class GetWarehouses
    {
        public class Query: IRequest<Result<WarehouseDto[]>>
        {
            
        }

        public class Handler(AppDbContext appDbContext, IMapper mapper) : IRequestHandler<Query, Result<WarehouseDto[]>>
        {
            public async Task<Result<WarehouseDto[]>> Handle(Query request, CancellationToken cancellationToken)
            {
                WarehouseDto[] warehouses = await appDbContext.Warehouses.ProjectTo<WarehouseDto>(mapper.ConfigurationProvider).ToArrayAsync(cancellationToken);
                return Result<WarehouseDto[]>.Success(warehouses);
            }
        }
    }
}
