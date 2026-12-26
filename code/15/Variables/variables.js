// let: a variable whose value can change
let cups = 3;
cups = cups + 1;
console.log("Cups sold:", cups);

// const: a name that can't be given a new value
const cafeName = "Sunny Café";
console.log("Welcome to", cafeName);

// cafeName = "Rainy Café";   // TypeError: Assignment to constant variable.

// No types are written: the value decides the type
let price = 2.2;
console.log(typeof price);
price = "two euros twenty";   // allowed in JavaScript (not in C#)
console.log(typeof price);
