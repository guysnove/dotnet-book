const order = { drink: "Coffee", customer: { name: "Ana" } };
const emptyOrder = { drink: "Tea" };

// ?. stops at null or undefined, instead of crashing
console.log(order.customer?.name);
console.log(emptyOrder.customer?.name);

// ?? gives a default only for null or undefined
console.log(emptyOrder.customer?.name ?? "guest");

// || gives a default for every falsy value, including 0
const quantity = 0;
console.log("with ||:", quantity || 1);
console.log("with ??:", quantity ?? 1);
