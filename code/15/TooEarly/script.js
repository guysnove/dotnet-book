console.log("The script is running");

const hour = new Date().getHours();
const greeting = document.querySelector("#greeting");

if (hour < 12) {
  greeting.textContent = "Good morning! Fresh croissants are ready.";
} else {
  greeting.textContent = "Good afternoon! Try our lemon tart.";
}

console.log(`It is ${hour} o'clock, so the greeting is: ${greeting.textContent}`);
