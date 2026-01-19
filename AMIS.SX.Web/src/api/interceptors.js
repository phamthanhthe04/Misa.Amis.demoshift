/**
 * Request interceptor - Add auth token
 */
export const authInterceptor = async ({ url, options }) => {
  const token = localStorage.getItem('auth_token')

  if (token) {
    options.headers = {
      ...options.headers,
      Authorization: `Bearer ${token}`,
    }
  }

  return { url, options }
}

/**
 * Request interceptor - Add tenant ID
 */
export const tenantInterceptor = async ({ url, options }) => {
  // Get tenant ID from localStorage or use default from env
  const tenantId =
    localStorage.getItem('tenant_id') ||
    import.meta.env.VITE_DEFAULT_TENANT_ID ||
    'fb01426a-f3a5-11f0-b3de-005056c00001'
  // Get user ID from localStorage or use default from env
  const userId =
    localStorage.getItem('user_id') ||
    import.meta.env.VITE_DEFAULT_USER_ID ||
    'fb041ec0-f3a5-11f0-b3de-005056c00001'

  // Initialize headers if not exists
  if (!options.headers) {
    options.headers = {}
  }

  // Remove any existing tenant/user headers (case-insensitive)
  const headersToRemove = Object.keys(options.headers).filter(
    (key) =>
      key.toLowerCase() === 'x-tenant-id' ||
      key.toLowerCase() === 'tenantid' ||
      key.toLowerCase() === 'x-user-id' ||
      key.toLowerCase() === 'userid',
  )

  headersToRemove.forEach((key) => delete options.headers[key])

  // Set tenant and user headers
  options.headers['X-Tenant-Id'] = tenantId
  options.headers['X-User-Id'] = userId

  return { url, options }
}

/**
 * Response interceptor - Handle errors
 */
export const errorInterceptor = async (response) => {
  if (!response.ok) {
    let errorData
    try {
      errorData = await response.json()
    } catch {
      errorData = { message: 'Có lỗi xảy ra' }
    }

    const error = new Error(errorData.message || 'Request failed')
    error.status = response.status
    error.data = errorData

    // Handle specific status codes
    if (response.status === 401) {
      // Unauthorized - only redirect if not on login page
      const token = localStorage.getItem('auth_token')
      if (token && !window.location.pathname.includes('/login')) {
        localStorage.removeItem('auth_token')
        localStorage.removeItem('user_id')
        window.location.href = '/login'
      }
    } else if (response.status === 403) {
      // Forbidden
      error.message = 'Bạn không có quyền thực hiện thao tác này'
    } else if (response.status === 404) {
      // Not found
      error.message = 'Không tìm thấy dữ liệu'
    } else if (response.status >= 500) {
      // Server error
      error.message = 'Lỗi hệ thống, vui lòng thử lại sau'
    }

    throw error
  }

  return response
}

/**
 * Response interceptor - Parse JSON
 */
export const jsonInterceptor = async (response) => {
  const contentType = response.headers.get('content-type')
  if (contentType && contentType.includes('application/json')) {
    const data = await response.json()
    return data
  }
  return response
}
