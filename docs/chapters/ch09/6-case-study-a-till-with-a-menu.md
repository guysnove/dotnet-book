---
chapter: 9
lesson: 6
---

# Case study: a till with a menu

### Designing the till: data first, then methods

{{picture 09-116-0 | Designing the till: data first, then methods. menu order dayOrders Dictionary<string, decimal> List<(string Item, int Quantity) > List<decimal> (one total per order); Readitem, Readint PrintReceipt PrintDayReport ask until the answer is valid prints the order, returns its total lists every order at closing}}

Now, the case study: the till you saw at the start of the chapter. When designing a program like this, a good habit is to decide on the data first, then the methods. The data. The menu: a dictionary from item names to prices. The current order: a list of tuples, each with an item and a quantity, because one customer can order several different things. And the day’s orders: a list of decimals, one total for each order, so the till can remember every one of them.

Then the methods, each with one job. ReadItem and ReadInt ask until the answer is valid. PrintReceipt prints one order and returns its total. And PrintDayReport lists every order at closing time. Notice how each method’s name says exactly what it does. The main part of the program will just call them, in the right order.

### CafeOrders: the main program

{{code 09/CafeOrders/Program.cs 1-15}}

Here’s the code. First, the main part, at the top. The menu dictionary, and the list that will hold the day’s order totals. Line 10 prints the menu’s keys, joined with commas: coffee, cake, tea. The outer loop serves one customer per iteration, just like the day till. Each customer gets a new, empty order list. The customer number is simply the number of orders so far, plus one.

{{code 09/CafeOrders/Program.cs 17-32}}

Read the first item. If it’s close, the day is over: break. Otherwise, the inner loop keeps going until the item is done. Each time, it asks how many, adds the item and quantity to the order as a tuple, and reads the next item. If close is typed in the middle of an order, it’s treated as done, so the order isn’t lost. If the order is empty, skip to the next customer. Otherwise, print the receipt, which returns the total, and add that total to the day’s list.

And after the loop, one line: print the day report. Read the main part again, and notice how it reads almost like a description in English. That’s what well-named methods give you.

### CafeOrders: the methods

{{code 09/CafeOrders/Program.cs 34-49}}

And now the methods, below the main part. ReadItem takes the menu as a parameter. It accepts “done”, “close”, or any key on the menu, checked with ContainsKey. Anything else gets a polite message. Because the menu is passed in, the method would work with any menu.

{{code 09/CafeOrders/Program.cs 53-68}}

ReadInt, exactly as before, now in its own compact form.

{{code 09/CafeOrders/Program.cs 66-81}}

PrintReceipt loops over the order’s tuples, looks up each price in the menu with square brackets, which is safe here because ReadItem only ever accepts items on the menu, prints a line, and adds up the total, which it returns.

### CafeOrders, running

{{picture 09-122-0 | CafeOrders, running. Terminal real output (first part); $ dotnet run; Sunny Café. Menu: coffee, cake, tea; Customer 1 (type 'done' to finish the order, 'close' to end the day); item: coffee; how many coffee? 2; item: cake; how many cake? 1; item: done; 2 x coffee 4.40; 1 x cake; Total:}}

And PrintDayReport. If there were no orders, say so and return early. Otherwise, list each order with its number, and finish with LINQ: Sum, Average, and Max, in one line.

Here’s a complete real run. Customer one orders two coffees and a cake. The receipt shows each line and the total: 8.15.

