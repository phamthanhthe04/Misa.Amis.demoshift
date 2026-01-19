/**
 * Application constants
 */

export const APP_NAME = 'AMIS.SX'
export const APP_VERSION = '1.0.0'

/**
 * API related constants
 */
export const API_TIMEOUT = 30000 // 30 seconds

/**
 * Pagination defaults
 */
export const DEFAULT_PAGE_SIZE = 20
export const PAGE_SIZES = [10, 20, 50, 100]

/**
 * Date & Time formats
 */
export const DATE_FORMAT = 'DD/MM/YYYY'
export const DATETIME_FORMAT = 'DD/MM/YYYY HH:mm'
export const TIME_FORMAT = 'HH:mm'

/**
 * Toast duration
 */
export const TOAST_DURATION = {
  SHORT: 2000,
  NORMAL: 3000,
  LONG: 5000,
}

/**
 * Storage keys
 */
export const STORAGE_KEYS = {
  AUTH_TOKEN: 'auth_token',
  USER_INFO: 'user_info',
  TENANT_ID: 'tenant_id',
  LANGUAGE: 'language',
}

/**
 * Status values
 */
export const STATUS = {
  ACTIVE: 1,
  INACTIVE: 0,
}

export const STATUS_LABELS = {
  [STATUS.ACTIVE]: 'Đang sử dụng',
  [STATUS.INACTIVE]: 'Ngừng sử dụng',
}

/**
 * HTTP Status codes
 */
export const HTTP_STATUS = {
  OK: 200,
  CREATED: 201,
  NO_CONTENT: 204,
  BAD_REQUEST: 400,
  UNAUTHORIZED: 401,
  FORBIDDEN: 403,
  NOT_FOUND: 404,
  INTERNAL_SERVER_ERROR: 500,
}
