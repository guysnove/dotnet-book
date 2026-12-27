---
chapter: 6
lesson: 6
---

# Case study: Sunny Café's bill

## Case study: Sunny Café’s bill {: data-t="5104" }

### Planning the bill calculator

{{picture 06-080-0 | Planning the bill calculator. Price list Quantities Calculate Format Print bill; const decimal int.Parse + Math.Round {x,8:F2} aligned columns}}

Now let’s build the case study you saw at the start. Sunny Café wants its receipt program to add up a bill. Here’s the plan. A price list, with constants, because prices don’t change while the program runs. And they’re decimal, because they’re money. Ask for the quantities, and convert them to ints with `int.Parse`. You can’t buy half a coffee, so int is the right type. Calculate the subtotal, the tax, and the total.

Format the numbers with two decimal places, in fixed-width columns. And print the bill. Every one of these steps uses something from this chapter.

### CafeBill: prices, quantities and calculations

{{code 06/CafeBill/Program.cs 1-16}}

Here’s the first part of CafeBill. Three constants: the price of a coffee, the price of a cake, and the tax rate, 23%, written as 0.23. All decimal, with the m suffix. The two questions. Notice that the questions themselves use interpolation with `F2`, so the prices are shown properly. Each answer is converted with `int.Parse`, using the pattern you now understand completely. Line 13 calculates the subtotal. Multiplication happens before addition, so this is coffees times the coffee price, plus cakes times the cake price.

Here, an int is multiplied by a decimal. That’s fine: C# converts the int to a decimal automatically, and the result is a decimal. Line 14 calculates the tax, and rounds it to two decimal places with `Math.Round`, giving it a second argument, 2. 14.10 times 0.23 is 3.243, and you can’t pay three tenths of a cent. Rounding at this point means the total really is the sum of the numbers printed on the bill. Line 15 adds up the total, and line 16 counts the items.

### CafeBill: printing the bill

{{code 06/CafeBill/Program.cs 18-25}}

And here’s the second part: printing. Lines 19 and 20 print one line for each product. The name, left-aligned in ten characters. The quantity, right-aligned in four. The price, in six, with two decimals. And the line total, in eight. Notice that a calculation, coffees times CoffeePrice, can go straight inside the braces. Line 21 prints a line of 35 dashes. `new string`, with a char and a number, makes a string by repeating that character. Much easier than typing 35 dashes, and easier to change.

And the last four lines print the subtotal, tax, total, and the number of items, all lined up on the right. The widths were chosen so the columns end in the same place.

### CafeBill, running: a normal order and an empty answer

