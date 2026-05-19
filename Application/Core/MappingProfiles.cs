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
            CreateMap<CreateWarehouseDto, Warehouse>();
            CreateMap<Warehouse, CreateWarehouseDto>();
            CreateMap<Warehouse, GetWarehouseDto>().ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id));
            CreateMap<GetWarehouseDto, Warehouse>();
            CreateMap<UpdateWarehouseZoneDto, WarehouseZone>()
                .ForMember(dest => dest.Name, opt => opt.Condition(src => src.Name != null))
                .ForMember(dest => dest.Description, opt => opt.Condition(src => src.Description != null))
                .ForMember(dest => dest.Capacity, opt =>
                {
                    opt.Condition(src => src.Capacity.HasValue);
                    opt.MapFrom(src => src.Capacity.Value);});
        }
    }
}
