using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MISA.AMIS.SX.Core.Common;
using MISA.AMIS.SX.Core.DTOs;
using MISA.AMIS.SX.Core.Entities;
using MISA.AMIS.SX.Core.Interfaces;

namespace MISA.AMIS.SX.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShiftsController : BaseController
    {
        private readonly IShiftService _service;

        public ShiftsController(IShiftService service)
        {
            _service = service;
        }

        private Guid? GetTenantId()
        {
            if (HttpContext.Items.TryGetValue("TenantId", out var t) && t is Guid gid) 
                return gid;
            
            // Return default tenant if not provided
            return DefaultValues.Tenant.Id;
        }

        private Guid GetUserId()
        {
            if (HttpContext.Items.TryGetValue("UserId", out var u) && u is Guid gid) 
                return gid;
            
            // Return default user "Ph?m Th?" if not provided
            return DefaultValues.User.Id;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<ShiftDto>>> GetAll([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 20, [FromQuery] string? q = null, [FromQuery] int? status = null, [FromQuery] string? sortBy = null, [FromQuery] string? sortDir = null)
        {
            var tenantId = GetTenantId();
            if (!tenantId.HasValue) return BadRequest("Missing tenant header");

            // Support alias 'search' from frontend if provided
            var search = q;
            if (string.IsNullOrWhiteSpace(search) && HttpContext.Request.Query.ContainsKey("search"))
            {
                search = HttpContext.Request.Query["search"].FirstOrDefault();
            }

            var result = await _service.GetAllAsync(tenantId.Value, pageIndex, pageSize, search, status, sortBy, sortDir);
            return ApiOk(result);
        }

        [HttpPost("filter")]
        public async Task<ActionResult<PagedResult<ShiftDto>>> GetAllAdvanced([FromBody] AdvancedFilterRequest request)
        {
            var tenantId = GetTenantId();
            if (!tenantId.HasValue) return BadRequest("Thiếu thông tin tenant");

            // Validate request
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                return BadRequest(errors);
            }

            var result = await _service.GetAllAdvancedAsync(tenantId.Value, request);
            return ApiOk(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ShiftDto>> GetById(Guid id)
        {
            var tenantId = GetTenantId();
            if (!tenantId.HasValue) return BadRequest("Missing tenant header");

            var dto = await _service.GetByIdAsync(tenantId.Value, id);
            if (dto == null) return NotFound();
            
            return ApiOk(dto);
        }

        [HttpPost]
        public async Task<ActionResult<ShiftDto>> Create([FromBody] ShiftCreateDto create)
        {
            var tenantId = GetTenantId();
            if (!tenantId.HasValue) return BadRequest("Missing tenant header");

            var userId = GetUserId();

            // Basic validation
            if (string.IsNullOrWhiteSpace(create.ShiftCode)) return BadRequest("ShiftCode is required");
            if (string.IsNullOrWhiteSpace(create.ShiftName)) return BadRequest("ShiftName is required");

            var entity = new Shift
            {
                Id = Guid.NewGuid(),
                ShiftCode = create.ShiftCode,
                ShiftName = create.ShiftName,
                StartTime = create.StartTime,
                EndTime = create.EndTime,
                BreakStartTime = create.BreakStartTime,
                BreakEndTime = create.BreakEndTime,
                WorkingHour = create.WorkingHour ?? 0,
                BreakHour = create.BreakHour ?? 0,
                Description = create.Description,
                Status = create.Status,
            };

            var dto = await _service.CreateAsync(tenantId.Value, entity, userId);
            return ApiCreated(dto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ShiftDto>> Update(Guid id, [FromBody] ShiftUpdateDto update)
        {
            var tenantId = GetTenantId();
            if (!tenantId.HasValue) return BadRequest("Missing tenant header");

            var userId = GetUserId();

            // Basic validation
            if (string.IsNullOrWhiteSpace(update.ShiftCode)) return BadRequest("ShiftCode is required");
            if (string.IsNullOrWhiteSpace(update.ShiftName)) return BadRequest("ShiftName is required");

            var entity = new Shift
            {
                ShiftCode = update.ShiftCode,
                ShiftName = update.ShiftName,
                StartTime = update.StartTime,
                EndTime = update.EndTime,
                BreakStartTime = update.BreakStartTime,
                BreakEndTime = update.BreakEndTime,
                WorkingHour = update.WorkingHour ?? 0,
                BreakHour = update.BreakHour ?? 0,
                Description = update.Description,
                Status = update.Status
            };

            var dto = await _service.UpdateAsync(tenantId.Value, id, entity, userId);
            return ApiOk(dto);
        }

        [HttpDelete]
        public async Task<ActionResult> Delete([FromQuery] Guid[] ids)
        {
            var tenantId = GetTenantId();
            if (!tenantId.HasValue) return BadRequest("Missing tenant header");

            var userId = GetUserId();

            if (ids == null || ids.Length == 0) return BadRequest("No ids provided");

            var res = await _service.DeleteAsync(tenantId.Value, ids, userId);
            return ApiOk(new { deleted = res });
        }

        [HttpPatch("status")]
        public async Task<ActionResult> UpdateStatus([FromBody] UpdateStatusDto body)
        {
            var tenantId = GetTenantId();
            if (!tenantId.HasValue) return BadRequest("Missing tenant header");

            var userId = GetUserId();

            if (body == null || body.Ids == null || !body.Ids.Any()) return BadRequest("No ids provided");

            var updated = await _service.UpdateStatusAsync(tenantId.Value, body.Ids, body.Status, userId);
            return ApiOk(new { updated = updated });
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportCurrentPage([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 20, [FromQuery] string? q = null, [FromQuery] int? status = null, [FromQuery] string? sortBy = null, [FromQuery] string? sortDir = null)
        {
            var tenantId = GetTenantId();
            if (!tenantId.HasValue) return BadRequest("Missing tenant header");

            // Support alias 'search' from frontend if provided
            var search = q;
            if (string.IsNullOrWhiteSpace(search) && HttpContext.Request.Query.ContainsKey("search"))
            {
                search = HttpContext.Request.Query["search"].FirstOrDefault();
            }

            var result = await _service.GetAllAsync(tenantId.Value, pageIndex, pageSize, search, status, sortBy, sortDir);

            // Build CSV
            var sb = new System.Text.StringBuilder();
            // Header
            sb.AppendLine("Mã ca,Tên ca,Giờ bắt đầu,Giờ kết thúc,Giờ bắt đầu nghỉ,Giờ kết thúc nghỉ,Tổng giờ làm,Tổng giờ nghỉ,Trạng thái,Mô tả,Người tạo,Ngày tạo,Người cập nhật,Ngày cập nhật");

            static string EscapeCsv(object? o)
            {
                if (o == null) return string.Empty;
                var s = o is DateTime dt ? dt.ToString("o") : o.ToString();
                if (s == null) return string.Empty;
                if (s.Contains('"')) s = s.Replace("\"", "\"\"");
                if (s.Contains(',') || s.Contains('\n') || s.Contains('\r') || s.Contains('"')) s = '"' + s + '"';
                return s;
            }

            foreach (var item in result.Items)
            {
                sb.Append(EscapeCsv(item.ShiftCode)); sb.Append(',');
                sb.Append(EscapeCsv(item.ShiftName)); sb.Append(',');
                sb.Append(EscapeCsv(item.StartTime)); sb.Append(',');
                sb.Append(EscapeCsv(item.EndTime)); sb.Append(',');
                sb.Append(EscapeCsv(item.BreakStartTime)); sb.Append(',');
                sb.Append(EscapeCsv(item.BreakEndTime)); sb.Append(',');
                sb.Append(EscapeCsv(item.WorkingHour)); sb.Append(',');
                sb.Append(EscapeCsv(item.BreakHour)); sb.Append(',');
                sb.Append(EscapeCsv(item.Status)); sb.Append(',');
                sb.Append(EscapeCsv(item.Description)); sb.Append(',');
                sb.Append(EscapeCsv(item.CreatedByName)); sb.Append(',');
                sb.Append(EscapeCsv(item.CreatedAt)); sb.Append(',');
                sb.Append(EscapeCsv(item.UpdatedByName)); sb.Append(',');
                sb.Append(EscapeCsv(item.UpdatedAt));
                sb.AppendLine();
            }

            var csvBytesWithoutBom = System.Text.Encoding.UTF8.GetBytes(sb.ToString());
            // Add BOM for Excel compatibility
            var bom = new byte[] { 0xEF, 0xBB, 0xBF };
            var bytes = new byte[bom.Length + csvBytesWithoutBom.Length];
            Buffer.BlockCopy(bom, 0, bytes, 0, bom.Length);
            Buffer.BlockCopy(csvBytesWithoutBom, 0, bytes, bom.Length, csvBytesWithoutBom.Length);

            var fileName = $"shifts_page_{pageIndex}.csv";
            return File(bytes, "text/csv; charset=utf-8", fileName);
        }
    }
}

