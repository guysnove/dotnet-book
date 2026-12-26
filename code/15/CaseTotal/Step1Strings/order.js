// First attempt: prices in euros, read straight from the data-price attributes.
const form = document.querySelector("#order-form");
const totalText = document.querySelector("#total");

function calculateTotal() {
  const drink = form.querySelector("#drink").selectedOptions[0];
  let total = drink.dataset.price;

  const size = form.querySelector('input[name="size"]:checked');
  if (size) {
    total = total + size.dataset.price;
  }

  for (const extra of form.querySelectorAll('input[name="extras"]:checked')) {
    total = total + extra.dataset.price;
  }

  return total * form.querySelector("#qty").value;
}

form.addEventListener("input", () => {
  totalText.textContent = `Total: €${calculateTotal()}`;
});
