using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MISA.AMIS.SX.Core.DTOs;
using MISA.AMIS.SX.Core.Entities;

namespace MISA.AMIS.SX.Core.Interfaces
{
    /// <summary>
    /// Repository interface for Shift entity
    /// </summary>
    public interface IShiftRepository
    {
        /// <summary>
        /// Get paginated list with basic filters
        /// </summary>
        Task<PagedResult<ShiftDto>> GetAllAsync(Guid tenantId, int pageIndex, int pageSize, string? q = null, int? status = null, string? sortBy = null, string? sortDir = null);

        /// <summary>
        /// Get paginated list with advanced filters
        /// </summary>
        Task<PagedResult<ShiftDto>> GetAllAdvancedAsync(Guid tenantId, AdvancedFilterRequest request);

        /// <summary>
        /// Get single shift by id
        /// </summary>
        Task<Shift?> GetByIdAsync(Guid tenantId, Guid id);

        /// <summary>
        /// Add new shift
        /// </summary>
        Task<Shift> AddAsync(Shift entity);

        /// <summary>
        /// Update existing shift
        /// </summary>
        Task<Shift> UpdateAsync(Shift entity);

        /// <summary>
        /// Soft delete multiple shifts
        /// </summary>
        Task<int> DeleteAsync(Guid tenantId, IEnumerable<Guid> ids, Guid deletedBy);

        /// <summary>
        /// Check if shift code exists (excluding specific id for update)
        /// </summary>
        Task<bool> ExistsByCodeAsync(Guid tenantId, string shiftCode, Guid? excludeId = null);

        /// <summary>
        /// Bulk update status
        /// </summary>
        Task<int> UpdateStatusAsync(Guid tenantId, IEnumerable<Guid> ids, int status, Guid updatedBy);
    }
}