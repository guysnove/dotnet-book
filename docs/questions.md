---
title: Common questions
hide: [navigation]
---

# Common questions

Short answers to the questions that beginners ask most. Each answer ends with the lesson that explains more. You can also search the whole book at the top of the page.
{ .lead }

## Before you start

### Do I need to know anything first?

No. Chapter 1 begins with “what is a computer?”. You only need to use a web browser and open files. If you already program in another language, start with [chapter 5](chapters/ch05/index.md).

### Do I have to install something?

Not at the beginning. The C# programs in chapters 5 to 10 and the web pages in chapters 11 to 15 run inside this book. From chapter 16 you build web servers, and they need your own computer. [Installing the .NET SDK](chapters/ch04/1-installing-the-net-sdk.md) shows every step.

### Is it free?

Yes. The book is free, and so are the tools in it: the .NET SDK, Visual Studio Code and Git.

### Do I need Windows?

No. .NET also works on macOS and Linux. The commands are the same. [Using the terminal](chapters/ch04/2-using-the-terminal.md) shows where the systems differ.

### Can I read it on a phone or tablet?

Reading, questions and small experiments work on a phone. Writing longer programs is much easier with a real keyboard.

### Must I read everything in order?

It is the safest way, because each chapter uses the earlier ones. If you want one subject only, open the [learning graph](learning-graph.md) and choose it. You then see what to learn first.

### Is my progress saved?

Yes, but only in this browser. If you clear the browser’s data, or use another computer, you start with empty ticks. Nothing is sent anywhere.

## The words

### What is the difference between C#, .NET and ASP.NET Core?

**C#** is the language you write. **.NET** is what turns your program into something that runs, together with a large library of ready-made code. **ASP.NET Core** is the part of .NET for web apps. Read [Servers, HTTP and .NET](chapters/ch16/1-servers-http-and-net.md).

### Is C# the same as C or C++?

No. The names and some signs look alike, but they are different languages. A lesson about C++ will not help you with this book.

### What is the difference between Visual Studio and Visual Studio Code?

They are two different programs. Visual Studio Code is a light editor for many languages, and this book uses it. Visual Studio is a much larger tool, made for .NET and C++. Both can build the apps in this book. Read [VS Code and your first app](chapters/ch04/3-vs-code-and-your-first-app.md).

### What is the difference between Git and GitHub?

Git is a program on your computer that remembers every version of your files. GitHub is a website where you can keep a copy and work with others. You can use Git without GitHub. Read [Git and GitHub](chapters/ch04/4-git-and-github.md).

## When something does not work

### The computer says `dotnet` is “not recognized” or “command not found”. What now?

First check the spelling. Then close the terminal and open a new one, because an old window does not know about programs that you installed later. If that does not help, restart the computer. Read [Practice and troubleshooting](chapters/ch04/5-practice-and-troubleshooting.md).

### There are ten error messages. Where do I begin?

With the first one. One small mistake can cause many messages. Repair the first, run again, and look at what is left. Read [Rules and error messages](chapters/ch05/3-rules-and-error-messages.md).

### What does `CS1002: ; expected` mean?

A semicolon is missing at the end of a statement. The numbers in front of the message, for example `(1,27)`, are the line and the position in that line.

### What does `CS0103: The name … does not exist` mean?

The compiler does not know this name. Usually it is a typing mistake, or a small letter where a capital belongs: `console` instead of `Console`. It can also mean that the variable was made inside other curly braces. Read [Variables](chapters/ch06/1-variables.md).

### What does “cannot implicitly convert type” mean?

You put a value into a box of the wrong type, for example text into an `int`. Convert it first. Read [Data types](chapters/ch06/2-data-types-var-and-const.md) and [Limits and conversions](chapters/ch06/4-limits-and-conversions.md).

### What is a `NullReferenceException`?

Your code used something that isn’t there. A variable was `null`, which means “no object”, and you asked it for a property or a method. Find out which variable is null, and why. Read [Shared objects, null, records and enums](chapters/ch10/3-shared-objects-null-records-and-enums.md).

### Why is `7 / 2` equal to 3?

