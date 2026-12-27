---
chapter: 8
---

# Practice for chapter 8

Write your program in the box and select “Check my answer”. The page runs it with several tests and shows what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The book’s own answers are at the end of the page, and each one opens only when you select it.

Create this chapter's projects in `projects/practice/ch08`. Test every loop with **zero, one and many** items.

## Guided exercises

### Exercise 1 — A times table (`TimesTable`)
Ask which times table, then use a `for` loop from 1 to 10 to print lines like ` 7 x 7 =  49`, aligned with `{i,2}` and `{i * n,3}`. Test 7 and 12. Going further: print a full grid with a header row (see `TimesGrid`).

{{exercise times-table}}

### Exercise 2 — Guess the number (`GuessNumber`)
`int secret = Random.Shared.Next(1, 101);`. Loop `while (guess != secret)`: validate with TryParse (`continue` on bad input), say "Higher!"/"Lower!", count valid guesses. Finish with "Correct! You needed 5 guesses." (and "1 guess"). Add a test mode: `dotnet run -- test` uses 42.

{{exercise guess-number}}

### Exercise 3 — Sum and average (`SumAverage`)
Keep asking "Number N (Enter to finish): ". An empty line ends the loop. Valid numbers (double) are summed and counted; invalid ones get a message and aren't counted. Print count, sum and average — or "No numbers entered."

{{exercise sum-average}}

### Exercise 4 — A times-table quiz (`QuizLoop`)
Five questions from the loop counter (`a = q + 2`, `b = q * 2 + 1`). An inner `while` keeps asking until the answer is a number. Count correct answers; show the right answer for wrong ones. Print "You scored X out of 5."

{{exercise quiz-loop}}

### Practice — Trace and predict
Work out each answer before you choose.

{{ask ch8-trace}}

And here is a bug to repair:

{{exercise count-fix}}

### Challenge — FizzBuzz (`FizzBuzz`)
1 to 15 (then 100): multiples of 3 → Fizz, of 5 → Buzz, of both → FizzBuzz, otherwise the number. Which check must come first?

{{exercise fizz-buzz}}

## Independent practice

### Practice A — Three attempts (`PasswordRetry`)
A `for` loop allows 3 password attempts; `break` on success. After 3 failures print "Too many attempts. Account locked for 15 minutes."

{{exercise password-retry}}

### Practice B — Savings table (`Savings`)
EUR 1000 at 3% a year (decimal). Print 5 rows: year, interest (rounded to cents), balance, aligned. Then use a `while` loop to find how many years it takes to double.

{{exercise savings}}

## Real-world case study
Extend `DayTill`: (1) add tea at EUR 1.80; (2) count how many customers ordered **only** coffee; (3) at closing time also print the percentage of takings that came from cakes. Answer the four loop questions (what repeats, when does it stop, what changes, what must be remembered) **before** you code, and test with zero customers, one, and several.

## Commit your work
`dotnet new gitignore` · `git init` · `git add .` · `git commit -m "Chapter 8: <project>"`

## Answers

Every program below was built and run with .NET SDK 10.0.114; the outputs shown are real. Full projects are in `code/08/`.

<details class="answer" markdown="1"><summary>Exercise 1</summary>

```csharp
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"{i,2} x {n} = {i * n,3}");
}
```
Real run (7): ` 1 x 7 =   7` … `10 x 7 =  70`.

{{code 08/TimesTable/Program.cs 1-8}}

{{code 08/TimesGrid/Program.cs 1-17}}

</details>

<details class="answer" markdown="1"><summary>Exercise 2</summary>

Real run with `dotnet run -- test` (secret 42): 50 Lower · 25 Higher · abc "That's not a number." (not counted) · 40 Higher · 45 Lower · 42 → `Correct! You needed 5 guesses.` Best strategy: always guess the middle (binary search) — never more than 7 guesses for 1–100.

{{code 08/GuessNumber/Program.cs 1-28}}

</details>

<details class="answer" markdown="1"><summary>Exercise 3</summary>

Real run (4, 8, x, 10.5, Enter): `Count: 3, sum: 22.5, average: 7.50`.

{{code 08/SumAverage/Program.cs 1-31}}

</details>

<details class="answer" markdown="1"><summary>Exercise 4</summary>

Real run (15, twenty, 20, 35, 42, 66): questions 3×3, 4×5, 5×7, 6×9, 7×11 → `You scored 2 out of 5.`

{{code 08/QuizLoop/Program.cs 1-28}}

</details>

<details class="answer" markdown="1"><summary>Trace and predict</summary>

1. `x = 32, steps = 5` (`code/08/TraceDoubling`).
2. `10 7 4 1` · `1 10 100 1000` · `Hi Hi Hi` · `10` (`code/08/PredictFor`).
3. It prints `1 2 3 4`. Fix: `i <= 5` (or start at 0, use `i < 5` and print `i + 1`) (`code/08/FindBug`).
4. `1 12 123` (`code/08/NestedPredict`).

{{code 08/TraceDoubling/Program.cs 1-8}}

{{code 08/PredictFor/Program.cs 1-9}}

{{code 08/FindBug/Program.cs 1-6}}

</details>

<details class="answer" markdown="1"><summary>Challenge</summary>

Check `i % 15 == 0` (both) **first**; otherwise multiples of 15 would print only "Fizz". Real output 1–15: `1 2 Fizz 4 Buzz Fizz 7 8 Fizz Buzz 11 Fizz 13 14 FizzBuzz` (one per line).

{{code 08/FizzBuzz/Program.cs 1-20}}

</details>

<details class="answer" markdown="1"><summary>Practice A</summary>

Real runs: `abc`, `sunny2026`, `Sunny2026` → Welcome! (third attempt) · `a`, `b`, `c` → `Too many attempts. Account locked for 15 minutes.`

{{code 08/PasswordRetry/Program.cs 1-17}}

</details>

<details class="answer" markdown="1"><summary>Practice B</summary>

Real output:
```
Year   Interest     Balance
   1      30.00     1030.00
   2      30.90     1060.90
   3      31.83     1092.73
   4      32.78     1125.51
   5      33.77     1159.28
At 3% a year, EUR 1000 doubles in 24 years.
```

{{code 08/Savings/Program.cs 1-20}}

</details>

<details class="answer" markdown="1"><summary>Case study — model answer</summary>

Four questions: repeats = serving a customer; stops = "close"; changes = the order; remember = customers, coffee-only customers, takings, cake takings, biggest. Add `TeaPrice` and a teas inner loop; `if (coffees > 0 && cakes == 0 && teas == 0) { coffeeOnly++; }`; keep `decimal cakeTakings += cakes * CakePrice;` and print `cakeTakings * 100 / takings` only when `takings > 0`. Test: close immediately (0 customers), one customer, several.



</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/08).
