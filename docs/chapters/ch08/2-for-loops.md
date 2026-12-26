---
chapter: 8
lesson: 2
---

# for loops

### The for loop: counting made easy

{{picture 08-020-0 | The for loop: counting made easy. Code: for (int i = 1; i <= 10; i++) { Console.WriteLine(i); } Below it, the same loop written with while: int j = 1; while (j <= 10) { Console.WriteLine(j); j++; } }}

Very often, you want to repeat something a known number of times: ten times, or once for every number from one to a hundred. You can do that with while, but C# has a loop designed exactly for counting: the for loop. The first line has three parts, separated by semicolons, inside the brackets. Part one: int `i = 1`. This creates the counter variable, and runs once, at the very start. Part two: `i <= 10`. That’s the condition, checked before every iteration, exactly like a while loop. Part three: `i++`.

That runs after every iteration, to move the counter on. And the body prints i. So this prints the numbers one to ten. Here’s the same loop written with while. The counter is created before the loop, the condition goes in the while, and the `++` goes at the end of the body. It does exactly the same thing. The for loop just gathers the three pieces, start, condition, and step, into one line, where you can see them all together.

That makes counting loops much easier to read, and much harder to get wrong. Forgetting the `j++`, for example, is a classic way to make an infinite while loop. By the way, the counter is traditionally called i, for index, and the next one j, but any name works.

### Countdown, rewritten as a for loop

{{code 08/CountdownFor/Program.cs 1-6}}

Remember Countdown, the very first while loop in this chapter? It counted down a known number of times, so it’s really a counting loop. Here it is rewritten as a for loop. Everything about the counter is now on one line. It starts at five, keeps going while it’s more than zero, and goes down by one each time. Compare that with the while version, where those three pieces were on three different lines: before the loop, in the condition, and at the end of the body.

{{picture 08-022-0 | Countdown, rewritten as a for loop. Terminal. $ dotnet run; 5...; 4...; 3...; 2...; 1...; Coffee's ready!}}

And the output is exactly the same as before: five down to one, and coffee’s ready. When you know where a loop starts, where it stops, and how it steps, a for loop says it most clearly.

### ForVariations: counting in different ways

{{code 08/ForVariations/Program.cs 1-16}}

{{output 08/ForVariations}}

By changing the three parts, a for loop can count in any way you like. Here are four variations, in a program called ForVariations. Each loop is written on one line to fit here. The first starts at zero and runs while i is less than five. So: zero, one, two, three, four. Five numbers, but not including five. Starting at zero and using less than is the most common pattern in programming, for a reason you’ll see in Chapter 9.

The second counts in fives, with `i += 5`. The third counts backwards: start at five, keep going while i is at least one, and subtract one each time. And the fourth starts at ten, with the condition i less than five. That’s false straight away, so the body never runs.

### Practice: predict these for loops

{{code 08/PredictFor/Program.cs 1-9}}

The real output: zero to four. 0 to 20 in fives. Five down to one. And nothing at all for the last one, just the word nothing, printed after the loop. Remember: a for loop checks its condition first, like while, so it can run zero times.

{{code 08/PredictFor/Program.cs 1-9}}

Prediction time. Four loops. For each one, write down exactly what it prints. Watch the step part carefully: it isn’t always `++`.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 08/PredictFor/Program.cs 1-9}}

One: start at ten, subtract three while i is more than zero. Ten, seven, four, one. The next would be minus two, which fails the condition. Two: start at one, multiply by ten each time, while i is at most a thousand. One, ten, a hundred, a thousand. Three: zero, one, two. Three iterations, so Hi three times. When a loop runs from zero while less than three, the number of iterations is simply three.

{{output 08/PredictFor}}

Four: an accumulator. One plus two plus three plus four is ten. And the real output confirms all four.

</details>

### A famous loop: adding 1 to 100

{{code 08/GaussSum/Program.cs 1-9}}

