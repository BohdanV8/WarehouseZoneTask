using System;
using System.Collections.Generic;
using System.Text;

namespace Application.WarehouseZones.Queries
{
    public class ZoneParams
    {
        private const int MaxPageSize = 50;
        public int PageNumber { get; set; } = 1;

        private int _pageSize = 10;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value > MaxPageSize) ? MaxPageSize : value;
        }
        public string? SearchTerm { get; set; }
        public bool? IsActive { get; set; }
    }
}
