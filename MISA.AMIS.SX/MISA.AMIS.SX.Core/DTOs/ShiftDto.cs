using System;

namespace MISA.AMIS.SX.Core.DTOs
{
    /// <summary>
    /// DTO tr? v? cho client (Response)
    /// K? th?a AuditableDto ?? tái s? d?ng audit properties
    /// </summary>
    public class ShiftDto : AuditableDto
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string ShiftCode { get; set; } = string.Empty;
        public string ShiftName { get; set; } = string.Empty;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public TimeSpan? BreakStartTime { get; set; }
        public TimeSpan? BreakEndTime { get; set; }
        
        // Working hours
        public decimal WorkingHour { get; set; }
        public decimal BreakHour { get; set; }
        
        public string? Description { get; set; }
        public int Status { get; set; }
        
        // Audit properties inherited from AuditableDto:
        // - CreatedBy, CreatedAt, UpdatedBy, UpdatedAt
        // - CreatedByName, UpdatedByName
    }
}