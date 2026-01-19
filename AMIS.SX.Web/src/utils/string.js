/**
 * String utilities
 */

/**
 * Remove Vietnamese diacritics (bỏ dấu tiếng Việt)
 * @param {string} str - Input string
 * @returns {string} String without diacritics
 *
 * @example
 * removeDiacritics('Mã ca') => 'Ma ca'
 * removeDiacritics('SÁNG') => 'SANG'
 */
export function removeDiacritics(str) {
  if (!str) return ''

  return str
    .normalize('NFD') // Decompose characters
    .replace(/[\u0300-\u036f]/g, '') // Remove diacritical marks
    .replace(/đ/g, 'd')
    .replace(/Đ/g, 'D')
}

/**
 * Compare two strings ignoring diacritics and case
 * @param {string} str1 - First string
 * @param {string} str2 - Second string
 * @returns {boolean} True if equal (ignoring diacritics and case)
 *
 * @example
 * compareIgnoreDiacritics('Sáng', 'sang') => true
 * compareIgnoreDiacritics('CA1', 'ca1') => true
 */
export function compareIgnoreDiacritics(str1, str2) {
  if (!str1 && !str2) return true
  if (!str1 || !str2) return false

  const normalized1 = removeDiacritics(str1).toLowerCase().trim()
  const normalized2 = removeDiacritics(str2).toLowerCase().trim()

  return normalized1 === normalized2
}
