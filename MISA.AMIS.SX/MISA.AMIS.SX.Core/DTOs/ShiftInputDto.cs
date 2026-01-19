using System;
using System.ComponentModel.DataAnnotations;

namespace MISA.AMIS.SX.Core.DTOs
{
    /// <summary>
    /// Base DTO cho Create/Update Shift
    /// Ch?a các properties chung gi?a Create và Update
    /// </summary>
    public abstract class ShiftInputDto
    {
        [Required(ErrorMessage = "Mã ca làm việc là bắt buộc")]
        [MaxLength(50, ErrorMessage = "Mã ca làm việc không được quá 20 kí tự.")]
        public string ShiftCode { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Tên ca làm việc là bắt buộc")]
        [MaxLength(100, ErrorMessage = "Tên ca làm việc không quá 50 kí tự.")]
        public string ShiftName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Giờ bắt đầu là bắt buộc")]
        public TimeSpan StartTime { get; set; }
        
        [Required(ErrorMessage = "Giờ kết thúc là bắt buộc")]
        public TimeSpan EndTime { get; set; }
        
        public TimeSpan? BreakStartTime { get; set; }
        public TimeSpan? BreakEndTime { get; set; }
        
        // ? Optional - auto-calculate if not provided
        [Range(0, 99.99, ErrorMessage = "Tổng thời gian làm việc phải từ 0 đến 99")]
        public decimal? WorkingHour { get; set; }
        
        [Range(0, 99.99, ErrorMessage = "Tổng thời gian nghỉ phải từ 0 đến 99")]
        public decimal? BreakHour { get; set; }
        
        [MaxLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự")]
        public string? Description { get; set; }
        
        [Range(0, 1, ErrorMessage = "Trạng thái phải là 0(Ngưng sử dụng) hoặc 1 (Dang sử dụng)")]
        public int Status { get; set; } = 1;
    }
}
