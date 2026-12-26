---
chapter: 5
lesson: 2
---

# Printing text and comments

## Printing text {: data-t="1007" }

### Write and WriteLine

<div class="pair" markdown="1">
<div markdown="1">

**Console.WriteLine writes the text, then starts a new line**

````csharp
Console.WriteLine("Hi");
Console.WriteLine("there");
// Hi
// there
````

</div>
<div markdown="1">

**Console.Write writes the text and stays on the same line**

````csharp
Console.Write("Hi ");
Console.Write("there");
// Hi there
````

</div>
</div>

`Console.WriteLine();` with nothing inside prints an empty line.

Now let’s get good at printing text. Console has two methods for it, and the difference between them is small but important. WriteLine writes your text, and then moves to the start of a new line, like pressing enter at the end of a sentence. So two WriteLine statements print two separate lines: Hi, and then there, underneath. Write, without the word Line, writes your text and stays on the same line. So the next thing printed continues right after it. Two Write statements print Hi there, on one line.

Notice the space inside the first string, after Hi. Without it, you’d get Hithere, all squashed together. The computer never adds spaces for you. One more useful trick. `Console.WriteLine` with nothing inside the brackets prints an empty line. It’s a simple way to add some breathing space to your output.

### BusinessCard: printing a design

{{code 05/BusinessCard/Program.cs 1-9}}

Let’s write a real program. It’s called BusinessCard, and it prints a small business card, made of text. I created it with dotnet new console, `-o`, BusinessCard, and replaced the code in `Program.cs` with this. The first line is my own comment, saying what the program does. It’s a good habit to start every program like this. Then five WriteLine statements. Each one prints one line of the card. The plus signs, dashes, and vertical bars are just characters inside strings.

The computer doesn’t know it’s drawing a box. It just prints exactly the characters you give it, including all the spaces, which is how the right-hand edge of the card lines up. And then three statements that work together. Write, Made with, and a space. Write, C#. And WriteLine, an exclamation mark. The first two stay on the same line, and the last one finishes the line. Let’s run it and see.

### BusinessCard, running

