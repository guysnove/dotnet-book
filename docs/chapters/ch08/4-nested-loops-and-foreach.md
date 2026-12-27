---
chapter: 8
lesson: 4
---

# Nested loops and foreach

## Nested loops {: data-t="2361" }

### Nested: a loop inside a loop

{{code 08/Nested/Program.cs 1-16}}

A loop’s body can contain another loop. That’s called a nested loop, and it’s how you work with anything that has rows and columns: tables, grids, calendars, spreadsheets. Here’s a program called Nested. The outer loop counts rows, one to five. For each row, the inner loop counts columns, one to five, and prints row times column, with Write, so they stay on the same line. After the inner loop finishes, WriteLine ends the row. So the inner loop runs completely, five times, for every single iteration of the outer loop. That’s 25 prints in total.

{{code 08/Nested/Program.cs 4-19}}

The second pair of loops draws a triangle. The trick is on line 14: the inner loop runs while `star <= row`. So row one prints one star, row two prints two, and so on. The inner loop’s limit depends on the outer loop’s counter.

{{picture 08-050-0 | Nested: a loop inside a loop. Terminal. $ dotnet run; 1 2 3 4 5; 2 4 6 8 10; 3 6 9 12 15; 4 8 12 16 20; 5 10 15 20 25; *; **; ***; ****}}

The real output: a five by five multiplication grid, and a triangle of stars. Nested loops are powerful, but be careful with them. A loop of a thousand inside a loop of a thousand runs a million times. That’s fine for a computer, until it’s a loop of a million inside a loop of a million.

### SeatMap: rows of letters, seats of numbers

{{code 08/SeatMap/Program.cs 1-14}}

Here’s another nested loop, a cinema seat map, with one surprise: the outer loop counts with letters. It starts at `char row = 'A'`, runs while `row` is at most `'D'`, and moves on with `row++`. Remember from Chapter 6 that a char is a number underneath. Capital A is 65, B is 66, so `++` moves to the next letter. Rows A, B, C, and D. The inner loop goes along each row, seats one to eight. To make an interesting pattern without real booking data, a seat counts as taken when the row’s number plus the seat number divides exactly by three. And an accumulator counts the taken seats.

{{picture 08-052-0 | SeatMap: rows of letters, seats of numbers. Text in a terminal window. The text of the lesson describes it.}}

The real output: four rows of eight seats, with X for taken, and 11 of 32 seats taken. In a real booking website, the taken seats would come from a database, but the nested loops that draw the map would look just like this.

### Practice: what does this nested loop print?

{{code 08/NestedPredict/Program.cs 1-9}}

A quick prediction. The outer loop counts i from one to three. The inner loop counts j from one up to i, and prints j, with no spaces. After each inner loop, a space. What’s printed?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 08/NestedPredict/Program.cs 1-9}}

{{output 08/NestedPredict}}

{{code 08/NestedPredict/Program.cs 1-9}}

{{output 08/NestedPredict}}

When i is one, the inner loop prints just one. Then a space. When i is two, it prints 12. When i is three, 123. So the output is `1 12 123`. The real output agrees. The trick, as with the triangle of stars, is that the inner loop’s limit is the outer loop’s counter.

</details>

### break in nested loops: leaving both

{{code 08/FindPair/Program.cs 1-17}}

Here’s something important about break in nested loops. This program searches for two different numbers from one to nine that multiply to make ten. The inner loop tries each y with the current x. When it finds a match, it prints it, sets found to true, and breaks. But break only leaves the inner loop. The outer loop would carry on searching. That’s why the outer loop’s condition includes: and not found. Once found is true, the outer loop stops too.

A flag variable like found is the usual way to leave several loops at once. In Chapter 9, you’ll learn a cleaner way: put the search in a method, and use return, which leaves the method immediately, however deeply nested the loops are.

### FindPair, running

{{output 08/FindPair}}

The real output shows every pair the program tried, because the inner loop prints each one before checking it. It tries one with every number up to nine. Then two with three, two with four, and two with five, which gives ten. Found. And then nothing more: both loops stopped. Without the found flag, the outer loop would have gone on to try three, four, and so on, wasting time.

### BoxDraw: a box of any size

{{code 08/BoxDraw/Program.cs 1-13}}

