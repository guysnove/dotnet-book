// Sunny Café: a live total for the order form.
// Prices are whole numbers of cents, so the maths is always exact.

const form = document.querySelector("#order-form");
const totalText = document.querySelector("#total");
const euros = new Intl.NumberFormat("en-IE", { style: "currency", currency: "EUR" });

function calculateTotal() {
  const drink = form.querySelector("#drink").selectedOptions[0];
  if (!drink.dataset.price) {
    return null; // no drink chosen yet
  }

  let cents = Number(drink.dataset.price);

  const size = form.querySelector('input[name="size"]:checked');
  if (size) {
    cents += Number(size.dataset.price);
  }

  for (const extra of form.querySelectorAll('input[name="extras"]:checked')) {
    cents += Number(extra.dataset.price);
  }

  const quantity = Number(form.querySelector("#qty").value);
  return cents * quantity;
}

function showTotal() {
  const cents = calculateTotal();
  if (cents === null) {
    totalText.textContent = "Total: choose a drink";
  } else if (!Number.isInteger(cents) || cents <= 0) {
    totalText.textContent = "Total: check the quantity";
  } else {
    totalText.textContent = `Total: ${euros.format(cents / 100)}`;
  }
}

form.addEventListener("input", showTotal);
// "reset" happens before the fields are cleared, so wait one moment
form.addEventListener("reset", () => setTimeout(showTotal, 0));
showTotal();
totalText.hidden = false; // the total only appears when JavaScript is running
