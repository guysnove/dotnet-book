---
chapter: 10
---

# Practice for chapter 10

Write your program in the box and select “Check my answer”. The page runs it with several tests and shows what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The book’s own answers are at the end of the page, and each one opens only when you select it.

Every exercise also has a runnable solution in `code/10/` (named below). Try each one yourself first. An unfinished attempt teaches you more than a solution you only read.

## Guided exercise 1 — a Book class (solution: `Book`)
1. Create a class `Book` with three read-only properties: `Title`, `Author` and `Year` (each `{ get; }`).
2. Add a constructor `Book(string title, string author, int year)` that sets all three.
3. Add a method `int AgeIn(int year)` that returns how old the book is in that year.
4. Override `ToString()` so that a book prints like `"Clean Code" by Robert C. Martin (2008)`.
5. Create two books, print them, and print one book's age in 2026.

{{exercise book-class}}

## Guided exercise 2 — a BankAccount that can't be broken (solution: `BankAccount`)
1. `Owner { get; }` is set in the constructor. `Balance` and `TransactionCount` use `{ get; private set; }`.
2. `Deposit(decimal amount)` refuses amounts of zero or less with an `ArgumentException`.
3. `Withdraw(decimal amount)` refuses zero or less, and throws an `InvalidOperationException` when the amount is more than the balance.
4. Each successful deposit or withdrawal adds 1 to `TransactionCount`.
5. Test it: deposit 100, withdraw 30, then try to withdraw 500 and to deposit −5, each inside `try`/`catch`.
6. Extra: try `account.Balance = 1000000m;` and read the build error (CS0272).

{{exercise bank-account}}

## Guided exercise 3 — extend TaskFlow's TaskItem (start from: `TaskFlowModel`, solution: `TaskItemExtended`)
1. Add `Reopen()`, which sets `IsDone` back to false.
2. Add `int? DaysUntilDue(DateTime today)`, which returns `null` when there is no due date. Hint: subtracting two dates gives a `TimeSpan`, and its `.Days` property is the number of days.
3. Add a `Notes` property that can be empty but never longer than 200 characters. Use a full property with a private field, as in the `Properties` program.
4. Test every rule in `Program.cs`.

{{exercise task-item}}

## Challenge — a small library (solution: `Library`)
- `Book` has `Title`, `BorrowedBy` (`string?`, `null` while the book is on the shelf) and a calculated `IsAvailable`.
- `Library` owns a private `List<Book>` and has `Add`, `Borrow(title, person)`, `Return(title)` and `PrintAll()`.
- `Borrow` returns a polite message for unknown titles and for books someone else already has. `Return` says who returned the book, and refuses a book that wasn't borrowed.
- `PrintAll` lists every book, sorted by title, with who has it. Finding a title ignores upper and lower case.

{{exercise library}}

## Independent practice A — shapes (solution: `Shapes`)
Write an `IShape` interface with `string Name { get; }` and `double Area()`. Implement `Rectangle` (whose `Name` is "Square" when the sides are equal) and `Circle`. Put several shapes in one `List<IShape>`, then print each area and the total. The solution's real output ends with `Total area: 22.14`.

{{exercise shapes}}

## Independent practice B — student scores (solution: `Student`)
A `Student` owns a private list of scores. `AddScore(int score)` refuses anything outside 0–100 (`ArgumentOutOfRangeException`). `Average` and `Best` are calculated properties, and they must work for a student with no scores (the solution returns 0 for both). Think about whether 0 is the right answer, or whether `double?` would be better.

{{exercise student}}

## Debugging hunts (use real breakpoints in VS Code: F9 to set one, F5 to start)
1. **DebugMe**: the average of 7, 8 and 8 should be 7.67, but the program prints 7.00. Find the line, explain why, and fix it. (Fixed version: `DebugMeFixed`.)
2. **LibraryBug**: after Ana returns "Refactoring", Ben still can't borrow it. Use a conditional breakpoint (`person == "Ben"`) on the availability check, and inspect `BorrowedBy`. (The working version is `Library`.)
3. **BuggyTotal** and **CafeClassesBug** from the lesson: reproduce each session yourself in VS Code. (Fixed: `BuggyTotalFixed`, and `CafeClasses`.)
4. **ConditionalBreak**: find the one bad order out of 100 without stepping through the loop.