One more nested loop, which combines loops with a bool condition. It draws a hollow box, with a hash on the edges, and spaces inside. Rows go from one to the height, and columns from one to the width. Line 9 is the key. A position is on the edge if it’s in the first row, or the last row, or the first column, or the last column. Four comparisons, joined with or. If it’s an edge, print a hash, otherwise a space.

{{picture 08-057-0 | BoxDraw: a box of any size. Text in a terminal window. The text of the lesson describes it.}}

The real output: a box eight wide and four high. Change width and height, and the box changes size, with no other changes to the code. Try making it ask the user for the size, with the ask-until-valid pattern.

## foreach {: data-t="2715" }

### CharsLoop: foreach visits every item

{{code 08/CharsLoop/Program.cs 3-18}}

The fourth kind of loop is foreach. It’s designed for one job: visiting every item in a collection, one at a time. You’ll use it constantly from Chapter 9 onwards, with lists. A string is already a kind of collection, a sequence of characters, so let’s start there. Here’s a program called CharsLoop. Line 5 reads: for each char c in word. Each time round, c holds the next character of the word: S, then u, then n, and so on, to the end.

There’s no counter, no condition, and no step to get wrong. Foreach handles all of it. Inside, if the character is one of the vowels in this string, count it. Contains works with a single char too. And lines 14 to 17 use a for loop instead, counting backwards from the last position to zero, to print the word in reverse. Foreach always goes forwards, from first to last, so when you need a different order, or the position number, use for.

One warning about reversing a text. A char is not always a whole symbol: an emoji uses two chars, as you saw in [Chapter 6](../ch06/2-data-types-var-and-const.md). This loop would turn the two halves round and break the emoji. For ordinary letters, it works well.

{{output 08/CharsLoop}}

The real output: Sunny Cafe has ten characters and three vowels: u, a, and e. And the word backwards. Foreach is the clearest loop when you simply want every item. For is best when you need to control the counting.

### Initials: building a result from characters

{{code 08/Initials/Program.cs 1-13}}

{{output 08/Initials}}

Here’s a small but satisfying foreach example: turning a full name into initials. `initials` starts as an empty string, an accumulator for text. For each character, `char.IsUpper` asks: is this a capital letter? If so, it’s added to the initials. The real output: AMSL. The small word da is skipped, because it has no capital letter, which happens to be exactly how initials work in many Portuguese and Brazilian names. Of course, it depends on people typing their names with capitals. Real data is messy, and real programs have to cope with that.

### A promise kept: ChangeMaker in a few lines

{{code 08/ChangeMakerLoop/Program.cs 1-14}}

In Chapter 6, ChangeMaker repeated the same two lines for every coin. I promised that loops would shrink it. Here it is, and it handles all eight euro coins, not just five. Line 5 is a preview of Chapter 9: an array, a list of values stored in one variable. `int[]` means: an array of ints. The coin values, in cents, from biggest to smallest, go inside curly braces. And line 6: for each coin in coins. Each time round, coin holds the next value: 200, then 100, then 50, and so on.

The body is exactly the two lines from Chapter 6, written once instead of five times: `howMany` of this coin fit, then keep the remainder. And only print coins that are actually used.

### ChangeMakerLoop, running

{{picture 08-062-0 | ChangeMakerLoop, running. Text in a terminal window. The text of the lesson describes it.}}

The real run, with 388 cents: one of every coin, which adds up to exactly 388. 200 plus 100, 50, 20, ten, five, two, and one. Compare the two versions. Chapter 6 needed two lines per coin, so ten lines for five coins. This version needs the same code for any number of coins. To support a new coin, you add one number to the array. That’s what loops give you: write it once, run it as many times as you need. This idea, don’t repeat yourself, is one of the most important principles in programming.

### Building a string in a loop: a progress bar

{{code 08/ProgressBar/Program.cs 1-10}}

{{output 08/ProgressBar}}

Loops can build up text, not just numbers. Here’s a progress bar, the kind TaskFlow might show for a project: seven of 20 tasks done. `bar` starts as an empty string, an accumulator for text. The loop runs 20 times. Each time, it adds one character: a hash if this position is within the number done, otherwise a dot. The conditional operator chooses which. And the result: seven hashes, 13 dots, and the percentage, 35%.

Notice the percentage is calculated as done times a hundred, divided by total, with the multiplication first. Seven divided by 20 first would be zero, with integer division! Order matters. One technical note. Because strings never change, each `+=` actually creates a brand-new string. For 20 characters, that doesn’t matter at all. For building a very large piece of text, say a hundred thousand lines, C# has a class called StringBuilder that’s much faster. You’ll meet it when you need it.

