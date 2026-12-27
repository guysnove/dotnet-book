---
chapter: 7
lesson: 5
---

# Case study: Sunny Café’s till

### The owner’s rules, written down

| Rule | In code |
|---|---|
| Quantities must be whole numbers, 0 or more | `TryParse` and a range check |
| An empty order doesn’t need a bill | `if (coffees + cakes == 0)` |
| Loyalty card holders get 10% off | `if (isMember)` |
| Otherwise, orders over EUR 20 get EUR 1 off | `else if (subtotal > 20)` |
| Only one discount per order | `if` / `else if`, not two ifs |
| Totals of EUR 15 or more get a free cookie | `?:` on the last line |

Now, the case study. Sunny Café’s owner has given you a list of rules for the till. The first job is always to write the rules down clearly, and decide how each one becomes code. Quantities must be whole numbers, zero or more. That’s TryParse, plus a range check. If nothing is ordered, don’t print a bill. Loyalty card holders get 10% off. Otherwise, orders over 20 euros get one euro off. And this rule is important: only one discount per order.

That decides the structure. If we wrote two separate if statements, a member with a big order would get both discounts. Using if, else if means only the first matching discount applies. So the order of the rules is a business decision: the loyalty discount wins. And totals of 15 euros or more get a free cookie. Notice how much easier it is to write code from a clear list like this. In real projects, a list of rules like this is called the requirements, and they’re worth getting right before writing any code.

Before you read any code, write your own tests on paper. For each rule, choose a value just below the limit, one exactly on it, and one just above it. For the free cookie, that is 14.99, 15.00 and 15.01. Write down the answer you expect.

### A decision table: every combination

| Loyalty card? | Subtotal over EUR 20? | Discount | Which rule |
|---|---|---|---|
| no | no | none | no rule applies |
| no | yes | EUR 1 | big order |
| yes | no | 10% | loyalty |
| yes | yes | 10% | loyalty wins: one discount only |

When rules interact, a decision table helps. You list every combination of the conditions, and write down what should happen in each one. Two yes-or-no conditions give four combinations. No card, small order: no discount. No card, big order: one euro off. Card, small order: 10%. And card with a big order: this is the row that needs a decision from the owner. The rules say only one discount, and the loyalty discount wins. Without the table, it’s easy to forget this case completely. Each row becomes a test case later. Business analysts and testers use decision tables like this in real projects, especially in banking and insurance, where the rules can be very complicated.

### Practice: trace the till by hand

Before reading the code, try tracing the rules by hand. Coffee is 2.20 and cake is 3.75. For each of these three orders, work out the discount, the total, and whether there’s a free cookie.

{{ask ch7-till}}

<details class="answer" markdown="1"><summary>Show the answer</summary>

One coffee with a card: 2.20, and 10% off is 22 cents, total 1.98. No cookie. Five coffees and three cakes, no card: 11 plus 11.25 is 22.25. Over 20, so one euro off: 21.25, and a free cookie. And four coffees, with a capital Y: 8.80, and 10% off is 88 cents, 7.92. A capital Y still counts as yes, because the code turns the answer into small letters. These are real results from running the till with exactly those answers.

</details>

### CafeTill: validating the order

{{code 07/CafeTill/Program.cs 1-16}}

Here’s the first half of CafeTill. Constants for the two prices, the member discount rate, and the `BigOrderLimit`. Naming the limit as a constant means that if the owner changes it to 25 euros, there’s one obvious place to change. The coffee question, and a guard clause. This condition combines two checks with or: the text is not a valid number, or the number is less than zero. Thanks to short-circuit evaluation, if TryParse fails, the second check is never even looked at. That matters, because coffees wouldn’t have a meaningful value.

{{code 07/CafeTill/Program.cs 12-27}}

The same pattern for cakes. And a third guard: if both quantities are zero, there’s nothing to bill, so the till says goodbye and stops. After these three guards, everything below can safely assume the order is valid. That makes the rest of the code much simpler.

