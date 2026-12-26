const questions = [
  { text: "What does \"2\" + 2 give?", options: ["4", "\"22\"", "An error"], answer: 1 },
  { text: "Which keyword makes a name that can't be reassigned?", options: ["let", "var", "const"], answer: 2 },
  { text: "Which is safe for showing text a visitor typed?", options: ["innerHTML", "textContent"], answer: 1 },
];

const form = document.querySelector("#quiz");
const area = document.querySelector("#questions");

questions.forEach((question, q) => {
  const fieldset = document.createElement("fieldset");
  const legend = document.createElement("legend");
  legend.textContent = `${q + 1}. ${question.text}`;
  fieldset.append(legend);

  question.options.forEach((option, o) => {
    const input = document.createElement("input");
    input.type = "radio";
    input.name = `q${q}`;
    input.id = `q${q}-o${o}`;
    input.value = o;
    const label = document.createElement("label");
    label.htmlFor = input.id;
    label.textContent = option;
    const line = document.createElement("p");
    line.append(input, " ", label);
    fieldset.append(line);
  });
  area.append(fieldset);
});

form.addEventListener("submit", (event) => {
  event.preventDefault();
  let score = 0;
  questions.forEach((question, q) => {
    const chosen = form.querySelector(`input[name="q${q}"]:checked`);
    if (chosen && Number(chosen.value) === question.answer) {
      score++;
    }
  });
  document.querySelector("#score").textContent = `You scored ${score} out of ${questions.length}.`;
});
