---
chapter: 1
lesson: 4
---

# How a web app fits together

## Frontend, backend and full-stack {: data-t="2585" }

### A restaurant has a front and a back

{{picture 01-041-0 | A restaurant has a front and a back. Customer orders Dining room Kitchen; what customers see: the FRONTEND; hidden work: the BACKEND; the user; Pantry; stored supplies: the DATABASE}}

You may have heard people describe developers as frontend, backend, or full stack. Let’s make sense of these words using a restaurant. A customer comes into a restaurant. In software, the customer is the user. The customer sits in the dining room. They see the menu, the tables, and the decoration. In software, everything the user sees and touches, the buttons, the pages, the forms, is called the frontend. The waiter carries the order back to the kitchen, where the real cooking happens. Customers never see the kitchen, but it does the important work.

In software, the hidden part that does the real work, checking passwords, calculating prices, and saving orders, is called the backend. And the kitchen keeps its supplies in a pantry. In software, information is kept in a database. A database is an organised store of information, like all of a shop’s products, customers, and orders. You’ll learn databases in Part Five.

### Three kinds of web developer

{{picture 01-042-0 | Three kinds of web developer. Frontend developer Backend developer Full-stack developer; Comfortable working on interact with in the the server and works with both the frontend and the browser. Uses HTML, CSS databases. Uses languages backend and JavaScript. like C# and SQL. This course teaches you to work across the full stack.}}

So now these job titles make sense. A frontend developer builds what users see and interact with in the web browser. They use three languages: HTML for the content of a page, CSS for how it looks, and JavaScript for how it behaves when you click things. A backend developer builds the hidden logic that runs on the server, and works with the database. They use languages like C#, which runs the logic, and SQL, which talks to databases.

And a full stack developer is comfortable working on both the frontend and the backend. The word stack refers to all the layers of technology piled on top of each other in an application. This course teaches you to work across the full stack. That doesn’t mean you must know everything about everything. Nobody does. It means you’ll understand how all the pieces fit together, and be able to build each of them.

### How TaskFlow will fit together

{{picture 01-043-0 | How TaskFlow will fit together. Frontend request Backend Database; HTML, CSS, JavaScript in; the browser; C# with ASP.NET Core on a tasks, projects and users, server via SQL; Parts and of the course teach these three pieces, in that order.}}

Here’s how TaskFlow, the application you’ll build, will fit together. The frontend runs in the user’s browser. It’s the pages where you see your tasks, and the forms where you create new ones. You’ll learn the frontend languages in Part Three. When you click save, the browser sends a request to the backend, written in C# using a framework called ASP.NET Core. It checks that you’re logged in, checks that the task makes sense, and decides what to do. That’s Part Four.

And the backend stores your tasks, projects, and user account in a database, so they’re still there tomorrow. That’s Part Five. Keep this picture in mind. Almost every web application you use, from online banking to social media, follows this same three part shape.

## Guided exercises {: data-t="2793" }

### Your turn

{{picture 01-044-0 | Your turn. Three guided exercises; Pause when you see the orange sign. Try it first, then compare with the answer.}}

Now it’s your turn. We’ll do three guided exercises together. For each one, I’ll show the question. Work out your answer before you open it. Then press play, and we’ll check it together, including the reasoning.

### Exercise 1: hardware or software?

{{picture 01-045-0 | Exercise 1: hardware or software? Item Your answer Why}}

Exercise one. Is each of these hardware or software? A keyboard. A web browser. Memory. Windows. And a game you downloaded.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 01-045-2 | Exercise 1: hardware or software? Item Your answer Why; Keyboard Hardware A physical device you can touch; Web browser Software A set of instructions you can install or delete; Memory (RAM) Hardware Physical chips inside the computer; The operating system: instructions that manage the computer; A game you; Software Downloaded instructions, nothing physical arrived}}

Let’s check. A keyboard is hardware. It’s a physical device you can touch. A web browser is software. It’s a set of instructions that you can install, update, or delete. Memory is hardware. Physical chips inside the computer. Windows is software. It’s the operating system, the instructions that manage the computer. And a game you downloaded is software. Notice the clue: when you downloaded it, nothing physical arrived at your door. Only information did. If you got all five right, excellent. If not, look back at the reasons, and the idea will click.

</details>

### Exercise 2: input, process, output at a cash machine

Exercise two. You withdraw 40 dollars from a cash machine. Identify the input, the process, and the output. And here’s a bonus question: what gets stored?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 01-046-2 | Exercise 2: input, process, output at a cash machine. INPUT PROCESS OUTPUT; check PIN, check balance, cash, receipt, new balance; card, PIN, amount ($40) subtract $40 on screen; Storage: the bank's database is updated with your new balance, so it's remembered.}}

