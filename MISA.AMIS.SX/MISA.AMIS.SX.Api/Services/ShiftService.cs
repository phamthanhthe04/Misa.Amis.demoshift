using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using MISA.AMIS.SX.Core.DTOs;
using MISA.AMIS.SX.Core.Entities;
using MISA.AMIS.SX.Core.Interfaces;

namespace MISA.AMIS.SX.Api.Services
{
    /// <summary>
    /// Chức năng: ca làm việc service
    /// </summary>
    /// Created by : PTThe (12/01/2025)
    public class ShiftService : IShiftService
    {
        private readonly IShiftRepository _repository;
        private readonly Func<IDbConnection> _connectionFactory;

        public ShiftService(IShiftRepository repository, Func<IDbConnection> connectionFactory)
        {
            _repository = repository;
            _connectionFactory = connectionFactory;
        }
        public async Task<PagedResult<ShiftDto>> GetAllAsync(Guid tenantId, int pageIndex, int pageSize, string? q = null, int? status = null, string? sortBy = null, string? sortDir = null)
        {
            return await _repository.GetAllAsync(tenantId, pageIndex, pageSize, q, status, sortBy, sortDir);
        }

        public async Task<PagedResult<ShiftDto>> GetAllAdvancedAsync(Guid tenantId, AdvancedFilterRequest request)
        {
            return await _repository.GetAllAdvancedAsync(tenantId, request);
        }

        public async Task<ShiftDto?> GetByIdAsync(Guid tenantId, Guid id)
        {
            var shift = await _repository.GetByIdAsync(tenantId, id);
            if (shift == null) return null;

            // Fetch user names and map to DTO
            var createdByName = await GetUserFullNameAsync(shift.CreatedBy);
            var updatedByName = shift.UpdatedBy.HasValue ? await GetUserFullNameAsync(shift.UpdatedBy.Value) : null;

            return MapToDto(shift, createdByName, updatedByName);
        }

        public async Task<ShiftDto> CreateAsync(Guid tenantId, Shift entity, Guid createdBy)
        {
            // Basic validations
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            if (string.IsNullOrWhiteSpace(entity.ShiftCode)) throw new ArgumentException("Mã ca làm việc là bắt buộc");
            if (string.IsNullOrWhiteSpace(entity.ShiftName)) throw new ArgumentException("Tên ca làm việc là bắt buộc");

            var exists = await _repository.ExistsByCodeAsync(tenantId, entity.ShiftCode);
            if (exists) throw new ArgumentException("Mã ca làm việc đã tồn tại");

            // Time validation: break within work time
            if (entity.BreakStartTime.HasValue && entity.BreakEndTime.HasValue)
            {
                if (!(entity.BreakStartTime.Value >= entity.StartTime && entity.BreakEndTime.Value <= entity.EndTime))
                {
                    throw new ArgumentException("Gi? ngh? ph?i n?m trong kho?ng th?i gian làm vi?c");
                }
            }

            // ? AUTO-CALCULATE working_hour if not provided
            if (entity.WorkingHour == 0)
            {
                entity.WorkingHour = CalculateWorkingHours(
                    entity.StartTime,
                    entity.EndTime,
                    entity.BreakStartTime,
                    entity.BreakEndTime
                );
            }

            // ? AUTO-CALCULATE break_hour if not provided
            if (entity.BreakHour == 0 && entity.BreakStartTime.HasValue && entity.BreakEndTime.HasValue)
            {
                entity.BreakHour = CalculateBreakHours(entity.BreakStartTime.Value, entity.BreakEndTime.Value);
            }

            // Set tenant and audit fields
            entity.TenantId = tenantId;
            entity.CreatedBy = createdBy;
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedBy = createdBy;  // ⭐ FIX: Set UpdatedBy khi tạo mới
            entity.UpdatedAt = DateTime.UtcNow;  // ⭐ FIX: Set UpdatedAt khi tạo mới

            var created = await _repository.AddAsync(entity);

            // Fetch user name and return DTO
            var createdByName = await GetUserFullNameAsync(created.CreatedBy);
            var updatedByName = await GetUserFullNameAsync(created.UpdatedBy!.Value);
            return MapToDto(created, createdByName, updatedByName);
        }

