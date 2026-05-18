using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Core
{
    public class PageList<T>(IEnumerable<T> items, int count, int pageNumber, int pageSize)
    {
        public List<T> Items { get; set; } = items.ToList();
        public int Count { get; set; } = count;
        public int PageNumber { get; set; } = pageNumber;
        public int PageSize { get; set; } = pageSize;
        public int TotalPages { get; set; } = (int) Math.Ceiling(count / (double) pageSize);
    }
}
