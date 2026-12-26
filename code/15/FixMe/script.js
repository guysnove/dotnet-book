const button = document.querySelector("#stamp");
const status = document.querySelector("stamps");

button.addEventListener("click", () => {
  let stamps = status.dataset.count;
  stamps = stamps + 1;
  status.dataset.count = stamps;

  if (stamps = 10) {
    status.textContent = "10 of 10 stamps: your next coffee is free!";
  } else {
    status.textContent = `${stamps} of 10 stamps`;
  }
});
