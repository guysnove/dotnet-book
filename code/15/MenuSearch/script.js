const search = document.querySelector("#search");
const count = document.querySelector("#count");
const dishes = [...document.querySelectorAll("#dishes li")];

function filterDishes() {
  const words = search.value.trim().toLowerCase();
  let shown = 0;
  for (const dish of dishes) {
    const matches = dish.textContent.toLowerCase().includes(words);
    dish.hidden = !matches;
    if (matches) {
      shown++;
    }
  }
  if (shown === 0) {
    count.textContent = `No dishes match "${search.value.trim()}".`;
  } else {
    count.textContent = `${shown} of ${dishes.length} dishes`;
  }
}

search.addEventListener("input", filterDishes);
filterDishes();
