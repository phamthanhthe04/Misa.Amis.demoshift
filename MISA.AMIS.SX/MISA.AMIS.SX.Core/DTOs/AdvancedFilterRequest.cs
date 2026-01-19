using System.Collections.Generic;

namespace MISA.AMIS.SX.Core.DTOs
{
    /// <summary>
    /// Request DTO cho lọc nâng cao
    /// </summary>
    public class AdvancedFilterRequest
    {
        /// <summary>
        /// Danh sách tiêu chí l?c
        /// </summary>
        public List<FilterCriteria> Filters { get; set; } = new List<FilterCriteria>();
        
        /// <summary>
        /// Trang hiện tại
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// Số bản ghi trên một trang
        /// </summary>
        public int PageSize { get; set; } = 20;
        
        /// <summary>
        /// Cột sắp xếp
        /// </summary>
        public string? SortBy { get; set; }

        /// <summary>
        /// Hướng sắp xếp (ASC/DESC)
        /// </summary>
        public string? SortDir { get; set; }
    }
}
