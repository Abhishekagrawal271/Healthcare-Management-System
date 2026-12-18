export const HRMS_MONTHS = [
  { key: '2026-10', label: 'October 2026' },
  { key: '2026-11', label: 'November 2026' },
  { key: '2026-12', label: 'December 2026' },
];

export const PAYROLL_LABELS = {
  draft: 'Draft',
  locked: 'Attendance locked',
  approved: 'Approved',
  paid: 'Disbursed',
};

export function formatInr(amount) {
  return '₹' + Math.round(Number(amount) || 0).toLocaleString('en-IN');
}

export function formatDecimalTime(decimalHours) {
  if (decimalHours == null) return '';
  const h = Math.floor(decimalHours);
  const m = Math.round((decimalHours - h) * 60);
  return `${String(h).padStart(2, '0')}:${String(m).padStart(2, '0')}`;
}

export function getMonthLabel(monthKey) {
  return HRMS_MONTHS.find((m) => m.key === monthKey)?.label || monthKey;
}
