import { formatCents, addVat } from "./money.js";

const items = [["Coffee", 220], ["Tea", 180], ["Lemon tart", 350]];
const list = document.querySelector("#prices");

for (const [name, cents] of items) {
  const li = document.createElement("li");
  li.textContent = `${name}: ${formatCents(cents)} (${formatCents(addVat(cents, 23))} with 23% VAT)`;
  list.append(li);
}
console.log("typeof euros in main.js:", typeof euros);
