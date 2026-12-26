const task = { title: "Call supplier", priority: "High", due: "2026-11-05" };

// take properties out into variables with the same names
const { title, priority } = task;
console.log(title, "-", priority);

// the same, for arrays: by position
const [first, second] = ["Coffee", "Tea", "Cake"];
console.log(first, second);

// in a parameter: very common for options
function describe({ title, due = "no date" }) {
  return `${title} (due ${due})`;
}
console.log(describe(task));
console.log(describe({ title: "Plan lunch" }));

// spread: join arrays, or copy and change an object
const drinks = ["Coffee", "Tea"];
const all = [...drinks, "Cake"];
console.log(all);
