using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Logging;
using MISA.AMIS.SX.Core.DTOs;
using MISA.AMIS.SX.Core.Entities;
using MISA.AMIS.SX.Core.Interfaces;

namespace MISA.AMIS.SX.Infrastructure.Repositories
{
    /// <summary>
    /// Repository Dapper cho Shift
    /// </summary>
    public class ShiftRepository : BaseRepository, IShiftRepository
    {
        public ShiftRepository(Func<IDbConnection> connectionFactory) : base(connectionFactory)
        {
        }

        public async Task<PagedResult<ShiftDto>> GetAllAsync(Guid tenantId, int pageIndex, int pageSize, string? q = null, int? status = null, string? sortBy = null, string? sortDir = null)
        {
            // Build filters for WHERE clause
            var filters = new Dictionary<string, object?>
            {
                { "TenantId", tenantId }
            };

            if (status.HasValue)
                filters["Status"] = status.Value;

            // Build WHERE clause using base method
            var whereClauseWithParams = BuildWhereFromFilters<Shift>(filters, q);

            // Use base generic method
            return await QueryPagedWithJoinAsync<Shift, ShiftDto>(
                tenantId,
                "shift",
                "s",
                whereClauseWithParams,
                pageIndex,
                pageSize,
                sortBy,
                sortDir,
                "created_at DESC"
            );
        }

        public async Task<Shift?> GetByIdAsync(Guid tenantId, Guid id)
        {
            // Use BaseRepository generic GetByIdAsync
            return await GetByIdAsync<Shift>(tenantId, id, "shift");
        }

        public async Task<Shift> AddAsync(Shift entity)
        {
            // Use BaseRepository generic InsertAsync
            await InsertAsync(entity, "shift");
            return entity;
        }

        public async Task<Shift> UpdateAsync(Shift entity)
        {
            // ⭐ Validate entity has required IDs
            if (entity.Id == Guid.Empty)
            {
                throw new ArgumentException("Shift ID is required for update");
            }
            if (entity.TenantId == Guid.Empty)
            {
                throw new ArgumentException("Tenant ID is required for update");
            }

            // Build WHERE clause for update
            var where = "tenant_id = @TenantId AND shift_id = @Id";
            var whereParams = new DynamicParameters();
            whereParams.Add("TenantId", entity.TenantId);
            whereParams.Add("Id", entity.Id);

            // Use BaseRepository generic UpdateAsync
            var affected = await UpdateAsync(entity, "shift", where, whereParams);
            if (affected <= 0)
            {
                throw new InvalidOperationException($"Update failed: no rows affected. TenantId: {entity.TenantId}, ShiftId: {entity.Id}");
            }

            return entity;
        }

        public async Task<int> DeleteAsync(Guid tenantId, IEnumerable<Guid> ids, Guid deletedBy)
        {
            // Use BaseRepository generic BulkSoftDeleteAsync
            return await BulkSoftDeleteAsync<Shift>(tenantId, ids, deletedBy, "shift");
        }

        public async Task<bool> ExistsByCodeAsync(Guid tenantId, string shiftCode, Guid? excludeId = null)
        {
            // Use explicit SQL with binary collation to make comparison accent- and case-sensitive
            using var db = CreateConnection();

            var sql = @"
SELECT COUNT(1)
FROM `shift`
WHERE `tenant_id` = @TenantId
  AND `shift_code` COLLATE utf8mb4_bin = @ShiftCode";

            if (excludeId.HasValue)
            {
                sql += "\n  AND `shift_id` <> @ExcludeId";
            }

            var count = await db.ExecuteScalarAsync<int>(sql, new { TenantId = tenantId, ShiftCode = shiftCode, ExcludeId = excludeId });
            return count > 0;
        }

        public async Task<int> UpdateStatusAsync(Guid tenantId, IEnumerable<Guid> ids, int status, Guid updatedBy)
        {
            // Use shift_status field name
            return await BulkUpdateFieldAsync<Shift>(tenantId, ids, "shift_status", status, updatedBy, "shift");
        }

        public async Task<PagedResult<ShiftDto>> GetAllAdvancedAsync(Guid tenantId, AdvancedFilterRequest request)
        {
            // Build initial clauses (tenant only)
            var initialClauses = new List<string>
            {
                "s.`tenant_id` = @TenantId"
            };

            // Build advanced WHERE clause using base method
            var (where, parameters) = BuildAdvancedWhere<Shift>(request.Filters, initialClauses);
            parameters.Add("TenantId", tenantId);

            var whereClauseWithParams = (where, parameters);

            // Use base generic method
            return await QueryPagedWithJoinAsync<Shift, ShiftDto>(
                tenantId,
                "shift",
                "s",
                whereClauseWithParams,
                request.PageIndex,
                request.PageSize,
                request.SortBy,
                request.SortDir,
                "created_at DESC"
            );
        }
    }
}