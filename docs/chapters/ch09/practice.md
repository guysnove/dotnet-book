---
chapter: 9
---

# Practice for chapter 9

Write your program in the box and select “Check my answer”. The page runs it with several tests and shows what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The book’s own answers are at the end of the page, and each one opens only when you select it.

Create this chapter's projects in `projects/practice/ch09`. Put methods **after** the top-level statements, give each one **one job**, and test with normal, empty and unusual inputs.

## Guided exercises

### Exercise 1 — Three small methods (`MaxOfTwo`)
Write `static int Max(int a, int b)`, `static bool IsEven(int n)` and `static double ToFahrenheit(double celsius)`. Print `Max(4, 9)`, `Max(-2, -7)`, `IsEven(10)`, `IsEven(7)` and `ToFahrenheit(21.5)`. Write at least one as an expression-bodied method (`=>`).

{{exercise three-methods}}

### Exercise 2 — A list of names (`NameList`)
Ask for names until an empty line; add them to a `List<string>`, refusing duplicates (`Contains`). Ask for one name to remove (`Remove` returns false if it wasn't there). Sort, then print a numbered list starting at 1. Test: Carla, Ana, Ben, Ana, then remove Ben. Extra: make duplicates case-insensitive.

{{exercise name-list}}

### Exercise 3 — A phone book (`PhoneBook`)
A `Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)` with three entries. Look names up until an empty line with `TryGetValue`; if a name is missing, ask for the number and save it. Test: `ana`, `dave` (new), `Dave`.

{{exercise phone-book}}

### Exercise 4 — A menu lookup method (`PriceLookup`)
`static string Describe(Dictionary<string, decimal> menu, string item, int quantity)` returns `"2 x coffee = EUR 4.40"`, or a message if the item isn't on the menu (guard clause + `TryGetValue`). Test: Coffee × 2, tea × 3, muffin × 1.

{{exercise price-lookup}}

### Practice — Trace and predict
1. `PredictCalls`: `Double(Add(2, 3))` and `Add(Double(1), Double(2))`.
2. `TraceList`: start `{ "Ana", "Ben" }`; `Add("Carla")`, `Insert(1, "Dave")`, `Remove("Ana")`, `Add("Ben")` — contents, `q[1]`, `IndexOf("Ben")`?
3. `PredictLinq` with `{ 5, 12, 3, 8, 12 }`: `Where(x => x > 4).Count()`, `OrderBy`, `Distinct`, `Select(x => x * 10).Max()`, `Any(x => x == 7)`.
4. `LeapTrace`: which `return` runs for 1900, 2000, 2024, 2026?
5. Find the bug in `DayNameBug` (`names[number]`).
6. Write the method header for: printing a welcome; a rectangle's area; "is this number positive?"; turning a price into "EUR 2.20".

Check your answers to 2 and 3:

{{ask ch9-trace}}

Repair the bug of 5 here:

{{exercise day-name-bug}}

And choose the best header for 6:

{{ask ch9-headers}}

### Challenge — A shopping list app (`ShoppingList`)
Menu loop: 1) Add 2) Remove 3) Show 0) Quit. Methods: `ReadInt(prompt, min, max)`, `ReadText(prompt)`, `Show(list)`. Adding refuses empty text; removing shows the numbered list and asks for 1…Count. Handle the empty list.

## Independent practice

### Practice A — Grade statistics (`GradeStats`)
Write `Average(List<int>)`, `Highest(List<int>)` and `CountAtLeast(List<int>, int limit)`. Test with `{ 95, 72, 88, 45, 67, 91, 53, 79 }` and compare with LINQ's `Average()` and `Max()`. What should `Average` do with an empty list?

{{exercise grade-stats}}

### Practice B — Word counter (`WordCount`)
Split `"the cat sat on the mat and the cat slept"` into words and count each one with a `Dictionary<string, int>`. Print the words, most frequent first, each with a bar of `*`.

{{exercise word-count}}

## Real-world case study
Sunny Cafe wants `CafeOrders` to (1) sell juice at EUR 2.90, (2) print, at closing time, how many of **each item** were sold that day, and (3) never lose an order when "close" is typed mid-order (see `CafeOrdersFixed`). Which collection would you use for (2)? Write the test plan first, then implement.

