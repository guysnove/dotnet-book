console.log("1. start");

setTimeout(() => {
  console.log("4. timer finished (after 0 ms!)");
}, 0);

Promise.resolve().then(() => {
  console.log("3. promise finished");
});

console.log("2. end of the script");