### CafeTill as a flowchart

{{picture 07-088-0 | CafeTill as a flowchart. Coffees valid? Cakes valid? Member? no > message, stop no > message, stop yes > 10% off; Print the bill Over EUR 20? total = 15 > free cookie yes > EUR 1 off}}

Before the second half of the code, here’s the whole till as a flowchart. Drawing one before you code, even roughly on paper, helps you spot missing cases. Three guards come first. Are the coffees valid? Are the cakes valid? Was anything ordered? Each one can stop the program early. Then the discount decision. Is the customer a member? If yes, 10% off. If not, is the order over 20 euros? If so, one euro off.

And finally, print the bill, with one last small decision about the cookie. Every box with a question in it is an if in the code. Notice that there’s no path where both discounts apply. The picture makes the rule, one discount per order, easy to check.

### CafeTill: discounts and the bill

{{code 07/CafeTill/Program.cs 29-44}}

And the second half. The loyalty card question. The answer is trimmed, turned into small letters, and compared with y. So y, capital Y, and y with spaces all count as yes. The result of the comparison is stored directly in a bool. The subtotal, and two variables with starting values: no discount, and the reason none. Starting values mean that if no discount rule matches, we still have sensible values to print. And the compiler is happy, because these variables always have a value.

{{code 07/CafeTill/Program.cs 33-47}}

The discount decision. If member, 10%, rounded to cents. Else if the subtotal is over the limit, one euro. Only one of these can run.

{{code 07/CafeTill/Program.cs 37-52}}

And the bill. The total, three aligned lines, and finally the conditional operator chooses between the free cookie message and a simple thank you.

### CafeTill, tested against every rule