{{picture 09-124-0 | CafeOrders, running. Terminal real output (same run, continued); Customer 2 (type 'done' to finish the order, 'close' to end the day); item: muffin; Sorry, isn't on the menu. item: tea; how many tea? 3; item: done; 3 x tea 5.40; Total: 5.40; Customer 3 (type 'done' to finish the order, 'close' to end the day); item: close; === End of day ===; Order 1: 8.15; Order 2: 5.40; 2 orders, takings 13.55, average 6.78, biggest 8.15}}

Customer two asks for a muffin, which isn’t on the menu, so ReadItem politely refuses. Then three teas: 5.40. Then close, and the day report lists both orders individually, and the totals: 13.55, an average of 6.78, and a biggest order of 8.15. 13.55 divided by two is 6.775, which rounds to 6.78. The till now remembers every order, as promised. And look how easy it is to change. To sell juice, add one line to the menu dictionary. No other code changes, because every method works from the menu. Data-driven code like this is much easier to grow than code with the products written into it.

### A test plan for the till

| Test | Expected result |
| --- | --- |
| Two customers, normal orders | Two receipts; the report lists both |
| An item that isn’t on the menu | A polite message; ask again |
| “close” before any order | “No orders today.” |
| “close” in the middle of an order | That order is kept, and the day ends |

Before calling the till finished, let’s test it properly, with a test plan. Expected results are written first, as you learned in Chapter 7. Two normal customers: two receipts, and both orders in the report. We’ve seen that work. An item that isn’t on the menu: a polite message, and ask again. That worked too, with the muffin. Close before any order: no orders today. I ran that, and it worked. And close in the middle of an order: the barista has rung up two teas, and then types close. The order should be kept, and the day should end. Let’s run that one.

### The last test finds a bug

{{picture 09-126-0 | The last test finds a bug. Terminal - real output (typed: tea, 2, close); $ dotnet run; Sunny Café. Menu: coffee, cake, tea; Customer 1 (type to finish the order, 'close' to end the day); item: tea; how many tea? 2; item: close; 2 x tea 5.60; 5.60; Customer 2 (type to finish the order, to end the day); item:}}

Here’s the real result. Two teas, then close. The order was kept, and a receipt was printed. Good. But then: customer two, item. The day didn’t end! The till is still waiting for the next customer. That’s a bug, and I didn’t notice it while writing the code. The test found it. Why did it happen? Look back at the inner loop. When close is typed in the middle of an order, the code changes it into done, so the inner loop finishes, and the order is saved.

But nothing tells the outer loop that the day is over, so it carries on. The fix needs one more piece of information to survive from the inner loop to the outer loop: are we closing? That’s a job for a bool, exactly like the found flag in Chapter 8.

### The fix: a closing flag

{{code 09/CafeOrdersFixed/Program.cs 8-23}}

Here’s the fixed main loop, in a copy called CafeOrdersFixed. A new bool, closing, starts as false.

{{code 09/CafeOrdersFixed/Program.cs 21-36}}

When close is typed in the middle of an order, set closing to true, as well as ending the order. The order is printed and saved if it has any items. And then, after that, if closing is true, break out of the outer loop too. Three small changes, and the methods didn’t need to change at all.

### The fix, tested

{{picture 09-129-0 | The fix, tested. Terminal real output (typed: coffee, 1, done, tea, 2, close); $ dotnet run; coffee 2.20; Total: 2.20; Customer 2 (type 'done' to finish the order, 'close' to end the day); item: tea; how many tea? 2; item: close; 2 x tea 3.60; Total: 3.60; === End of day ===; Order 1: 2.20; Order 2: 3.60; 2 orders, takings 5.80, average 2.90, biggest 3.60}}

And the real test of the fix. One customer with a coffee, then a second customer with two teas, and close in the middle. This time, the second order is printed, and the day ends straight away, with both orders in the report: 5.80 in total. The bug is fixed. And because I re-ran the earlier tests too, I know the fix didn’t break them. Every program has bugs. Professionals find them with deliberate tests like these, before customers do.

## Challenge {: data-t="5410" }

### Challenge: a shopping list app

1. **Menu:** 1) Add 2) Remove 3) Show 0) Quit, in a loop.
2. **Methods:** `ReadInt(prompt, min, max)`, `ReadText(prompt)`, `Show(list)`.
3. **Add:** refuse empty text.
4. **Remove:** show the numbered list, then ask for a number from 1 to Count.
5. **Edge cases:** removing from an empty list? Showing an empty list?

