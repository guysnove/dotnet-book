// == converts types before comparing; === does not
console.log("5 == 5     ", 5 == 5);
console.log("'5' == 5   ", "5" == 5);
console.log("'5' === 5  ", "5" === 5);
console.log("0 == ''    ", 0 == "");
console.log("0 === ''   ", 0 === "");
console.log("null == undefined ", null == undefined);
console.log("null === undefined", null === undefined);

// + joins text if either side is text
console.log("2" + 2);
console.log(2 + 2);
console.log("2" - 2);
console.log(Number("2") + 2);
