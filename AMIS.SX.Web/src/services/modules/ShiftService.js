import { shiftRepository } from './ShiftRepository.js'

/**
 * Service xử lý nghiệp vụ Ca làm việc
 * Updated to match backend OpenAPI spec (14/01/2026)
 */
export class ShiftService {
  constructor() {
    this.repository = shiftRepository
  }

  /**
   * Lấy danh sách ca làm việc có phân trang
   * @param {Object} params - Query parameters
   * @returns {Promise<PagedResult>}
   */
  async getShifts(params) {
    const response = await this.repository.getPaged(params)
    if (response.success) {
      return response.data
    }
    throw new Error(response.message || 'Không thể tải danh sách ca làm việc')
  }

  /**
   * Alias for getShifts (for backward compatibility)
   * @param {Object} params - Query parameters
   * @returns {Promise<PagedResult>}
   */
  async getPaged(params) {
    return this.getShifts(params)
  }

  /**
   * Lấy chi tiết ca làm việc
   * @param {string} id - Shift UUID
   * @returns {Promise<ShiftDto>}
   */
  async getShiftById(id) {
    const response = await this.repository.getShiftById(id)
    if (response.success) {
      return response.data
    }
    throw new Error(response.message || 'Không tìm thấy ca làm việc')
  }

  /**
   * Thêm mới ca làm việc
   * @param {Shift} shift - Shift model instance or object
   * @returns {Promise<ShiftDto>}
   */
  async createShift(shift) {
    // Transform data to match API format
    const payload = {
      shiftCode: shift.shiftCode || shift.shift_code,
      shiftName: shift.shiftName || shift.shift_name,
      startTime: this.formatTime(shift.startTime || shift.start_time),
      endTime: this.formatTime(shift.endTime || shift.end_time),
      breakStartTime:
        shift.breakStartTime || shift.break_start_time
          ? this.formatTime(shift.breakStartTime || shift.break_start_time)
          : null,
      breakEndTime:
        shift.breakEndTime || shift.break_end_time
          ? this.formatTime(shift.breakEndTime || shift.break_end_time)
          : null,
      description: shift.description || null,
      status: shift.status ?? 1,
    }

    const response = await this.repository.createShift(payload)
    if (response.success) {
      return response.data
    }
    throw new Error(response.message || 'Không thể thêm ca làm việc')
  }

  /**
   * Cập nhật ca làm việc
   * @param {string} id - Shift UUID
   * @param {Shift} shift - Shift model instance or object
   * @returns {Promise<ShiftDto>}
   */
  async updateShift(id, shift) {
    // Transform data to match API format
    const payload = {
      shiftCode: shift.shiftCode || shift.shift_code,
      shiftName: shift.shiftName || shift.shift_name,
      startTime: this.formatTime(shift.startTime || shift.start_time),
      endTime: this.formatTime(shift.endTime || shift.end_time),
      breakStartTime:
        shift.breakStartTime || shift.break_start_time
          ? this.formatTime(shift.breakStartTime || shift.break_start_time)
          : null,
      breakEndTime:
        shift.breakEndTime || shift.break_end_time
          ? this.formatTime(shift.breakEndTime || shift.break_end_time)
          : null,
      description: shift.description || null,
      status: shift.status ?? 1,
    }

    const response = await this.repository.updateShift(id, payload)
    if (response.success) {
      return response.data
    }
    throw new Error(response.message || 'Không thể cập nhật ca làm việc')
  }

  /**
   * Xóa ca làm việc
   * @param {string} id - Shift UUID
   * @returns {Promise<Object>}
   */
  async deleteShift(id) {
    const response = await this.repository.deleteShift(id)
    if (response.success) {
      return response.data
    }
    throw new Error(response.message || 'Không thể xóa ca làm việc')
  }

  /**
   * Xóa hàng loạt
   * @param {string[]} ids - Array of shift UUIDs
   * @returns {Promise<Object>}
   */
  async bulkDeleteShifts(ids) {
    if (!ids || ids.length === 0) {
      throw new Error('Vui lòng chọn ít nhất 1 bản ghi để xóa')
    }

    const response = await this.repository.bulkDelete(ids)
    if (response.success) {
      return response.data
    }
    throw new Error(response.message || 'Không thể xóa ca làm việc')
  }

  /**
   * Cập nhật trạng thái hàng loạt
   * @param {string[]} ids - Array of shift UUIDs
   * @param {number} status - New status (0 or 1)
   * @returns {Promise<Object>}
   */
  async updateShiftsStatus(ids, status) {
    if (!ids || ids.length === 0) {
      throw new Error('Vui lòng chọn ít nhất 1 bản ghi')
    }

    const response = await this.repository.bulkUpdateStatus({ ids, status })
    if (response.success) {
      return response.data
    }
    throw new Error(response.message || 'Không thể cập nhật trạng thái')
  }

  /**
   * Format time from HH:mm to HH:mm:ss
   * @param {string} time - Time in HH:mm format
   * @returns {string} Time in HH:mm:ss format
   */
  formatTime(time) {
    if (!time) return null
    // If already in HH:mm:ss format, return as is
    if (time.split(':').length === 3) return time
    // Convert HH:mm to HH:mm:ss
    return `${time}:00`
  }

  /**
   * Parse time from HH:mm:ss to HH:mm
   * @param {string} time - Time in HH:mm:ss format
   * @returns {string} Time in HH:mm format
   */
  parseTime(time) {
    if (!time) return ''
    // Extract HH:mm from HH:mm:ss
    return time.substring(0, 5)
  }

  /**
   * Advanced filter with POST /api/Shifts/filter
   * @param {Object} params - Filter params
   * @returns {Promise<PagedResult>}
   */
  async filterShifts(params) {
    const response = await this.repository.filterShifts(params)
    if (response.success) {
      return response.data
    }
    throw new Error(response.message || 'Không thể lọc dữ liệu')
  }

  /**
   * Export shifts to Excel/CSV
   * @param {Object} params - Export params (pageIndex, pageSize, q, status, etc.)
   * @returns {Promise<void>} - Downloads file to browser
   */
  async exportShifts(params = {}) {
    const response = await this.repository.exportShifts(params)

    // Create blob from response
    const blob = new Blob([response.data], {
      type:
        response.headers['content-type'] ||
        'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
    })

    // Extract filename from Content-Disposition header
    const contentDisposition = response.headers['content-disposition']
    let filename = 'shifts.xlsx'

    if (contentDisposition) {
      const match = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/.exec(contentDisposition)
      if (match && match[1]) {
        filename = match[1].replace(/['"]/g, '')
      }
    }

    // Create download link
    const url = window.URL.createObjectURL(blob)
    const link = document.createElement('a')
    link.href = url
    link.download = filename
    document.body.appendChild(link)
    link.click()

    // Cleanup
    link.remove()
    window.URL.revokeObjectURL(url)
  }
}

export const shiftService = new ShiftService()
export default shiftService
