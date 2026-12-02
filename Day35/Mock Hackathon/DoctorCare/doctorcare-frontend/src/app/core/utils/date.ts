/**
 * The API stores and compares times in UTC. Values read back from SQL Server usually
 * have no "Z" suffix, and the browser would then treat them as local time.
 */
export function parseApiDate(value: string): Date {
  const hasZone = /(Z|[+-]\d{2}:?\d{2})$/i.test(value);
  return new Date(hasZone ? value : `${value}Z`);
}

/** Local calendar day as yyyy-MM-dd, the format used by <input type="date">. */
export function toDateKey(date: Date): string {
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${date.getFullYear()}-${month}-${day}`;
}
