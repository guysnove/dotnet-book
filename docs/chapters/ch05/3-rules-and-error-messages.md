---
chapter: 5
lesson: 3
---

# Rules and error messages

## The rules of C# {: data-t="1782" }

### Five rules the compiler always checks

1. **Case matters:** `Console` is not `console`, and `WriteLine` is not `Writeline`.
2. **Statements end with `;`** like a full stop at the end of a sentence.
3. **Strings use double quotes:** `"Hello"` is a string; `'Hello'` is an error.
4. **Pairs must match:** every `(` needs a `)`, every `{` needs a `}`, every `"` needs a closing `"`.
5. **Spelling is exact:** the compiler never guesses what you meant.

Before we break things on purpose, here are the five rules the compiler checks most often. Almost every beginner error breaks one of these. One. Case matters. C# is case-sensitive, which means capital and small letters are different. Console, with a capital C, is the class you want. Console with a small c means nothing to the compiler. The same goes for WriteLine, which has a capital W and a capital L. Two. Statements end with a semicolon. Three. Strings use double quotes. Single quotes mean something else in C#: a single character, which you’ll meet in Chapter 6.

So Hello in single quotes is an error. Four. Pairs must match. Every opening bracket needs a closing bracket. Every opening curly brace needs a closing curly brace. And every string that starts with a double quote must end with one, on the same line. And five. Spelling is exact. The compiler never guesses. If you write Consol, without the e, it won’t think, oh, they probably meant Console. It will report an error. That strictness feels annoying at first, but it’s actually a gift. The compiler catches these mistakes in a second, before your program ever runs, and before any user ever sees them.

## Reading error messages {: data-t="1879" }

### Anatomy of an error message

{{picture 05-026-0 | Anatomy of an error message. A real error, from dotnet build (path shortened); Program.cs(1,27): error CS1002:; expected [Mistakes.csproj]; Program.cs the file with the problem; Line 1, column 27; error it's an error (the build fails), not a warning; CS1002 the error's code: search it to Learn more}}

Let’s learn to read an error message. This is a real one. I wrote `Console.WriteLine`, Hello, and left off the semicolon. Then I ran dotnet build. The first line is exactly what the compiler printed, except that I’ve shortened the folder path at the end. Error messages always have the same shape, so once you can read one, you can read them all. Let’s go through it. First, the file: `Program.cs`. In bigger projects with many files, this tells you where to look.

Then, in brackets, two numbers. The line, and the column. Line 1, column 27. The column is the position along the line, counting characters from the left. Column 27 is just after the closing bracket, exactly where the semicolon should be. VS Code shows line and column numbers at the bottom right of the window, so you can jump straight there. Then, the word error. An error means the build failed, and your program won’t run until you fix it.

Sometimes you’ll see warning instead, which we’ll come to shortly. Then a code: CS1002. Every kind of error has its own code. If a message doesn’t make sense to you, search the web for that code, and you’ll find Microsoft’s explanation, with examples. And finally, the message itself: semicolon expected. The compiler is telling you what it wanted to find there. Read it literally. It’s usually exactly right.

### What dotnet run does when there’s an error

{{picture 05-027-0 | What dotnet run does when there’s an error. Terminal real output (path shortened); $ dotnet run; Program.cs(1,27): error CS1002:; expected [Mistakes.csproj]; The build failed. Fix the build errors and run again.}}

And here’s what dotnet run does with the same mistake. Remember, dotnet run builds first, and then runs. Here, the build fails, so it prints the error, and then a helpful sentence: the build failed, fix the build errors and run again. The important thing is what didn’t happen. Nothing was printed by the program. Hello wasn’t printed. When there’s an error, the program doesn’t run at all, not even the lines that were correct.

The compiler insists that the whole file is correct first. This is very different from some other languages, where a program runs until it reaches the broken line. In C#, you find out before anything runs.

## Common errors {: data-t="2037" }

### Real errors for common mistakes

