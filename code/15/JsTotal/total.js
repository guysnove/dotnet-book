// The same order total as CSharpTotal, in JavaScript (prices in cents)
const prices = { coffee: 220, tea: 180, large: 50, oatMilk: 30 };
const order = ["coffee", "large", "oatMilk"];
const quantity = 3;

let cents = 0;
for (const part of order) {
  cents += prices[part];
}
const total = cents * quantity;
console.log(`Total: €${(total / 100).toFixed(2)}`);
