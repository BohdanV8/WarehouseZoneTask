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
        public class Query: IRequest<Result<GetWarehouseDto[]>>
        {
            
        }

        public class Handler(AppDbContext appDbContext, IMapper mapper) : IRequestHandler<Query, Result<GetWarehouseDto[]>>
        {
            public async Task<Result<GetWarehouseDto[]>> Handle(Query request, CancellationToken cancellationToken)
            {
                GetWarehouseDto[] warehouses = await appDbContext.Warehouses.ProjectTo<GetWarehouseDto>(mapper.ConfigurationProvider).ToArrayAsync(cancellationToken);
                return Result<GetWarehouseDto[]>.Success(warehouses);
            }
        }
    }
}