| You wrote | The compiler said | The fix |
| --- | --- | --- |
| `Console.WriteLine("Hello")` | (1,27): error CS1002: ; expected | Add `;` |
| `console.WriteLine("Hello");` | (1,1): error CS0103: The name 'console' does not exist in the current context | Capital C |
| `Console.Writeline("Hello");` | (1,9): error CS0117: 'Console' does not contain a definition for 'Writeline' | Capital L |
| `Console.WriteLine('Hello');` | (1,19): error CS1012: Too many characters in character literal | Double quotes |
| `Console.WriteLine("Hello";` | (1,26): error CS1026: ) expected | Add `)` |
| `Console.WriteLine("Hello);` | (1,19): error CS1010: Newline in constant (+ 2 more errors) | Close the string |

Each row was really built with .NET 10. File names and project paths are left out.

Here are six of the most common mistakes, and the real error that the compiler gave for each one. I built each mistake separately, with .NET 10. No semicolon. Error CS1002, semicolon expected. You’ve seen this one. Console with a small c. Error CS 103: the name console does not exist in the current context. In other words: I don’t know anything called console. This message, the name does not exist, almost always means a spelling or capital letter mistake. WriteLine with a small l. Error CS 117: Console does not contain a definition for Writeline.

The compiler found Console, but Console has no method with that exact spelling. Single quotes. Error CS1012: too many characters in character literal. That message is confusing until you know that single quotes are for one single character. Hello is five characters, so the compiler complains. A missing closing bracket. Error CS1026: closing bracket expected. And a missing closing quote. Error CS1010: newline in constant. This means the string reached the end of the line without being closed.

Here, the compiler also reported two more errors, because once the string swallowed the closing bracket and semicolon, those seemed missing too. You don’t need to memorise these codes. But do notice the pattern: the message almost always points at the right spot, and tells you what was expected. Whenever you get an error, go to that line and column, and read the message slowly.

### A calm method for fixing errors

1. **Read the first error.** Start at the top. Later errors are often caused by the first one.
2. **Go to the line and column.** Look at that exact spot, and just before it.
3. **Read the message literally.** “; expected” means a semicolon is missing there.
4. **Fix one thing, then rebuild.** Errors can change after each fix. That’s progress.
5. **Still stuck?** Search the error code, for example “CS0103”.

Here’s a calm, step-by-step method for fixing errors. Professional developers do exactly this, all day. Read the first error. If there are several, start at the top. One mistake can cause several errors further down, as you saw with the missing quote. Fixing the first one often makes others disappear. Go to the line and column it mentions. Look at that exact spot, and just before it. Often the real problem is at the end of the previous line. Read the message literally. Semicolon expected means a semicolon is missing right there. Name does not exist means a spelling or capital letter is wrong. Fix one thing, then build again.

Sometimes new errors appear after a fix. That isn’t failure. It’s progress, because the compiler can now read further into your code. And if you’re still stuck, search the web for the error code, like CS0103. Microsoft’s documentation explains every error code, with examples of how to fix it. Getting errors isn’t a sign that you’re bad at programming. Every programmer gets them, every day. Being good at programming mostly means being good at fixing them calmly.

### Where to get help

1. **Microsoft Learn:** learn.microsoft.com has the official C# guide, and a page for every error code.
2. **Search well:** search the code and key words: “CS0117 does not contain a definition”.
3. **Ask well:** say what you expected, what happened, the exact error, and the code.
4. **AI assistants:** useful for explaining errors. Always check, and make sure you understand the fix.

Sooner or later, you’ll meet an error you can’t fix alone. Every developer does. Here’s where to get help. Microsoft Learn, at `learn.microsoft.com`, has the official C# guide, and it has a page explaining every compiler error code. It’s free, and it’s always up to date for the current version of .NET. When you search the web, include the error code, and the key words of the message. CS0117 does not contain a definition, will find much better results than, my code doesn’t work.

When you ask a person for help, on a forum, or a colleague, give them four things: what you expected to happen, what actually happened, the exact error message, copied, not retyped, and the code that caused it. A well-asked question usually gets a fast answer. Often, you’ll even solve it yourself while writing the question down. And AI assistants can be very good at explaining an error in plain words. But treat their answers like advice from a helpful stranger. Check them, run the code, and make sure you understand why the fix works.

If you paste in a fix you don’t understand, you haven’t really learned anything, and the next error will be just as hard.

## Guided exercise 2 {: data-t="2352" }

### Exercise 2: fix this program

