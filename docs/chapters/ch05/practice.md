---
chapter: 5
---

# Practice for chapter 5

Write your program in the box and select “Check my answer”. The page runs it with several tests and shows what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The course’s own answers are at the end of the page, and each one opens only when you select it.

Create every project for this chapter inside a folder such as `projects/practice/ch05`.
Remember the loop: **create → edit → save → run**.

## Guided exercises

### Exercise 1 — Your own business card
1. `dotnet new console -o MyCard`, then `cd MyCard` and `code .`
2. Replace `Program.cs` with a comment saying what the program does.
3. Print a card with your name, a job title you'd like, and your city. Add a border if you like.
4. Use `Console.Write` at least once, and `\n` or `\t` at least once.
5. Run it with `dotnet run` and check that the edges line up.

{{exercise my-card}}

### Practice — Predict the output
Before running it, write down exactly what this prints:
```csharp
Console.Write("A");
Console.WriteLine("B");
Console.Write("C\nD");
Console.WriteLine();
Console.WriteLine("E\tF");
Console.WriteLine(@"G\nH");
```

{{ask ch5-predict}}

### Exercise 2 — Fix this program
Create a new console app, paste in these four lines **exactly**, and fix every mistake using the error messages (there are five). Rebuild after each fix.
```csharp
console.WriteLine("Welcome to my program")
Console.Writeline("Today we learn C#");
Console.WriteLine('Have fun!');
Console.WriteLine("Goodbye);
```

{{exercise fix-program}}

### Exercise 3 — Three questions
Create a console app called `Questions` that:

1. asks for the user's name, favourite food, and a place they'd like to visit (use `Console.Write` for each question);
2. stores each answer in its own `string?` variable with a clear name;
3. prints at least two sentences using string interpolation (`$"...{food}..."`);
4. is tested twice with different answers, and once pressing Enter without typing anything.

{{exercise three-questions}}

### Reading practice — What does this print?
```csharp
string city = "porto";
string drink = "Tea";
Console.Write("Order: ");
Console.WriteLine(drink + " x2");
Console.WriteLine($"From {city.ToUpper()}, with love");
// Console.WriteLine("Done!");
Console.WriteLine($"{drink.Length}{city.Length}");
```

{{ask ch5-reading}}

### Challenge — A better receipt
Start from your copy of `CafeReceipt`:

1. Ask for the size (small, medium, large) and print it on the receipt.
2. Show the time as well as the date (format `"HH:mm"`).
3. If a word is given after `dotnet run --`, use it as the cafe's name (look at `ArgsDemo` for how to do this safely).
4. Stretch: print a short tagline under the cafe's name, centred by hand.

{{exercise receipt-size}}

## Independent practice

### Practice A — Story maker
Ask for a name, an animal, a colour and a place. Print a silly four-sentence story that uses every answer at least once. Use interpolation, and at least one escape sequence (for example, quotes around something a character says).

{{exercise story-maker}}

### Practice B — Introduce a friend
Take a friend's name and hobby as **command-line arguments** (`dotnet run -- Sam "playing guitar"`) and print a short introduction. If fewer than two arguments are given, print a helpful message explaining how to run the program, instead of crashing.

## Real-world case study
Sunny Cafe's owner reads your receipt program and asks for three changes: (1) the receipt should say "Takeaway" or "Eat in", (2) it should show the name of the staff member who served the customer, and (3) the welcome message should be easy to change without editing the code. For each request, write down: what new input is needed, where it comes from (a question or a command-line argument), and which line(s) of the receipt change. Then implement requests 1 and 2.

## Commit your work
In each project folder that works: `dotnet new gitignore`, `git init`, `git add .`, `git commit -m "Chapter 5: <project name>"`.

## Answers

Every solution below was built and run with .NET SDK 10.0.114; the outputs shown are real. Full projects are in `code/`.

<details class="answer" markdown="1"><summary>Exercise 1</summary>

