const prices = [3.75, 2.2, 1.8, 4.5];

// sort numbers with a comparing function (a - b: smallest first)
const sorted = [...prices].sort((a, b) => a - b);
console.log(sorted, "original:", prices);

// forEach runs a function for every item, with its index
prices.forEach((price, index) => console.log(index, price));

// some: is at least one true? every: are all true?
console.log(prices.some((p) => p > 4), prices.every((p) => p > 1));

// indexOf and slice
console.log(prices.indexOf(1.8), prices.slice(1, 3));

// map + join: build one line of text
console.log(prices.map((p) => `€${p.toFixed(2)}`).join(" | "));
