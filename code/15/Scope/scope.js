// let and const belong to the block { } they are written in
const cups = 3;
if (cups > 0) {
  const message = "We have coffee";
  console.log(message);
}
// console.log(message);   // ReferenceError: message is not defined

// var ignores blocks: one reason to avoid it
for (var i = 0; i < 3; i++) { /* just counting */ }
console.log("var i after the loop:", i);

for (let j = 0; j < 3; j++) { /* just counting */ }
console.log("typeof j after the loop:", typeof j);
