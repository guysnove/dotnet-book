const order = { drink: "Coffee", size: "large", extras: ["oat milk"], quantity: 2 };

const text = JSON.stringify(order);
console.log(text);
console.log(typeof text);

const back = JSON.parse(text);
console.log(back.extras[0]);

console.log(JSON.stringify(order, null, 2));