```csharp
// MyCard: my business card (Exercise 1, one possible answer).
Console.WriteLine("******************************");
Console.WriteLine("*  Ana Learner               *");
Console.WriteLine("*  Future Web Developer      *");
Console.WriteLine("*  Lisbon, Portugal          *");
Console.WriteLine("******************************");
Console.Write("Skills: ");
Console.WriteLine("C#, HTML, CSS");
Console.WriteLine("Email:\tana@example.com\nWeb:\twww.example.com");
```
Any card that runs and prints what you intended is correct.

{{code 05/MyCard/Program.cs 1-9}}

</details>

<details class="answer" markdown="1"><summary>Predict the output</summary>

```
AB
C
D
E	F
G\nH
```
(The last line is a verbatim string, so `\n` is printed literally.)

{{code 05/Predict/Program.cs 1-6}}

</details>

<details class="answer" markdown="1"><summary>Exercise 2 — fixed program</summary>

```csharp
Console.WriteLine("Welcome to my program");
Console.WriteLine("Today we learn C#");
Console.WriteLine("Have fun!");
Console.WriteLine("Goodbye");
```
The five mistakes: missing `;` (line 1), lowercase `console` (line 1), `Writeline` (line 2), single quotes (line 3), missing closing `"` (line 4). The compiler reports the punctuation errors first; `console` and `Writeline` only appear in the second build.



</details>

<details class="answer" markdown="1"><summary>Exercise 3</summary>

```csharp
Console.Write("What's your name? ");
string? name = Console.ReadLine();
Console.Write("What's your favourite food? ");
string? food = Console.ReadLine();
Console.Write("Where would you like to visit? ");
string? place = Console.ReadLine();
Console.WriteLine();
Console.WriteLine($"{name}, I hope you eat {food} in {place} one day.");
Console.WriteLine($"Travel tip: say \"hello\" to the locals in {place}!");
```

{{code 05/Questions/Program.cs 1-13}}

</details>

<details class="answer" markdown="1"><summary>Reading practice</summary>

```
Order: Tea x2
From PORTO, with love
35
```
Line 6 is commented out; line 7 puts 3 and 5 side by side as text.

{{code 05/ReadMe/Program.cs 1-7}}

</details>

<details class="answer" markdown="1"><summary>Challenge</summary>

Uses `args` for the cafe's name (with a default), a third question for the size, and `DateTime.Now.ToString("HH:mm")` for the time. Real run with `dotnet run -- "MOON CAFE"`:
```
==============================
        MOON CAFE
      Fresh coffee daily
==============================
Date:      2026-11-04  13:21
Customer:  Ana
Drink:     Flat white (medium)
------------------------------
Thank you, Ana! Enjoy.
==============================
```
Note: a much longer cafe name won't stay centred — centring automatically needs string lengths and arithmetic (Chapter 6).

{{code 05/BetterReceipt/Program.cs 1-37}}

</details>

<details class="answer" markdown="1"><summary>Practice A</summary>

Real run (Leo, penguin, purple, Paris):
```
One morning, Leo found a purple penguin in Paris.
The penguin said, "Please take me home, Leo!"
So Leo and the penguin walked all the way across Paris.
Now everyone in Paris wants a purple penguin too.
```

{{code 05/StoryMaker/Program.cs 1-15}}

</details>

<details class="answer" markdown="1"><summary>Practice B</summary>

Uses `if (args.Length < 2)` to print usage help instead of crashing. Real runs:
```
$ dotnet run
Please give a name and a hobby, for example:
  dotnet run -- Sam "playing guitar"
$ dotnet run -- Sam "playing guitar"
Everyone, meet Sam!
Sam loves playing guitar.
Ask Sam about playing guitar - you'll be there for hours.
```

{{code 05/IntroduceFriend/Program.cs 1-15}}

</details>

<details class="answer" markdown="1"><summary>Case study — model answer</summary>

1. *Takeaway / Eat in*: new input from a question (`Console.Write` + `ReadLine` into `string? orderType`); add a line `Order:     {orderType}` to the receipt.
2. *Staff member*: changes per shift, not per customer, so a command-line argument suits it (`dotnet run -- Maria`); add `Served by: {staff}` to the receipt, with a default such as "our team" when no argument is given.
3. *Changeable welcome*: also a command-line argument (or, later in the course, a configuration file — Chapter 21). Only the welcome line changes.



</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/05).
