---
chapter: 5
lesson: 6
---

# Case study: a receipt for Sunny Café

## Case study: Sunny Café {: data-t="4122" }

### Case study: a receipt for Sunny Café

> Sunny Café wants a small program for its counter: ask the customer’s name and drink, then print a neat receipt.
>
> Real projects start with a request like this. Let’s turn it into code, step by step.

Now let’s put everything together in a case study. Sunny Café, a small café, wants a little program for its counter. Here’s their request, in their own words: ask the customer’s name and drink, and then print a neat receipt. That’s typical. Real software projects almost always start with a short description like this, written by someone who isn’t a programmer. A developer’s first job is to turn that request into a precise list of steps. Let’s do that together, and then turn the steps into code.

### From request to plan

{{picture 05-056-0 | From request to plan. Welcome Ask name Ask drink Get date Print receipt; print a greeting Write + ReadLine Write + ReadLine today, as text one raw string; Input > processing output, in five steps.}}

Here’s the plan, as five steps in order. One: print a welcome message. Two: ask for the customer’s name, with Write, and read the answer, with ReadLine. Three: the same for their drink. Four: get today’s date, so it can go on the receipt. That’s something new, and I’ll show you how. And five: print the receipt, all at once, using a raw string literal with interpolation. Input, processing, output. Writing a plan like this before you code, even just in your head, or as comments in your file, makes the coding much easier. Many developers literally start by writing the steps as comments, and then fill in the code under each one.

### CafeReceipt: steps one to four

{{code 05/CafeReceipt/Program.cs 1-13}}

Here’s the first part of the program, CafeReceipt. Two comment lines describe what the program does. Anyone opening this file knows immediately what it’s for. Step one. Print the welcome, and then an empty line, using WriteLine with nothing inside. Steps two and three. The two questions, each with Write and ReadLine, stored in variables called customer and drink. This is exactly the pattern from Greeter. And step four, which is new. `DateTime.Now` gives the current date and time, from the computer’s clock. `.ToString` turns it into a string, and the text in quotes says how to format it: four digits for the year, two for the month, and two for the day, with dashes between.

Capital `MM` means month. Small `mm` would mean minutes, which is a classic mistake. The result goes into a string variable called today. Notice there’s no question mark after string here, because this method never returns null.

### CafeReceipt: step five, the receipt

{{code 05/CafeReceipt/Program.cs 15-26}}

And here’s step five, the receipt itself. First, an empty line, to separate the questions from the receipt. Then, one single WriteLine. Inside it, a dollar sign, and three double quotes. That’s an interpolated raw string literal. The dollar sign means curly braces will be filled in with values. The three quotes mean everything up to the closing three quotes is printed exactly as written, line by line. The receipt’s lines are written exactly as they should look. `{customer}`, `{drink}`, and `{today}` stand where the values should go.

The values drop into place. And the closing three quotes, followed by the bracket and semicolon. There’s one more clever detail. See how every line inside is indented by four spaces, the same as the closing quotes? C# removes that shared indentation from every line. So the code can be neatly indented, while the printed receipt starts at the left edge. Compare this with writing 11 separate WriteLine statements. The raw string is far easier to read, and to change.

### CafeReceipt, running

{{picture 05-059-0 | CafeReceipt, running. Terminal real output (answers typed: Ben, Iced latte); $ dotnet run; Welcome to SUNNY CAFE! Your name: Ben; Your drink: Iced Latte; SUNNY CAFE; Date: 2026-11-04; Customer: Ana; Drink: Iced Latte; Thank you,! Enjoy.}}

And here’s the real result, the same run you saw at the start of the chapter. Now you understand every line that produced it. The welcome. The two questions, answered with Ben, and Iced latte. Then the receipt: today’s date, the fourth of November 2026, the day I ran the program. Customer Ben. Drink Iced latte. And a personal thank-you. When you run it, you’ll see your own date. Let’s think like the café owner for a moment.

What would they ask for next? Probably prices, and a total. That needs numbers and arithmetic, which is exactly what Chapter 6 teaches. Then they’d want to handle a customer who types nothing, which needs decisions, from Chapter 7. And then, several drinks per order, which needs loops and lists, from Chapters 8 and 9. Each new chapter will give you the tool for the next request. That’s how real software grows.

### Testing with unusual input

{{picture 05-060-0 | Testing with unusual input. Terminal real output (long answers typed on purpose); $ dotnet run; Welcome to SUNNY CAFE! Your name: Maximilian Hamilton; Your drink: Double chocolate caramel frappuccino; SUNNY CAFE; Date: 2026-11-04; Customer: Maximilian Alexander Hamilton; Drink: Double chocolate caramel frappuccino; Thank you, Maximilian Alexander Hamilton! Enjoy.}}

A program that works for Ben, with an iced latte, isn’t necessarily finished. Professional developers test with unusual input too. So I ran CafeReceipt again, with a very long name, and a very long drink. Look at the result. Nothing crashed, and every value is correct. But the long lines now stick out past the edges of the receipt, which is 30 characters wide. On a real receipt printer, they might be cut off. So testing has found a design problem that the café owner would care about.

How would you fix it? You might shorten long values, or move them onto their own lines. You’ll learn the tools for that, measuring a string and making decisions, in Chapters 6 and 7. For now, the important habit is this: always test with normal input, empty input, and extreme input. We tried all three in this chapter, and each one taught us something different.

## Challenge {: data-t="4501" }

### Challenge: a better receipt

1. **Add a question:** ask for the size (small, medium, large) and print it on the receipt.
2. **Add the time:** show the time too, using the format `"HH:mm"`.
3. **Use an argument:** if a word is given after `dotnet run --`, use it as the café’s name.
4. **Stretch:** print a short tagline under the café’s name, centred by hand.

