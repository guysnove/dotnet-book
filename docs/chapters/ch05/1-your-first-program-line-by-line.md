---
chapter: 5
lesson: 1
---

# Your first program, line by line

## A program that talks back {: data-t="116" }

### Where we’re heading: a real café receipt

{{picture 05-002-0 | Where we’re heading: a real café receipt. Terminal - real output (your answers typed after each question) $ dotnet run Welcome to Sunny Cafe! Your name: Ben Your drink: Iced Latte SUNNY CAFE Date: 2026-11-04 Customer: Ben Drink: Iced latte Thank you, Ben! Enjoy.}}

Before we start, let me show you where we’re heading. This is a program you’ll understand completely by the end of this chapter. It’s a tiny receipt printer for a café called Sunny Café. The program welcomes the customer, and asks two questions: your name, and your drink. Here, someone typed Ben, and iced latte. Then the program prints a neat receipt, with today’s date, the customer’s name, their drink, and a thank-you message that uses their name again. It’s small, but it does the three things that almost every program does.

It takes input, here from the keyboard. It processes that input, here by putting it into the right places. And it produces output, here the text on the screen. A web application does exactly the same three things. The input comes from a form in a browser, and the output is a web page, but the idea is identical. So the skills in this chapter are the foundation for everything that follows.

### How to follow along: your coding loop

