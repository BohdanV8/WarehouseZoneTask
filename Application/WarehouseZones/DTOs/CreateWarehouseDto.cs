using System;
using System.Collections.Generic;
using System.Text;

namespace Application.WarehouseZones.DTOs
{
    public class CreateWarehouseDto
    {
        public required string Name { get; set; }
        public required string Address { get; set; }
    }
}
