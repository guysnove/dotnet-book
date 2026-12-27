---
chapter: 6
---

# Practice for chapter 6

Write your program in the box and select “Check my answer”. The page runs it with several tests and shows what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The book’s own answers are at the end of the page, and each one opens only when you select it.

Create this chapter's projects in `projects/practice/ch06`. After every calculation, **check one answer by hand**.

> **Decimal comma?** If your computer uses a comma for decimals (Portugal, Brazil, Germany, France…), type `21,5` instead of `21.5` when your own program asks for a number. In the boxes on this page, always use a dot.

## Guided exercises

### Exercise 1 — Temperature converter (`TempConverter`)
Ask for a temperature in Celsius, convert it with `double.Parse(Console.ReadLine() ?? "0")`, calculate `celsius * 9 / 5 + 32`, and print it with one decimal place (`{fahrenheit:F1}`). Test with 0 (→ 32) and 100 (→ 212). Then try writing the formula as `9 / 5 * celsius + 32` and explain the wrong answer.

{{exercise temp-converter}}

### Exercise 2 — Seconds to h/min/s (`TimeSplitter`)
Ask for a number of seconds and print it as hours, minutes and seconds using `/` and `%`. 7384 → `2 h 3 min 4 s`.

{{exercise time-splitter}}

### Exercise 3 — Tip calculator (`TipCalculator`)
Ask for a bill and a tip percentage (both `decimal`). Print the tip and the total with two decimal places. 48.60 and 15 → tip 7.29, total 55.89.

{{exercise tip-calculator}}

### Exercise 4 — Change in coins (`ChangeMaker`)
Ask for an amount of change in **cents** (int). Print how many 2 euro, 1 euro, 50c, 20c and 10c coins to give, and what's left. 385 → one of each, 5c left.

{{exercise change-maker}}

### Practice — Predict the output
```csharp
int a = 10;
int b = 4;
Console.WriteLine(a / b);
Console.WriteLine(a % b);
Console.WriteLine(a / (double)b);
Console.WriteLine(a + b * 2);
Console.WriteLine("a" + a + b);
Console.WriteLine(a > b && b > 5);
```

{{ask ch6-predict}}

### Practice — Which type will `var` choose?
{{ask ch6-var}}

### Practice — Which type would you choose?
{{ask ch6-types}}

### Challenge — Split the bill (`BillSplitter`)
Ask for a total bill (decimal) and a number of people (int). Print each person's share rounded to 2 decimals, and the rounding difference `bill - share * people`. Try 100 and 3. Why isn't the difference zero, and what should a real app do with it?

{{exercise bill-splitter}}

## Independent practice

### Practice A — Unit converter (`UnitConverter`)
Ask for a distance in kilometres. Print it in miles (use `const double KmPerMile = 1.609344;`) with 2 decimals, and in metres with thousands separators (`:N0`). Try a marathon: 42.195 km.

{{exercise unit-converter}}

### Practice B — Shopping total (`ShoppingTotal`)
Ask for a price, a quantity and a discount percentage. Print the total before discount, the discount (rounded to 2 decimals), and the amount to pay, right-aligned in one column. Choose the type of every variable deliberately.

{{exercise shopping-total}}

## Real-world case study
Sunny Cafe now sells tea (EUR 1.80). Starting from `CafeBill`, add tea to the bill. Then answer: (1) Which lines had to change, and why so few? (2) Check the bill for 3 coffees, 2 cakes and 2 teas **by hand**. (3) The cafe wants VAT rounded "half up" by law. Which line changes, and how?

## Commit your work
`dotnet new gitignore` · `git init` · `git add .` · `git commit -m "Chapter 6: <project>"`

## Answers

Every program below was built and run with .NET SDK 10.0.114 on a computer that uses a dot for decimals; the outputs shown are real. Full projects are in `code/06/`.

<details class="answer" markdown="1"><summary>Exercise 1</summary>

