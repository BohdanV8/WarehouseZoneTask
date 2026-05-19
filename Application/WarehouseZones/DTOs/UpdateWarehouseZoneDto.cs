using System;
using System.Collections.Generic;
using System.Text;

namespace Application.WarehouseZones.DTOs
{
    public class UpdateWarehouseZoneDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Capacity { get; set; }
    }
}
