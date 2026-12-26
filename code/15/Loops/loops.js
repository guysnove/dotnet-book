for (let i = 1; i <= 3; i++) {
  console.log(`Cup number ${i}`);
}

const cakes = ["Sponge", "Lemon tart", "Carrot cake"];
for (const cake of cakes) {
  console.log(cake);
}

let stock = 3;
while (stock > 0) {
  console.log(`Selling one, ${stock - 1} left`);
  stock--;
}
