import { BaseModel } from './BaseModel.js'

/**
 * Model Ca làm việc
 */
export class Shift extends BaseModel {
  constructor(data = {}) {
    super(data)

    // Primary fields
    this.id = data.id || null
    this.tenantId = data.tenant_id || data.tenantId || null
    this.shiftCode = data.shift_code || data.shiftCode || ''
    this.shiftName = data.shift_name || data.shiftName || ''

    // Time fields
    this.startTime = data.start_time || data.startTime || ''
    this.endTime = data.end_time || data.endTime || ''
    this.breakStartTime = data.break_start_time || data.breakStartTime || null
    this.breakEndTime = data.break_end_time || data.breakEndTime || null

    // Additional fields
    this.description = data.description || ''
    this.status = data.status !== undefined ? data.status : 1
    this.isDeleted = data.is_deleted || data.isDeleted || 0

    // Audit fields (inherited from BaseModel but can override)
    this.createdBy = data.created_by || data.createdBy || null
    this.updatedBy = data.updated_by || data.updatedBy || null
  }

  /**
   * Tính tổng giờ làm việc (không bao gồm giờ nghỉ)
   * @returns {number} Tổng giờ làm việc (đơn vị: giờ)
   */
  getTotalWorkHours() {
    if (!this.startTime || !this.endTime) return 0

    const start = this._timeToMinutes(this.startTime)
    const end = this._timeToMinutes(this.endTime)
    let totalMinutes = end - start

    // Xử lý ca qua đêm (end < start)
    if (totalMinutes < 0) {
      totalMinutes += 24 * 60
    }

    // Trừ đi thời gian nghỉ nếu có
    if (this.breakStartTime && this.breakEndTime) {
      const breakStart = this._timeToMinutes(this.breakStartTime)
      const breakEnd = this._timeToMinutes(this.breakEndTime)
      const breakMinutes = breakEnd - breakStart
      totalMinutes -= breakMinutes > 0 ? breakMinutes : 0
    }

    return (totalMinutes / 60).toFixed(2)
  }

  /**
   * Tính tổng giờ nghỉ
   * @returns {number} Tổng giờ nghỉ (đơn vị: giờ)
   */
  getTotalBreakHours() {
    if (!this.breakStartTime || !this.breakEndTime) return 0

    const breakStart = this._timeToMinutes(this.breakStartTime)
    const breakEnd = this._timeToMinutes(this.breakEndTime)
    const breakMinutes = breakEnd - breakStart

    return breakMinutes > 0 ? (breakMinutes / 60).toFixed(2) : 0
  }

  /**
   * Kiểm tra ca làm việc có hợp lệ không
   * @returns {object} { valid: boolean, errors: string[] }
   */
  validate() {
    const errors = []

    if (!this.shiftCode || this.shiftCode.trim() === '') {
      errors.push('Mã ca làm việc không được để trống')
    }

    if (!this.shiftName || this.shiftName.trim() === '') {
      errors.push('Tên ca làm việc không được để trống')
    }

    if (!this.startTime) {
      errors.push('Giờ vào ca không được để trống')
    }

    if (!this.endTime) {
      errors.push('Giờ hết ca không được để trống')
    }

    // Validate logic thời gian nghỉ
    if (this.breakStartTime && this.breakEndTime) {
      const start = this._timeToMinutes(this.startTime)
      const end = this._timeToMinutes(this.endTime)
      const breakStart = this._timeToMinutes(this.breakStartTime)
      const breakEnd = this._timeToMinutes(this.breakEndTime)

      if (breakEnd <= breakStart) {
        errors.push('Giờ kết thúc nghỉ phải lớn hơn giờ bắt đầu nghỉ')
      }

      // Check break time nằm trong khoảng làm việc
      // Xử lý ca thường (không qua đêm)
      if (end > start) {
        if (breakStart < start || breakEnd > end) {
          errors.push(
            'Thời gian bắt đầu nghỉ giữa ca phải nằm trong khoảng thời gian từ giờ vào ca đến giờ hết ca. Vui lòng kiểm tra lại.',
          )
        }
      }
    }

    // Validate chỉ có break_start mà không có break_end
    if (this.breakStartTime && !this.breakEndTime) {
      errors.push('Vui lòng nhập giờ kết thúc nghỉ giữa ca')
    }

    // Validate chỉ có break_end mà không có break_start
    if (!this.breakStartTime && this.breakEndTime) {
      errors.push('Vui lòng nhập giờ bắt đầu nghỉ giữa ca')
    }

    return {
      valid: errors.length === 0,
      errors,
    }
  }

  /**
   * Chuyển thời gian HH:mm sang phút
   * @private
   */
  _timeToMinutes(timeString) {
    if (!timeString) return 0
    const [hours, minutes] = timeString.split(':').map(Number)
    return hours * 60 + minutes
  }

  /**
   * Convert model sang object để gửi API (snake_case)
   * @returns {object}
   */
  toJSON() {
    return {
      id: this.id,
      tenant_id: this.tenantId,
      shift_code: this.shiftCode,
      shift_name: this.shiftName,
      start_time: this.startTime,
      end_time: this.endTime,
      break_start_time: this.breakStartTime,
      break_end_time: this.breakEndTime,
      description: this.description,
      status: this.status,
      is_deleted: this.isDeleted,
      created_by: this.createdBy,
      created_at: this.createdDate,
      updated_by: this.updatedBy,
      updated_at: this.modifiedDate,
    }
  }

  /**
   * Tạo instance từ API response
   * @param {object} data
   * @returns {Shift}
   */
  static fromJSON(data) {
    return new Shift(data)
  }
}

export default Shift
