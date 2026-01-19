using System;
using MISA.AMIS.SX.Core.Common;

namespace MISA.AMIS.SX.Core.Entities
{
    /// <summary>
    /// Entity biểu diễn ca làm việc
    /// Mapping: shift_id (GUID) → Id (Guid)
    /// Mapping: shift_status → Status
    /// </summary>
    /// Created by : PTThe (06/06/2024)
    public class Shift : BaseEntity
    {
        // Map DB primary key shift_id (CHAR(36) GUID) to Guid Id here and hide BaseEntity.Id
        // ⭐ KHÔNG hiển thị trên table, chỉ dùng internal
        [Column("shift_id")] 
        public new Guid Id { get; set; } = Guid.NewGuid();

        // ⭐ KHÔNG hiển thị trên table, chỉ dùng internal
        [Column("tenant_id")] 
        public Guid TenantId { get; set; }
        
        // ✅ Hiển thị trên table: Mã ca
        [Column("shift_code", Searchable = true, Sortable = true)] 
        public string ShiftCode { get; set; } = string.Empty;
        
        // ✅ Hiển thị trên table: Tên ca
        [Column("shift_name", Searchable = true, Sortable = true)] 
        public string ShiftName { get; set; } = string.Empty;

        // ✅ Hiển thị trên table: Giờ vào ca (CHỈ sort, KHÔNG search, KHÔNG filter nâng cao)
        [Column("start_time", Sortable = true)] 
        public TimeSpan StartTime { get; set; }
        
        // ✅ Hiển thị trên table: Giờ hết ca (CHỈ sort, KHÔNG search, KHÔNG filter nâng cao)
        [Column("end_time", Sortable = true)] 
        public TimeSpan EndTime { get; set; }
        
        // ✅ Hiển thị trên table: Giờ bắt đầu nghỉ (CHỈ sort, KHÔNG search, KHÔNG filter nâng cao)
        [Column("break_start_time", Sortable = true)] 
        public TimeSpan? BreakStartTime { get; set; }
        
        // ✅ Hiển thị trên table: Giờ kết thúc nghỉ (CHỈ sort, KHÔNG search, KHÔNG filter nâng cao)
        [Column("break_end_time", Sortable = true)] 
        public TimeSpan? BreakEndTime { get; set; }

        // ✅ Hiển thị trên table: Tổng giờ làm (sort + filter nâng cao kiểu số)
        [Column("working_hour", Sortable = true)] 
        public decimal WorkingHour { get; set; }
        
        // ✅ Hiển thị trên table: Tổng giờ nghỉ (sort + filter nâng cao kiểu số)
        [Column("break_hour", Sortable = true)] 
        public decimal BreakHour { get; set; }

        // ⭐ KHÔNG hiển thị trên table, chỉ hiện trong form chi tiết
        [Column("description")] 
        public string? Description { get; set; }

        // ✅ Hiển thị trên table: Trạng thái (sort + search text + filter dropdown)
        [Column("shift_status", Searchable = true, Sortable = true)] 
        public int Status { get; set; } = 1;

        // ⭐ KHÔNG dùng trực tiếp, dùng CreatedByName từ DTO
        [Column("created_by")] 
        public Guid CreatedBy { get; set; }
        
        // ⭐ KHÔNG dùng trực tiếp, dùng UpdatedByName từ DTO
        [Column("updated_by")] 
        public Guid? UpdatedBy { get; set; }

        // Validation constraints
        public const int ShiftCodeMaxLength = 20;
        public const int ShiftNameMaxLength = 50;
    }
}