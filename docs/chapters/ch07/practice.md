---
chapter: 7
---

# Practice for chapter 7

Write your program in the box and select “Check my answer”. The page runs it with several test values and shows what works and what does not yet.
{ .lead }

Your work is saved in this browser. The book’s own answers are at the end of the page, and each one opens only when you select it.

Create this chapter's projects in `projects/practice/ch07`. For every decision, **write the expected answers first**, then test on and around every boundary.

## Guided exercises

### Exercise 1 — Even or odd, positive or negative (`EvenOdd`)
Ask for a whole number. Decide even/odd with `% 2`, then positive / negative / zero with `if / else if / else`. Test 7, -4 and 0.

{{exercise even-odd}}

### Exercise 2 — Weather advice (`WeatherAdvice`)
Validate a temperature with `double.TryParse` (message + `return` if it fails). Advice: below 0 freezing · below 15 cold · below 25 pleasant · otherwise hot. Test -3, 0, 14.9, 15, 30 and the word `warm`.

{{exercise weather-advice}}

### Exercise 3 — Day names (`DayName`)
Ask for a day number (1 = Monday … 7 = Sunday). Use a **switch expression** for the name (`_ => "not a day"`) and `bool isWeekend = day is 6 or 7;`. Test 3, 6 and 9. Extra: add a guard clause so 9 gets a clearer message.

{{exercise day-name}}

### Exercise 4 — Is Sunny Cafe open? (`OpeningHours`)
Ask for a day (1–7) and an hour (0–23), validating both. Weekdays 08:00–19:00, weekends 09:00–17:00 (choose with `?:`). Open if `hour >= opens && hour < closes`. Test Wed 8, Wed 19, Sat 8, Sun 16, day 9, hour 25.

{{exercise opening-hours}}

### Practice — Work out each condition
Here `a` is 4, `b` is 9 and `ok` is false.

{{ask ch7-conditions}}

### Practice — Bug hunt
Rules: up to 12 → 4.50 · 65 and over → 5.00 · everyone else → 9.00. Find the two bugs:
```csharp
int age = 65;
decimal price;
if (age > 12) { price = 9.00m; }
else if (age > 65) { price = 5.00m; }
else { price = 4.50m; }
Console.WriteLine($"Age {age}: EUR {price:F2}");
```

{{exercise bug-hunt}}

### Practice — Which tool would you use?

{{ask ch7-tools}}

### Challenge — Leap year (`LeapYear`)
Divisible by 4 → leap year, except years divisible by 100, unless also divisible by 400. Write one `bool` expression with `%`, `&&`, `||` and brackets. Compare with `DateTime.IsLeapYear(year)`. Test 2024, 2026, 1900, 2000.

{{exercise leap-year}}

## Independent practice

### Practice A — Shipping cost (`Shipping`)
Validate a weight in kg (> 0). Destination `PT`, `EU` or `WORLD` (case-insensitive) chooses the base price with a switch expression (3.50 / 8.00 / 15.00). Parcels over 2 kg pay EUR 1.20 per kg above 2. Unknown destinations get a message.

{{exercise shipping}}

### Practice B — Calculator (`Calculator`)
Two numbers and an operator (`+ - * /`). Use `switch` to calculate; refuse division by zero; handle unknown operators.

{{exercise calculator}}

## Real-world case study
Sunny Cafe's owner adds a rule: "Students get 15% off, but never together with the loyalty discount — the customer gets whichever discount is bigger." (1) Extend the decision table to include this rule (how many combinations are there now?). (2) Write down the test orders you'd use. (3) Implement it in a copy of `CafeTill`.

## Commit your work
`dotnet new gitignore` · `git init` · `git add .` · `git commit -m "Chapter 7: <project>"`

## Answers

Every program below was built and run with .NET SDK 10.0.114; the outputs shown are real. Full projects are in `code/07/`.

<details class="answer" markdown="1"><summary>Exercise 1</summary>

Guard with `int.TryParse`, then `if (n % 2 == 0) … else …`, then `if (n > 0) … else if (n < 0) … else …`.
Real runs: `7 is odd. It's positive.` · `-4 is even. It's negative.` · `0 is even. It's zero.`