## Guided exercise 3 {: data-t="3042" }

### Exercise 3: sum and average

1. **Create** a console app called SumAverage.
2. **Loop:** keep asking for numbers: `"Number 1 (Enter to finish): "`.
3. **Stop:** an empty line ends the loop (`break`).
4. **Accumulate:** valid numbers: add to sum, `count++`. Invalid: a message, and don’t count it.
5. **Report** the count, sum and average, or “No numbers entered”.

Guided exercise three combines input loops and accumulators. Create a console app called SumAverage. Keep asking for numbers. Make the question show which number it is: number one, number two, and so on. Your count accumulator can help with that. An empty line ends the loop. Valid numbers are added to the sum, and counted. Invalid ones get a message, and aren’t counted. Allow decimals, with double. At the end, print the count, the sum, and the average, or a message if no numbers were entered.

[Write it here and check it](practice.md#sum-average){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 08/SumAverage/Program.cs 7-22}}

Here’s one answer. The question uses count plus one, so the first question says number one. Notice that count only goes up for valid numbers, so after an invalid answer, the same number is asked for again. Empty line: break. Valid number: add and count. Otherwise: a message.

{{code 08/SumAverage/Program.cs 16-30}}

And after the loop, the report, protected by the check for zero.

{{picture 08-067-0 | Exercise 3, running. Terminal - real output (typed: 4, 8, x, 10.5, then Enter); $ dotnet run; Number 1 (Enter to finish): 4; Number 2 (Enter to finish): 8; Number 3 (Enter to finish): x; Not a number - ignored. Number 3 (Enter to finish): 10.5; Number 4 (Enter to finish): Count: 3, sum: 22.5, average: 7.50}}

The real run. Four, eight, then x, which is ignored, and notice the next question is still number three. Then 10.5, and an empty line. Three numbers, a sum of 22.5, and an average of 7.50. Check: four plus eight plus ten and a half is 22 and a half, divided by three is seven and a half. Correct. If your version works, you can now process any amount of input, which is exactly what servers do with a stream of requests.

</details>

## Guided exercise 4 {: data-t="3168" }

### Exercise 4: a times-table quiz

1. **Loop:** a for loop over 5 questions.
2. **Make a question:** use the loop counter: `a = q + 2`, `b = q * 2 + 1`.
3. **Inner loop:** keep asking until the answer is a number.
4. **Mark it:** correct: `score++`. Wrong: show the right answer.
5. **Result:** “You scored 2 out of 5.”

Here’s a fourth guided exercise, combining a for loop, an inner validation loop, a decision, and an accumulator: a small times-table quiz. Use a for loop over five questions. Make each question from the loop counter, so they’re different each time but always the same from run to run. `a = q + 2`, and `b = q * 2 + 1`. Inside, use a while loop to keep asking until the answer is a number. If the answer is right, add one to the score. If not, show the correct answer. At the end, print the score.

[Write it here and check it](practice.md#quiz-loop){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 08/QuizLoop/Program.cs 1-15}}

Here’s one answer. The score accumulator, and the number of questions as a constant. The outer for loop, and the question built from the counter. Question one is three times three, question two is four times five, and so on. The inner while loop keeps asking until TryParse succeeds. The condition is not TryParse, so the loop body runs only for bad answers.

{{code 08/QuizLoop/Program.cs 13-28}}

The marking, and after the loop, the score.

{{picture 08-071-0 | Exercise 4, running. Terminal real output (typed: 15, twenty, 20, 35, 42, 66); $ dotnet run; Question 1: 3 x 3 = 15; Not quite: Question 2: 4 x 5 = twenty; Please type a number: 20; Correct! Question 3: 5 x 7 = 35; Correct! Question 4: 6 x 9 = 42; Not quite: 6 x 9 = 54; Question 5: 7 x 11 = 66; Not quite: 7 x 11 = 77; You scored 2 out of 5.}}

My real run, with some deliberate mistakes. Three times three: I typed 15, wrong. Four times five: I typed the word 20, which the inner loop refused, then 20, correct. Five times seven, 35, correct. Six times nine, I said 42, which is a famous joke answer, but wrong: it’s 54. And seven times 11 isn’t 66, it’s 77. Two out of five. You can surely beat that. If you want random questions, use `Random.Shared.Next`, like the guessing game, and add a test mode, so you can still check it.

</details>
