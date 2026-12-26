// TaskFlow, Chapter 15 challenge: the task list, plus a Delete button on every task.
// The tasks are kept in an array, and saved in localStorage so they survive a refresh.

const STORAGE_KEY = "taskflow-tasks";
const starterTasks = [
  { id: 1, title: "Write report", priority: "High", due: "2026-11-02", done: false },
  { id: 2, title: "Call supplier", priority: "High", due: "2026-11-05", done: false },
  { id: 3, title: "Renew licence", priority: "Medium", due: "2026-11-03", done: false },
  { id: 4, title: "Plan team lunch", priority: "Low", due: "", done: false },
];

let tasks = loadTasks();

function loadTasks() {
  const saved = localStorage.getItem(STORAGE_KEY);
  return saved ? JSON.parse(saved) : starterTasks;
}

function saveTasks() {
  localStorage.setItem(STORAGE_KEY, JSON.stringify(tasks));
}

// Today's date as text, like "2026-11-05", in the visitor's own time zone
function today() {
  const now = new Date();
  const month = String(now.getMonth() + 1).padStart(2, "0"); // getMonth() counts from 0
  const day = String(now.getDate()).padStart(2, "0");
  return `${now.getFullYear()}-${month}-${day}`;
}

function isOverdue(task) {
  return !task.done && task.due !== "" && task.due < today();
}

function render() {
  const list = document.querySelector("#tasks");
  const openOnly = document.querySelector("#open-only").checked;
  list.replaceChildren(); // remove the old list items

  const visible = openOnly ? tasks.filter((t) => !t.done) : tasks;
  for (const task of visible) {
    const item = document.createElement("li");

    const box = document.createElement("input");
    box.type = "checkbox";
    box.id = `task-${task.id}`;
    box.checked = task.done;
    box.addEventListener("change", () => {
      task.done = box.checked;
      saveTasks();
      render();
    });

    const label = document.createElement("label");
    label.htmlFor = box.id;
    label.textContent = `${task.title} (${task.priority})`;
    if (task.done) {
      label.classList.add("done");
    }

    const remove = document.createElement("button");
    remove.type = "button";
    remove.className = "delete";
    remove.textContent = "Delete";
    remove.setAttribute("aria-label", `Delete ${task.title}`);
    remove.addEventListener("click", () => {
      tasks = tasks.filter((t) => t.id !== task.id); // keep every task except this one
      saveTasks();
      render();
      document.querySelector("#title").focus(); // the button is gone, so move the focus somewhere useful
    });

    item.append(box, " ", label, " ", remove);
    if (task.due !== "") {
      const due = document.createElement(isOverdue(task) ? "mark" : "span");
      due.textContent = isOverdue(task) ? ` due ${task.due}, overdue` : ` due ${task.due}`;
      item.append(due);
    }
    list.append(item);
  }

  const open = tasks.filter((t) => !t.done).length;
  const overdue = tasks.filter(isOverdue).length;
  document.querySelector("#summary").textContent = `${open} open tasks, ${overdue} overdue`;
}

document.querySelector("#add-form").addEventListener("submit", (event) => {
  event.preventDefault(); // stay on this page: don't send the form anywhere
  const titleBox = document.querySelector("#title");
  const title = titleBox.value.trim();
  if (title === "") {
    return;
  }
  const nextId = Math.max(0, ...tasks.map((t) => t.id)) + 1;
  tasks.push({
    id: nextId,
    title: title,
    priority: document.querySelector("#priority").value,
    due: document.querySelector("#due").value,
    done: false,
  });
  saveTasks();
  render();
  event.target.reset();
  titleBox.focus();
});

document.querySelector("#open-only").addEventListener("change", render);

render();