{{output 08/GaussSum}}

{{code 08/FindBug/Program.cs 1-6}}

Here’s a famous problem. There’s a well-known story that the mathematician Carl Friedrich Gauss, as a young schoolboy, was told to add up all the numbers from one to a hundred, and answered almost instantly. Historians aren’t sure exactly how true the story is, but the trick is real. Let’s solve it two ways. The loop way: an accumulator, and a for loop from one to a hundred, adding each number. The computer does a hundred additions.

The clever way: pair the numbers up. One plus a hundred is 101. Two plus 99 is 101. There are 50 such pairs, so the answer is n times n plus one, divided by two. One calculation, no loop. The real output: both give 5,050. There’s a lesson here. A loop is often the simplest, clearest way to solve a problem. But sometimes a little thinking finds a shortcut. Using the formula as a check for the loop, or the loop as a check for the formula, is also a great way to test your code.

### Practice: find the bug

{{code 08/FindBug/Program.cs 1-6}}

{{output 08/FindBug}}

A quick bug hunt. This loop is supposed to print the numbers one to five. Before I run it, can you see what it really prints, and why?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 08/FindBug/Program.cs 1-6}}

{{output 08/FindBug}}

{{picture 08-028-2 | Practice: how many times does it run? Text in a terminal window. The text of the lesson describes it.}}

It starts at one, and keeps going while i is less than five. So it prints one, two, three, four, and stops. Four numbers, not five. The real output confirms it. It’s an off-by-one error, the most common loop bug of all. There are two correct fixes. Start at one and use `<= 5`. Or start at zero, use `< 5`, and print i plus one. Both run five times.

The rule to remember: from one to n inclusive uses less than or equal. From zero to n, not including n, uses less than. When in doubt, count the iterations on your fingers, or trace it in a table.

</details>

### Practice: how many times does it run?

{{picture 08-029-0 | Practice: how many times does it run? A table with the first answer filled in. for (int i = 0; i < 10; i++) runs 10 times.}}

Counting iterations is the best defence against off-by-one errors, so let’s practise. How many times does each of these five loops run its body?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 08-029-1 | Practice: how many times does it run? A table with every answer. for (int i = 0; i < 10; i++) runs 10 times. for (int i = 1; i <= 10; i++) runs 10 times. for (int i = 0; i <= 10; i += 2) runs 6 times: 0, 2, 4, 6, 8, 10. for (int i = 10; i > 0; i--) runs 10 times. for (int i = 5; i < 5; i++) runs 0 times.}}

Zero while less than ten: ten times, zero to nine. One while `i <= 10`: also ten times, one to ten. Two different ways to write ten iterations. Zero to ten, in steps of two: zero, two, four, six, eight, ten. That’s six times, not five. Including both ends adds one. Ten down to one: ten times. And five while less than five: zero times. The condition is false from the start.

A quick formula for counting: with less than, the count is the end minus the start, divided by the step. With less than or equal, add one. When in doubt, write out the first few values, as I did for the third one.

</details>

## Guided exercise 1 {: data-t="1549" }

### Exercise 1: a times table

{{picture 08-030-0 | Exercise 1: a times table. Create; Ask; Loop; Print; Test; A console app called TimesTable; "Which times table? and convert the answer to an int; A for loop from 1 to 10; "1x 7 line the numbers up with {i,2} and {i n,3}; Try 7, then 12. Do the columns still line up?}}

Time for guided exercise one: a times table. Create a console app called TimesTable. Ask which times table the user wants, and convert the answer to an int. Write a for loop that counts from one to ten. Inside it, print one line of the table. Use the alignment you learned in Chapter 6, comma two and comma three inside the braces, so the numbers line up in neat columns. Test it with seven, and then with 12. Do the columns still line up?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 08/TimesTable/Program.cs 1-8}}

Here’s one answer. Only a handful of lines. The loop runs i from one to ten, and each iteration prints one line, with i, n, and their product, i times n.

