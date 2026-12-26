// Version 1 again, with console.log added to see what the values really are.
const form = document.querySelector("#order-form");
const totalText = document.querySelector("#total");

function calculateTotal() {
  const drink = form.querySelector("#drink").selectedOptions[0];
  let total = drink.dataset.price;
  console.log("drink:", typeof total, total);

  const size = form.querySelector('input[name="size"]:checked');
  if (size) {
    total = total + size.dataset.price;
    console.log("after size:", typeof total, total);
  }

  for (const extra of form.querySelectorAll('input[name="extras"]:checked')) {
    total = total + extra.dataset.price;
  }

  return total * form.querySelector("#qty").value;
}

form.addEventListener("input", () => {
  totalText.textContent = `Total: €${calculateTotal()}`;
});
