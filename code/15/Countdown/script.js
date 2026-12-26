let seconds = 3;
const status = document.querySelector("#status");

const timer = setInterval(() => {
  seconds--;
  if (seconds > 0) {
    status.textContent = `Your coffee will be ready in ${seconds} second${seconds === 1 ? "" : "s"}.`;
  } else {
    status.textContent = "Your coffee is ready. Enjoy!";
    clearInterval(timer); // stop the timer, or it runs forever
  }
}, 1000);