{{picture 07-092-0 | CafeTill, tested against every rule. Terminal real output (runs 1-3; questions shortened); $ dotnet run # 3, 2, card y; Subtotal: 14.10; Discount: 1.41 (loyalty card 10%); Total: 12.69; Thank you! $ dotnet run # 6, 3, card; Subtotal: 24.45; Discount: 1.00 (big order, EUR 1 off); Total: Free cookie with this order! $ dotnet run # 2, 1, card; Subtotal: Discount: 0.00 (none); Total: 8.15; Thank you!}}

I tested CafeTill with five orders, one for each rule. The answers I typed are after each hash sign. A member, with a 14.10 order: 1.41 off, which is 10%, rounded. 12.69. Under 15, so no cookie. No card, but 24.45, which is over 20: one euro off, 23.45. And that’s over 15, so a free cookie. No card, and a small order of 8.15: no discount, and the reason says none.

{{picture 07-093-0 | CafeTill, tested against every rule. Terminal - real output (runs 4-6; questions shortened); dotnet run two; Please enter a whole number of or more. $ dotnet run #0, 0; Nothing ordered. See you next time! dotnet run 6, 3, card y; 24.45; Discount: 2.44 (loyalty card 10%); 22.01; Free cookie with this order!}}

The word two: politely refused. And zero coffees and zero cakes: nothing ordered. And the last run tests a combination: a member with a big order. According to the rules, only the loyalty discount applies, and it did: not one euro, but 10%. But look at the amount. 10% of 24.45 is 2.445, exactly halfway between 2.44 and 2.45. And the till gave 2.44. Remember banker’s rounding from Chapter 6? `Math.Round` sends halves to the even number by default. Is that what the café wants? That’s a question for the owner, and if they want halves rounded up, the fix is `MidpointRounding.AwayFromZero` on line 38. Testing combinations of rules, not just each rule alone, is how you find surprises like this.

## Challenge {: data-t="4689" }

### Challenge: is it a leap year?

1. **The rule:** a year divisible by 4 is a leap year…
2. **Except:** years divisible by 100 are not leap years…
3. **Except again:** unless they’re also divisible by 400.
4. **Write it** as one bool, built with `%`, `&&`, `||` and brackets.
5. **Check:** compare with `DateTime.IsLeapYear(year)`. Test 2024, 2026, 1900 and 2000.

Here’s this chapter’s challenge. It’s a classic, because the rule has exceptions to its exceptions. A year divisible by four is a leap year. Except that years divisible by 100 are not leap years. Except that years divisible by 400 are leap years after all. So 1900 was not a leap year, but 2000 was. Write a program that asks for a year, and works out whether it’s a leap year, with a single bool expression using the remainder operator, and, or, and brackets. Then check your answer against .NET’s own method, `DateTime.IsLeapYear`. Test with 2024, 2026, 1900, and 2000.

[Write it here and check it](practice.md#leap-year){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

The solution is on the [practice page](practice.md).

</details>

## Independent practice {: data-t="4763" }

### Independent practice (on the [practice page](practice.md))

| Practice | What to build |
|---|---|
| **A: Shipping cost** | A weight (validated) and a destination: PT, EU or WORLD. A switch expression for the base price, plus EUR 1.20 per kg over 2 kg. |
| **B: Calculator** | Two numbers and an operator (`+ - * /`). Use switch, refuse to divide by zero, and handle unknown operators. |

[Write A here and check it](practice.md#shipping){ .btn } [Write B here and check it](practice.md#calculator){ .btn }

And two independent exercises, described fully on the [practice page](practice.md). Practice A is a shipping cost calculator. The parcel weight must be validated. The destination, Portugal, Europe, or the rest of the world, chooses the base price with a switch expression. And parcels over two kilos pay extra for every kilo above two. Practice B is a simple calculator. Two numbers, and an operator: plus, minus, times, or divide. Use a switch to choose the calculation. Refuse to divide by zero, and handle an operator you don’t recognise. Both are perfect for practising guard clauses.

## Common mistakes {: data-t="4814" }

### Common mistakes, and how to spot them

| Mistake | What you see | Fix |
|---|---|---|
| `=` instead of `==` in a condition | CS0029 cannot convert int to bool | `==` |
| `;` after `if (…)` | CS0642 warning; the block always runs | Remove the `;` |
| No braces | Only the first line is controlled | Always use `{ }` |
| Wrong order in an else-if chain | Some branches never run | Most specific first |
| Missing `break` in a case | CS0163 cannot fall through | Add `break;` |
| A path that sets no value | CS0165 unassigned variable | Add `else`, or a start value |
| `0 < a < 10` | CS0019 | `a > 0 && a < 10` |
| No `_` in a switch expression | CS8509 warning, then a crash | Add `_ =>` |

Here are this chapter’s common mistakes, together. A single equals sign in a condition. A semicolon after the if line, which makes the block always run. Leaving out braces, so only the first line is controlled. The wrong order in an else if chain. No error, just branches that never run. A missing break in a switch case. A path through the decisions that never gives a variable a value. A maths-style chained comparison. And a switch expression with no discard. Most of these are caught by the compiler.

The dangerous ones are the wrong order, and the semicolon, because the program runs and looks fine. Testing at the boundaries is how you find them.

### A recipe: from rules to working decisions

1. **Write the rules down** in plain words, one rule per line, like Sunny Café’s list.
2. **List the combinations** in a decision table: what should happen in every case?
3. **Guard first:** reject bad input early with `TryParse`, range checks and `return`.
4. **Then decide** with `if`, `else if` or `switch`, most specific rule first.
5. **Test the edges:** write the expected answers first, and test on and around every boundary.

Let’s turn this chapter into a recipe you can follow every time you write decisions. One: write the rules down in plain words, one per line, like Sunny Café’s list. Two: list the combinations, in a decision table, and agree what should happen in every case. This is where you find the questions to ask, like: does exactly 20 euros count as a big order? Three: guard first. Reject bad input early, with TryParse, range checks, and return. Four: then make the decisions, with if, else if, or switch, putting the most specific rule first.

And five: test the edges. Write the expected answers before you run anything, and test on and around every boundary. Follow these five steps, and your decisions will be right far more often, first time.
