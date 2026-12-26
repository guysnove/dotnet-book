// Four ways to write the same small function
function addVat1(cents) {
  return Math.round(cents * 1.23);
}
const addVat2 = (cents) => {
  return Math.round(cents * 1.23);
};
const addVat3 = (cents) => Math.round(cents * 1.23); // one expression: no { } and no return
const addVat4 = cents => Math.round(cents * 1.23);   // one parameter: brackets are optional

console.log(addVat1(220), addVat2(220), addVat3(220), addVat4(220));

// A common mistake: { } with no return gives undefined
const broken = (cents) => { Math.round(cents * 1.23); };
console.log(broken(220));

// Returning an object needs ( ) around it
const asItem = (name, cents) => ({ name, cents });
console.log(asItem("Tea", 180));

// No parameters: empty brackets
const now = () => "08:00";
console.log(now());
