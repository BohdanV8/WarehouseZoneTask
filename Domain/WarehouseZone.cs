using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
namespace Domain
{
    public class WarehouseZone
    {
        public Guid Id { get; set; }
        public required string Code { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public int Capacity { get => _capacity; set => _capacity = (value > 0 ? value : throw new ArgumentException("Capacity must be greater than 0")); }
        public bool IsActive { get; set; } = false;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public Guid WarehouseId { get; set; }
        public Warehouse Warehouse { get; set; }

        private int _capacity;
    }
}
