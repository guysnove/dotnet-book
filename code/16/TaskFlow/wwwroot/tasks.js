// TaskFlow, Chapter 16: the list now comes from the server, at /api/tasks
async function loadTasks() {
  const response = await fetch("/api/tasks");
  return await response.json();
}

function render(tasks) {
  const list = document.querySelector("#tasks");
  list.replaceChildren();
  for (const task of tasks) {
    const item = document.createElement("li");
    item.textContent = `${task.title} (${task.priority})${task.due ? `, due ${task.due}` : ""}`;
    list.append(item);
  }
  document.querySelector("#summary").textContent = `${tasks.filter((t) => !t.done).length} open tasks`;
}

document.querySelector("#add-form").addEventListener("submit", async (event) => {
  event.preventDefault();
  const response = await fetch("/api/tasks", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({
      title: document.querySelector("#title").value,
      priority: document.querySelector("#priority").value,
      due: document.querySelector("#due").value || null,
    }),
  });
  if (response.ok) {
    render(await loadTasks());
    event.target.reset();
  }
});

loadTasks().then(render);