{{picture 08-032-0 | Exercise 1: one possible answer. Terminal, with 7 typed as the answer. Which times table? 7. Then ten lines, from 1 x 7 = 7 to 10 x 7 = 70, with the numbers lined up.}}

The real output for seven: one times seven is seven, all the way to ten times seven is 70 perfectly lined up. Ten lines of output from a three-line loop. And if you wanted the table up to a thousand, you’d change one number. That’s the power of loops. With 12, the biggest result is 120, which still fits in three characters, so the columns stay neat.

</details>

### Halfway check: four quick questions

{{picture 08-033-0 | Halfway check: four quick questions. 1. int n = 0; while (n < 3) { n++; } What is n afterwards? 2. Can a while loop's body run zero times? A do-while's? 3. What are the three parts of a for loop's first line? 4. for (int i = 2; i <= 10; i += 2) prints what?}}

Halfway check. Four quick questions. One. N starts at zero. `while (n < 3)`, then `n++`. What is n afterwards? Two. Can a while loop’s body run zero times? Can a do while loop’s body? Three. What are the three parts of a for loop’s first line? Four. A for loop from two, while i is at most ten, adding two each time. What does it print?

<details class="answer" markdown="1"><summary>Show the answer</summary>

The answers. One: three. The loop stops as soon as n reaches three. Two: a while loop’s body can run zero times, because the condition is checked first. A do while loop’s body always runs at least once. Three: the start, the condition, and the step, separated by semicolons. Four: two, four, six, eight, ten. The even numbers up to ten. If those felt comfortable, you’re in great shape for the second half of the chapter.

</details>

### Going further: a full times grid with headers

{{code 08/TimesGrid/Program.cs 1-17}}

If you finished exercise one quickly, here’s a harder version to study: a whole times grid, with a header row and a header column, like the ones printed in school books. First, the header row: a little gap, a vertical bar, then a loop that prints the column numbers, each four characters wide. Then a line of dashes, using new string from Chapter 6, with the width calculated from the size. Then the nested loops. Each row starts with its row number and a bar, and the inner loop fills in the products.

{{picture 08-035-0 | Going further: a full times grid with headers. Terminal. $ dotnet run; | 1 2 3 4 5 6; ----------------------------; 1 | 1 2 3 4 5 6; 2 | 2 4 6 8 10 12; 3 | 3 6 9 12 15 18; 4 | 4 8 12 16 20 24; 5 | 5 10 15 20 25 30; 6 | 6 12 18 24 30 36}}

The real output: a neat six by six grid. Change Size to 12 and you get the full 12 times table, perfectly aligned, with no other changes. Notice how a named constant controls the whole shape of the output.

## break and continue {: data-t="1787" }

### BreakContinue: skipping and stopping

{{code 08/BreakContinue/Program.cs 1-16}}

You’ve already met break, which leaves a loop immediately. Its partner is continue, which skips the rest of the current iteration, and jumps straight to the next one. Here’s a program called BreakContinue. A waiter is looking for a free table, checking tables one to ten. Table four is reserved. So: print a message, and continue. The rest of the body, including the occupied message, is skipped for table four, and the loop moves on to table five. Table seven is free. Print a message, and break.

The loop stops completely. Tables eight, nine, and ten are never checked, because there’s no need: we’ve found what we were looking for. And every other table prints occupied.

### BreakContinue, running

{{output 08/BreakContinue}}

The real output. Tables one to three are occupied. Table four: reserved, skipping, with no occupied line after it, thanks to continue. Five and six, occupied. Table seven: free, stopping the search. And then search finished, the line after the loop. Use break when you’ve found what you need, or when the user wants to stop. Use continue to skip items you’re not interested in. Both are useful, but use them sparingly. A loop with many breaks and continues becomes hard to follow, because the reader has to keep track of all the ways out.
