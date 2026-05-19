using System;
using System.Collections.Generic;
using System.Text;

namespace Application.WarehouseZones.DTOs
{
    public class GetWarehouseDto
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Address { get; set; }
    }
}
