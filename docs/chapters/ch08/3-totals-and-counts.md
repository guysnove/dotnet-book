---
chapter: 8
lesson: 3
---

# Totals and counts

## Accumulators {: data-t="1885" }

### Accumulators: variables that collect results

| Accumulator | The pattern |
| --- | --- |
| **Total** | Start at 0. Each time round: `total += amount;` |
| **Count** | Start at 0. Each time round: `count++;` |
| **Biggest so far** | Start very low. If this one is bigger, remember it. |
| **Average** | After the loop: `total / count` (only if `count > 0`!) |

Loops become really useful when they collect results as they go: a running total, a count, the biggest value seen so far. A variable that collects a result across iterations is called an accumulator. A total starts at zero, before the loop. Each time round, you add the new amount to it. A count also starts at zero, and goes up by one each time something is counted. The biggest so far starts very low, so that the first real value is bigger. Each time round, if the new value is bigger than the biggest so far, remember the new one.

The smallest works the same way, the other way round. And the average is calculated after the loop: total divided by count. But only if count is more than zero. Dividing by zero would be a bug, as you saw in Chapter 6. The golden rule for accumulators: create them before the loop, update them inside the loop, and use them after the loop.

### Accumulators: a day’s orders

{{code 08/Accumulators/Program.cs 1-16}}

Here’s a program that uses all four. It reads a day’s order totals, one per line, until the user presses enter on an empty line. Four accumulators, created before the loop. Biggest starts at `decimal.MinValue`, the smallest possible decimal, so any real order will be bigger. Smallest starts at MaxValue, for the same reason in reverse. The loop reads a line. An empty line means: finished, so break.

{{code 08/Accumulators/Program.cs 13-28}}

An invalid amount gets a message, and continue skips the rest of this iteration, so the bad value is never added to anything. And a valid amount updates all four accumulators.

{{code 08/Accumulators/Program.cs 21-36}}

After the loop, if nothing was entered, say so. Otherwise, print the count, total, average, biggest, and smallest. The check for zero protects the division.

### Accumulators, running

{{picture 08-042-0 | Accumulators, running. Terminal real output (two separate runs); $ dotnet run; Enter today's order totals. Press Enter on an empty line to finish. Order total: 12.50; Order total: abc; Please enter an amount above 0. Order total: 8.15; Order total: -3; Please enter an amount above 0. Order total: 24.45; Order total: Orders: 3 Total: 45.10 Average: 15.03; Biggest: 24.45 Smallest: 8.15; $ dotnet run; Enter today's order totals. Press Enter on an empty line to finish. Order total: No orders today.}}

Two real runs. In the first, I entered 12.50, then abc, which was refused, 8.15, minus three, also refused, 24.45, and then an empty line. The result: three orders, a total of 45.10, an average of 15.03, the biggest 24.45 and the smallest 8.15. The two bad inputs were ignored completely, thanks to continue. Let’s check the average: 45.10 divided by three is 15.033, rounded to 15.03. Correct. And in the second run, I pressed enter straight away. No orders today. No crash, no division by zero, and no strange biggest value printed. Always test a loop with zero iterations. It’s the edge case that’s easiest to forget.

### Debugging a loop: the total that won’t grow

{{code 08/BuggyTotal/Program.cs 1-9}}

{{output 08/BuggyTotal}}

Here’s the most common accumulator bug, and a way to find it. This program should add up three orders, but the total is wrong. To find out why, I print the total after every iteration. This is the loop version of the print-the-steps technique from Chapter 6. Line 2 is a preview of arrays: three order amounts in one variable, which the foreach visits one by one. Look closely at line 6. Total is created, and set to zero, inside the loop.

The real output makes the problem obvious. After 12.50, the total is 12.50. After 8.15, it’s 8.15. It never grows, because every iteration starts a brand-new total at zero. Printing each step turned a mystery into something you can see. The fix is to move that line above the loop, so the total is created once, and keeps its value from one iteration to the next. Accumulators belong before the loop. And there’s a second clue the compiler gives you: because total is declared inside the loop, you can’t even print it after the loop.

If you try, you’ll get the name does not exist error, which is the compiler’s way of telling you something’s in the wrong place.

## Guided exercise 2 {: data-t="2176" }

### Exercise 2: guess the number

1. **Secret:** `int secret = Random.Shared.Next(1, 101);` (a random number from 1 to 100).
2. **Loop:** `while (guess != secret)`, so keep asking.
3. **Validate:** if it isn’t a number, say so and `continue`.
4. **Hint:** “Higher!” or “Lower!”, and count the guesses.
5. **Finish:** “Correct! You needed 5 guesses.” (1 guess, not 1 guesses!)

Guided exercise two is a classic game: guess the number. The computer picks a secret number from one to a hundred. `Random.Shared.Next`, with 1 and 101, gives a random whole number from one up to, but not including, 101. That means one to a hundred. Use a while loop that keeps going as long as the guess isn’t the secret. Validate each guess with TryParse. If it isn’t a number, say so, and continue. Give a hint, higher or lower, and count the guesses with an accumulator. When the loop ends, the guess was right. Print how many guesses it took, with correct grammar for one guess.

[Write it here and check it](practice.md#guess-number){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

Then play it a few times. What’s the best strategy?

{{code 08/GuessNumber/Program.cs 2-16}}

Here’s one answer, with one extra trick for testing. Line 3. Random numbers make testing hard, because every run is different. So this program has a test mode: if you run it with `dotnet run -- test`, the secret is always 42. Otherwise, it’s random. Building a way to make a program predictable for testing is a very professional habit. The loop: while the guess isn’t the secret. Guess starts at zero, which can never be the secret, so the loop always runs at least once. Validation with continue. Notice that guesses is only counted after the validation, so a typo doesn’t count as a guess.

{{code 08/GuessNumber/Program.cs 13-28}}

The hints. There’s no else for a correct guess, because the loop condition handles that: the loop simply ends. And the result, with the conditional operator for guess or guesses.

{{picture 08-047-0 | Exercise 2, running in test mode. Terminal real output (secret fixed at 42 by test mode); $ dotnet run -- test; I'm thinking of a number from 1 to 100. Your guess: 50; Lower! Your guess: 25; Higher! Your guess: abc; That's not a number. Your guess: 40; Higher! Your guess: 45; Lower! Your guess: 42; Correct! You needed 5 guesses.}}

A real run in test mode, so the secret is 42. 50: lower. 25: higher. `abc`: not a number, and not counted. 40: higher. 45: lower. 42: correct, in five guesses. Did you spot the best strategy? Always guess the middle of the range that’s left: 50, then 25 or 75, and so on. Each guess cuts the possibilities in half, so you never need more than seven guesses for a hundred numbers. This idea is called binary search, and it’s one of the most important ideas in computer science. Databases use it to find a record among millions in a fraction of a second.

</details>
