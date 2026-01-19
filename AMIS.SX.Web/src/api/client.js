import axios from 'axios'

// Create axios instance
const axiosInstance = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || '/api/v1',
  timeout: 30000,
  headers: {
    'Content-Type': 'application/json',
  },
})

// Request interceptor - Add tenant ID and auth token
axiosInstance.interceptors.request.use(
  (config) => {
    // Add tenant ID
    const tenantId =
      localStorage.getItem('tenant_id') ||
      import.meta.env.VITE_DEFAULT_TENANT_ID ||
      'fb01426a-f3a5-11f0-b3de-005056c00001'
    const userId =
      localStorage.getItem('user_id') ||
      import.meta.env.VITE_DEFAULT_USER_ID ||
      'fb041ec0-f3a5-11f0-b3de-005056c00001'

    config.headers['X-Tenant-Id'] = tenantId
    config.headers['X-User-Id'] = userId

    // Add auth token
    const token = localStorage.getItem('auth_token')
    if (token) {
      config.headers.Authorization = `Bearer ${token}`
    }

    return config
  },
  (error) => {
    return Promise.reject(error)
  },
)

// Response interceptor - Handle errors
axiosInstance.interceptors.response.use(
  (response) => {
    return response
  },
  (error) => {
    if (error.response) {
      const errorMessage = error.response.data?.message || 'Network response was not ok'
      const customError = new Error(errorMessage)
      customError.status = error.response.status
      customError.data = error.response.data
      return Promise.reject(customError)
    }
    return Promise.reject(error)
  },
)

// Generic HTTP Client wrapper for axios
export class HttpClient {
  constructor(instance) {
    this.axios = instance
  }

  async get(path, options = {}) {
    const response = await this.axios.get(path, options)
    return response.data
  }

  async post(path, body, options = {}) {
    const response = await this.axios.post(path, body, options)
    return response.data
  }

  async put(path, body, options = {}) {
    const response = await this.axios.put(path, body, options)
    return response.data
  }

  async delete(path, options = {}) {
    const response = await this.axios.delete(path, options)
    return response.data
  }

  // Export to Excel/CSV - returns blob
  async exportFile(path, options = {}) {
    const response = await this.axios.get(path, {
      ...options,
      responseType: 'blob',
    })
    return response
  }
}

export const httpClient = new HttpClient(axiosInstance)

// Export axios instance for direct usage if needed
export { axiosInstance }
