// Sunny Café: friendly checks for the contact form, before it is sent.
// The server must still check everything again (Chapter 12).

const form = document.querySelector("#contact-form");
const fields = {
  name: document.querySelector("#cname"),
  email: document.querySelector("#cemail"),
  message: document.querySelector("#cmessage"),
};

function problemWith(field) {
  const value = field.value.trim();
  if (field === fields.name && value === "") {
    return "Please enter your name.";
  }
  if (field === fields.email && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value)) {
    return "Please enter an email address, like ana@example.com.";
  }
  if (field === fields.message && value.length < 10) {
    return "Please write at least 10 characters.";
  }
  return "";
}

function showProblem(field, message) {
  const errorText = document.querySelector(`#${field.id}-error`);
  errorText.textContent = message;
  field.setAttribute("aria-invalid", message ? "true" : "false");
}

form.addEventListener("submit", (event) => {
  event.preventDefault();
  let firstBad = null;
  for (const field of Object.values(fields)) {
    const message = problemWith(field);
    showProblem(field, message);
    if (message && !firstBad) {
      firstBad = field;
    }
  }
  if (firstBad) {
    firstBad.focus(); // take keyboard and screen reader users straight to the problem
    return;
  }
  document.querySelector("#sent").textContent = `Thank you, ${fields.name.value.trim()}! We'll reply soon.`;
  form.reset();
  updateCount();
});

// Clear a field's message as soon as it is fixed
for (const field of Object.values(fields)) {
  field.addEventListener("input", () => {
    if (field.getAttribute("aria-invalid") === "true" && problemWith(field) === "") {
      showProblem(field, "");
    }
  });
}

const count = document.querySelector("#cmessage-count");
function updateCount() {
  const left = fields.message.maxLength - fields.message.value.length;
  count.textContent = `${left} characters left`;
}
fields.message.addEventListener("input", updateCount);
