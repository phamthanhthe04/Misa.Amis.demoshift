using MISA.AMIS.SX.Core.Enums;

namespace MISA.AMIS.SX.Core.DTOs
{
    /// <summary>
    /// Tiêu chí lọc nâng cao cho một trường 
    /// </summary>
    public class FilterCriteria
    {
        /// <summary>
        /// Tên trường  (property name ho?c column name)
        /// </summary>
        public string Field { get; set; } = string.Empty;
        
        /// <summary>
        /// Toán tử lọc 
        /// </summary>
        public FilterOperator Operator { get; set; } = FilterOperator.Contains;
        
        /// <summary>
        /// Giá trị lọc  (có th? là string, number, array...)
        /// </summary>
        public object? Value { get; set; }
        
        /// <summary>
        /// Logic kết hợp với tiêu chí  (AND/OR)
        /// </summary>
        public string LogicOperator { get; set; } = "AND";
    }
}
