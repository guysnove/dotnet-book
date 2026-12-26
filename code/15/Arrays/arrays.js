const menu = [
  { name: "Coffee", price: 2.2, vegetarian: true },
  { name: "Tea", price: 1.8, vegetarian: true },
  { name: "Bacon roll", price: 4.5, vegetarian: false },
  { name: "Cake", price: 3.75, vegetarian: true },
];

console.log(menu.length);
console.log(menu[0].name);

const names = menu.map((item) => item.name);
console.log(names);

const veggie = menu.filter((item) => item.vegetarian);
console.log(veggie.map((item) => item.name));

const tea = menu.find((item) => item.name === "Tea");
console.log(tea);

const total = menu.reduce((sum, item) => sum + item.price, 0);
console.log(total.toFixed(2));

const order = [];
order.push("Coffee");
order.push("Cake");
console.log(order, order.includes("Cake"));