Here’s a challenge, to stretch what you’ve learned. Start from your own copy of CafeReceipt. Add a third question, for the size of the drink: small, medium, or large. And show it on the receipt. Show the time as well as the date. The format for hours and minutes is `HH:mm`. Capital `HH` means hours on a 24-hour clock. Use a command-line argument. If the user runs `dotnet run --` and a name, use that name as the café’s name on the receipt.

Look back at ArgsDemo for how to do that safely. And a stretch goal: add a short tagline under the café’s name, like Fresh coffee daily, and centre it by hand, by counting characters.

[Write it here and check it](practice.md#receipt-size){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

A model answer is on the [practice page](practice.md).

</details>

## Independent practice {: data-t="4576" }

### Independent practice (on the [practice page](practice.md))

| Practice | What to build |
| --- | --- |
| **A: Story maker** | Ask for a name, an animal, a colour and a place. Print a four-sentence silly story using all the answers. |
| **B: Introduce a friend** | Take a friend’s name and hobby as command-line arguments, and print an introduction. Handle the case where no arguments are given. |

There are two independent exercises on the [practice page](practice.md). Independent means there are no step-by-step instructions. You decide how to build them. Practice A is a story maker. Your program asks for a name, an animal, a colour, and a place, and then prints a short, silly four-sentence story that uses all the answers. This is a classic beginner program, and a fun one to show friends. Practice B: introduce a friend. This time, the friend’s name and hobby come from command-line arguments, not questions.

And your program must not crash when no arguments are given. Both are described in full on the [practice page](practice.md), along with example solutions to check against once you’ve tried.

[Write A here and check it](practice.md#story-maker){ .btn }

## Common mistakes {: data-t="4635" }

### Common mistakes, and how to spot them

| Mistake | What you see | Fix |
| --- | --- | --- |
| Missing `;` | error CS1002: ; expected | Add a semicolon at the end |
| Wrong capital letter | CS0103 name does not exist, or CS0117 | `Console`, `WriteLine`, `ReadLine` |
| Single quotes for text | CS1012 too many characters | Use `"double quotes"` |
| Forgot the `$` | Braces printed: {name} | `$"Hello {name}"` |
| No spaces between pieces | Hello,Ana! or HelloAna | Put spaces inside the strings |
| Running in the wrong folder | Couldn’t find a project to run | `cd` into the project folder |
| Ignoring warnings | The program runs, but fails later | Read every warning |

Let’s collect the common mistakes from this chapter in one place, so you can recognise them quickly. A missing semicolon gives CS1002. A wrong capital letter usually gives name does not exist, or does not contain a definition for. Single quotes around text give too many characters in character literal. Forgetting the dollar sign doesn’t give an error at all. Your braces are simply printed. That’s why you should always run your program and read its output carefully. Missing spaces don’t give an error either.

The words just run together. Again, read your output. Running `dotnet run` in the wrong folder, which you saw in Chapter 4, gives couldn’t find a project to run. Use `pwd` to check where you are. And ignoring warnings. The program runs, so it’s tempting, but warnings point at real future problems. Notice that three of these mistakes produce no error message at all. The compiler can only check that your code is valid. It can’t check that it does what you meant. Only you can do that, by running it and reading the output carefully.

### Good habits to start today

1. **Small steps:** write two or three lines, then run. Don’t write fifty lines and hope.
2. **Save, then run:** unsaved changes are the number one “it didn’t change!” mystery.
3. **Read the output:** compare it, character by character, with what you expected.
4. **Type, don’t paste:** typing the examples yourself builds the muscle memory.
5. **Commit working code:** `git add .` and `git commit -m "…"` each time something works.

And here are five habits that will prevent most of those mistakes. Start them today, and they’ll serve you for your whole career. Work in small steps. Write two or three lines, then run the program. If you write 50 lines and then run it, and it breaks, the problem could be anywhere. If you write three, it’s in those three. Save, then run. Unsaved changes are the number one cause of the mystery: I changed it, but nothing changed. Read the output carefully. Compare it with what you expected, character by character: spaces, capitals, punctuation. Type the examples, don’t copy and paste them. It’s slower, but typing builds muscle memory, and you’ll make small mistakes that teach you how to read errors.

And commit working code with Git, which you learned in Chapter 4. Each time a program works, type `git add .`, and `git commit` with a message. Then, if you break it later, you can always get back to the working version with `git restore`. A commit is a save point you can’t lose.

### Reading practice: what does this print?

{{code 05/ReadMe/Program.cs 1-7}}

{{output 05/ReadMe}}

Let’s finish this section with a reading exercise. Professional developers spend more time reading code than writing it. This program uses almost everything from this chapter. Read it, and predict the exact output, before I reveal it. There are two small traps. Lines 1 and 2 create two string variables, with values. They don’t have a question mark, because they’re given text directly, so they can never be null. Notice that porto is written with a small p.

Lines 3 and 4. Write prints `Order: `, and stays on the line. Then WriteLine joins `drink` with `" x2"`. So: `Order: Tea x2`. Line 5 uses ToUpper inside the curly braces. You can call methods inside interpolation. So: From PORTO, in capitals, with love. Line 6 is the first trap. It’s commented out, so it doesn’t run. Done is never printed. And line 7 is the second trap. Two sets of braces, side by side: the length of Tea, which is three, and the length of porto, which is five. Interpolation puts them next to each other as text, so it prints 35. Not eight, because nothing adds them. Here’s the real output. `Order: Tea x2`. `From PORTO, with love`. `35`. How did you do?
