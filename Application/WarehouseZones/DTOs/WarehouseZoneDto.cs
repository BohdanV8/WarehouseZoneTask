using System;
using System.Collections.Generic;
using System.Text;

namespace Application.WarehouseZones.DTOs
{
    public class WarehouseZoneDto
    {
        public required string Code { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required int Capacity {  get; set; }
        public required Guid WarehouseId { get; set; }
        public bool? IsActive { get; set; }
    }
}
