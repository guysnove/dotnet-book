---
chapter: 8
lesson: 6
---

# Case study: a till for the whole day

### Planning the day till: loops inside a loop

{{picture 08-087-0 | Planning the day till: loops inside a loop. Outer loop: each customer Inner loop: coffees Inner loop: cakes; while (open) ask until valid, or 'close' ask until valid; xt customer close; After the loop: the report; Update the accumulators totals, average, biggest; customers, sold, takings, biggest}}

Now, the case study: Sunny Café’s till for a whole day. Here’s the plan. It’s loops inside a loop. The outer loop runs once for each customer, while the till is open. For each customer, an inner loop asks for coffees until the answer is valid. This loop also watches for the word close, which ends the whole day. A second inner loop asks for cakes until valid. Then the order is added to the accumulators, and the outer loop goes round for the next customer.

And when close is typed, the outer loop ends, and the report is printed using the accumulators. Every technique from this chapter, in one program.

### The four loop questions, answered for the till

| Question | Outer loop (customers) | Inner loops (one answer) |
| --- | --- | --- |
| What repeats? | Serving one customer | Asking one question |
| When does it stop? | When “close” is typed | When the answer is valid |
| What changes each time? | The customer and their order | What the barista typed |
| What must be remembered? | Customers, sold, takings, biggest | The valid answer |

Remember the four questions to ask before writing a loop? Here they are, answered for the till’s two kinds of loop. What repeats? The outer loop serves one customer each time. Each inner loop asks one question. When does it stop? The outer loop stops when close is typed. An inner loop stops when the answer is valid. What changes each time? For the outer loop, the customer. For the inner loop, what the barista typed.

And what must be remembered? The outer loop needs four accumulators. The inner loop only needs the valid answer. With this table written, the code almost writes itself.

### DayTill: the code

{{code 08/DayTill/Program.cs 4-18}}

Here’s the code. We’ll go through it in sections. Prices as constants, and five accumulators, all created before any loop. And a bool called open, which controls the outer loop. The outer loop: while open. Each customer starts with coffees and cakes set to minus one, which means: not answered yet.

{{code 08/DayTill/Program.cs 50-65}}

The coffees loop runs while coffees is still minus one. If the answer is close, it sets open to false, and breaks out of this inner loop. Notice: break only leaves the innermost loop, the one it’s in. So line 31 checks open, and breaks out of the outer loop too. If the answer isn’t a valid number, coffees is reset to minus one, so the inner loop asks again. That’s needed because a failed TryParse sets coffees to zero, which would otherwise end the loop.

### DayTill: a whole (short) day

{{picture 08-091-0 | DayTill: a whole (short) day. Terminal real output (first part); dotnet run; Customer 1: coffees: 3; cakes: 2; Order: EUR 14.10 (takings so far: EUR 14.10); Customer 2: coffees: x; Please type a whole number of or more. coffees: 1; cakes: 0; Order: EUR 2.20 (takings so far: EUR 16.30)}}

The cakes loop works the same way, without the close option. If nothing was ordered, continue skips to the next customer, without counting this one.

Otherwise, update every accumulator, and show the running total. And after the outer loop, the end-of-day report, with the average protected against dividing by zero.

Here’s the complete real run. I’ve left out only the opening line. Customer one: three coffees, two cakes, 14.10. Customer two: x is refused, then one coffee, no cakes. The running total is 16.30.

{{picture 08-094-0 | DayTill: a whole (short) day. Terminal real output (same run, continued); Customer 3: coffees: 0; cakes: 0; Nothing ordered. Customer 3: coffees: 6; cakes: three; Please type a whole number of or more. cakes: 3; Order: EUR 24.45 (takings so far: EUR 40.75); Customer 4: coffees: close; === End of day ===; Customers: 3; Sold: 10 coffees, 5 cakes; Takings: EUR 40.75; Average order: EUR 13.58 Biggest: EUR 24.45}}

Then someone orders nothing. The till says nothing ordered, and it still says customer three next time, because the empty order wasn’t counted. Then six coffees, a typo for the cakes, and three cakes. Takings: 40.75. And close ends the day. Three customers, ten coffees, five cakes, 40.75, an average of 13.58, and a biggest order of 24.45. Let’s check one number: 40.75 divided by three is 13.583, rounded to 13.58. Correct.

There’s one thing this till still can’t do: remember each individual order. It only keeps totals. To print a list of every order at the end of the day, it needs to store many values, a collection. That’s exactly what Chapter 9 is about. And when the program closes, everything is forgotten. Saving data permanently needs a database, which comes in Chapter 22.

### Testing the zero case: closing straight away

