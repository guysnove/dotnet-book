const cakes = ["Sponge", "Lemon tart", "Carrot cake"];

// 1. Find elements
const list = document.querySelector("#cakes");
const note = document.querySelector(".note");

// 2. Create one li for each cake
for (const cake of cakes) {
  const item = document.createElement("li");
  item.textContent = cake;
  list.append(item);
}

// 3. Change text and classes
document.querySelector("#count").textContent = `${cakes.length} cakes today`;
note.classList.add("highlight");

console.log(list.children.length, "li elements added");
console.log(note.className);