{{picture 06-083-0 | CafeBill, running: a normal order and an empty answer. Terminal real output (paths shortened); $ dotnet run # typed: 3, 2; Subtotal 14.10; VAT 23% 3.24; TOTAL (EUR) 17.34; 0 items. Thank you! $ dotnet run # typed: 2, then just Enter; Sunny Cafe - new order; How many coffees (EUR 2.20 each)? 2; How many cakes (EUR 3.75 each)? Unhandled exception. System.FormatException: The input string '' was not in a correct format. at 1 value); at s); at Program.<Main>$(String[] args) in ../CafeBill/Program.cs:line 11}}

Let’s test it. A normal order of three coffees and two cakes gives the bill you saw at the start of the chapter. I’ve cut the top of it here, to save space. The total is 17.34. Let’s double-check the maths ourselves, because a program that calculates money must be checked. 6.60 plus 7.50 is 14.10. 14.10 times 0.23 is 3.243, rounded to 3.24. 14.10 plus 3.24 is 17.34. Correct. Now the unusual input. Two coffees, and then I pressed enter without typing a number of cakes. Crash.

FormatException: the input string, empty quotes, was not in a correct format, on line 11. The `??` only protected us from null. An empty string isn’t null, it’s text with no characters, and Parse can’t turn that into a number. A café can’t have its till crash every time someone presses enter too early. The fix is TryParse, plus a decision: if the answer isn’t a number, ask again. That’s the first thing you’ll build in Chapter 7. Finding the problem is already half the work, and you found it by testing with unusual input, just like in Chapter 5.

### The owner asks for tea: changing the program

{{code 06/CafeBillTea/Program.cs 1-30}}

A week later, Sunny Café starts selling tea, at 1.80 euros. How much of the program has to change? Here’s the updated version, called CafeBillTea. Let’s find every change. A new constant, for the price of tea. Because prices are named constants, there’s exactly one place to put it. A new question, and a new variable, teas. The subtotal and the item count each gain one more term. And one new line on the bill, written exactly like the other two. That’s it: six lines changed or added.

The tax, the total, and the formatting all keep working without any change, because they’re built on the subtotal. This is what well-organised code feels like: a new requirement means a small, obvious change. Notice the repetition, though: the coffee, cake, and tea lines are almost identical. With lists and loops, from Chapters 8 and 9, a café with 50 products won’t need 50 copies.

### CafeBillTea, running

{{picture 06-085-0 | CafeBillTea, running. Terminal real output (typed: 3, 2, 2); $ dotnet run; Sunny Cafe - new order; How many coffees (EUR 2.20 each)? 3; How many cakes (EUR 3.75 each)? 2; How many teas (EUR 1.80 each)? 2; Coffee 0 x 2.20 = 0.00; Cake 2 = 7.50; Tea 1.80 = 3.60; Subtotal 17.70; VAT 23% 4.07; TOTAL; 0 items. Thank you!}}

And here’s a real run: three coffees, two cakes, and two teas. The new tea line is there, lined up with the others. Let’s check by hand again. 6.60 plus 7.50 plus 3.60 is 17.70. Times 0.23 is 4.071, rounded to 4.07. And 17.70 plus 4.07 is 21.77. Seven items. Everything is correct. Checking the arithmetic by hand, every time a program that handles money changes, is a habit that will serve you well. In Chapter 28, you’ll learn to write automated tests that do this checking for you.

## Challenge {: data-t="5517" }

### Challenge: split the bill

1. **Ask** for the total bill (decimal) and the number of people (int).
2. **Share:** each person’s share, rounded to 2 decimal places with `Math.Round`.
3. **Check:** print the rounding difference: bill − share × people.
4. **Think:** why isn’t the difference always zero? What should a real app do with it?

Here’s this chapter’s challenge. A bill splitter, for friends sharing a meal. Ask for the total bill, as a decimal, and the number of people, as an int. Work out each person’s share, rounded to two decimal places. Then print the rounding difference: the bill, minus the share times the number of people. And think about it: why isn’t that difference always zero? And what should a real app do with it? Try a bill of 100, shared by three people.

[Write it here and check it](practice.md#bill-splitter){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

The solution, and a real run, are on the [practice page](practice.md).

</details>

## Independent practice {: data-t="5572" }

### Independent practice (on the [practice page](practice.md))

| Practice | What to build |
| --- | --- |
| **A: Unit converter** | Kilometres to miles and metres. Use a const for kilometres per mile, double for distances, and format the results. |
| **B: Shopping total** | Price, quantity and a discount percentage. Print the total before discount, the discount, and the amount to pay, aligned. |

And two independent exercises, described fully on the [practice page](practice.md). Practice A: a unit converter, from kilometres to miles and metres. Use a constant for the number of kilometres in a mile, doubles for the distances, and format the results neatly. Try it with the length of a marathon: 42.195 kilometres. Practice B: a shopping total. Ask for a price, a quantity, and a discount percentage, then print the total before the discount, the discount itself, and the amount to pay, in aligned columns. Think carefully about which types to use for each value.

[Write A here and check it](practice.md#unit-converter){ .btn } [Write B here and check it](practice.md#shopping-total){ .btn }

## Common mistakes {: data-t="5621" }

### Common mistakes, and how to spot them

| Mistake | What you see | Fix |
| --- | --- | --- |
| int / int when you wanted decimals | 7 / 2 gives 3; wrong averages | Use `7.0`, or a double or decimal variable |
| double for money | 0.30000000000000004 | Use decimal and the `m` suffix |
| Forgetting the `m` | CS0664 … use an 'M' suffix | `3.50m` |
| Cast instead of rounding | `(int)3.99` gives 3 | `Math.Round(3.99)` gives 4 |
| Parse on bad input | FormatException; crash | `TryParse` (Chapter 7) |
| `=` instead of `==` | A compiler error, or the wrong value | `==` asks; `=` assigns |
| Not storing a string result | `s.ToUpper();` does nothing visible | `s = s.ToUpper();` |

Here are this chapter’s common mistakes in one place. Dividing two ints when you wanted decimals. No error, just wrong answers. Make at least one side a double or decimal. Using double for money, and getting tiny errors. Forgetting the m on a decimal literal. The compiler tells you exactly what to do. Casting when you meant to round. A cast chops; `Math.Round` rounds. Using Parse on input that might not be a number, and crashing. Using one equals sign when you meant two.

And calling a string method without storing the result. Notice again that most of these give no error at all. The program runs, and gives the wrong answer. That’s why checking your results by hand, with numbers you know, is so important when your program calculates anything.

### Questions beginners often ask

| Question | Answer |
| --- | --- |
| **Why not use double for everything?** | Money needs exactness (decimal); counting needs whole numbers (int). The right type documents your intent. |
| **Why not use long instead of int?** | int is the normal choice and fits almost every count. Use long when values can pass about 2 billion. |
| **Is var lazy or bad?** | No. It’s still strongly typed. Use it when the type is obvious from the right-hand side. |
| **Is null the same as 0 or `""`?** | No. 0 and `""` are values. null means there is no value at all. |

Here are four questions that beginners often ask at this point. Maybe you’ve wondered about some of them. Why not use double for everything? Because types communicate meaning. Money needs exactness, so decimal. Counting needs whole numbers, so int. When another developer sees decimal price, they know immediately it’s money, and that it’s exact. Choosing the right type documents your intentions. Why not use long instead of int, just to be safe? Because int is the normal choice, and it fits almost every count you’ll meet. Libraries and databases expect int for ordinary numbers. Use long when your values can really pass about 2 billion, like file sizes in bytes, or very large ids.

Is var lazy, or bad practice? No. A var variable is still strongly typed; the compiler just works out the type for you. Professional C# code uses var a lot. The guideline is to use it when the type is obvious from the right-hand side, and write the type when it helps the reader. And is null the same as zero, or an empty string? No. Zero is a number. An empty string is text with no characters. Null means there’s no value at all.

A product rating of zero means terrible. A rating of null means nobody has rated it yet. That difference matters, and C# makes you think about it.
