---
chapter: 9
lesson: 5
---

# LINQ and tuples

## LINQ {: data-t="4177" }

### LINQ: asking questions about a collection

{{code 09/LinqBasics/Program.cs 1-17}}

In Chapter 8, you saw a preview of LINQ: Sum, Count, and Max. LINQ lets you ask questions about a collection in one line, instead of writing a loop and accumulators each time. Here’s a program called LinqBasics, with five orders. Count, Sum, Average, Max, and Min. Each one is a loop with an accumulator, already written for you. Line 7 introduces something new: Where, with o arrow o greater than ten inside. The part in brackets is a lambda: a tiny, nameless method. Read it as: given an order o, is o greater than ten? Where keeps only the items for which the answer is true.

And ToList turns the result into a new list. OrderByDescending sorts, biggest first. The lambda says what to sort by: the order itself. Any asks: is there at least one order over 20? And First gives the first order over 15. And Select transforms every item into something else. Here, each number becomes a label, like EUR 12.50. Where filters, Select transforms, OrderBy sorts. Those three, plus the totals, cover most of what you’ll need.

### LinqBasics, running

{{output 09/LinqBasics}}

The real output. Five orders, 66.25 in total, an average of 13.25. Biggest 24.45, smallest 3.75. The orders over ten, in their original order. All orders, biggest first. Yes, there’s one over 20. The first over 15 is 24.45, because it comes before 17.40 in the list. And the labels. LINQ is one of C#’s best features, and it’s everywhere in ASP.NET Core applications. In Chapter 23, you’ll write almost exactly these lines to query a database: where the task is overdue, order by due date. Entity Framework will turn them into SQL for you. So the time you spend getting comfortable with LINQ now will pay off many times.

### Chaining LINQ: filter, sort, transform

{{code 09/LinqChains/Program.cs 1-17}}

LINQ methods can be chained, each working on the result of the one before. This is where LINQ really shines. Here’s the menu as a list of tuples. Read the chain from top to bottom, like a recipe. Start with the menu. Keep only items under three euros. Order them by price. Turn each one into a label. And make a list. Each step on its own line makes it easy to read. Count with a condition counts only the matching items. And OrderByDescending, then First, finds the most expensive item.

{{output 09/LinqChains}}

The real output: four items under three euros, cheapest first. Two items start with c. And the most expensive is cake. Without LINQ, this would take three loops and several variables. With LINQ, the code says what you want, not how to do it, step by step. In Chapter 23, you’ll write chains just like this to query a real database.

### Reading a lambda

| The lambda: a tiny method with no name | Read it as “given an x, work out …” |
| --- | --- |
| `o => o > 10` | given an order o: is o more than 10? |
| `m => m.Price` | given a menu item m: its price |
| `t => !t.Done && t.Due < today` | given a task t: not done, and due before today? |

Lambdas are the part of LINQ that looks strangest at first, so let’s practise reading them. A lambda has a parameter name on the left of the arrow, and an expression on the right. The name is usually a single letter, chosen to remind you what each item is: o for order, m for menu item, t for task. Read each one as: given an x, work out this. Given an order o: is o more than ten? Given a menu item m: its price. Given a task t: is it not done, and due before today? Where needs a lambda that answers true or false. OrderBy needs one that gives a value to sort by.

Select needs one that gives the new value. Once you can read lambdas aloud like this, LINQ becomes very natural.

### Sorting by two things: OrderBy, then ThenBy

{{code 09/SortThenBy/Program.cs 1-14}}

TaskFlow will sort tasks by priority, and then, within each priority, by due date. LINQ does that with OrderBy, followed by ThenBy. Five tasks, each with a title, a priority from one to three, and a due date. OrderBy priority, then ThenBy due. The foreach loops directly over the sorted result, so no ToList is needed here.

{{output 09/SortThenBy}}

The real output: the two priority one tasks first, the earlier due date first. Then the priority two tasks, again by date. Then priority three. Without ThenBy, tasks with the same priority would stay in their original order. A second OrderBy would be a mistake, because it would sort everything again by date alone, throwing away the priority order.

### A LINQ cheat sheet

| Method | Gives you | Example |
| --- | --- | --- |
| Where | Only the matching items | `orders.Where(o => o > 10)` |
| Select | Each item transformed | `orders.Select(o => o * 2)` |
| OrderBy / ThenBy | Items sorted (…Descending for reverse) | `tasks.OrderBy(t => t.Due)` |
| First / FirstOrDefault | The first match (or a default) | `names.FirstOrDefault(n => n.StartsWith("A"))` |
| Any / All | true or false | `orders.Any(o => o > 20)` |
| Count / Sum / Average / Min / Max | A single number | `orders.Sum()` |
| Distinct | Duplicates removed | `parts.Distinct()` |
| ToList | A new List from the result | `….ToList()` |

{{code 09/PredictLinq/Program.cs 1-6}}

