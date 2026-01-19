using System;

namespace MISA.AMIS.SX.Core.DTOs
{
    /// <summary>
    /// Base DTO cho các thuộc tính audit (CreatedBy, UpdatedBy, timestamps)
    /// </summary>
    public abstract class AuditableDto
    {
        /// <summary>
        /// ID người tạo 
        /// </summary>
        public Guid CreatedBy { get; set; }
        
        /// <summary>
        /// Thời gian tạo 
        /// </summary>
        public DateTime CreatedAt { get; set; }
        
        /// <summary>
        /// ID người cập nhật
        /// </summary>
        public Guid? UpdatedBy { get; set; }
        
        /// <summary>
        /// Thời gian cập nhật
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
        
        /// <summary>
        /// Tên người tạo  (human-readable)
        /// </summary>
        public string? CreatedByName { get; set; }
        
        /// <summary>
        /// Tên người cập nhật (human-readable)
        /// </summary>
        public string? UpdatedByName { get; set; }
    }
}