## Commit your work
`dotnet new gitignore` · `git init` · `git add .` · `git commit -m "Chapter 9: <project>"`

## Answers

Every program below was built and run with .NET SDK 10.0.114; the outputs shown are real. Full projects are in `code/09/`.

<details class="answer" markdown="1"><summary>Exercise 1</summary>

```csharp
static int Max(int a, int b) { return a > b ? a : b; }
static bool IsEven(int n) => n % 2 == 0;
static double ToFahrenheit(double celsius) => celsius * 9 / 5 + 32;
```
Real output: `Max(4, 9) = 9` · `Max(-2, -7) = -2` · `IsEven(10) = True, IsEven(7) = False` · `Celsius 21.5 = 70.7 F`.

{{code 09/MaxOfTwo/Program.cs 1-14}}

</details>

<details class="answer" markdown="1"><summary>Exercise 2</summary>

Real run (Carla, Ana, Ben, Ana, Enter, remove Ben): `Ana is already on the list.` … `2 name(s): 1. Ana 2. Carla`. For case-insensitive duplicates: `names.Contains(name, StringComparer.OrdinalIgnoreCase)`.

{{code 09/NameList/Program.cs 1-29}}

</details>

<details class="answer" markdown="1"><summary>Exercise 3</summary>

Real run: `ana` → `+351 912 000 001` · `dave` → asked for a number, saved (4 entries) · `Dave` → found. (The numbers are made up.)

{{code 09/PhoneBook/Program.cs 1-29}}

</details>

<details class="answer" markdown="1"><summary>Exercise 4</summary>

Real output: `2 x coffee = EUR 4.40` · `3 x tea = EUR 5.40` · `'muffin' is not on the menu`.

{{code 09/PriceLookup/Program.cs 1-18}}

</details>

<details class="answer" markdown="1"><summary>Trace and predict</summary>

1. `Start`, `10`, `[Middle]`, `6`, `End`.
2. `4: Dave, Ben, Carla, Ben` and `q[1] = Ben, IndexOf("Ben") = 1`.
3. `4` · `3,5,8,12,12` · `5,12,3,8` · `120` · `False`.
4. 1900 → `return false` (÷100) · 2000 → `return true` (÷400) · 2024 → last line, true · 2026 → last line, false.
5. `names[number]` should be `names[number - 1]`: day 1 returns Tuesday, day 7 throws IndexOutOfRangeException.
6. `static void PrintWelcome(string name)` · `static double Area(double width, double height)` · `static bool IsPositive(int n)` · `static string FormatPrice(decimal price)`.



</details>

<details class="answer" markdown="1"><summary>Challenge</summary>

Real run (abridged): Show → `(the list is empty)`; add Milk, (empty → "Please type something."), Bread, Eggs; Remove → numbered list, remove 2 → `Removed Bread`; menu choice 9 → `Please enter a whole number from 0 to 3.`; Show → `1. Milk 2. Eggs`; Quit → `Goodbye! 2 item(s) on your list.`

{{code 09/ShoppingList/Program.cs 1-66}}

</details>

<details class="answer" markdown="1"><summary>Practice A</summary>

Real output: `Average: 73.8` · `Highest: 95   Lowest: 45` · `Passed (50+): 7 of 8`. `Average` returns 0 for an empty list (a design decision — document it); LINQ's `Average()` throws on an empty sequence.

{{code 09/GradeStats/Program.cs 1-27}}

</details>

<details class="answer" markdown="1"><summary>Practice B</summary>

Real output: `the *** 3` · `cat ** 2` · then sat, on, mat, and, slept with 1 each.

{{code 09/WordCount/Program.cs 1-20}}

</details>

<details class="answer" markdown="1"><summary>Case study — model answer</summary>

(1) Add `["juice"] = 2.90m` to the menu; nothing else changes. (2) A `Dictionary<string, int>` of quantities per item, updated in the inner loop with the counting pattern, printed at closing. (3) See `code/09/CafeOrdersFixed`: a `bool closing` flag set when "close" is typed mid-order, checked after the order is saved. Real test (coffee 1, done, tea 2, close): both orders printed, then `2 orders, takings 5.80, average 2.90, biggest 3.60`.

{{code 09/CafeOrdersFixed/Program.cs 1-85}}

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/09).