Both numbers are whole numbers, so C# gives a whole number and drops the rest. Write `7 / 2.0`, or `7 / 2m` for money. Read [Arithmetic and rounding](chapters/ch06/3-arithmetic-and-rounding.md).

### My program never stops. What do I do?

It is probably in a loop whose condition never becomes false. In a terminal, press Ctrl and C. In this book, the page stops the program by itself after 10 seconds. Read [Choosing a loop and common mistakes](chapters/ch08/5-choosing-a-loop-and-common-mistakes.md).

### I changed my web app, but the page looks the same. Why?

Check three things. Did you save the file? Did you stop the app with Ctrl and C and start it again? If you changed CSS, did you reload the page without the old copy, with Ctrl and F5? Read [Debugging a web app](chapters/ch17/7-debugging-a-web-app.md).

### It says “address already in use”. What does that mean?

Another copy of your app is still running, often in a forgotten terminal window. Stop that one first, then start again. Read [The MVC pattern](chapters/ch17/1-the-mvc-pattern.md).

### The first run of a program in this book is slow. Is something wrong?

No. The first time, your browser downloads the real C# compiler. After that, it is much faster.

## Writing code

### What is the difference between `=` and `==`?

One sign gives a value: `age = 20`. Two signs ask a question: `age == 20` is either true or false. Read [If, else and else if](chapters/ch07/1-if-else-and-else-if.md).

### Which number type should I use?

Use `int` for counting whole things, `decimal` for money, and `double` for measurements such as a distance. Read [Data types](chapters/ch06/2-data-types-var-and-const.md).

### When do I use `for`, `foreach` or `while`?

`foreach` goes through every item of a list. `for` is good when you need the number of each round. `while` is for “until something happens”, when you cannot know how many rounds there will be. Read [Choosing a loop](chapters/ch08/5-choosing-a-loop-and-common-mistakes.md).

### What is the difference between a class and an object?

A class is the plan, and an object is a thing made from it. One plan of a house can give you a hundred houses. Read [Classes and properties](chapters/ch10/1-classes-and-properties.md).

### Why do we need interfaces?

An interface says what something can do, not how. So you can exchange one part for another, for example a real database for a small copy in a test. Read [Inheritance and interfaces](chapters/ch10/5-inheritance-and-interfaces.md).

### Must I learn all this by heart?

No. Every developer looks things up, every day. Remember what is possible and where to find it. The rest comes from practice.

## Web apps and data

### What is the difference between GET and POST?

GET asks for a page and must not change anything. POST sends something that changes data, such as a new task. Read [GET and POST](chapters/ch12/3-get-and-post.md).

### I check the form in the browser. Why must the server check it again?

Because anyone can send a request without your form. The check in the browser is a help for the visitor. The check on the server is the one that protects you. Read [Validation](chapters/ch19/3-validation-and-file-uploads.md).

### Do I need SQL if I use Entity Framework Core?

Yes, a little. Entity Framework Core writes the SQL for you. But when a page is slow, or shows the wrong data, you have to understand what it wrote. Chapter 22 teaches enough. Read [What EF Core is](chapters/ch23/1-what-ef-core-is.md).

### What is a migration?

A small file that describes a change to the database, such as a new table. It keeps the database in step with your classes, without losing the data. Read [Migrations](chapters/ch23/2-migrations.md).

### May I save passwords in my database?

Never the password itself. Save only a hash, made by a slow method that was built for passwords. ASP.NET Core has one ready. Read [Passwords and hashing](chapters/ch25/1-passwords-and-hashing.md).

## Afterwards

### What should I build when I finish?

Something small that you, or a friend, would really use. Plan it, build the smallest version, test it, and put it online. Read [What comes next](chapters/ch30/8-what-comes-next.md).

### An exercise says “Not yet”, but I think my answer is right. What can I do?

Open the hints, then compare the text letter by letter. A missing space or a full stop counts. If you still think the book is wrong, please [report it](https://github.com/guysnove/dotnet-book/issues). Books have mistakes too.

This page follows an idea from [Dan McCreary](https://github.com/dmccreary)’s intelligent textbooks, which often have a page of common questions. The questions and answers were written for this book.
{ .small }
