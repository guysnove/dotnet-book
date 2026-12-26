---
chapter: 1
lesson: 4
---

# How a web app fits together

## Frontend, backend and full-stack {: data-t="2585" }

### A restaurant has a front and a back

{{picture 01-041-0 | A restaurant. The customer, who is the user, orders in the dining room. That is what customers see: the frontend. A waiter takes the order to the kitchen. That is the hidden work: the backend. The kitchen uses the pantry with the stored supplies: the database.}}

You may have heard people describe developers as frontend, backend, or full stack. Let’s make sense of these words using a restaurant. A customer comes into a restaurant. In software, the customer is the user. The customer sits in the dining room. They see the menu, the tables, and the decoration. In software, everything the user sees and touches, the buttons, the pages, the forms, is called the frontend. The waiter carries the order back to the kitchen, where the real cooking happens. Customers never see the kitchen, but it does the important work.

In software, the hidden part that does the real work, checking passwords, calculating prices, and saving orders, is called the backend. And the kitchen keeps its supplies in a pantry. In software, information is kept in a database. A database is an organised store of information, like all of a shop’s products, customers, and orders. You’ll learn databases in Part Five.

### Three kinds of web developer

| Developer | What they build |
| --- | --- |
| Frontend developer | what users see and use in the browser, with HTML, CSS and JavaScript |
| Backend developer | the hidden logic on the server, and the work with databases, with languages like C# and SQL |
| Full-stack developer | both the frontend and the backend |

This course teaches you to work across the full stack.

So now these job titles make sense. A frontend developer builds what users see and interact with in the web browser. They use three languages: HTML for the content of a page, CSS for how it looks, and JavaScript for how it behaves when you click things. A backend developer builds the hidden logic that runs on the server, and works with the database. They use languages like C#, which runs the logic, and SQL, which talks to databases.

And a full stack developer is comfortable working on both the frontend and the backend. The word stack refers to all the layers of technology piled on top of each other in an application. This course teaches you to work across the full stack. That doesn’t mean you must know everything about everything. Nobody does. It means you’ll understand how all the pieces fit together, and be able to build each of them.

### How TaskFlow will fit together