{{picture 05-015-0 | BusinessCard, running. Terminal. $ dotnet run; +------------------------------+; | Ana Learner |; | Junior Web Developer |; | ana@example.com |; +------------------------------+; Made with C#!; Name: Ana; City: Lisbon; She said "hello" to me.; Files live in C:\Users\Ana}}

Here’s the real output. The card, perfectly lined up, and underneath it: Made with C#, exclamation mark, on one line. Three statements, one line of output.

## Special characters {: data-t="1158" }

### Escape sequences: typing the untypeable

| You write | You get | Example |
| --- | --- | --- |
| `\n` | A new line | `"Line one\nLine two"` |
| `\t` | A tab (jumps to the next column) | `"Name:\tAna"` |
| `\"` | A double quote inside a string | `"She said \"hi\""` |
| `\\` | One backslash | `"C:\\Users\\Ana"` |

The backslash `\` means “the next character is special”. It’s called an escape character.

Here’s a puzzle. A string starts and ends with double quotes. So how do you print a double quote? And how do you put a new line in the middle of a string? The answer is escape sequences. Backslash n means a new line. Wherever you put it in a string, the text after it starts on the next line. So one WriteLine can print several lines. Backslash t means a tab. A tab jumps forward to the next column, which is handy for lining things up. Backslash, double quote, gives you a double quote inside a string, without ending the string.

And because the backslash is now special, how do you print an actual backslash? Two of them. Backslash backslash prints one backslash. You’ll need this for Windows folder paths, which are full of backslashes. In each case, the backslash means: the next character is special, don’t treat it normally. The backslash is called the escape character, because it lets the next character escape its usual meaning. And together, the two characters are called an escape sequence.

### Escape sequences in action

{{code 05/BusinessCard/Program.cs 10-12}}

{{output 05/BusinessCard}}

These are the last three lines of the BusinessCard program. Line 10 uses tabs and a new line. Name, colon, tab, Ana. Then backslash n, so City starts on a new line. Then another tab, and Lisbon. Line 11 prints a sentence with double quotes inside it. Each inner quote has a backslash in front. And line 12 prints a Windows folder path. Each backslash in the path is written as two. And here’s the real output. Name and City on separate lines, with Ana and Lisbon lined up in a column, thanks to the tabs. She said, hello, in quotes, to me.

And the Windows path, with single backslashes. On screen, I’ve drawn each tab as spaces, because a tab’s width depends on your terminal.

### Practice: predict the output

{{code 05/Predict/Program.cs 1-6}}

Here’s a quick practice exercise. This program has six lines. Before I show you the output, predict exactly what it prints. Write your prediction down, line by line. Think about Write versus WriteLine, and about each escape sequence. Pay special attention to the last line.

{{ask ch5-predict}}

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{output 05/Predict}}

Let’s go through it. Line 1 writes A, and stays on the line. Line 2 writes B, and ends the line. So the first line of output is AB, together.

Line 3 writes C, then a new line, then D, and stays on the line after D. Line 4, an empty WriteLine, ends that line. So we get C, and then D on the next line. Line 5: E, a tab, and F. And line 6 is the trick. It’s a verbatim string, with an at sign. In a verbatim string, backslash n is not special. So it prints G, backslash, n, H, exactly as written.

Here’s the real output. AB. C. D. E, tab, F. And `G\nH`. If you got all six right, excellent. If not, look at which ones surprised you, and run this program yourself. Predicting output before running code is one of the best ways to learn programming, because it shows you exactly what you do and don’t understand yet.

</details>

### Two easier ways to write tricky strings

<div class="pair" markdown="1">
<div markdown="1">

**Verbatim string: backslashes are just backslashes**

````csharp
@"C:\Users\Ana\Documents"
// No need to double them.
// A quote inside is written ""
````

</div>
<div markdown="1">

**Raw string literal: write text exactly as it looks**

````csharp
"""
She said "hi" at C:\Users
"""
// Great for several lines.
````

</div>
</div>

You’ll use a raw string literal in the case study to print a whole receipt at once.

Escape sequences work, but they can get ugly. A long Windows path with doubled backslashes is hard to read. So C# offers two easier options. A verbatim string starts with an at sign, just before the opening quote. Inside it, a backslash is just a backslash. So you can write a Windows path exactly as it looks. The one oddity is that a double quote inside a verbatim string is written as two double quotes.

And a raw string literal starts and ends with three double quotes. For text over several lines, the opening and closing quotes each go on their own line. Inside, you write the text exactly as it should appear, across as many lines as you like, with quotes and backslashes and all, and nothing is special. Raw string literals were added to C# in version 11, so you’ll see them in modern code, but not in older tutorials.

You’ll use a raw string literal in this chapter’s case study, to print a whole receipt with one statement. For now, just remember that they exist: when a string gets complicated, there’s usually a cleaner way to write it.

## Comments {: data-t="1484" }

### Comments: notes for humans

{{picture 05-020-0 | Comments: notes for humans. Three Kinds of comment; // A single-Line comment: everything after // is ignored. Console.WriteLine("Hi"); // A comment can follow code, too. A multi-line comment; starts with slash-star; and ends with star-slash. /// <summary>Three slashes: documentation comments (later chapters) .</summary>; Console.WriteLine("Not run"); "commented out'}}

Let’s talk about comments, because good programmers use them well. A comment is a note for humans. The compiler completely ignores it. Two slashes start a single-line comment. Everything after them, to the end of the line, is ignored. A comment can also come after some code, on the same line. The code runs, and the comment is ignored. For a longer note, a multi-line comment starts with `/*`, and ends with `*/`. Everything between them is ignored, however many lines that is. Three slashes start a documentation comment. These describe what a piece of code does, and your editor can show them as tooltips.

You’ll see them in later chapters. And here’s a trick developers use every day. Putting two slashes in front of a line of code turns it into a comment, so it doesn’t run. That’s called commenting out. It’s a quick way to switch off a line while you test something, without deleting it. In VS Code, Control and slash, or Command and /on a Mac, comments out the current line, or uncomments it again.

### What makes a good comment?

<div class="pair" markdown="1">
<div markdown="1">

**Not helpful: repeats what the code already says**

````csharp
// print hello
Console.WriteLine("Hello");
````

</div>
<div markdown="1">

**Helpful: explains why, or gives context**

````csharp
// The kiosk prints this greeting
// when a customer walks in.
Console.WriteLine("Hello");
````

</div>
</div>

Explain the why. Good code already shows the what.

What makes a comment good? This comment isn’t helpful. It says print hello, right above a line that obviously prints hello. It repeats what the code already says, so it just adds clutter. This one is helpful. It explains why the line exists: the kiosk prints this greeting when a customer walks in. That’s something the code alone can’t tell you. So, the rule of thumb: comments explain the why. Good, clear code already shows the what. While you’re learning, though, it’s perfectly fine to write comments that explain things to yourself. Many beginners keep comments like, this prints a blank line, as a personal reminder. Your future self, reading your code next month, will thank you.

## Guided exercise 1 {: data-t="1621" }

### Exercise 1: your own business card

1. **Create:** `dotnet new console -o MyCard`, then `cd MyCard` and `code .`
2. **Start:** replace Program.cs with a comment saying what the program does.
3. **Draw:** print a card with your name, a job title you’d like, and a city.
4. **Combine:** use `Write` at least once, and `\n` or `\t` at least once.
5. **Run:** use `dotnet run` and check the edges line up.

Time for your first guided exercise. You’ll make your own business card. Here are the steps. Create a new console app called MyCard. Dotnet new console, `-o`, MyCard. Then cd MyCard, and code dot, to open it in VS Code. Delete the template code in `Program.cs`, and start with a comment saying what your program does. Print a business card with your name, a job title you’d like to have one day, and your city. Draw a border around it if you like. Use `Console.Write` at least once, and an escape sequence, backslash n or backslash t, at least once.

Then run it with dotnet run, and check that the edges of your card line up. If they don’t, count the spaces.

[Write it here and check it](practice.md#my-card){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

I’ll show you one possible answer afterwards. Welcome back. If your card printed, well done: you’ve written your first C# program from scratch. If the edges didn’t line up, that’s normal. Each line needs the same number of characters, so you have to count. One solution is in the practice materials. Every answer will look a bit different, and that’s fine, as long as it runs and does what you intended.

{{code 05/MyCard/Program.cs 1-9}}

Here’s one possible answer, so you can compare it with yours. It starts with a comment, saying what the program is. Five WriteLine statements draw the card, this time with stars for the border. Every line inside the card is exactly 30 characters long, including the spaces, so the right-hand edge lines up. Write and WriteLine work together to print Skills, followed by a list, on one line. And the last line uses two tabs and a new line, to print the email and the website in a neat column. Let’s run it.

{{picture 05-024-0 | Exercise 1, running. Terminal real output (tabs shown as spaces); $ dotnet run; * Ana Learner *; * Future Web Developer *; * Lisbon, Portugal *; Skills: C#, HTML, CSS; Email: ana@example.com; Web: www.example.com}}

And here’s the real output. Yours will be different, and that’s the point. If yours ran, and printed what you intended, it’s correct. In programming, there are almost always many correct answers.

</details>