The input is your card, your PIN, and the amount you chose, 40 dollars. The process is checking that the PIN is correct, checking that you have enough money, and subtracting 40 dollars from your balance. The output is the cash, the receipt, and the new balance on the screen. And the bonus: your new balance is stored in the bank’s database, so that it’s remembered tomorrow. If it were only kept in memory, a power cut could make your withdrawal disappear. Banks are very careful about storage!

</details>

### Exercise 3: match the file to its type

{{picture 01-047-0 | Exercise 3: match the file to its type. File name Kind of file}}

Exercise three. What kind of file is each of these? `holiday.jpg`. `Program.cs`. `index.html`. `lecture.mp4`. And `styles.css`.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 01-047-2 | Exercise 3: match the file to its type. holiday.jpg A picture Program.cs C# source code index.html A web page lecture.mp4 A video; styles.css Web page styling (how it looks)}}

`holiday.jpg` is a picture. `Program.cs` is C# source code. `index.html` is a web page. In fact, index is the traditional name for the main page of a website. `lecture.mp4` is a video. And `styles.css` controls how a web page looks: its colours, fonts, and layout. You’ll write files like this in Chapter 13.

</details>

## Independent practice {: data-t="3010" }

### Practise on your own

{{picture 01-048-0 | Practise on your own. Write 8-12 precise steps for brushing your teeth. Ask a Precise steps friend to find a gap. Find your OS and version, how much memory (RAM) and storage you have, and turn on file extensions. Create a folder called my-course with notes and code Organise folders inside. Save a notes file. Full instructions and model answers are in this chapter's practice materials.}}

Here are some exercises to do on your own, after this chapter. First. Write 8 to 12 precise steps for brushing your teeth, as if for a robot that has never seen a toothbrush. Then ask a friend or family member to read your steps, and look for anything vague or missing. You’ll be surprised how many gaps they find. This is exactly what programmers experience when computers follow their instructions too literally. Second. Explore your own computer. Find out which operating system and version you have, how much memory it has, and how much storage.

Then turn on file extensions, using the steps we covered earlier. And third. Using your normal file manager, create a folder called my course, with a notes folder and a code folder inside it, and save a text file of notes from this chapter in the notes folder. You will reuse this folder throughout the course. You’ll find full instructions, hints, and model answers in this chapter’s practice materials.

## Case study {: data-t="3087" }

### Case study: booking a hospital appointment online

{{picture 01-049-0 | Case study: booking a hospital appointment online. Patient Frontend Backend; checks the slot is free, books it; booking page in the; picks a doctor and a time browser; respon; Database; Confirmation; doctors, slots, appointments; page + reminder message}}

Let’s bring everything together with a real world case study: a hospital appointment booking system. A patient wants to see a doctor. They choose a doctor, a day, and a time. They do this on a booking page in their browser. That’s the frontend. It shows the available times and a Book button. From the computer’s point of view, the patient’s clicks are input. When they click Book, a request goes to the backend on the hospital’s server.

The backend is the process step. It checks that the time slot is still free, because someone else might have just taken it, and then books it. The backend reads and saves information in the database: the list of doctors, their available slots, and every appointment. That’s storage, kept safely even if the server restarts. Finally, the backend sends back a response, which the browser shows as a confirmation page. Later, a reminder message is sent. That’s the output.

Notice how every idea from this chapter appears here. Input, process, output, and storage. Hardware and software. Frontend, backend, and a database. And the engineering cycle: someone had to understand the hospital’s needs, design this, build it, test it, release it, and maintain it. By the end of this course, you’ll be able to build a system just like this one.

## Common mistakes {: data-t="3186" }

### Common mistakes and misunderstandings

{{picture 01-050-0 | Common mistakes and misunderstandings. No. Memory is the fast, temporary desk. Storage is the Memory = storage? long-term filing cabinet. Computers are smart? No. They fast, but they do exactly what instructions say, mistakes included. Rename = convert? No. Changing .jpg to .txt only changes the label, not the contents. Bugs = failure? No. Every programmer writes bugs. Debugging is a normal, daily; No. It means understanding how the layers connect, and; = = i Full-stack = everything? building each one.}}

Before we finish, let’s look at some common mistakes and misunderstandings, so you can avoid them. Mistake one: thinking memory and storage are the same thing. They are not. Memory is the fast, temporary desk. Storage is the long-term filing cabinet. When someone says my computer has 16 gigabytes, ask: memory or storage? Mistake two: thinking computers are smart. They are fast, but they follow instructions exactly, including the mistakes. When a program does something strange, the cause is almost always in the instructions. Mistake three: thinking that renaming a file converts it. Changing `.jpg` to `.txt` only changes the label, not what’s inside. Mistake four: thinking that bugs mean you’re bad at programming.

Every programmer writes bugs. Debugging is a normal skill that you’ll practise throughout this course. And mistake five: thinking full stack means knowing everything. It doesn’t. It means understanding how the layers connect, and being able to build each one. That’s exactly what this course will give you.
