// Today's orders at Sunny Café (prices in cents)
const orders = [
  { time: "08:05", item: "Coffee", cents: 220, paid: "card" },
  { time: "08:20", item: "Croissant", cents: 190, paid: "cash" },
  { time: "09:10", item: "Coffee", cents: 220, paid: "card" },
  { time: "10:45", item: "Lemon tart", cents: 350, paid: "card" },
  { time: "12:30", item: "Soup of the day", cents: 590, paid: "card" },
  { time: "12:35", item: "Coffee", cents: 220, paid: "cash" },
  { time: "15:00", item: "Tea", cents: 180, paid: "card" },
];
const euros = (cents) => `€${(cents / 100).toFixed(2)}`;

// 1. Total takings
const total = orders.reduce((sum, order) => sum + order.cents, 0);
console.log("Total:", euros(total));

// 2. Card payments only
const card = orders.filter((order) => order.paid === "card");
console.log("Paid by card:", card.length, "orders,", euros(card.reduce((s, o) => s + o.cents, 0)));

// 3. How many of each item? Count into an object
const counts = {};
for (const order of orders) {
  counts[order.item] = (counts[order.item] ?? 0) + 1;
}
console.log(counts);

// 4. The most expensive order, and the morning orders
const dearest = [...orders].sort((a, b) => b.cents - a.cents)[0];
console.log("Most expensive:", dearest.item, euros(dearest.cents));
console.log("Before noon:", orders.filter((o) => o.time < "12:00").map((o) => o.item).join(", "));
