using System;
using System.ComponentModel.DataAnnotations;

namespace MISA.AMIS.SX.Core.DTOs
{
    /// <summary>
    /// DTO dùng ?? t?o m?i ca làm vi?c (Request)
    /// K? th?a ShiftInputDto ?? tái s? d?ng validation và properties
    /// </summary>
    public class ShiftCreateDto : ShiftInputDto
    {
        // ? All properties inherited from ShiftInputDto:
        // - ShiftCode, ShiftName (with validation)
        // - StartTime, EndTime, BreakStartTime, BreakEndTime
        // - WorkingHour, BreakHour
        // - Description, Status
        
        // Không c?n thêm properties nào - t?t c? ?ã có trong base class
    }
}