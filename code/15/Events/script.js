let stamps = 0;
const button = document.querySelector("#stamp");
const status = document.querySelector("#stamps");

button.addEventListener("click", () => {
  stamps++;
  if (stamps === 10) {
    status.textContent = "10 of 10 stamps: your next coffee is free!";
    button.disabled = true;
  } else {
    status.textContent = `${stamps} of 10 stamps`;
  }
  console.log("click", stamps);
});

const nameBox = document.querySelector("#name");
const preview = document.querySelector("#preview");

nameBox.addEventListener("input", () => {
  const name = nameBox.value.trim();
  preview.textContent = `Card for: ${name || "(nobody yet)"}`;
});