{{picture 01-043-0 | Three boxes. The frontend, HTML, CSS and JavaScript in the browser, sends a request to the backend, C# with ASP.NET Core on a server. The backend uses the database, which keeps tasks, projects and users, with SQL.}}

Here’s how TaskFlow, the application you’ll build, will fit together. The frontend runs in the user’s browser. It’s the pages where you see your tasks, and the forms where you create new ones. You’ll learn the frontend languages in Part Three. When you click save, the browser sends a request to the backend, written in C# using a framework called ASP.NET Core. It checks that you’re logged in, checks that the task makes sense, and decides what to do. That’s Part Four.

And the backend stores your tasks, projects, and user account in a database, so they’re still there tomorrow. That’s Part Five. Keep this picture in mind. Almost every web application you use, from online banking to social media, follows this same three part shape.

## Guided exercises {: data-t="2793" }

### Your turn

Now it’s your turn. We’ll do three guided exercises together. For each one, I’ll show the question. Work out your answer before you open it. Then press play, and we’ll check it together, including the reasoning.

### Exercise 1: hardware or software?

Exercise one. Is each of these hardware or software? A keyboard. A web browser. Memory. Windows. And a game you downloaded.

{{ask ch1-hardware}}

<details class="answer" markdown="1"><summary>Show the answer</summary>

| Item | Answer | Why |
| --- | --- | --- |
| Keyboard | Hardware | a physical device you can touch |
| Web browser | Software | a set of instructions you can install or delete |
| Memory (RAM) | Hardware | physical chips inside the computer |
| Windows | Software | the operating system: instructions that manage the computer |
| A game you downloaded | Software | downloaded instructions; nothing physical arrived |

Let’s check. A keyboard is hardware. It’s a physical device you can touch. A web browser is software. It’s a set of instructions that you can install, update, or delete. Memory is hardware. Physical chips inside the computer. Windows is software. It’s the operating system, the instructions that manage the computer. And a game you downloaded is software. Notice the clue: when you downloaded it, nothing physical arrived at your door. Only information did. If you got all five right, excellent. If not, look back at the reasons, and the idea will click.

</details>

### Exercise 2: input, process, output at a cash machine

Exercise two. You withdraw 40 dollars from a cash machine. Identify the input, the process, and the output. And here’s a bonus question: what gets stored?

<details class="answer" markdown="1"><summary>Show the answer</summary>

- **Input:** card, PIN, amount ($40)
- **Process:** check the PIN, check the balance, subtract $40
- **Output:** cash, receipt, the new balance on the screen
- **Storage:** the bank’s database gets your new balance, so it’s remembered

The input is your card, your PIN, and the amount you chose, 40 dollars. The process is checking that the PIN is correct, checking that you have enough money, and subtracting 40 dollars from your balance. The output is the cash, the receipt, and the new balance on the screen. And the bonus: your new balance is stored in the bank’s database, so that it’s remembered tomorrow. If it were only kept in memory, a power cut could make your withdrawal disappear. Banks are very careful about storage!

</details>

### Exercise 3: match the file to its type

Exercise three. What kind of file is each of these? `holiday.jpg`. `Program.cs`. `index.html`. `lecture.mp4`. And `styles.css`.

{{ask ch1-files}}

<details class="answer" markdown="1"><summary>Show the answer</summary>

| File name | Kind of file |
| --- | --- |
| `holiday.jpg` | a picture |
| `Program.cs` | C# source code |
| `index.html` | a web page |
| `lecture.mp4` | a video |
| `styles.css` | web page styling (how it looks) |

`holiday.jpg` is a picture. `Program.cs` is C# source code. `index.html` is a web page. In fact, index is the traditional name for the main page of a website. `lecture.mp4` is a video. And `styles.css` controls how a web page looks: its colours, fonts, and layout. You’ll write files like this in Chapter 13.

</details>

## Independent practice {: data-t="3010" }

### Practise on your own

1. **Precise steps:** write 8 to 12 precise steps for brushing your teeth. Ask a friend to find a gap.
2. **Explore:** find your operating system and its version, and how much memory (RAM) and storage you have. Turn on file extensions.
3. **Organise:** create a folder called `my-course`, with `notes` and `code` folders inside. Save a notes file.

Here are some exercises to do on your own, after this chapter. First. Write 8 to 12 precise steps for brushing your teeth, as if for a robot that has never seen a toothbrush. Then ask a friend or family member to read your steps, and look for anything vague or missing. You’ll be surprised how many gaps they find. This is exactly what programmers experience when computers follow their instructions too literally. Second. Explore your own computer. Find out which operating system and version you have, how much memory it has, and how much storage.

Then turn on file extensions, using the steps we covered earlier. And third. Using your normal file manager, create a folder called my course, with a notes folder and a code folder inside it, and save a text file of notes from this chapter in the notes folder. You will reuse this folder throughout the course. You’ll find full instructions, hints, and model answers in this chapter’s practice materials.

## Case study {: data-t="3087" }

### Case study: booking a hospital appointment online

{{picture 01-049-0 | The patient picks a doctor and a time. The frontend, the booking page in the browser, sends a request to the backend. The backend checks that the slot is free and books it in the database of doctors, slots and appointments. Then it sends a response: a confirmation page and a reminder message.}}

Let’s bring everything together with a real world case study: a hospital appointment booking system. A patient wants to see a doctor. They choose a doctor, a day, and a time. They do this on a booking page in their browser. That’s the frontend. It shows the available times and a Book button. From the computer’s point of view, the patient’s clicks are input. When they click Book, a request goes to the backend on the hospital’s server.

The backend is the process step. It checks that the time slot is still free, because someone else might have just taken it, and then books it. The backend reads and saves information in the database: the list of doctors, their available slots, and every appointment. That’s storage, kept safely even if the server restarts. Finally, the backend sends back a response, which the browser shows as a confirmation page. Later, a reminder message is sent. That’s the output.

Notice how every idea from this chapter appears here. Input, process, output, and storage. Hardware and software. Frontend, backend, and a database. And the engineering cycle: someone had to understand the hospital’s needs, design this, build it, test it, release it, and maintain it. By the end of this course, you’ll be able to build a system just like this one.

## Common mistakes {: data-t="3186" }

### Common mistakes and misunderstandings

| What people think | What is true |
| --- | --- |
| Memory is the same as storage | Memory is the fast, temporary desk. Storage is the long-term filing cabinet. |
| Computers are smart | They are fast, but they do exactly what the instructions say, mistakes included. |
| Renaming a file converts it | Changing `.jpg` to `.txt` only changes the label, not the contents. |
| A bug means you failed | Every programmer writes bugs. Debugging is a normal, daily skill. |
| Full-stack means knowing everything | It means understanding how the layers connect, and building each one. |

Before we finish, let’s look at some common mistakes and misunderstandings, so you can avoid them. Mistake one: thinking memory and storage are the same thing. They are not. Memory is the fast, temporary desk. Storage is the long-term filing cabinet. When someone says my computer has 16 gigabytes, ask: memory or storage? Mistake two: thinking computers are smart. They are fast, but they follow instructions exactly, including the mistakes. When a program does something strange, the cause is almost always in the instructions. Mistake three: thinking that renaming a file converts it. Changing `.jpg` to `.txt` only changes the label, not what’s inside. Mistake four: thinking that bugs mean you’re bad at programming.

Every programmer writes bugs. Debugging is a normal skill that you’ll practise throughout this course. And mistake five: thinking full stack means knowing everything. It doesn’t. It means understanding how the layers connect, and being able to build each one. That’s exactly what this course will give you.
