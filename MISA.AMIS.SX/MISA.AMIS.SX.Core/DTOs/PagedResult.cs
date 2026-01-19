using System.Collections.Generic;

namespace MISA.AMIS.SX.Core.DTOs
{
    /// <summary>
    /// N?i dung hàm
    /// </summary>
    /// Chức năng : kết quả phân trang 
    /// Created by : PTThe (11/01/2024)
    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
}