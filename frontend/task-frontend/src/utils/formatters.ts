import dayjs from 'dayjs'
import relativeTime from 'dayjs/plugin/relativeTime'
import utc from 'dayjs/plugin/utc'

dayjs.extend(relativeTime)
dayjs.extend(utc)

/**
 * Format date only: "Oct 28, 2025"
 */
export function formatDate(date: string | null): string {
  if (!date) return 'No deadline'
  return dayjs.utc(date).local().format('MMM D, YYYY')
}

/**
 * Format date & time: "Oct 28, 2025 2:00 PM"
 */
export function formatDateTime(date: string | null): string {
  if (!date) return 'N/A'
  return dayjs.utc(date).local().format('MMM D, YYYY h:mm A')
}

/**
 * Relative time: "2 hours ago", "in 3 days"
 */
export function fromNow(date: string | null): string {
  if (!date) return ''
  return dayjs.utc(date).local().fromNow()
}

/**
 * Check if a deadline is past
 */
export function isOverdue(deadline: string | null): boolean {
  if (!deadline) return false
  return dayjs.utc(deadline).isBefore(dayjs())
}

/**
 * Priority labels: 0 = Low, 1 = Medium, 2 = High
 */
export function getPriorityLabel(priority: number): string {
  const labels: Record<number, string> = {
    0: 'Low',
    1: 'Medium',
    2: 'High'
  }
  return labels[priority] || 'Unknown'
}

/**
 * Tailwind classes for priority badges
 */
export function getPriorityColor(priority: number): string {
  const colors: Record<number, string> = {
    0: 'text-green-600 bg-green-100',
    1: 'text-yellow-600 bg-yellow-100',
    2: 'text-red-600 bg-red-100'
  }
  return colors[priority] || 'text-gray-600 bg-gray-100'
}
