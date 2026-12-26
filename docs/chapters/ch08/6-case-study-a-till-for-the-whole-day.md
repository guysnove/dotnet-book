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

{{picture 08-088-0 | The four loop questions, answered for the till. Question Outer loop (customers); What repeats? Serving one customer; When does it stop? When 'close' is typed; What changes each; The customer and their order time? What must be; Customers, sold, takings, biggest; Inner loops (one answer); Asking one question; When the answer is valid; What the barista typed; The valid answer}}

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

Here’s the complete real run. I’ve left out only the opening line. Customer one: three coffees, two cakes, 14.10. Customer two: x is refused, then one coffee, no cakes. The running total is 16 30.

{{picture 08-094-0 | DayTill: a whole (short) day. Terminal real output (same run, continued); Customer 3: coffees: 0; cakes: 0; Nothing ordered. Customer 3: coffees: 6; cakes: three; Please type a whole number of or more. cakes: 3; Order: EUR 24.45 (takings so far: EUR 40.75); Customer 4: coffees: close; === End of day ===; Customers: 3; Sold: 10 coffees, 5 cakes; Takings: EUR 40.75; Average order: EUR 13.58 Biggest: EUR 24.45}}

Then someone orders nothing. The till says nothing ordered, and it still says customer three next time, because the empty order wasn’t counted. Then six coffees, a typo for the cakes, and three cakes. Takings: 40 75. And close ends the day. Three customers, ten coffees, five cakes, 40 75, an average of 13 58, and a biggest order of 24 45. Let’s check one number: 40 75 divided by three is 13 point 583, rounded to 13 58. Correct.

There’s one thing this till still can’t do: remember each individual order. It only keeps totals. To print a list of every order at the end of the day, it needs to store many values, a collection. That’s exactly what Chapter 9 is about. And when the program closes, everything is forgotten. Saving data permanently needs a database, which comes in Chapter 22.

### Testing the zero case: closing straight away

{{picture 08-095-0 | Testing the zero case: closing straight away. Terminal - real output; $ dotnet run; Sunny Cafe - till open. Type '''close' instead of a number to end the day. Customer 1: coffees: close; === End of day ===; Customers: 0; Sold: 0 coffees, cakes; Takings: EUR 0.00}}

And the most important extra test for any loop: zero iterations. What if the café closes before a single customer arrives? I typed close straight away. The report says zero customers, zero sold, zero takings. And notice what’s missing: the average line. Because customers is zero, the if skipped it, so there’s no division by zero, and no meaningless average. Zero, one, and many: the case study has now been tested with all three.

## Challenge {: data-t="4245" }

### Challenge: FizzBuzz

{{picture 08-096-0 | Challenge: FizzBuzz. Count; Fizz; Buzz; FizzBuzz; Think; From 1 to 15 (then try 100); multiplies of 3 print "Fizz" instead of the number; multiplies of 5 print "Buzz"; multiplies of both print "FizzBuzz"; Which check must come first? Why?}}

Here’s this chapter’s challenge. It’s called FizzBuzz, and it’s famous, because it has been used in job interviews for programmers for years. It tests loops, the remainder operator, and decision order, all at once. Count from 1 to 15. Then try a hundred. For multiples of three, print Fizz instead of the number. For multiples of five, print Buzz. For multiples of both three and five, print FizzBuzz. And think carefully about the order of your checks. It’s the same lesson as the grades in Chapter 7.

<details class="answer" markdown="1"><summary>Show the answer</summary>

The answer, and its real output, are in the practice materials.

</details>

## Independent practice {: data-t="4308" }

### Independent practice (in your practice materials)

{{picture 08-097-0 | Independent practice (in your practice materials). Three attempts Savings table; A password prompt that allows 3 attempts EUR 1000 at 3% a year: print 5 years of with a for loop, then says the account is interest and balance, then use a while loop locked. Use break on success. to find how many years it takes to double.}}

And two independent exercises, fully described in the practice materials. Practice A: a password prompt that allows three attempts, using a for loop, and break when the password is right. After three wrong attempts, it says the account is locked. Real login pages do exactly this, to slow down attackers who try to guess passwords. Practice B: a savings table. A thousand euros, at 3% interest a year. Print five years of interest and balance in neat columns, using decimal for the money.

Then use a while loop to find out how many years it takes for the money to double. The answer might surprise you.

## Common mistakes {: data-t="4359" }

### Common mistakes, and how to spot them

{{picture 08-098-0 | Common mistakes, and how to spot them. Mistake What you see Fix; Nothing changes the condition The program never ends (infinite loop); stop instead of < with positions IndexOutOfRangeException i < length, or use foreach after for or while CS0642 warning; body runs once Remove the Using the counter after the loop CS0103 name does not exist Declare it before the loop Changing the counter body Numbers skipped Let the for line control it Accumulator created inside the loop Total keeps restarting at Create it before the loop … The picture shows more.}}

Here are this chapter’s common mistakes together. Nothing changes the condition, so the loop never ends. Less than or equal, instead of less than, with positions: an out of range crash. A semicolon after the loop line. Using the counter after the loop. Changing the counter inside the body. Creating an accumulator inside the loop. Then it’s reset to zero on every iteration, and the total never grows. A very common bug, and one the compiler can’t detect.

And dividing by the count when nothing was counted. Always test your loops with zero items, one item, and many items. Most loop bugs show up in one of those three tests.

### Questions beginners often ask

{{picture 08-099-0 | Questions beginners often ask. Why do loops often start at 0? Positions in strings, arrays and lists start at 0, so length 1 matches them exactly. Can loop forever on purpose? Yes: servers and games do. They stop when told to (Ctrl+C, or a quit command). Is while (true) bad? No, if there's a clear way out (break). It's a common pattern for input and menus. for or foreach? foreach when you just need every item; for when you need the position or another order.}}

{{picture 08-099-1 | Practice: which loop would you use? Task A good choice}}

Here are four questions that beginners often ask about loops. Why do loops so often start at zero? Because positions in strings, arrays, and lists start at zero. So a loop from zero, while less than the length, visits exactly every position. Is while true bad practice? No, as long as there’s a clear way out, usually a break. It’s a common, readable pattern for input loops and menus. Can a program loop forever on purpose? Yes. Web servers and games do. They keep running until they’re told to stop.

And for, or foreach? Use foreach when you simply need every item. Use for when you need the position number, a different order, or a step other than one.

### Practice: which loop would you use?

{{picture 08-100-0 | Practice: which loop would you use? Task A good choice; Print every task title in a list foreach; Print the numbers from 10 down to 1 for}}

One last practice. Which loop would you use for each task?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 08-100-1 | Practice: which loop would you use? Task A good choice; Print every task title in a list; Print the numbers from 10 down to 1; Keep reading lines until the user types "quit"; Show a menu, then repeat until is chosen; Find the position of the cheapest product; foreach; for; while; do-while; for}}

Every task title in a list: foreach. You want every item. Ten down to one: for. You know exactly where it starts and stops. Reading until quit: while. You don’t know how many lines there’ll be. A menu shown at least once: do while. And the position of the cheapest product: for, because you need the position, just like the warmest day. If you got these right, you know how to choose a loop.

</details>
