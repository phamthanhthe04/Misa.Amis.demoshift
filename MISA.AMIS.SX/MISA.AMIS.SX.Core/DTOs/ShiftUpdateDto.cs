using System;
using System.ComponentModel.DataAnnotations;

namespace MISA.AMIS.SX.Core.DTOs
{
    /// <summary>
    /// DTO d?ng ?? c?p nh?t ca làm vi?c (Request)
    /// Ké th?a ShiftInputDto d? tái s??ng validation và properties
    /// </summary>
    public class ShiftUpdateDto : ShiftInputDto
    {
        // ? T?t c? các thu?p tín inherited t? ShiftInputDto:
        // - ShiftCode, ShiftName (v?i validation)
        // - StartTime, EndTime, BreakStartTime, BreakEndTime
        // - WorkingHour, BreakHour
        // - Description, Status
        
        // Không câ?n thêm properties nào - tâ?t c? ?ã c? trong base class
    }
}