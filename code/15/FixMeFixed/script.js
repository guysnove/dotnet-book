const button = document.querySelector("#stamp");
const status = document.querySelector("#stamps");          // fix 1: # for an id

button.addEventListener("click", () => {
  let stamps = Number(status.dataset.count);              // fix 2: text to number
  stamps = stamps + 1;
  status.dataset.count = stamps;

  if (stamps === 10) {                                     // fix 3: === compares, = assigns
    status.textContent = "10 of 10 stamps: your next coffee is free!";
  } else {
    status.textContent = `${stamps} of 10 stamps`;
  }
});