        public async Task<ShiftDto> UpdateAsync(Guid tenantId, Guid id, Shift entity, Guid updatedBy)
        {
            var existing = await _repository.GetByIdAsync(tenantId, id);
            if (existing == null) throw new KeyNotFoundException("Không tìm th?y ca làm vi?c");

            // ⭐ DEBUG: Log existing entity
            Console.WriteLine($"=== ShiftService.UpdateAsync DEBUG ===");
            Console.WriteLine($"Input: tenantId={tenantId}, id={id}, updatedBy={updatedBy}");
            Console.WriteLine($"Existing from DB: TenantId={existing.TenantId}, Id={existing.Id}, ShiftCode={existing.ShiftCode}");
            Console.WriteLine($"Entity from DTO: TenantId={entity.TenantId}, Id={entity.Id}, ShiftCode={entity.ShiftCode}");

            var exists = await _repository.ExistsByCodeAsync(tenantId, entity.ShiftCode, id);
            if (exists) throw new ArgumentException("Mã ca làm vi?c ?ã t?n t?i");

            // Time validation
            if (entity.BreakStartTime.HasValue && entity.BreakEndTime.HasValue)
            {
                if (!(entity.BreakStartTime.Value >= entity.StartTime && entity.BreakEndTime.Value <= entity.EndTime))
                {
                    throw new ArgumentException("Gi? ngh? ph?i n?m trong kho?ng th?i gian làm vi?c");
                }
            }

            // ? AUTO-CALCULATE working_hour if not provided or if times changed
            if (entity.WorkingHour == 0 || 
                entity.StartTime != existing.StartTime || 
                entity.EndTime != existing.EndTime ||
                entity.BreakStartTime != existing.BreakStartTime ||
                entity.BreakEndTime != existing.BreakEndTime)
            {
                entity.WorkingHour = CalculateWorkingHours(
                    entity.StartTime,
                    entity.EndTime,
                    entity.BreakStartTime,
                    entity.BreakEndTime
                );
            }

            // ? AUTO-CALCULATE break_hour
            if (entity.BreakStartTime.HasValue && entity.BreakEndTime.HasValue)
            {
                entity.BreakHour = CalculateBreakHours(entity.BreakStartTime.Value, entity.BreakEndTime.Value);
            }
            else
            {
                entity.BreakHour = 0;
            }

            // ⭐ Update existing entity (KEEP Id and TenantId from existing)
            existing.ShiftCode = entity.ShiftCode;
            existing.ShiftName = entity.ShiftName;
            existing.StartTime = entity.StartTime;
            existing.EndTime = entity.EndTime;
            existing.BreakStartTime = entity.BreakStartTime;
            existing.BreakEndTime = entity.BreakEndTime;
            existing.WorkingHour = entity.WorkingHour;
            existing.BreakHour = entity.BreakHour;
            existing.Description = entity.Description;
            existing.Status = entity.Status;
            existing.UpdatedBy = updatedBy;
            existing.UpdatedAt = DateTime.UtcNow;
            
            // ⭐ IMPORTANT: Don't modify existing.TenantId and existing.Id - they should remain unchanged
            
            // ⭐ DEBUG: Log before UpdateAsync
            Console.WriteLine($"Before UpdateAsync: existing.TenantId={existing.TenantId}, existing.Id={existing.Id}");

            var updated = await _repository.UpdateAsync(existing);

            // Fetch user names and return DTO
            var createdByName = await GetUserFullNameAsync(updated.CreatedBy);
            var updatedByName = updated.UpdatedBy.HasValue ? await GetUserFullNameAsync(updated.UpdatedBy.Value) : null;
            return MapToDto(updated, createdByName, updatedByName);
        }

        public async Task<int> DeleteAsync(Guid tenantId, IEnumerable<Guid> ids, Guid deletedBy)
        {
            return await _repository.DeleteAsync(tenantId, ids, deletedBy);
        }

        public async Task<int> UpdateStatusAsync(Guid tenantId, IEnumerable<Guid> ids, int status, Guid updatedBy)
        {
            // basic validation
            if (ids == null || !ids.Any()) throw new ArgumentException("Không có ID nào ???c cung c?p");
            if (status != 0 && status != 1) throw new ArgumentException("Tr?ng thái không h?p l?");

            return await _repository.UpdateStatusAsync(tenantId, ids, status, updatedBy);
        }

        #region Helper Methods

        /// <summary>
        /// Map Shift entity to ShiftDto
        /// </summary>
        private ShiftDto MapToDto(Shift shift, string? createdByName, string? updatedByName)
        {
            return new ShiftDto
            {
                Id = shift.Id,
                TenantId = shift.TenantId,
                ShiftCode = shift.ShiftCode,
                ShiftName = shift.ShiftName,
                StartTime = shift.StartTime,
                EndTime = shift.EndTime,
                BreakStartTime = shift.BreakStartTime,
                BreakEndTime = shift.BreakEndTime,
                WorkingHour = shift.WorkingHour,
                BreakHour = shift.BreakHour,
                Description = shift.Description,
                Status = shift.Status,
                CreatedBy = shift.CreatedBy,
                CreatedAt = shift.CreatedAt,
                UpdatedBy = shift.UpdatedBy,
                UpdatedAt = shift.UpdatedAt,
                CreatedByName = createdByName,
                UpdatedByName = updatedByName
            };
        }

        /// <summary>
        /// Fetch user full name from database
        /// </summary>
        private async Task<string?> GetUserFullNameAsync(Guid userId)
        {
            using var db = _connectionFactory();
            // ⭐ Updated: user table and user_id column (not app_user and id)
            var sql = "SELECT full_name FROM `user` WHERE user_id = @UserId";
            return await db.QueryFirstOrDefaultAsync<string>(sql, new { UserId = userId });
        }

        /// <summary>
        /// Calculate working hours from start/end time minus break time
        /// </summary>
        private decimal CalculateWorkingHours(TimeSpan startTime, TimeSpan endTime, TimeSpan? breakStartTime, TimeSpan? breakEndTime)
        {
            // Calculate total shift duration
            double totalHours;
            
            if (endTime < startTime)
            {
                // Overnight shift (e.g., 22:00 - 06:00)
                // Calculate as: (24h - start) + end
                totalHours = (24 - startTime.TotalHours) + endTime.TotalHours;
            }
            else
            {
                // Regular shift within same day
                totalHours = (endTime - startTime).TotalHours;
            }

            // Subtract break time if exists
            if (breakStartTime.HasValue && breakEndTime.HasValue)
            {
                var breakHours = (breakEndTime.Value - breakStartTime.Value).TotalHours;
                totalHours -= breakHours;
            }

            // Round to 2 decimal places
            return Math.Round((decimal)totalHours, 2);
        }

        /// <summary>
        /// Calculate break hours from break start/end time
        /// </summary>
        private decimal CalculateBreakHours(TimeSpan breakStartTime, TimeSpan breakEndTime)
        {
            var breakHours = (breakEndTime - breakStartTime).TotalHours;
            return Math.Round((decimal)breakHours, 2);
        }

        #endregion
    }
}