{{picture 05-003-0 | How to follow along: your coding loop. Create Edit Save Run dotnet new console Program.cs in VS Ctrl+S / Cmd+S dotnet run, read the -o Name Code output Then back to Edit, again and again. Keep this chapter's projects in projects/practice/ch05.}}

Before we write any code, let’s agree on how you’ll follow along. You’ll repeat the same small loop many times in this chapter, and for the rest of the course. Create. Each new program starts with dotnet new console, `-o`, and a name. That makes a folder and a project. Then cd into the folder. Edit. Open the folder in VS Code with code dot, and edit `Program.cs`. Save. This is the step beginners forget most.

If you don’t save, dotnet run builds the old version of your file, and you’ll wonder why nothing changed. Press Control S, or Command S on a Mac. A white dot on the file’s tab in VS Code means it has unsaved changes. You can also turn on Auto Save, in the File menu. Run. Type dotnet run in VS Code’s terminal, and read the output carefully. Then go back, change something, save, and run again. Programmers go round this loop hundreds of times a day. Small changes, run often.

That way, when something breaks, you know it was the last small thing you changed. To stay organised, I suggest making a folder called ch 5 inside your practice folder, and creating all of this chapter’s projects in there.

## What is a program? {: data-t="280" }

### A program is a list of instructions

{{picture 05-004-0 | A program is a list of instructions. A program is a list of instructions, written for a computer, in a language it can be translated into. Each instruction is called a statement. The computer runs them in order, top to bottom.}}

Let’s start with the basics. What actually is a program? A program is a list of instructions for a computer. Like a recipe is a list of instructions for a cook. But a cook can deal with vague instructions, like, add a pinch of salt. A computer can’t. Every instruction must be exact, and written in a language with strict rules. That language, for us, is C#. In C#, each instruction is called a statement.

And the computer runs the statements in order, from the top of the file to the bottom, one at a time. It never skips ahead, and it never guesses what you meant. If your instructions are in the wrong order, the program does things in the wrong order. Later in the course, you’ll learn how to make decisions and repeat things, but the starting point is always this: top to bottom, one statement at a time.

### Statements run in order, top to bottom

{{picture 05-005-0 | Statements run in order, top to bottom. Console.WriteLine('Good morning!'); statement 1 runs first Console.WriteLine('Coffee is ready.'); then statement 2 Console.WriteLine('Have a nice day.'); then statement 3, and the program ends}}

Here’s a program with three statements. Each one prints a line of text. When you run it, the first statement runs first. It prints Good morning. Then the second statement. Coffee is ready. Then the third. Have a nice day. And when there are no statements left, the program ends. If you swapped the first and last lines, the program would print Have a nice day first, and Good morning last. The computer doesn’t know that’s silly.

It just does exactly what it’s told, in exactly the order it’s told. That’s both the hardest thing and the best thing about programming. The computer is perfectly obedient, so when something goes wrong, the cause is always in the instructions, and you can always find it.

## Hello, World, line by line {: data-t="395" }

### The program dotnet wrote for you

{{code 05/HelloWorld/Program.cs 1-2}}

{{output 05/HelloWorld}}

Let’s look again at the program dotnet created in Chapter 4, and read it slowly, piece by piece. This is the same file. I created a fresh copy with dotnet new console, in a folder called HelloWorld. The first line starts with two slashes. Two slashes start a comment. A comment is a note for humans. The computer ignores everything after the two slashes, to the end of the line. This one just tells you where to read more about the template.

You can delete it, and the program works exactly the same. The second line is the only real statement. `Console.WriteLine`, an opening bracket, the text Hello, World in double quotes, a closing bracket, and a semicolon. We’ll take this apart in a moment. And here’s what happens when you run it. Dotnet run, and the output is Hello, World. One statement, one line of output.

### Taking one statement apart

{{picture 05-007-0 | Taking one statement apart. Console .WriteLine ( ) The console: the text The dot means 'inside'. Brackets hold what you give window your program runs WriteLine is a method of Console: an action it can do the method to work with. in. It's a class, a bundle of This is called an argument. ready-made code from .NET. It writes a line of text. 'Hello, World!' Together Text in double quotes is a The semicolon ends the strin…}}

Let’s take that one statement apart. It has five pieces, and once you understand them, you’ll be able to read a huge amount of C#. Console. The console is the text window your program runs in. In the code, Console is a class. A class is a bundle of ready-made code. This one comes free with .NET, and it knows how to work with the console window. You’ll write your own classes in Chapter 10. `.WriteLine`.

The dot means: look inside. So `Console.WriteLine` means, the WriteLine that belongs to Console. WriteLine is a method. A method is an action that a class can do. This one writes a line of text, and then moves to the next line. The brackets. When you use a method, you put what it should work with inside brackets. That’s called an argument. Here, the argument is the text we want written. Using a method like this is called calling the method.

The text in double quotes is called a string. A string is a piece of text: a word, a sentence, a single letter, or even nothing at all. The double quotes aren’t printed. They just mark where the text starts and ends. And the semicolon ends the statement, like a full stop ends a sentence in English. Forgetting it is the most common mistake in C#. You’ll see what happens when you forget it, very soon. Put together, the statement reads something like: Console, please write this line: Hello, World. Every time you see a dot followed by a word and some brackets, you’re looking at a method being called. That pattern is everywhere in C#.

### Spaces and line breaks: what the compiler ignores

{{code 05/Layout/Program.cs 1-5}}

{{output 05/Layout}}

Here’s something that surprises many beginners. The compiler doesn’t care about spaces and line breaks between the pieces of your code. Let me show you with a real program, called Layout. Line 2 has lots of extra spaces inside the brackets. That’s fine. The compiler ignores them. Spaces inside the quotes would be printed, because they’re part of the string, but spaces between the pieces of code don’t matter. Lines 3 and 4 are one statement, split over two lines. That’s fine too.

The statement ends at the semicolon, not at the end of the line. That’s actually the reason semicolons exist. They tell the compiler where each statement ends, no matter how the lines are arranged. And line 5 has two statements on the same line. Also legal, because each has its own semicolon. And here’s the real output. One, two, three, four, each on its own line, exactly as if the code had been neatly written.

So why bother writing it neatly? Because code is read by humans far more often than it’s written. The convention is one statement per line, with consistent indentation. VS Code can tidy your file for you: right-click and choose Format Document.

### New words so far

{{picture 05-009-0 | New words so far. Word Meaning In our program Console.WriteLine('Hello, Statement One complete instruction, ending with ; World!'); Comment A note for humans; the computer ignores it // See https://aka.ms/... class A bundle of ready-made code Console Method An action a class can do WriteLine Argument What you give a method, inside ( ) 'Hello, World!' String A piece of text, in double quotes 'Hello, World!'}}

Here are the new words from that single line, in one place. It’s worth pausing on this table, because these words will come up in every chapter from now on. A statement: one complete instruction, ending with a semicolon. A comment: a note for humans, which the computer ignores. A class: a bundle of ready-made code. Console is one. A method: an action that a class can do. WriteLine is one. An argument: what you give a method to work with, inside the brackets.

And a string: a piece of text in double quotes. Don’t worry about memorising all of this right now. You’ll use these words so often that they’ll stick on their own.

## What happens when you run it {: data-t="729" }

### From your code to a running program

{{picture 05-010-0 | From your code to a running program. Program.cs Compiler HelloWorld.dll -NET runtime checks and Intermediate your C# code (text) runs it on your translates Language computer}}

What actually happens when you type dotnet run? Remember from Chapter 1 that a computer’s processor only understands machine code, ones and zeros. Your C# file is just text. So something has to translate it. Your code lives in a file called `Program.cs`. To the computer, it’s just text, like a letter. First, a program called the compiler reads your code. It checks that it follows all the rules of C#. If anything is wrong, it stops and reports errors.

If everything is fine, it translates your code. The translation is saved in a file ending in `.dll`. It contains your program in a form called Intermediate Language, a compact set of instructions that’s halfway between C# and machine code. Finally, the .NET runtime loads that file, and turns the Intermediate Language into machine code for your particular processor, while the program runs. That’s why the same `.dll` file works on Windows, Mac, and Linux. Dotnet run does all of this for you in one command.

It builds, which means compiles, and then it runs. When you’re learning, that’s all you need. But knowing that there are two stages, building and running, will help you understand error messages. Some errors happen while building, and some happen while running.

### Building on its own: dotnet build

{{picture 05-011-0 | Building on its own: dotnet build. Terminal - real output (Linux, paths shortened) $ dotnet build Determining projects to restore... ALL projects are up-to-date for restore. HelloWorld -> HelloWorld/bin/Debug/net10.0/HelloWorld. dil Build succeeded. 0 Warning(s) 0 Error(s) $ ls bin/Debug/net10.0/ HelloWorld HeLLoWorld.deps. json HelloWorld.dtl HelloWorld.pdb HeLLoWorld.runtimeconfig.json $ ./bin/Debug/net10.0/HeLLoWo…}}

You can do the first stage on its own, with dotnet build. Here’s the real output. I’ve shortened the folder paths so they fit here. It first checks that the project has everything it needs. That’s called restoring. Then it compiles, and tells you where it put the result: in the bin folder, then Debug, then net10.0, a file called `HelloWorld.dll`. And finally: build succeeded, zero warnings, zero errors. That’s the line you’re always hoping to see.

If we list that folder, we see the `.dll`, plus a few helper files. There’s also a file called just HelloWorld, with no extension. That’s a small launcher, which starts the .NET runtime and runs the dll. The dot pdb file helps the debugger, which you’ll meet in Chapter 10. And we can run that launcher directly, without dotnet run. It prints Hello, World. So now you’ve seen the two stages separately. In everyday work, you’ll just use dotnet run, which does both.

Remember from Chapter 4 that the bin folder is created by the build, so you never edit anything in it, and you don’t commit it to Git.

### VS Code spots mistakes as you type

{{picture 05-012-0 | VS Code spots mistakes as you type. Red squiggle A wavy red line under code means an error, before you even build Hover Rest the mouse on the squiggle to read the error message Problems panel View > Problems lists every error and warning; click one to jump to it Yellow / green squiggle A warning, or a suggestion to improve the code IntelliSense Type Console. and a list of what's available pops up}}

You don’t have to wait for dotnet build to find mistakes. With the C# Dev Kit you installed in Chapter 4, VS Code checks your code as you type, using the same compiler behind the scenes. A wavy red line under some code means there’s an error there. You’ll see it within a second or two of making the mistake. Rest your mouse on the squiggle, and a small box shows the error message, the same message dotnet build would print.

The Problems panel, from the View menu, lists every error and warning in your project. Click one, and VS Code jumps straight to the right line and column. A yellow squiggle means a warning. And sometimes you’ll see faint dots or a green line, which are suggestions for improving the code. They’re optional. And IntelliSense. When you type Console, then a dot, VS Code shows a list of everything Console can do. Start typing W, R, I, and it narrows the list to Write and WriteLine. Press tab or enter to accept. This saves typing, and it prevents spelling mistakes, because you’re choosing from names that really exist. Use it constantly.