Here’s this chapter’s challenge, which uses almost everything: a shopping list app. A menu in a loop: add, remove, show, or quit. Write three methods: ReadInt, ReadText, and Show. The main loop should be short, and call them. Adding refuses empty text. Removing shows the numbered list, then asks for a number from one to the number of items. Notice that the allowed range changes as the list changes. That’s easy with ReadInt’s parameters. And think about the edge cases. What should happen if you try to remove from an empty list, or show an empty list?

<details class="answer" markdown="1"><summary>Show the answer</summary>

A solution, with a real run, is on the [practice page](practice.md).

</details>

## Independent practice {: data-t="5477" }

### Independent practice (on the [practice page](practice.md))

| Practice | What to build |
| --- | --- |
| **A: Grade statistics** | Write Average, Highest and CountAtLeast methods that take a `List<int>` of scores. Compare your results with LINQ’s Average and Max. |
| **B: Word counter** | Split a sentence into words and count each one with a `Dictionary<string, int>`. Print the words, most frequent first. |

And two independent exercises, described fully on the [practice page](practice.md). Practice A: grade statistics. Write methods that take a list of scores, and return the average, the highest score, and how many scores are at least a given number. Then check your methods against LINQ’s Average and Max, which should give the same answers. Practice B: a word counter. Split a sentence into words, with Split, and count how many times each word appears, using a dictionary from words to counts.

Then print them, most frequent first. Word counting like this is the first step in how search engines work out what a page is about.

