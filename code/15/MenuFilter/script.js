// 1. querySelectorAll + a loop + the hidden property
const vegOnly = document.querySelector("#veg-only");
vegOnly.addEventListener("change", () => {
  for (const item of document.querySelectorAll("#menu li")) {
    item.hidden = vegOnly.checked && item.dataset.veg === "no";
  }
});

// 2. One listener for every button: event delegation
const basket = [];
document.querySelector("#menu").addEventListener("click", (event) => {
  const button = event.target.closest("button.add");
  if (!button) {
    return; // the click wasn't on an Add button
  }
  const name = button.parentElement.firstChild.textContent.trim();
  basket.push(name);
  document.querySelector("#basket").textContent = `Basket: ${basket.join(", ")}`;
});
