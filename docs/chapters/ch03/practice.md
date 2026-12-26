---
chapter: 3
---

# Practice for chapter 3

Try each exercise in your own editor first. The answers are at the end of the page, and every one opens only when you select it.
{ .lead }

Try each one before opening `solutions.md`.

## Guided exercises (talked through in the lessons)

### Exercise 1 — Frontend, backend or database?
1. Make a button turn blue when the mouse is over it.
2. Check that a password is correct.
3. Keep every customer's address for next year.
4. Show a "Saved!" message without reloading the page.
5. Refuse a discount code that has expired.

### Exercise 2 — Which language? (HTML, CSS, JavaScript, C#, SQL)
1. Add a heading and a paragraph to a page.
2. Make all headings dark green.
3. Find every task due this week.
4. Calculate the price of an order on the server.
5. Open a pop-up when a button is clicked.

### Exercise 3 — Language or framework?
C# · ASP.NET Core · SQL · React

### Exercise 4 — Design the tiers of a library app
Members can borrow up to 5 e-books at once, for 3 weeks each. For the action **"Borrow a book"**, describe what the frontend, backend and database each do.

### Exercise 5 — Which tier has the bug?
1. Clicking "Add to cart" does nothing; there's a red error in the browser Console.
2. Saving shows an error page with status 500.
3. All prices show correctly, but every total is $0.
4. Yesterday's orders have disappeared.

### Exercise 6 — Read this JSON
```json
[
  { "id": 7, "title": "Write report", "status": "Done", "priority": "High" },
  { "id": 8, "title": "Book dentist", "status": "To do", "priority": "Low" },
  { "id": 9, "title": "Plan trip", "status": "In progress", "priority": "Medium" }
]
```
Is it one item or a list? How many tasks? Which task is in progress, and with what priority?

## More practice (easy → harder)

### Exercise 7 — Read more JSON
```json
[{"id":1,"name":"Umbrella","price":18.50},{"id":2,"name":"Sunglasses","price":24.00}]
```
1. Is this one item or a list? How can you tell? 2. How many products are there? 3. What is the price of product 2? 4. Write JSON for a third product: id 3, a water bottle costing 9.99.

### Exercise 8 — Predict the response
Using Sunny Shop's API (`GET /api/products`, `POST /api/orders`), predict the status code:
1. `GET /api/products` 2. `POST /api/orders` with `{"productId":1,"quantity":2}` 3. `POST /api/orders` with `{"productId":7,"quantity":1}` 4. `GET /api/shoes`
For request 2, what total will the backend calculate?

### Exercise 9 — Read the SQL
What does each query return, using the products table (Umbrella 18.50, Sunglasses 24.00, Water bottle 9.99)?
1. `SELECT name FROM products;`
2. `SELECT name FROM products WHERE price > 10;`
3. `SELECT price FROM products WHERE name = 'Umbrella';`

### Exercise 10 — Spot the security mistake
A developer builds a shop where JavaScript in the browser calculates the total price and sends it to the backend, which saves whatever total it receives. What's wrong, and how should it be fixed?

## Independent practice

### Practice A — Draw three tiers
Choose an app you use (food delivery, banking, school portal). Draw three boxes — frontend, backend, database — and under each write 3 things it does in that app.

### Practice B — Find JSON in the wild
Open a busy website with developer tools on the **Network** tab. Use the filter box to show **Fetch/XHR** requests. Click one whose response type is JSON and look at the **Response** or **Preview** tab. Write down what you think the data is for.

### Practice C — Trace "Add a comment"
Write the 7 steps that happen when you add a comment to a social media post, following the order trace from the lesson (click → request → check → rules → save → response → update page).

## Real-world case study
A cinema wants online seat booking. Two people must never get the same seat. Explain, in a short paragraph, why this rule can't be enforced only in the frontend, and which tiers must work together to enforce it.

## Answers



<details class="answer" markdown="1"><summary>Exercise 1</summary>

1. Frontend (CSS) — appearance 2. Backend — secrets and rules belong on the server 3. Database — must be permanent 4. Frontend (JavaScript) — page behaviour 5. Backend — a business rule users mustn't bypass



</details>

<details class="answer" markdown="1"><summary>Exercise 2</summary>

1. HTML 2. CSS 3. SQL 4. C# 5. JavaScript



</details>

<details class="answer" markdown="1"><summary>Exercise 3</summary>

C# — language · ASP.NET Core — framework (in C#) · SQL — language · React — a JavaScript library that many people call a framework



</details>

<details class="answer" markdown="1"><summary>Exercise 4 — Library app</summary>

- **Frontend:** search box, book page, Borrow button; afterwards shows "Due back on …".
- **Backend:** checks the member is logged in, the book is available, and the member has fewer than 5 loans; sets the due date to 3 weeks from today.
- **Database:** members, books, and loans (member, book, due date).



</details>

<details class="answer" markdown="1"><summary>Exercise 5 — Which tier?</summary>

1. Frontend (JavaScript error in the Console) 2. Backend (5xx) 3. Backend (totals are a business rule) 4. Database, or the backend code that saves to it



</details>

<details class="answer" markdown="1"><summary>Exercise 6 — JSON</summary>

A list (square brackets); three tasks (ids 7, 8, 9); "Plan trip" is in progress, with Medium priority.



</details>

<details class="answer" markdown="1"><summary>Exercise 7</summary>

1. A list — it starts with `[`. 2. Two. 3. 24.00. 4. `{"id":3,"name":"Water bottle","price":9.99}`



</details>

<details class="answer" markdown="1"><summary>Exercise 8</summary>

1. 200 OK 2. 201 Created — total 18.50 × 2 = 37.00 3. 400 Bad Request ("No such product") 4. 404 Not Found (no endpoint for that path)



</details>

<details class="answer" markdown="1"><summary>Exercise 9</summary>

1. Umbrella, Sunglasses, Water bottle 2. Umbrella, Sunglasses 3. 18.5



</details>

<details class="answer" markdown="1"><summary>Exercise 10</summary>

The backend trusts a price calculated in the browser. A user could change the JavaScript (or send their own request) and pay $0.01. **Fix:** the frontend sends only the product id and quantity; the backend looks up the real price and calculates the total itself.



</details>

<details class="answer" markdown="1"><summary>Practice A–C</summary>

Answers vary. A good Practice C answer: (1) click Post (JavaScript) (2) `POST /api/posts/42/comments` with the text as JSON (3) backend checks you're logged in and the text isn't empty or too long (4) applies rules, e.g. blocked users can't comment (5) `INSERT` into a comments table (6) `201 Created` with the new comment as JSON (7) JavaScript adds the comment to the page.



</details>

<details class="answer" markdown="1"><summary>Case study — cinema seats</summary>

Each browser only knows about its own user, so two browsers could both see seat F7 as free and both try to book it. Only the backend, working with the database, sees every booking. The backend must check and reserve the seat in a single, safe step in the database (for example, by refusing to save a second booking for the same seat and show), and return an error to the second person.



</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/03).
