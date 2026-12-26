// A module: only what is exported can be used by other files.
const euros = new Intl.NumberFormat("en-IE", { style: "currency", currency: "EUR" });

export function formatCents(cents) {
  return euros.format(cents / 100);
}

export function addVat(cents, ratePercent) {
  return Math.round(cents * (100 + ratePercent) / 100);
}