```csharp
Console.Write("Temperature in Celsius: ");
double celsius = double.Parse(Console.ReadLine() ?? "0");
double fahrenheit = celsius * 9 / 5 + 32;
Console.WriteLine($"{celsius} C = {fahrenheit:F1} F");
```
Real run: `21.5 C = 70.7 F`. Written as `9 / 5 * celsius + 32`, the result for 21.5 is **53.5**: `9 / 5` is integer division (= 1). Fix: `9.0 / 5`.

{{code 06/TempConverter/Program.cs 1-7}}

</details>

<details class="answer" markdown="1"><summary>Exercise 2</summary>

```csharp
int hours = total / 3600;
int minutes = total % 3600 / 60;
int seconds = total % 60;
```
Real run: `7384 s = 2 h 3 min 4 s`.

{{code 06/TimeSplitter/Program.cs 1-9}}

</details>

<details class="answer" markdown="1"><summary>Exercise 3</summary>

```csharp
decimal tip = bill * tipPercent / 100;
decimal total = bill + tip;
```
Real run (48.60, 15): `Tip: 7.29`, `Total: 55.89`.

{{code 06/TipCalculator/Program.cs 1-12}}

</details>

<details class="answer" markdown="1"><summary>Exercise 4</summary>

Divide by the coin value, then keep the remainder (`cents %= 200;` …). Real run (385): `2 euro: 1, 1 euro: 1, 50c: 1, 20c: 1, 10c: 1, left: 5c`.

{{code 06/ChangeMaker/Program.cs 1-16}}

</details>

<details class="answer" markdown="1"><summary>Predict the output</summary>

`2` · `2` · `2.5` · `18` · `a104` · `False`

{{code 06/Predict/Program.cs 1-8}}

</details>

<details class="answer" markdown="1"><summary>Which type will var choose?</summary>

`Int32 = 2` · `Double = 2.5` · `Char = x` · `String = x` · `Decimal = 5.0` · `Boolean = True`

{{code 06/WhatType/Program.cs 1-13}}

</details>

<details class="answer" markdown="1"><summary>Which type would you choose?</summary>

int · decimal · double · bool · string · **string** (never used for arithmetic; may start with 0 or +).



</details>

<details class="answer" markdown="1"><summary>Challenge</summary>

```csharp
decimal share = Math.Round(bill / people, 2);
decimal difference = bill - share * people;
```
Real run (100, 3): `Each person pays 33.33`, `Rounding difference: 0.01`. 100 can't be split exactly into three amounts with whole cents. A real app usually adds the leftover cent(s) to one person's share (for example the person who paid).

{{code 06/BillSplitter/Program.cs 1-12}}

</details>

<details class="answer" markdown="1"><summary>Practice A</summary>

Real run (42.195): `42.195 km = 26.22 miles = 42,195 metres`

{{code 06/UnitConverter/Program.cs 1-10}}

</details>

<details class="answer" markdown="1"><summary>Practice B</summary>

Real run (19.99, 3, 10):
```
Before discount:    59.97
Discount:            6.00
To pay:             53.97
```
(price `decimal`, quantity `int`, discount percentage `decimal`; the discount is rounded with `Math.Round(..., 2)`.)

{{code 06/ShoppingTotal/Program.cs 1-17}}

</details>

<details class="answer" markdown="1"><summary>Case study</summary>

(1) Six lines: a `TeaPrice` constant, a question, a `teas` variable, the subtotal, the item count, and one bill line. Tax, total and formatting are built on the subtotal, so they don't change.
(2) Real run (3, 2, 2): 6.60 + 7.50 + 3.60 = 17.70; VAT 17.70 × 0.23 = 4.071 → 4.07; total 21.77; 7 items.
(3) The VAT line: `Math.Round(subtotal * VatRate, 2, MidpointRounding.AwayFromZero)`.

{{code 06/CafeBillTea/Program.cs 1-30}}

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/06).