[Write A here and check it](practice.md#grade-stats){ .btn } [Write B here and check it](practice.md#word-count){ .btn }

## Common mistakes {: data-t="5527" }

### Method mistakes the compiler catches

{{picture 09-132-0 | Method mistakes the compiler catches. Real compiler output - # shows the code built (paths shortened); $ # static int Add(int a, int b) { int sum = a + b; }; Program.cs(2,12): error CS0161: 'Add(int, int)': not all code paths return a value; # Greet(); where static void Greet(string name); Program.cs(1,1): error CS7036: There is no argument given that corresponds to the required; parameter 'name' of 'Greet(string); $ int x = Twice("4"); where static int Twice(int n); Program.cs(1,15): error CS1503: Argument 1: cannot convert from 'string' to 'int' … The picture shows more.}}

Now the common mistakes, made on purpose, starting with five method mistakes. Each one was built for real. A method that promises an int, but never returns. Error CS0161: not all code paths return a value. The method calculated the sum, but forgot to return it. Calling a method without the argument it needs. Error CS7036: there is no argument given that corresponds to the required parameter name. Passing the wrong type: a string where an int is expected. CS1503: cannot convert from string to int. Using the result of a void method. Void means no result, so there’s nothing to put into r. Cannot convert type void to string.

And the static rule from earlier: a static method at the bottom of the program tried to use a variable from the main program. Error CS8421. The fix is to pass the value in as a parameter, which also makes the method’s needs obvious from its header.

### Common mistakes, and how to spot them

| Mistake | What you see | Fix |
| --- | --- | --- |
| Forgetting to return | CS0161 not all code paths return a value | return on every path |
| Expecting a method to change your variable | The variable is unchanged | Return the new value |
| Index = Count or Length | ArgumentOutOfRange / IndexOutOfRange | Last index is Count - 1 |
| Changing a list inside foreach | InvalidOperationException | Backwards for, or a new list |
| `[key]` for a missing key | KeyNotFoundException | `TryGetValue` or `ContainsKey` |
| Adding the wrong type | CS1503 cannot convert | Match the list’s type |
| `array.Add(…)` | CS1061 no definition for 'Add' | Use a List |

Here are this chapter’s common mistakes together. Forgetting to return a value. Expecting a method to change the caller’s variable. It gets a copy, so return the new value instead. Using Count or Length as an index. The last index is always one less. Changing a list while a foreach is visiting it. Square brackets with a dictionary key that doesn’t exist. Adding the wrong type to a list. A list of strings only accepts strings. I tried adding 42, and got CS1503.

And trying to Add to an array. Arrays have a fixed size, so they have no Add method. I tried it, and got CS1061. If you need to add, use a list.

### A method that calls itself: recursion

{{code 09/Recursion/Program.cs 1-16}}

Here’s a curiosity that you’ll meet sooner or later: a method can call itself. That’s called recursion. Countdown prints n, then calls Countdown with n minus one. Each call works on a smaller problem. And the if at the top is essential: when n reaches zero, print Go, and return without calling itself again. That’s called the base case. Without it, the method would call itself forever, like an infinite loop, until the program crashes. Factorial is a classic example: five factorial is five times four times three times two times one.

In one line: if n is one or less, the answer is one, otherwise n times the factorial of n minus one.

{{output 09/Recursion}}

The real output: three, two, one, Go, and five factorial is 120. For everyday code, a loop is usually simpler and clearer than recursion. But some problems, like exploring folders inside folders, are naturally recursive, and you’ll recognise the idea when you see it.

### Questions beginners often ask

| Question | Answer |
| --- | --- |
| **How long should a method be?** | Short enough to understand at a glance. If it doesn’t fit on one screen, consider splitting it. |
| **List or array?** | Default to List. Use an array when the size is fixed and known. |
| **Is LINQ slower than a loop?** | Slightly, sometimes. Clarity matters more; optimise only when you’ve measured a problem. |
| **Where do methods go?** | For now, after the top-level statements. From Chapter 10, inside classes. |

Four questions beginners often ask about methods and collections. How long should a method be? Short enough to understand at a glance. If it doesn’t fit on one screen, think about splitting it into smaller methods with good names. List or array? Default to a list. Use an array when the size is fixed and known in advance, like the days of the week. Is LINQ slower than a loop? Sometimes, slightly. But for almost all code, clarity matters far more than tiny speed differences.

Remember LoopSpeed from Chapter 8: a hundred million additions in a fifth of a second. Optimise only when you’ve measured a real problem. And where do methods go? For now, after the top-level statements, at the bottom of the file. From Chapter 10, inside classes, where most C# methods live.

### From the till to the web

| In this chapter: a console till | From Chapter 17: a web application |
| --- | --- |
| Methods: ReadItem, PrintReceipt | Each page or API endpoint is a method |
| A Dictionary menu | Data looked up by id |
| A List of the day’s orders | Lists of rows from a database |
| LINQ for the report | LINQ queries with Entity Framework |

Let’s see how this chapter connects to web development, because the connection is very direct. In this chapter, the till is built from methods, a dictionary for the menu, a list of the day’s orders, and LINQ for the report. In a web application, each page, or each API endpoint, is handled by a method. Data is looked up by an id, just like a key in a dictionary. Pages show lists of rows, which come from a database as collections.

And you’ll query that database with the same LINQ methods: Where, OrderBy, and Select. So everything you practised in this chapter carries straight over to ASP.NET Core. The only new thing will be where the data comes from, and where the output goes.

### A recipe: organising a program with methods and collections

1. **Data first:** which collections do you need? Array, List, Dictionary?
2. **Name the steps:** write the main program as calls to methods that don’t exist yet.
3. **Fill in each method:** one job each; parameters in, return value out.
4. **Test each method** with normal, empty and unusual inputs.
5. **Test the whole program:** write a test plan; expected results first.

Let’s turn this chapter into a recipe for organising any program. Data first. Decide which collections you need, and what type each holds. Name the steps. Write the main part as a few calls to methods that don’t exist yet, like ReadOrder, PrintReceipt, PrintReport. This is sometimes called top-down design. The main program becomes a readable outline. Fill in each method, with one job each, taking parameters and returning values. Test each method on its own, with normal, empty, and unusual inputs.

And test the whole program with a test plan, writing the expected results first. That last step is exactly what found the closing bug in the case study. Follow this recipe, and even large programs stay manageable.
