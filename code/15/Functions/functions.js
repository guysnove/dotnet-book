// A function declaration
function priceWithTip(price, tipPercent) {
  return price + price * tipPercent / 100;
}
console.log(priceWithTip(20, 10));

// A default value for a parameter
function greet(name = "friend") {
  return `Hello, ${name}!`;
}
console.log(greet("Ben"));
console.log(greet());

// An arrow function: a shorter way to write a small function
const double = (n) => n * 2;
console.log(double(21));

// Functions are values: you can pass one to another function
function applyTwice(fn, value) {
  return fn(fn(value));
}
console.log(applyTwice(double, 5));

// Missing arguments are undefined, not an error
console.log(priceWithTip(20));
