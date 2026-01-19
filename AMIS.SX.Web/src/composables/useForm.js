import { ref, reactive, computed } from 'vue'

/**
 * Composable for form state management and validation
 */
export function useForm(initialData = {}, validationRules = {}) {
  const formData = reactive({ ...initialData })
  const errors = reactive({})
  const touched = reactive({})
  const isSubmitting = ref(false)

  // Computed
  const isValid = computed(() => {
    return Object.keys(errors).length === 0
  })

  const hasErrors = computed(() => {
    return Object.keys(errors).length > 0
  })

  // Validation rules
  const validators = {
    required: (value, message = 'Trường này là bắt buộc') => {
      if (value === null || value === undefined || value === '') {
        return message
      }
      return null
    },
    email: (value, message = 'Email không hợp lệ') => {
      if (!value) return null
      const regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
      return regex.test(value) ? null : message
    },
    min: (minValue, message) => (value) => {
      if (!value) return null
      return value >= minValue ? null : message || `Giá trị tối thiểu là ${minValue}`
    },
    max: (maxValue, message) => (value) => {
      if (!value) return null
      return value <= maxValue ? null : message || `Giá trị tối đa là ${maxValue}`
    },
    minLength: (minLen, message) => (value) => {
      if (!value) return null
      return String(value).length >= minLen
        ? null
        : message || `Độ dài tối thiểu là ${minLen} ký tự`
    },
    maxLength: (maxLen, message) => (value) => {
      if (!value) return null
      return String(value).length <= maxLen ? null : message || `Độ dài tối đa là ${maxLen} ký tự`
    },
    pattern:
      (regex, message = 'Định dạng không hợp lệ') =>
      (value) => {
        if (!value) return null
        return regex.test(value) ? null : message
      },
  }

  // Methods
  const validateField = (field) => {
    const rules = validationRules[field]
    if (!rules) return

    const value = formData[field]
    let error = null

    // Execute validation rules
    for (const rule of rules) {
      if (typeof rule === 'function') {
        error = rule(value)
      } else if (typeof rule === 'string' && validators[rule]) {
        error = validators[rule](value)
      }

      if (error) {
        errors[field] = error
        return
      }
    }

    // Clear error if valid
    delete errors[field]
  }

  const validateAll = () => {
    Object.keys(validationRules).forEach((field) => {
      validateField(field)
    })
    return isValid.value
  }

  const setFieldValue = (field, value) => {
    formData[field] = value
    touched[field] = true
    validateField(field)
  }

  const setFieldError = (field, error) => {
    errors[field] = error
  }

  const clearFieldError = (field) => {
    delete errors[field]
  }

  const clearAllErrors = () => {
    Object.keys(errors).forEach((key) => {
      delete errors[key]
    })
  }

  const resetForm = () => {
    Object.keys(formData).forEach((key) => {
      formData[key] = initialData[key]
    })
    clearAllErrors()
    Object.keys(touched).forEach((key) => {
      touched[key] = false
    })
  }

  const setFormData = (data) => {
    Object.keys(data).forEach((key) => {
      if (key in formData) {
        formData[key] = data[key]
      }
    })
  }

  const handleSubmit = async (callback) => {
    if (isSubmitting.value) return

    const valid = validateAll()
    if (!valid) {
      return
    }

    isSubmitting.value = true
    try {
      await callback(formData)
    } catch (error) {
      console.error('Form submission error:', error)
      throw error
    } finally {
      isSubmitting.value = false
    }
  }

  return {
    // State
    formData,
    errors,
    touched,
    isSubmitting,

    // Computed
    isValid,
    hasErrors,

    // Validators
    validators,

    // Methods
    validateField,
    validateAll,
    setFieldValue,
    setFieldError,
    clearFieldError,
    clearAllErrors,
    resetForm,
    setFormData,
    handleSubmit,
  }
}