{{exercise debug-me}}

## Answers

Each solution is a project in `code/10/`. Run it with `dotnet run` from inside its folder. All the outputs below were produced by actually running the code (.NET SDK 10.0.114).

<details class="answer" markdown="1"><summary>Exercise 1 — Book</summary>

```
"The Pragmatic Programmer" by Hunt and Thomas (1999)
"Clean Code" by Robert C. Martin (2008)
The Pragmatic Programmer is 27 years old.
```
Key idea: `AgeIn(int year) => year - Year;`. The capital `Year` is the property, and the lowercase `year` is the parameter.

{{code 10/Book/Program.cs 1-25}}

</details>

<details class="answer" markdown="1"><summary>Exercise 2 — BankAccount</summary>

```
Ana: balance 70.00, 2 transactions
Refused: Not enough money: balance is 70.00.
Refused: A deposit must be more than zero.
Balance is still 70.00
```
Key idea: check first, and change the balance only after every check has passed. Then a refused action changes nothing.

{{code 10/BankAccount/Program.cs 1-37}}

</details>

<details class="answer" markdown="1"><summary>Exercise 3 — TaskItemExtended</summary>

```
Days until due: -2, 2, none
[x] #2 Book meeting room (Medium, due 06 Nov)
[ ] #2 Book meeting room (Medium, due 06 Nov)
Notes: Ask about vegetarian options.
Refused: Notes can't be longer than 200 characters. (Parameter 'value')
Notes are still: Ask about vegetarian options.
```
```csharp
public void Reopen() => IsDone = false;

public int? DaysUntilDue(DateTime today)
{
    if (DueDate is null) return null;
    return (DueDate.Value.Date - today.Date).Days;
}
```

{{code 10/TaskItemExtended/Program.cs 1-28}}

</details>

<details class="answer" markdown="1"><summary>Challenge — Library</summary>

```
Ana borrowed "Refactoring".
"Refactoring" is already borrowed by Ana.
Sorry, we don't have "Design Patterns".
Ana returned "Refactoring".
Ben borrowed "Refactoring".

  Clean Code                 available
  Refactoring                borrowed by Ben
  The Pragmatic Programmer   available
```
Design notes: `Borrow` and `Return` return messages instead of throwing, because these are normal situations at a library desk. `Find` is a private helper that compares titles with `StringComparison.OrdinalIgnoreCase`.

{{code 10/Library/Program.cs 1-61}}

</details>

<details class="answer" markdown="1"><summary>Practice A — Shapes</summary>

```
Rectangle  area   10.00
Circle     area    3.14
Square     area    9.00
Total area: 22.14
```

{{code 10/Shapes/Program.cs 1-31}}

</details>

<details class="answer" markdown="1"><summary>Practice B — Student</summary>

```
Carla: 3 scores, average 85.0, best 95
Refused: A score must be from 0 to 100. (Parameter 'score')
Dan: average 0.0, best 0
```
Without the `scores.Count == 0` checks, LINQ's `Average()` and `Max()` throw an `InvalidOperationException` for an empty list.

{{code 10/Student/Program.cs 1-31}}

</details>

<details class="answer" markdown="1"><summary>Debugging hunts</summary>

- **DebugMe**: `sum / values.Length` divides an `int` by an `int`, so `23 / 3` is `7`, and the fraction is gone before the result is stored in a `double`. Fix: `(double)sum / values.Length`. `DebugMeFixed` prints `Average: 7.67`.
- **LibraryBug**: `GiveBack()` sets `BorrowedBy = ""` (an empty string) instead of `null`, so `IsAvailable` (`BorrowedBy is null`) stays false. Fix: `BorrowedBy = null;`.
- **BuggyTotal**: the loop starts at `int i = 1`, so the first amount (6.60) is skipped. `BuggyTotalFixed` starts at 0 and prints `Total: 14.10`.
- **CafeClassesBug**: `AddMore` in `OrderLine.cs` says `Quantity = quantity` instead of `Quantity += quantity`. `CafeClasses` has the correct line.
- **ConditionalBreak**: `break Program.cs:12 if orders[i] < 0` (in VS Code, right-click the red dot and choose Edit Breakpoint, then type the condition) stops at `i = 72`, where the order is −50.00.

{{code 10/DebugMeFixed/Program.cs 1-15}}

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/10).
