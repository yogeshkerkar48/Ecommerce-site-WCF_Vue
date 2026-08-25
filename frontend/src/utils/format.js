// Matches decimal.ToString("C") in the legacy app (en-US culture).
export function formatCurrency(value) {
  return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(value || 0)
}
