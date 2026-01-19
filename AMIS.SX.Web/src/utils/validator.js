/**
 * Validation utilities
 */

export const required = (message = 'Trường này là bắt buộc') => {
  return (value) => {
    if (value === null || value === undefined || value === '') {
      return message
    }
    return null
  }
}

export const email = (message = 'Email không hợp lệ') => {
  return (value) => {
    if (!value) return null
    const regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
    return regex.test(value) ? null : message
  }
}

export const minLength = (min, message) => {
  return (value) => {
    if (!value) return null
    return String(value).length >= min ? null : message || `Độ dài tối thiểu là ${min} ký tự`
  }
}

export const maxLength = (max, message) => {
  return (value) => {
    if (!value) return null
    return String(value).length <= max ? null : message || `Độ dài tối đa là ${max} ký tự`
  }
}

export const minValue = (min, message) => {
  return (value) => {
    if (!value) return null
    return Number(value) >= min ? null : message || `Giá trị tối thiểu là ${min}`
  }
}

export const maxValue = (max, message) => {
  return (value) => {
    if (!value) return null
    return Number(value) <= max ? null : message || `Giá trị tối đa là ${max}`
  }
}

export const pattern = (regex, message = 'Định dạng không hợp lệ') => {
  return (value) => {
    if (!value) return null
    return regex.test(value) ? null : message
  }
}

export const phone = (message = 'Số điện thoại không hợp lệ') => {
  return (value) => {
    if (!value) return null
    const regex = /^(0|\+84)[0-9]{9}$/
    return regex.test(value.replace(/\s/g, '')) ? null : message
  }
}

export const url = (message = 'URL không hợp lệ') => {
  return (value) => {
    if (!value) return null
    try {
      new URL(value)
      return null
    } catch {
      return message
    }
  }
}

export const numeric = (message = 'Chỉ được nhập số') => {
  return (value) => {
    if (!value) return null
    return /^\d+$/.test(value) ? null : message
  }
}

export const alphanumeric = (message = 'Chỉ được nhập chữ và số') => {
  return (value) => {
    if (!value) return null
    return /^[a-zA-Z0-9]+$/.test(value) ? null : message
  }
}

export const time = (message = 'Thời gian không hợp lệ (HH:mm)') => {
  return (value) => {
    if (!value) return null
    const regex = /^([0-1]?[0-9]|2[0-3]):[0-5][0-9]$/
    return regex.test(value) ? null : message
  }
}

export const timeRange = (startTime, endTime, message = 'Giờ kết thúc phải sau giờ bắt đầu') => {
  return () => {
    if (!startTime || !endTime) return null

    const start = startTime.split(':').map(Number)
    const end = endTime.split(':').map(Number)

    const startMinutes = start[0] * 60 + start[1]
    const endMinutes = end[0] * 60 + end[1]

    return endMinutes > startMinutes ? null : message
  }
}

export const unique = (list, key, message = 'Giá trị đã tồn tại') => {
  return (value) => {
    if (!value) return null
    const exists = list.some((item) => item[key] === value)
    return exists ? message : null
  }
}
