import { BaseRepository } from '../base/BaseRepository.js'
import { httpClient } from '@/api/client'

/**
 * Repository xử lý API Ca làm việc
 * Updated to match backend OpenAPI spec (14/01/2026)
 */
export class ShiftRepository extends BaseRepository {
  constructor() {
    super(httpClient, '/api/Shifts') // Fix: Uppercase 'S' to match backend
  }

  /**
   * Get paged shifts with filters
   * @param {Object} params - Query parameters
   * @param {number} params.pageIndex - Page number (default: 1)
   * @param {number} params.pageSize - Items per page (default: 20)
   * @param {string} params.q - Search query
   * @param {number} params.status - Status filter (0 or 1)
   * @param {string} params.sortBy - Sort field
   * @param {string} params.sortDir - Sort direction (asc/desc)
   * @returns {Promise<ApiResponsePagedShifts>}
   */
  async getPaged(params = {}) {
    return this.getAll(params)
  }

  /**
   * Get shift by ID
   * @param {string} id - Shift UUID
   * @returns {Promise<ApiResponseShift>}
   */
  async getShiftById(id) {
    return this.getById(id)
  }

  /**
   * Create new shift
   * @param {ShiftCreateDto} data - Shift data
   * @param {string} data.shiftCode - Shift code (max 20 chars)
   * @param {string} data.shiftName - Shift name (max 50 chars)
   * @param {string} data.startTime - Start time (HH:mm:ss)
   * @param {string} data.endTime - End time (HH:mm:ss)
   * @param {string} data.breakStartTime - Break start time (optional)
   * @param {string} data.breakEndTime - Break end time (optional)
   * @param {string} data.description - Description (optional)
   * @param {number} data.status - Status (0 or 1, default: 1)
   * @returns {Promise<ApiResponseShift>}
   */
  async createShift(data) {
    return this.create(data)
  }

  /**
   * Update existing shift
   * @param {string} id - Shift UUID
   * @param {ShiftUpdateDto} data - Updated shift data
   * @returns {Promise<ApiResponseShift>}
   */
  async updateShift(id, data) {
    return this.update(id, data)
  }

  /**
   * Bulk update shift status
   * @param {Object} data
   * @param {string[]} data.ids - Array of shift UUIDs
   * @param {number} data.status - New status (0 or 1)
   * @returns {Promise<ApiResponseUpdateResult>}
   */
  async bulkUpdateStatus(data) {
    return this.httpClient.patch(`${this.resourcePath}/status`, data)
  }

  /**
   * Soft-delete shifts (bulk)
   * @param {string[]} ids - Array of shift UUIDs
   * @returns {Promise<ApiResponseDeleteResult>}
   */
  async bulkDelete(ids) {
    const params = new URLSearchParams()
    ids.forEach((id) => params.append('ids', id))
    return this.httpClient.delete(`${this.resourcePath}?${params.toString()}`)
  }

  /**
   * Delete single shift
   * @param {string} id - Shift UUID
   * @returns {Promise<ApiResponseDeleteResult>}
   */
  async deleteShift(id) {
    return this.bulkDelete([id])
  }

  /**
   * Advanced filter with POST /api/Shifts/filter
   * @param {Object} params
   * @param {number} params.pageIndex - Page number
   * @param {number} params.pageSize - Items per page
   * @param {Array} params.filters - Array of filter objects
   * @param {string} params.sortBy - Sort field
   * @param {string} params.sortDir - Sort direction
   * @returns {Promise<ApiResponsePagedShifts>}
   */
  async filterShifts(params) {
    return this.httpClient.post(`${this.resourcePath}/filter`, params)
  }

  /**
   * Export shifts to Excel/CSV
   * @param {Object} params - Export params
   * @param {number} params.pageIndex - Page number
   * @param {number} params.pageSize - Items per page
   * @param {string} params.q - Search query
   * @param {number} params.status - Status filter
   * @returns {Promise<AxiosResponse>} - Axios response with blob data
   */
  async exportShifts(params = {}) {
    return this.httpClient.exportFile(`${this.resourcePath}/export`, { params })
  }
}

export const shiftRepository = new ShiftRepository()
export default shiftRepository