{{picture 08-095-0 | Testing the zero case: closing straight away. Terminal - real output; $ dotnet run; Sunny Cafe - till open. Type '''close' instead of a number to end the day. Customer 1: coffees: close; === End of day ===; Customers: 0; Sold: 0 coffees, cakes; Takings: EUR 0.00}}

And the most important extra test for any loop: zero iterations. What if the café closes before a single customer arrives? I typed close straight away. The report says zero customers, zero sold, zero takings. And notice what’s missing: the average line. Because customers is zero, the if skipped it, so there’s no division by zero, and no meaningless average. Zero, one, and many: the case study has now been tested with all three.

## Challenge {: data-t="4245" }

### Challenge: FizzBuzz

1. **Count** from 1 to 15 (then try 100).
2. **Fizz:** multiples of 3 print “Fizz” instead of the number.
3. **Buzz:** multiples of 5 print “Buzz”.
4. **FizzBuzz:** multiples of both print “FizzBuzz”.
5. **Think:** which check must come first? Why?

Here’s this chapter’s challenge. It’s called FizzBuzz, and it’s famous, because it has been used in job interviews for programmers for years. It tests loops, the remainder operator, and decision order, all at once. Count from 1 to 15. Then try a hundred. For multiples of three, print Fizz instead of the number. For multiples of five, print Buzz. For multiples of both three and five, print FizzBuzz. And think carefully about the order of your checks. It’s the same lesson as the grades in Chapter 7.

[Write it here and check it](practice.md#fizz-buzz){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

The answer, and its real output, are on the [practice page](practice.md).

</details>

## Independent practice {: data-t="4308" }

### Independent practice (on the [practice page](practice.md))

| Practice | What to build |
| --- | --- |
| **A: Three attempts** | A password prompt that allows 3 attempts with a for loop, then says the account is locked. Use `break` on success. |
| **B: Savings table** | EUR 1000 at 3% a year: print 5 years of interest and balance, then use a while loop to find how many years it takes to double. |

And two independent exercises, fully described on the [practice page](practice.md). Practice A: a password prompt that allows three attempts, using a for loop, and break when the password is right. After three wrong attempts, it says the account is locked. Real login pages do exactly this, to slow down attackers who try to guess passwords. Practice B: a savings table. A thousand euros, at 3% interest a year. Print five years of interest and balance in neat columns, using decimal for the money.

Then use a while loop to find out how many years it takes for the money to double. The answer might surprise you.

[Write A here and check it](practice.md#password-retry){ .btn } [Write B here and check it](practice.md#savings){ .btn }

## Common mistakes {: data-t="4359" }

### Common mistakes, and how to spot them

| Mistake | What you see | Fix |
| --- | --- | --- |
| Nothing changes the condition | The program never ends (infinite loop) | Update the variable; Ctrl+C to stop |
| `<=` instead of `<` with positions | IndexOutOfRangeException | `i < length`, or use foreach |
| `;` after `for (…)` or `while (…)` | CS0642 warning; the body runs once | Remove the `;` |
| Using the counter after the loop | CS0103 name does not exist | Declare it before the loop |
| Changing the counter in the body | Numbers skipped | Let the for line control it |
| Accumulator created inside the loop | Total keeps restarting at 0 | Create it before the loop |
| Dividing by count when it’s 0 | Crash or nonsense average | Check `count > 0` first |

Here are this chapter’s common mistakes together. Nothing changes the condition, so the loop never ends. Less than or equal, instead of less than, with positions: an out of range crash. A semicolon after the loop line. Using the counter after the loop. Changing the counter inside the body. Creating an accumulator inside the loop. Then it’s reset to zero on every iteration, and the total never grows. A very common bug, and one the compiler can’t detect.

And dividing by the count when nothing was counted. Always test your loops with zero items, one item, and many items. Most loop bugs show up in one of those three tests.

### Questions beginners often ask

| Question | Answer |
| --- | --- |
| **Why do loops often start at 0?** | Positions in strings, arrays and lists start at 0, so 0 to length − 1 matches them exactly. |
| **Is `while (true)` bad?** | No, if there’s a clear way out (`break`). It’s a common pattern for input and menus. |
| **Can I loop forever on purpose?** | Yes: servers and games do. They stop when told to (Ctrl+C, or a quit command). |
| **for or foreach?** | foreach when you just need every item; for when you need the position or another order. |

Here are four questions that beginners often ask about loops. Why do loops so often start at zero? Because positions in strings, arrays, and lists start at zero. So a loop from zero, while less than the length, visits exactly every position. Is while true bad practice? No, as long as there’s a clear way out, usually a break. It’s a common, readable pattern for input loops and menus. Can a program loop forever on purpose? Yes. Web servers and games do. They keep running until they’re told to stop.

And for, or foreach? Use foreach when you simply need every item. Use for when you need the position number, a different order, or a step other than one.

### Practice: which loop would you use?

One last practice. Which loop would you use for each task?

{{ask ch8-choose}}

<details class="answer" markdown="1"><summary>Show the answer</summary>

Every task title in a list: foreach. You want every item. Ten down to one: for. You know exactly where it starts and stops. Reading until quit: while. You don’t know how many lines there’ll be. A menu shown at least once: do while. And the position of the cheapest product: for, because you need the position, just like the warmest day. If you got these right, you know how to choose a loop.

</details>
