// Second attempt: every price is turned into a number first.
const form = document.querySelector("#order-form");
const totalText = document.querySelector("#total");

function calculateTotal() {
  const drink = form.querySelector("#drink").selectedOptions[0];
  let total = Number(drink.dataset.price);

  const size = form.querySelector('input[name="size"]:checked');
  if (size) {
    total = total + Number(size.dataset.price);
  }

  for (const extra of form.querySelectorAll('input[name="extras"]:checked')) {
    total = total + Number(extra.dataset.price);
  }

  return total * Number(form.querySelector("#qty").value);
}

form.addEventListener("input", () => {
  totalText.textContent = `Total: €${calculateTotal()}`;
});
