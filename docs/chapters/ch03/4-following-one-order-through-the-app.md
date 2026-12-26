---
chapter: 3
lesson: 4
---

# Following one order through the app

## Tracing an order {: data-t="2886" }

### One order, all three tiers

{{picture 03-045-0 | One order, all three tiers. 1. click 2. Request 3. Check; "Place order" POST /api/orders + logged in? data (JavaScript) JSON valid? 7. Update page 6. Response; "Thank you! Order; 1001" 201 Created + JSON; 4. Rules; stock, price x quantity; 5. Save; INSERT INTO orders...}}

Let’s bring everything together and trace a single order through all three tiers, step by step. One. In the browser, you click Place order. JavaScript notices the click. Two. JavaScript sends a post request to `/api/orders`, with the order as JSON in the body. Product two, quantity three. Three. On the server, the backend receives the request and checks it. Is the user logged in? Does the product exist? Is the quantity sensible? Four. It applies the business rules. Is there enough stock?

What’s the total, using the real price from the database? Five. It saves the order in the database, using an SQL insert statement. Six. It sends back a response: 201 created, with the order’s details as JSON. And seven. Back in the browser, JavaScript reads the response and updates the page: thank you, your order number is 10:01. Three tiers, five languages, one click. And by the end of this course, you’ll be able to build every one of these steps yourself.

## TaskFlow preview {: data-t="2969" }

### TaskFlow, tier by tier

{{picture 03-046-0 | TaskFlow, tier by tier. Feature Sign up and log in; Create a project; Add task with a due date; Filter tasks by status; Only admins delete projects; Frontend; Forms; Form + button; Form, date picker; Dropdown, list; Hide the button; Backend; Check passwords, cookies; Validate the name; Check date, link to project; Build the query; Enforce the rule; Database; Users table; Projects table; Tasks table; SELECT WHERE; Roles}}

Let’s use what you’ve learned to preview TaskFlow, the application you’ll build, tier by tier. Signing up and logging in. The frontend shows the forms. The backend checks passwords and issues the session cookie. And the database stores the users. Creating a project. The frontend has a form and a button. The backend validates the name, for example, it can’t be empty. The database stores the project. Adding a task with a due date. The frontend offers a date picker.

The backend checks the date makes sense, and links the task to its project. The database stores the task. Filtering tasks by status, say, showing only tasks that are in progress. The frontend shows a dropdown. The backend builds the right database query. And the database answers it with a select statement and a where clause. And a permission rule: only administrators may delete projects. The frontend hides the delete button from ordinary users, which is friendly.

But the backend must enforce the rule, which is what actually keeps the data safe, because, as you now know, anything in the browser can be bypassed. This is exactly the kind of thinking professional developers do before writing a single line of code.

## Guided exercises {: data-t="3064" }

### Exercise 1: frontend, backend or database?

{{picture 03-047-0 | Exercise 1: frontend, backend or database? Text in a terminal window. The text of the lesson describes it.}}

Guided exercise one. For each job, decide: frontend, backend, or database?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 03-047-2 | Exercise 1: frontend, backend or database? Job Where Why; Make a button turn blue when the; Frontend (CSS) It's about appearance mouse is over it; Secrets and rules belong on the; Check a password is correct Backend server; Keep every customer's address for Database It must be permanent next year; Frontend (JS) It's page behaviour reloading Backend A business rule users mustn't bypass; expired}}

Making a button turn blue when the mouse is over it: frontend, specifically CSS, because it’s about appearance. Checking a password: backend. Secrets and rules belong on the server. Keeping every customer’s address for next year: database. It must be permanent. Showing a saved message without reloading the page: frontend, specifically JavaScript, because it’s page behaviour. Refusing an expired discount code: backend. It’s a business rule, and if the check were only in the browser, users could bypass it.

</details>

### Exercise 2: which language?

{{picture 03-048-0 | Exercise 2: which language? Text in a terminal window. The text of the lesson describes it.}}

Exercise two. Which of the five languages would you use for each task?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 03-048-2 | Exercise 2: which language? Task Language; Add a heading and a paragraph to a page; Make all headings dark green; Find every task due this week; Calculate the price of an order on the server; Open a pop-up when a button is clicked; HTML; CSS; SQL; C#; JavaScript}}

Adding a heading and a paragraph: HTML, the structure. Making all headings dark green: CSS, the appearance. Finding every task due this week: SQL, a question for the database. Calculating an order’s price on the server: C#, the backend. And opening a pop-up when a button is clicked: JavaScript, the page’s behaviour.

</details>

### Exercise 3: language or framework?

