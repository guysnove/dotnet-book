// Is Sunny Café open at a given date and time?
// Opening hours as minutes after midnight; Sunday is day 0.
const HOURS = {
  0: null,                  // Sunday: closed
  6: [9 * 60, 17 * 60],     // Saturday: 9:00 to 17:00
};
const WEEKDAY = [8 * 60, 18 * 60]; // Monday to Friday: 8:00 to 18:00

function isOpen(date) {
  const day = date.getDay();
  const hours = day in HOURS ? HOURS[day] : WEEKDAY;
  if (hours === null) {
    return false;
  }
  const minutes = date.getHours() * 60 + date.getMinutes();
  return minutes >= hours[0] && minutes < hours[1];
}

// Test it with fixed dates (November 2026: the 5th is a Thursday)
const tests = [
  ["Thu 07:59", new Date(2026, 10, 5, 7, 59)],
  ["Thu 08:00", new Date(2026, 10, 5, 8, 0)],
  ["Thu 17:59", new Date(2026, 10, 5, 17, 59)],
  ["Thu 18:00", new Date(2026, 10, 5, 18, 0)],
  ["Sat 10:00", new Date(2026, 10, 7, 10, 0)],
  ["Sat 17:30", new Date(2026, 10, 7, 17, 30)],
  ["Sun 12:00", new Date(2026, 10, 8, 12, 0)],
];
for (const [label, date] of tests) {
  console.log(label, isOpen(date) ? "open" : "closed");
}
