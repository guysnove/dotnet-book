// Imagine this text was typed into a review form by a visitor.
const review = 'Great cake! <img src="x.png" onerror="showWarning()">';

// Safe: the text is shown exactly as typed. Nothing is run.
document.querySelector("#safe").textContent = review;

// Unsafe: the browser treats the text as HTML, and runs the visitor's code.
document.querySelector("#unsafe").innerHTML = review;

// The "visitor's code" calls this, to prove that it ran.
// eslint-disable-next-line no-unused-vars -- it is called from the HTML text above
function showWarning() {
  document.querySelector("#warning").textContent = "The visitor's code just ran on this page!";
}
