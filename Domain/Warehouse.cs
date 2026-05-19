using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Warehouse
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Address { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public ICollection<WarehouseZone> Zones { get; set; } = new List<WarehouseZone>();
    }
}
