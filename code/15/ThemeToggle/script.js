// A light/dark switch that remembers the visitor's choice.
// With no saved choice, follow the device's setting (prefers-color-scheme).
const button = document.querySelector("#theme");
const saved = localStorage.getItem("theme");
const deviceIsDark = window.matchMedia("(prefers-color-scheme: dark)").matches;

function applyTheme(theme) {
  document.documentElement.dataset.theme = theme; // <html data-theme="...">
  button.setAttribute("aria-pressed", String(theme === "dark"));
}

applyTheme(saved ?? (deviceIsDark ? "dark" : "light"));

button.addEventListener("click", () => {
  const next = document.documentElement.dataset.theme === "dark" ? "light" : "dark";
  applyTheme(next);
  localStorage.setItem("theme", next);
});
