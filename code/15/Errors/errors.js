// try / catch works as in C#
function parseQuantity(text) {
  const n = Number(text);
  if (!Number.isInteger(n) || n < 1) {
    throw new Error(`"${text}" is not a valid quantity`);
  }
  return n;
}

for (const input of ["2", "zero", "1.5"]) {
  try {
    console.log("Quantity:", parseQuantity(input));
  } catch (error) {
    console.log("Problem:", error.message);
  }
}
