// A fixed date and time, so the output is the same every time
const pickup = new Date(2026, 10, 5, 9, 30); // months count from 0: 10 is November
console.log(pickup.getFullYear(), pickup.getMonth(), pickup.getDate(), pickup.getHours());
console.log(pickup.getDay()); // 0 is Sunday ... 4 is Thursday

// Formatting for people, in a chosen language and style
console.log(pickup.toLocaleDateString("en-GB", { weekday: "long", day: "numeric", month: "long" }));
console.log(pickup.toLocaleTimeString("en-GB", { hour: "2-digit", minute: "2-digit" }));

// Differences are in milliseconds
const later = new Date(2026, 10, 5, 11, 0);
console.log((later - pickup) / 60000, "minutes");