{{code 07/EvenOdd/Program.cs 1-29}}

</details>

<details class="answer" markdown="1"><summary>Exercise 2</summary>

Real runs: -3 → Freezing · 0 → Cold · 14.9 → Cold · 15 → Pleasant · 30 → Hot · warm → `Please type a number.`

{{code 07/WeatherAdvice/Program.cs 1-24}}

</details>

<details class="answer" markdown="1"><summary>Exercise 3</summary>

Real runs: 3 → `Day 3 is Wednesday.` · 6 → `Day 6 is Saturday.` + `Weekend! Sunny Cafe opens at 09:00.` · 9 → `Day 9 is not a day.`

{{code 07/DayName/Program.cs 1-23}}

</details>

<details class="answer" markdown="1"><summary>Exercise 4</summary>

Real runs: Wed 8 → Open (08:00-19:00) · Wed 19 → Closed · Sat 8 → Closed (09:00-17:00) · Sun 16 → Open · day 9 → `Please enter a day from 1 to 7.` · hour 25 → `Please enter an hour from 0 to 23.`

{{code 07/OpeningHours/Program.cs 1-27}}

</details>

<details class="answer" markdown="1"><summary>Work out each condition</summary>

false · true · true · false · false (`&&` is evaluated before `||`).

{{code 07/TruthPractice/Program.cs 1-8}}

</details>

<details class="answer" markdown="1"><summary>Bug hunt</summary>

Bug 1: `age > 12` is checked first, so seniors never reach their rule. Bug 2: `> 65` should be `>= 65`. The broken program prints `Age 65: EUR 9.00`. Fixed order: `>= 65` → 5.00, `> 12` → 9.00, else 4.50. Real runs of the fixed version: 65 → 5.00 · 12 → 4.50 · 13 → 9.00 · 64 → 9.00.

{{code 07/BugHunt/Program.cs 1-18}}

{{code 07/BugHuntFixed/Program.cs 1-18}}

</details>

<details class="answer" markdown="1"><summary>Which tool?</summary>

`?:` · switch expression · `if` + `TryParse` guard · switch statement · switch expression (relational patterns) or else-if chain.

</details>

<details class="answer" markdown="1"><summary>Challenge</summary>

```csharp
bool isLeap = (year % 4 == 0 && year % 100 != 0) || year % 400 == 0;
```
Real runs (each also checked with `DateTime.IsLeapYear`): 2024 leap · 2026 not · 1900 not · 2000 leap.

{{code 07/LeapYear/Program.cs 1-8}}

</details>

<details class="answer" markdown="1"><summary>Practice A</summary>

Real runs: 1.5 kg, `pt` → `Shipping to PT: EUR 3.50` · 4 kg, `EU` → `Shipping to EU: EUR 10.40` (8.00 + 2 × 1.20) · `mars` → `Unknown destination: MARS`.

{{code 07/Shipping/Program.cs 1-27}}

</details>

<details class="answer" markdown="1"><summary>Practice B</summary>

Real runs: `7 / 2 = 3.5000` · `7 / 0` → `You can't divide by zero.` · `3 x 4 = unknown operator` (an improvement: check the operator with a guard clause before asking for the second number).

{{code 07/Calculator/Program.cs 1-24}}

</details>

<details class="answer" markdown="1"><summary>Case study — model answer</summary>

(1) Three yes/no conditions (card, student, over EUR 20) → 8 combinations. Rule: if card and student, use the bigger of 10% and 15% (always 15%); otherwise apply whichever applies; the EUR 1 big-order discount only when neither applies. (2) Test at least one order per row of the table, plus an order of exactly EUR 20.00. (3) Add `bool isStudent`, then:
```csharp
if (isStudent) { discount = Math.Round(subtotal * 0.15m, 2); reason = "student 15%"; }
else if (isMember) { … }
else if (subtotal > BigOrderLimit) { … }
```
(Because 15% is always bigger than 10%, "student first" gives "the bigger discount".)

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/07).
