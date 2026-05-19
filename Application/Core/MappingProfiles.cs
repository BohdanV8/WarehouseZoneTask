using System;
using System.Collections.Generic;
using System.Text;
using Application.WarehouseZones.DTOs;
using AutoMapper;
using Domain;
namespace Application.Core
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles() { 
            CreateMap<WarehouseZoneDto, WarehouseZone>();
            CreateMap<WarehouseZone, WarehouseZoneDto>();
            CreateMap<WarehouseDto, Warehouse>();
            CreateMap<Warehouse, WarehouseDto>();
        }
    }
}
