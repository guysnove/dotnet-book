const form = document.querySelector("#order");
const result = document.querySelector("#result");

form.addEventListener("submit", async (event) => {
  event.preventDefault();
  const data = Object.fromEntries(new FormData(form)); // { name: "...", drink: "..." }

  try {
    const response = await fetch("/echo", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(data),
    });
    const reply = await response.json();
    result.textContent = `Sent! The server received ${reply.length} characters at ${reply.at}.`;
    form.reset();
  } catch (error) {
    result.textContent = "Sorry, the order could not be sent. Please try again.";
    console.error(error);
  }
});
