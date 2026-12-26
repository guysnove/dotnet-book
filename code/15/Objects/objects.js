const task = {
  title: "Write report",
  priority: "High",
  done: false,
  due: "2026-11-02",
};

console.log(task.title);
console.log(task["priority"]);

task.done = true;          // change a property
task.notes = "For Maria";  // add a new one
console.log(task);

// Objects and arrays are shared, not copied
const sameTask = task;
sameTask.title = "Write the final report";
console.log(task.title);

// A copy, with the spread syntax
const copy = { ...task, title: "Another task" };
console.log(task.title, "|", copy.title);

// A method: a function stored in an object
const cafe = {
  name: "Sunny Café",
  open: 8,
  close: 18,
  isOpenAt(hour) {
    return hour >= this.open && hour < this.close;
  },
};
console.log(cafe.isOpenAt(9), cafe.isOpenAt(20));
