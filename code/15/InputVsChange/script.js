const box = document.querySelector("#name");
box.addEventListener("input", () => console.log(`input:  "${box.value}"`));
box.addEventListener("change", () => console.log(`change: "${box.value}"`));
