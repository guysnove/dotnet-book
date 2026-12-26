// Turning text into numbers: the details matter
console.log(Number("12"), Number("12px"), Number(""), Number("  "), Number("1,5"));
console.log(parseInt("12px"), parseInt("2.9"), parseFloat("2.5kg"));
console.log(Number.isNaN(Number("abc")), Number("abc") === NaN);

// Rounding for display can surprise you too
console.log((2.345).toFixed(2), (1.005).toFixed(2), (1.5).toFixed(0), (2.5).toFixed(0));
console.log(Math.round(2.5), Math.round(-2.5), Math.round(100.5));
