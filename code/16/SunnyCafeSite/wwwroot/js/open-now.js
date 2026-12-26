// Ask the server whether the café is open, and show the answer
async function showOpenNow() {
  const status = document.querySelector("#open-now");
  try {
    const response = await fetch("/api/open-now");
    if (!response.ok) {
      throw new Error(`The server answered ${response.status}`);
    }
    const answer = await response.json();
    status.textContent = answer.message;
    status.classList.add(answer.open ? "open" : "closed");
  } catch (error) {
    status.textContent = "";
    console.error(error);
  }
}

showOpenNow();
