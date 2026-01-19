using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MISA.AMIS.SX.Core.DTOs
{
    /// <summary>
    /// DTO for bulk status update
    /// </summary>
    public class UpdateStatusDto
    {
        [Required(ErrorMessage = "Danh sách ID là b?t bu?c")]
        [MinLength(1, ErrorMessage = "Ph?i có ít nh?t 1 ID")]
        public IEnumerable<Guid> Ids { get; set; } = new List<Guid>();
        
        [Required(ErrorMessage = "Tr?ng thái là b?t bu?c")]
        [Range(0, 1, ErrorMessage = "Tr?ng thái ph?i là 0 (Ng?ng s? d?ng) ho?c 1 (?ang s? d?ng)")]
        public int Status { get; set; }
    }
}