Here’s a LINQ cheat sheet, also in your practice materials. These eight lines cover most of the LINQ you’ll ever write. Where filters. Select transforms. OrderBy and ThenBy sort. First finds the first match, and FirstOrDefault does the same, but gives a default value instead of crashing when there’s no match. You’ll see that difference for real in a moment. Any asks whether at least one item matches. All asks whether every item does. Count, Sum, Average, Min, and Max reduce a whole collection to one number. Distinct removes duplicates.

And ToList turns a LINQ result into a real list, which you need if you want to keep it, change it, or loop over it more than once.

### Practice: predict the LINQ results

{{code 09/PredictLinq/Program.cs 1-6}}

Use the cheat sheet to predict these five lines. The list is five, 12, three, eight, 12.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 09/PredictLinq/Program.cs 1-6}}

{{output 09/PredictLinq}}

Where greater than four, then Count: five, 12, eight, 12. Four. OrderBy: three, five, eight, 12, 12. The duplicate stays. Distinct: five, 12, three, eight. Duplicates removed, and the original order is kept. Select times ten, then Max: 120. And Any equal to seven: False. The real output confirms all five.

</details>

### First or FirstOrDefault?

{{code 09/FirstOrDefaultDemo/Program.cs 1-12}}

What happens when nothing matches? This program asks three lists for things that aren’t there. FirstOrDefault for an order over a hundred. There isn’t one, so it returns the default for a decimal: zero. FirstOrDefault for a name starting with Z. The default for a string is null, so the result is a `string?`, and we check it with is null. All asks whether every order is under 30. And First, without OrDefault, for an order over a hundred.

{{output 09/FirstOrDefaultDemo}}

The real output: zero, True, True, and then a crash: InvalidOperationException, sequence contains no matching element. The rule: use First only when you’re sure there’s a match. Otherwise use FirstOrDefault, and check the result. It’s the same idea as Parse and TryParse, and square brackets and TryGetValue. When something might be missing, use the method that can’t crash.

## Tuples {: data-t="4690" }

### Tuples: keeping related values together

{{code 09/Tuples/Program.cs 1-15}}

In Chapter 8, I promised a better way to keep related values together than two separate arrays. Here’s a first one: tuples. A tuple is a small group of values, written in round brackets. Line 2 creates a list where each item is a tuple of two values: a string called Item, and an int called Quantity. Each entry, like coffee and two, keeps an item and its quantity together. They can never get out of step. The foreach takes each tuple apart into two variables, item and quantity. That’s called deconstruction.

{{code 09/Tuples/Program.cs 5-20}}

Tuples also let a method return more than one value. Summarise returns a count and a total together, and line 14 takes them apart into two variables.

{{output 09/Tuples}}

The real output: two coffees, one cake, three teas, and three orders totalling 45.10. Tuples are perfect for small, quick groupings like these. For anything bigger or more important, like a task with a title, a due date, and a priority, you’ll create your own type with a class, in Chapter 10.

### One method for any table of items

{{code 09/PrintTable/Program.cs 1-16}}

Methods can take collections as parameters, which makes them reusable for any amount of data. Here, one PrintTable method prints both the drinks and the food menus. Two lists of tuples, with different lengths.

{{code 09/PrintTable/Program.cs 3-18}}

PrintTable takes a heading and a list. It prints the heading, every row, and a summary, with LINQ’s Average. Average with a lambda says what to average: each row’s price.

{{output 09/PrintTable}}

The real output: two neat tables, one with two items, and one with three, from a single method. If the café adds a desserts menu, it’s one more list and one more call.

### Any number of arguments: params

{{code 09/ParamsDemo/Program.cs 1-12}}

One more parameter trick, which explains how methods like `string.Join` can take any number of values. It’s the word params. Total takes params int array. Inside, numbers is an ordinary array, added up with a foreach. But params means the caller has a choice. Pass an array, like line 3. Or just list the values, separated by commas, like line 4, and C# builds the array for you. Or pass nothing at all, and you get an empty array.

{{output 09/ParamsDemo}}

The real output: 23 six, and zero. The empty case gives zero, not a crash, because a foreach over an empty array simply doesn’t run. `Console.WriteLine` uses the same feature behind the scenes in some of its overloads.

### TaskFlow preview: a task list with LINQ

{{code 09/TaskPreview/Program.cs 4-19}}

Let’s bring everything together in a TaskFlow preview. Four tasks, each a tuple with a title, a due date, and whether it’s done. One LINQ line finds the overdue tasks: not done, and due before today, sorted by due date, oldest first. Notice var. The type of this list is long to write, so var is a sensible choice here. A foreach prints each overdue task, using a small method to calculate how many days late it is. And Count with a condition counts the finished tasks.

{{output 09/TaskPreview}}

The real output: two overdue tasks, the team lunch, three days late, and the report, two days late. The invoice was due earlier, but it’s done, so it isn’t counted as overdue. One of four done. This is very close to what TaskFlow’s dashboard will do. The only big difference is that TaskFlow’s tasks will be objects, not tuples, and they’ll come from a database. Both of those start in the next chapter.