{{code 05/Mistakes/Program.cs 1-4}}

Guided exercise two. This program has four lines, and every line has a mistake. Your job is to find and fix all of them, using the error messages. Create a new console app, paste in these four lines exactly as they are, and run dotnet build. Here’s a hint. There are five mistakes in total, not four, because the first line has two problems.

[Repair it here and check it](practice.md#fix-program){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

Then come back, and I’ll show you something surprising that happens along the way.

{{code 05/Mistakes/Program.cs 1-4}}

{{picture 05-032-1 | Errors come in waves. Terminal real output (paths shortened, # notes added); $ dotnet build # first build: the broken program; Program.cs(1,43): error CS1002:; expected; Program.cs(3,19): error Too many characters in character literal; Program.cs(4,19): error CS1010: Newline in constant; Program.cs(4,29): error CS1002:; expected; Program.cs(4,29): error CS1026: ) expected; $ dotnet build # after fixing those; Program.cs(1,1): error CS0103: The name does not exist in the current context … The picture shows more.}}

Welcome back. Here’s what really happened when I did this exercise. This surprises almost every beginner. The first build reported five errors. A missing semicolon on line 1. The single quotes on line 3. And three errors on line 4, all caused by the missing closing quote. But look closely. Nothing about the small c in console, on line 1, or the small l in Writeline, on line 2. Why not? Because the compiler works in stages.

First, it checks the grammar: semicolons, quotes, and brackets. Only when the grammar is correct does it check the meaning: does a thing called console exist? So after I fixed the punctuation, I built again, and two new errors appeared. Console doesn’t exist, and Writeline isn’t defined. I fixed those two: a capital C, and a capital L. And this time, dotnet run printed all four lines. Welcome to my program. Today we learn C#. Have fun. Goodbye.

So the lesson is this. When you fix errors and new ones appear, don’t despair. The compiler is getting further through your code. Errors come in waves, and each wave is smaller than the last.

</details>

## Errors and warnings {: data-t="2496" }

### Errors vs. warnings

| Error | Warning |
| --- | --- |
| The build fails | The build succeeds, but… |
| The code breaks the rules of C# | The code is legal, but probably risky |
| Nothing runs until it’s fixed | The program still runs |
| Example: CS1002 ; expected | Example: CS8600 possible null value |
|  | Don’t ignore warnings: read them |

The compiler can report two kinds of problem, and it’s important to know the difference. An error means your code breaks the rules of C#. The build fails, and nothing runs until you fix it. Everything we’ve seen so far has been an error. A warning means your code is legal, so the build succeeds, and the program runs. But the compiler has spotted something that’s probably risky, and it’s telling you, politely, to have a look.

You’ll meet your first real warning in a few minutes, called CS8600. Many beginners ignore warnings, because the program runs anyway. Don’t. A warning is the compiler pointing at a bug that hasn’t happened yet. Read every warning, and understand it, even if you decide it’s fine.

### A different kind of problem: a runtime error

{{picture 05-034-0 | A different kind of problem: a runtime error. Terminal real output (paths shortened); $ cat Program.cs; Console.WriteLine("B"); Console.WriteLine(args[0]); Console.WriteLine( "One" ); $ dotnet run; Start; Unhandled exception. Index was outside the bounds of the array. at Program.<Main>$(String[] args) in ../Mistakes/Program.cs:line 2}}

There’s one more kind of problem. Some mistakes can’t be caught by the compiler, because they only happen while the program is running. These are called runtime errors, or exceptions. Here’s a tiny program. Line 2 prints something called args, square bracket, zero. You’ll learn what that means later in this chapter. For now, just know that it asks for the first word typed after the command, and I didn’t type any. Look at what happened.

The program built successfully, because the code follows all the rules. It started running, and printed Start. Then, on line 2, it crashed. Unhandled exception: index out of range. Index was outside the bounds of the array. And it tells you where: in `Program.cs`, line 2. End was never printed, because the program stopped at the crash. So now you know all three kinds of problem. Errors stop the build. Warnings let it build, but point at risks.

And exceptions happen while the program runs, and stop it at that line. In Chapter 10, you’ll learn to use the debugger to investigate exceptions, and later in the course, how to handle them gracefully, so your program doesn’t crash.