Exercise three. Language or framework? C#. ASP.NET Core. SQL. And React.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 03-049-2 | Exercise 3: language or framework? C# Language ASP.NET Core Framework (for web apps, written in C#) SQL Language (for databases); React Framework/library (for frontends, in JavaScript)}}

C# is a language. ASP.NET Core is a framework, for building web applications, written in C#. SQL is a language, for databases. And React is a tool for building frontends, written in JavaScript. Its makers call it a library, though many people call it a framework, because it shapes how you build the whole frontend. The fact that experts argue about this shows the line can be blurry. What matters is understanding the idea.

</details>

### Exercise 4: design the tiers of a library app

{{picture 03-050-0 | Exercise 4: design the tiers of a library app. Tier What it does for "Borrow a book"}}

One more guided exercise, a little harder. A town library wants a web app where members can borrow e-books. Members can borrow up to five books at once, for three weeks each. For the action borrow a book, describe what each tier does.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 03-050-2 | Exercise 4: design the tiers of a library app. Tier What it does for "Borrow a book"; Frontend Search box, book page, Borrow button; shows "Due back on 12 May"; Is the member logged in? Is the book available? Under the 5-book limit? Backend Set the due date; Database Members, books, loans (which member has which book, and until when)}}

The frontend shows a search box, a page for each book, and a borrow button. Afterwards, it shows a message like: due back on the twelfth of May. The backend checks that the member is logged in, that the book is available, and that the member hasn’t reached the five-book limit. Then it calculates the due date, three weeks from today. All of these are business rules, so they belong on the server. And the database stores the members, the books, and the loans: which member has which book, and until when. If you described something similar, you’re already thinking like a software engineer.

</details>

### Exercise 5: which tier has the bug?

{{picture 03-051-0 | Exercise 5: which tier has the bug? What happens Tier clue}}

Exercise five: be a detective. For each problem, which tier most likely has the bug?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 03-051-2 | Exercise 5: which tier has the bug? What happens Tier; clicking "Add to cart" does nothing; red; error in the Console Frontend The page shows an error, status 500, when Backend saving; All prices show correctly, but every total is Backend; $0; Database (or; Yesterday's orders have disappeared data access); clue; JavaScript errors appear in the Console; 5XX = server-side problem; Totals are a business rule; Saved data went missing}}

Clicking add to cart does nothing, and there’s a red error in the browser’s console. That’s the frontend. JavaScript errors appear in the console. The page shows an error with status 500 when saving. That’s the backend. A five means a server-side problem. All the prices show correctly, but every total is zero dollars. That’s the backend too, because totals are a business rule, calculated on the server. And yesterday’s orders have disappeared. Look at the database, or the backend code that saves to it. Saved data shouldn’t vanish.

Notice that you can reason your way to the likely culprit before reading a single line of code. That’s a superpower in debugging.

</details>

### Exercise 6: read this JSON

{{picture 03-052-0 | Exercise 6: read this JSON. A response from GET /api/tasks; { "id": 7, "title": "Write report", "status": "Done", "priority": "High" }, { "id": 8, "title": "Book dentist", "status": "To do", "priority": "Low" }, { "id": 9, "title": "Plan trip", "status": "In progress", "priority": "Medium" } }}

Exercise six. Here’s a JSON response from a TaskFlow-like API. Answer three questions. Is it one item or a list? How many tasks are there? And which task is in progress, and with what priority?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 03-052-1 | Exercise 6: read this JSON. A response from GET /api/tasks; { "id": 7, "title": "Write report", "status": "Done", "priority": "High" }, { "id": 8, "title": "Book dentist", "status": "To do", "priority": "Low" }, "title": "Plan "status": "In "Medium" } }}

{{picture 03-052-2 | Exercise 6: read this JSON. A response from GET /api/tasks; { "id": 7, "title": "Write report", "status": "Done", "priority": "High" }, { "id": 8, "title": "Book dentist", "status": "To do", "priority": "Low" }, { "id": 9, "title": "Plan trip", "status": "In progress", "priority": "Medium" } }}

It’s a list, because it starts and ends with square brackets. There are three tasks, one inside each pair of curly brackets, with ids seven, eight, and nine. And the task that’s in progress is plan trip, with medium priority. Reading JSON like this will become second nature, because your own TaskFlow API will send data in exactly this shape.

</details>

## Independent practice {: data-t="3452" }

### Practise on your own

