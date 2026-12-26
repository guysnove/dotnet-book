function describeOrder(cups) {
  if (cups === 0) {
    return "Nothing ordered";
  } else if (cups < 5) {
    return "A normal order";
  } else {
    return "A big order!";
  }
}
console.log(describeOrder(0));
console.log(describeOrder(3));
console.log(describeOrder(12));

// Truthy and falsy: these all count as false in an if
const samples = [[0, "0"], ["", '""'], [null, "null"], [undefined, "undefined"], [NaN, "NaN"],
                 [false, "false"], ["0", '"0"'], [[], "[]"], [1, "1"]];
for (const [value, label] of samples) {
  console.log(label, value ? "is truthy" : "is falsy");
}

const size = "large";
switch (size) {
  case "small":
    console.log("€2.20");
    break;
  case "large":
    console.log("€2.70");
    break;
  default:
    console.log("Unknown size");
}
