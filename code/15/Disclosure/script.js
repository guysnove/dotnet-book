const button = document.querySelector("#hours-button");
const panel = document.querySelector("#hours");

function setOpen(open) {
  panel.hidden = !open;
  button.setAttribute("aria-expanded", String(open));
}

button.addEventListener("click", () => {
  setOpen(panel.hidden); // if it's hidden, open it; otherwise close it
});

// Escape closes the panel, and gives the focus back to the button
document.addEventListener("keydown", (event) => {
  if (event.key === "Escape" && !panel.hidden) {
    setOpen(false);
    button.focus();
  }
});