{{picture 03-053-0 | Practise on your own. Pick an app you use. Draw its three tiers and label what Three tiers each does. In the Network tab, find a response with; Spot the JSON Content-Type application/json and read it. Write the 7 steps of "Add a comment" on a social media Trace post, like our order trace. Instructions and model answers are in the practice materials.}}

Independent practice for after this chapter. One. Pick an app you use often, and draw its three tiers. Label what the frontend shows, what the backend probably decides, and what the database stores. Two. With the browser’s developer tools open on the Network tab, browse a busy website, and find a response whose content type is `application/json`. Click it, and read the data. Can you work out what it’s for? Three. Write out the seven steps that happen when you add a comment to a social media post, following the same pattern as our order trace. As always, you’ll find full instructions and model answers in the practice materials.

### Optional: run Sunny Shop yourself (after Chapter 4)

{{picture 03-054-0 | Optional: run Sunny Shop yourself (after Chapter 4). Get the chapter's code folder: code/ShopServer; In a terminal, cd into ShopServer and type: dotnet run; Open http://localhost:5080 in your browser; Change a price in Program.cs, stop the app (Ctrl + C), run it again, refresh}}

Here’s an optional bonus. Once you’ve installed the tools in Chapter 4, come back and run Sunny Shop on your own computer. Its complete code is in this chapter’s code folder. Get the code folder called ShopServer. In a terminal, move into that folder, and type dotnet run. Then open your browser at `localhost:5080`. You’ll see the same shop you saw in this chapter, running on your own machine. And then experiment. Change a price in `Program.cs`, stop the app with control C, run it again, and refresh the page. Seeing your change appear in the browser is a great feeling, and a perfect preview of the course ahead.

## Case study {: data-t="3558" }

### Case study: a student registration system

{{picture 03-055-0 | Case study: a student registration system. Frontend post Backend Database; is the student eligible? any seats left? students, courses, registrations; course list, Register button; Rule; no two students in the last seat}}

Let’s apply everything to a case study: a university’s student registration system. The frontend shows the list of courses, with a register button next to each. When a student clicks register, a post request goes to the backend. The backend checks the business rules. Is this student eligible, for example, have they passed the required earlier course? Are there any seats left? The database stores the students, the courses, and the registrations, linking them together with ids, just like orders and products.

And here’s a rule that only the backend and database together can enforce properly. If two students click register for the very last seat at the same moment, only one of them may get it. That can’t be checked in the browser, because neither browser knows about the other student. Problems like this are why the backend and database exist, and they’re the kind of problems professional developers solve every day.

## Common mistakes {: data-t="3630" }

### Common mistakes and misunderstandings

{{picture 03-056-0 | Common mistakes and misunderstandings. Anything checked only in JavaScript can be bypassed. Check again on the server. Passwords and keys in HTML or JavaScript can be read by; anyone. Secrets in the frontend; Browser > database The browser must never talk to the database directly. Java JavaScript Different languages. The similar name was marketing. HTML is programming? HTML describes structure. Logic lives in JavaScript and}}

Common mistakes to avoid. Putting rules only in the browser. Anything checked only in JavaScript can be bypassed by a determined user. Always check again on the server. Putting secrets in the frontend. Anything in HTML or JavaScript is downloaded to the user’s computer, where anyone can read it. Keys and passwords belong on the backend. Letting the browser talk to the database directly. Always go through the backend. Confusing Java and JavaScript. They’re different languages.

And thinking of HTML as a programming language. HTML describes structure. It can’t make decisions or repeat steps. The logic lives in JavaScript and C#. This isn’t a criticism of HTML. It simply has a different job.

## New words {: data-t="3695" }

### New words from this chapter

{{picture 03-057-0 | New words from this chapter. Word Meaning; Frontend backend The part in the browser the part on the server; Endpoint A path the backend answers, like GET /api/products; API An agreed list of requests a program will answer; JSON A text format for data: names and values in and lists in Business rules The rules of the business: prices, limits, permissions; Table, row, column How a relational database organises data; Primary key A value that uniquely identifies each row; Framework Ready-made structure that calls your code}}

This chapter introduced quite a few new words. Here they are in one place. You may want to copy them into your notes. Frontend and backend: the part in the browser, and the part on the server. An endpoint: a path the backend answers, like get `/api/products`. An API: an agreed list of requests a program will answer. JSON: a text format for data, with names and values in curly brackets, and lists in square brackets. Business rules: the rules of the business itself, like prices, limits, and permissions. Tables, rows, and columns: how a relational database organises its data.

A primary key: a value that uniquely identifies each row. And a framework: a ready-made structure that calls your code. If any of these still feel fuzzy, that’s fine. Every one of them will come back, with practice, later in the course.
