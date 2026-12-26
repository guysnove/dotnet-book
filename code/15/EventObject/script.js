// Every listener receives an event object, describing what happened
for (const button of document.querySelectorAll("button")) {
  button.addEventListener("click", (event) => {
    console.log(`${event.type} on #${event.target.id}`);
  });
}

document.querySelector("#code").addEventListener("keydown", (event) => {
  console.log(`keydown: key="${event.key}" shift=${event.shiftKey}`);
  if (event.key === "Enter") {
    console.log(`Enter pressed: checking code "${event.target.value}"`);
  }
});
