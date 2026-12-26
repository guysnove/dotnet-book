const calculator = document.querySelector("#calculator");
const result = document.querySelector("#result");
const euros = new Intl.NumberFormat("en-IE", { style: "currency", currency: "EUR" });

function update() {
  const billCents = Math.round(Number(calculator.querySelector("#bill").value) * 100);
  const tipPercent = Number(calculator.querySelector("#tip").value);
  const people = Number(calculator.querySelector("#people").value);

  if (!(billCents >= 0) || !Number.isInteger(people) || people < 1) {
    result.textContent = "Please enter a bill of 0 or more, and at least 1 person.";
    return;
  }
  const totalCents = Math.round(billCents * (100 + tipPercent) / 100);
  const eachCents = Math.ceil(totalCents / people); // round up, so the bill is always covered
  result.textContent = `Total ${euros.format(totalCents / 100)}: ${euros.format(eachCents / 100)} each`;
}

calculator.addEventListener("input", update); // input events bubble up from each box
update();
