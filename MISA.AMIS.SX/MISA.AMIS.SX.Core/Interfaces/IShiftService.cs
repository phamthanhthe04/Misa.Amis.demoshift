using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MISA.AMIS.SX.Core.DTOs;
using MISA.AMIS.SX.Core.Entities;

namespace MISA.AMIS.SX.Core.Interfaces
{
    /// <summary>
    /// N?i dung hàm
    /// </summary>
    /// Ch?c n?ng: Service cho Shift (business logic)
    /// Created by : PTThe (06/06/2024)
    public interface IShiftService
    {
        /// <summary>
        /// N?i dung hàm
        /// </summary>
        /// Ch?c n?ng: L?y danh sách phân trang
        /// Created by : PTThe (06/06/2024)
        Task<PagedResult<ShiftDto>> GetAllAsync(Guid tenantId, int pageIndex, int pageSize, string? q = null, int? status = null, string? sortBy = null, string? sortDir = null);

        /// <summary>
        /// L?y danh sách v?i l?c nâng cao
        /// </summary>
        Task<PagedResult<ShiftDto>> GetAllAdvancedAsync(Guid tenantId, AdvancedFilterRequest request);

        /// <summary>
        /// L?y chi ti?t ca làm vi?c (tr? v? DTO v?i user names)
        /// </summary>
        Task<ShiftDto?> GetByIdAsync(Guid tenantId, Guid id);

        /// <summary>
        /// T?o m?i ca làm vi?c (tr? v? DTO)
        /// </summary>
        Task<ShiftDto> CreateAsync(Guid tenantId, Shift entity, Guid createdBy);

        /// <summary>
        /// C?p nh?t ca làm vi?c (tr? v? DTO)
        /// </summary>
        Task<ShiftDto> UpdateAsync(Guid tenantId, Guid id, Shift entity, Guid updatedBy);

        /// <summary>
        /// N?i dung hàm
        /// </summary>
        /// Ch?c n?ng: Xóa (soft) nhi?u id
        /// Created by : PTThe (06/06/2024)
        Task<int> DeleteAsync(Guid tenantId, IEnumerable<Guid> ids, Guid deletedBy);

        /// <summary>
        /// Bulk update status for multiple shifts
        /// </summary>
        Task<int> UpdateStatusAsync(Guid tenantId, IEnumerable<Guid> ids, int status, Guid updatedBy);
    }
}