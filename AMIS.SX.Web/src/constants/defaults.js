/**
 * Constants for default values
 */

// Default Tenant and User IDs from seed data
export const DEFAULT_TENANT_ID = import.meta.env.VITE_DEFAULT_TENANT_ID
export const DEFAULT_USER_ID = import.meta.env.VITE_DEFAULT_USER_ID

// Tenant info
export const DEFAULT_TENANT_NAME = 'Công ty cổ phần MISA'

// Initialize default values in localStorage if not exists
export const initializeDefaults = () => {
  if (!localStorage.getItem('tenant_id')) {
    localStorage.setItem('tenant_id', DEFAULT_TENANT_ID)
  }

  if (!localStorage.getItem('user_id')) {
    localStorage.setItem('user_id', DEFAULT_USER_ID)
  }

  if (!localStorage.getItem('tenant_name')) {
    localStorage.setItem('tenant_name', DEFAULT_TENANT_NAME)
  }
}
