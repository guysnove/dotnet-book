const name = "Ana";
const drink = "coffee";
const price = 2.2;

// Template literals: backticks and ${ }
console.log(`Hi ${name}, one ${drink} is €${price.toFixed(2)}.`);

console.log(drink.length);
console.log(drink.toUpperCase());
console.log("  lemon tart  ".trim());
console.log("lemon tart".includes("tart"));
console.log("Tea,Coffee,Cake".split(","));
