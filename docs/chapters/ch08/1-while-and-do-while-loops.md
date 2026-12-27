---
chapter: 8
lesson: 1
---

# while and do-while loops

## Doing things many times {: data-t="100" }

### Where we’re heading: a till for a whole day

{{picture 08-002-0 | Where we’re heading: a till for a whole day. Terminal real output (answers typed after each prompt); $ dotnet run; Customer 1: coffees: 3; cakes: 2; Order: EUR 14.10 (takings so far: EUR 14.10); Customer 2: coffees: x; Please type a whole number of or more. coffees: 1; cakes: 0; Order: EUR 2.20 (takings so far: EUR 16.30); === End of day ===; Customers: 3; Sold: 10 coffees, 5 cakes; Takings: EUR 40.75; Average order: EUR 13.58 Biggest: EUR 24.45}}

Here’s where we’re heading: this chapter’s case study. Until now, Sunny Café’s till served one customer, and then the program ended. This version stays open all day. It serves customer one: three coffees and two cakes. Then customer two. Look: the barista typed x by mistake, and the till simply asked again. No stopping, no crash. Then a third customer, which I’ve cut here to save space. And when the barista types close, the till prints an end-of-day report: three customers, ten coffees and five cakes sold, 40.75 euros taken, the average order, and the biggest order. To build this, the program has to repeat things: repeat for every customer, repeat a question until it’s answered properly, and keep running totals. That’s exactly what loops do.

### Life without loops

<div class="pair" markdown="1">
<div markdown="1">

**Without a loop: one line per repetition**

````csharp
Console.WriteLine(1);
Console.WriteLine(2);
Console.WriteLine(3);
// … 97 more lines …
Console.WriteLine(100);
````

</div>
<div markdown="1">

**With a loop: the same work, any number of times**

````csharp
for (int i = 1; i <= 100; i++)
{
    Console.WriteLine(i);
}
````

</div>
</div>

To see why loops matter, imagine printing the numbers from one to a hundred, with only what you know so far. You’d need a hundred WriteLine statements. A hundred lines of almost identical code. And if someone asked for a thousand, you’d need a thousand. If the number came from the user, you couldn’t do it at all, because you don’t know in advance how many lines to write. With a loop, it’s four lines, and it works for a hundred, a thousand, or a number the user types. Don’t worry about the details of this code yet. By the end of this section, you’ll be able to read every part of it.

The idea to hold on to is this: a loop lets you write an instruction once, and have the computer repeat it as many times as needed.

### You already think in loops

| In daily life | Which loop it is |
| --- | --- |
| **Stirring a coffee** | Keep stirring while the sugar hasn’t dissolved: a while loop |
| **Climbing stairs** | Repeat “step up” for each of the 12 steps: a for loop |
| **Checking your post** | For each letter: open it, read it, sort it: a foreach loop |
| **Tasting the soup** | Taste, add salt, and taste again until it’s right: a do-while loop |

Before the code, here’s something reassuring: you already think in loops, every day. The four loops in this chapter match four everyday situations. Stirring a coffee: you keep stirring while the sugar hasn’t dissolved. You don’t know in advance how many stirs it’ll take. That’s a while loop. Climbing stairs: you repeat one step for each of the 12 steps. You know the count before you start. That’s a for loop. Checking your post: for each letter, open it, read it, and sort it.

You do the same thing to every item in a pile. That’s a foreach loop. And tasting soup: you taste, add salt, and taste again, until it’s right. You always taste at least once. That’s a do while loop. Keep these four pictures in mind. When you meet a new problem, ask: which of these situations is it like? The answer usually tells you which loop to use.

### Loops are everywhere in web applications

| In a web app | What the loop does |
| --- | --- |
| **Showing a list** | One loop turns 50 tasks into 50 rows on the TaskFlow page |
| **Adding up an order** | Loop over every line of a shopping basket to find the total |
| **Checking a form** | Loop over every field and collect all the error messages |
| **The server itself** | A web server is a loop: wait for a request, answer it, repeat |

Loops aren’t just for console programs. Here’s where they appear in web applications. Showing a list. When TaskFlow shows 50 tasks, one loop produces 50 rows of HTML, one per task. Adding up an order. A shop loops over every line in your basket to calculate the total. Checking a form. The server loops over the fields, and collects every error message to show you together. And the server itself. Remember HelloServer from Chapter 2? Inside, a web server is a loop: wait for a request, answer it, and go back to waiting, for as long as it’s running. That’s why it keeps going until you press Ctrl + C.

### A loop goes round and round

{{picture 08-006-0 | A loop goes round and round. Check the condition true or false? false; Run the body; the statements inside the loop; Carry on after the loop; when the condition is false}}

Here’s the idea of a loop as a picture. First, the program checks a condition, exactly like the conditions in Chapter 7. True or false? If it’s true, it runs the body of the loop: the statements inside it. And then, instead of carrying on downwards, it goes back up and checks the condition again. As long as the condition stays true, it keeps going round. Each time round is called an iteration. When the condition finally becomes false, the loop ends, and the program carries on with whatever comes after it.

Notice the difference from an if: an if checks once and runs its block at most once. A loop checks again and again, and can run its block many times.

### Four questions to ask before writing any loop

1. **What repeats?** That’s the body of the loop.
2. **When does it stop?** That’s the condition (or the break).
3. **What changes each time?** Something must change, or it never stops.
4. **What must be remembered?** Those are your accumulators: totals, counts, the biggest.

Before we write our first loop, here are four questions that will help you design any loop. Experienced programmers ask them almost without thinking. What repeats? That becomes the body of the loop. For the day till, it’s serving one customer. When does it stop? That becomes the condition, or a break. For the till: when the barista types close. What changes each time? Something must change, or the loop can never stop. For the till, it’s the customer, and the answer typed.

And what must be remembered from one time round to the next? Those become your accumulators: the number of customers, the takings, the biggest order. If you can answer these four questions, writing the loop is usually straightforward. If you can’t, you’re not ready to code yet. Think a little more first.

## while loops {: data-t="451" }

### Countdown: your first while loop

{{code 08/Countdown/Program.cs 1-10}}

Here’s that picture as a real program, called Countdown. Line 2 creates a variable, seconds, starting at five. Line 4 is the loop. The word while, and a condition in brackets: seconds greater than zero. It looks just like an if. The difference is what happens after the block. The body prints the number of seconds, and then line 7 takes one away. That line is essential. It changes the variable that the condition depends on, so that eventually, the condition becomes false. Without it, the loop would never end. And line 10 runs once the loop has finished.

{{picture 08-009-0 | Countdown: your first while loop. Text in a terminal window. The text of the lesson describes it.}}

Here’s the real output: five, four, three, two, one, and coffee’s ready. Let’s trace it. Seconds is five: five is greater than zero, so print five, then seconds becomes four. Check again: four is greater than zero, print four. And so on, until seconds becomes zero. Zero is not greater than zero, so the loop stops, and the last line runs. Five iterations, then done.

### Tracing the loop, one iteration at a time

| Iteration | seconds before | seconds > 0 ? | Prints | seconds after |
| --- | --- | --- | --- | --- |
| 1 | 5 | true | 5... | 4 |
| 2 | 4 | true | 4... | 3 |
| 3 | 3 | true | 3... | 2 |
| 4 | 2 | true | 2... | 1 |
| 5 | 1 | true | 1... | 0 |
| (end) | 0 | false | loop ends |  |

Tracing a loop like this, in a table, is one of the best ways to understand exactly what it does. Professional developers do this on paper when a loop confuses them. Iteration one: seconds is five, the condition is true, print five, seconds becomes four. Iterations two, three, and four work the same way. Iteration five: seconds is one, still true, print one, seconds becomes zero. And then the check happens once more. Zero greater than zero is false, so the loop ends.

Notice that the condition was checked six times, but the body ran only five times. The final check, the one that’s false, is what stops the loop. Keep that in mind when you count iterations.

### Practice: trace this loop

{{code 08/TraceDoubling/Program.cs 1-8}}

Your turn to trace a loop. `x` starts at 1. While `x` is less than 20, `x` doubles, and `steps` goes up by one. What are x and steps when the loop ends? Make a table like the last one: x before, the condition, x after.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 08/TraceDoubling/Program.cs 1-8}}

{{output 08/TraceDoubling}}

Let’s trace it. x is one: less than 20, so x becomes two, steps one. x is two: x becomes four, steps two. Four becomes eight, steps three. Eight becomes 16, steps four. 16 is still less than 20, so x becomes 32, steps five. Now x is 32, which is not less than 20, so the loop ends. The real output says the same: x is 32, and steps is 5. Notice that x ended up well past 20.

A while loop only checks its condition at the top, so the last iteration can overshoot. That’s a detail that often matters.

</details>

### AskUntilValid: the till asks again

{{code 08/AskUntilValid/Program.cs 1-14}}

Now the promise from Chapter 7: asking again until the answer is valid. Here’s a program called AskUntilValid. Line 2 declares coffees without a value. The loop will fill it in. Line 4 says `while (true)`. The condition is always true, so this loop would go on forever, unless something inside it stops it. This pattern is very common for input loops, and it’s perfectly safe, as long as there’s a way out. Inside: ask the question, and check the answer. TryParse must succeed, and the number must be from 0 to 20.

If both are true, line 9 runs: `break`. It means: leave this loop immediately, and continue after it. That’s the way out. If the answer wasn’t valid, the if block is skipped, line 11 prints a message, and the loop goes round again, asking the same question. And only when the loop has finished, which means a valid number has been typed, does line 14 use it. Compare this with Chapter 7, where the program stopped on bad input. Now it’s patient.

### AskUntilValid, running

{{picture 08-013-0 | AskUntilValid, running. Terminal real output (answers typed: two, 50, -1, 3); $ dotnet run; How many coffees two; Please enter a whole number from 0 to 20. How many coffees (0-20)? 50; Please enter a whole number from 0 to 20. How many coffees (0-20)? -1; Please enter a whole number from 0 to 20. How many coffees (0-20)? 3; OK: 3 coffee(s), EUR 6.60}}

Here’s a real run, with three bad answers in a row. The word two: not a number, ask again. 50: a number, but too big, ask again. Minus one: too small, ask again. And finally three: valid. The loop breaks, and the order is confirmed at 6.60. This is exactly how good software behaves: it’s patient with people, and it never accepts nonsense. You’ll write this ask-until-valid pattern many times. In Chapter 9, you’ll put it inside a method, so you can reuse it with one line, wherever you need a number.

### The same pattern with do-while

{{code 08/DoWhileInput/Program.cs 1-15}}

There’s more than one way to write an ask-until-valid loop. Here’s the same idea written with a do while loop, which you’ll meet properly in a moment. It’s here so you can compare the two shapes. A bool called valid records whether the answer was acceptable. Notice the pattern after TryParse: age is between zero and 120. Because and stops early, the range is only checked if TryParse succeeded. If it wasn’t valid, a message.

And the loop repeats while the answer is not valid. Because the check is at the bottom, the question is always asked at least once, which is exactly what we want. There’s no break here. The condition does all the work.

### DoWhileInput, running

{{picture 08-015-0 | DoWhileInput, running. Terminal real output (typed: abc, 150, 29); $ dotnet run; Your age: abc; Please enter an age from 0 to 120. Your age: 150; Please enter an age from 0 to 120. Your age: 29; Thanks! In 10 years be 39.}}

The real run: abc and 150 are refused, 29 is accepted, and the program calculates that in ten years you’ll be 39. Which version is better: while true with break, or do while? Both are correct and common. Choose whichever you find easier to read. Many developers like do while here because the loop’s exit condition is written in one place, at the bottom.

## do-while loops {: data-t="875" }

### while or do-while?

<div class="pair" markdown="1">
<div markdown="1">

**while checks first: it may run zero times**

````csharp
while (condition)
{
    …
}
````

</div>
<div markdown="1">

**do-while runs first, then checks: at least once**

````csharp
do
{
    …
} while (condition);
````

</div>
</div>

There’s a second kind of loop, which is a small twist on while. A while loop checks its condition first. If the condition is false right at the start, the body never runs at all. Zero times. A do while loop runs the body first, and checks the condition at the end. So the body always runs at least once. Notice the shape: the word do, the block, and then while with the condition, after the closing brace, followed by a semicolon. That semicolon is required here, and it’s the only loop where it is.

### MenuLoop: a menu that keeps coming back

{{code 08/MenuLoop/Program.cs 1-16}}

When is at least once useful? A menu is the classic example. You always want to show it once, and then keep showing it until the user chooses to quit. Here’s MenuSwitch from Chapter 7, wrapped in a do while loop. Line 2 declares choice outside the loop. That’s important: the condition at the bottom needs to use it, and a variable declared inside the block would no longer exist down there. You learned about this scope rule in Chapter 6. Inside the do block: print the menu, read the choice, and handle it with the switch statement you already know.

{{code 08/MenuLoop/Program.cs 11-26}}

And the last line: while choice is not zero. If the user typed anything other than zero, go round again and show the menu. Typing zero ends the loop.

### MenuLoop, running

{{picture 08-019-0 | MenuLoop, running. Terminal real output (choices typed: 1, 7, 0); $ dotnet run; 1) Show menu) 2) Opening hours Quit; Choose: 1; Coffee 2.20 Cake 3.75 Tea 1.80; 1) Show menu 2) Opening hours Quit; Choose: 7; Unknown option: 7; 1) Show 2) Opening hours Quit; Choose: 0; Goodbye!}}

A real run. The menu appears, and I choose one: the prices are shown, and the menu comes back. I choose seven: unknown option, and the menu comes back again. Then zero: goodbye, and the program ends, because the condition, choice is not zero, is now false. In practice, do while is used much less often than while and for. But for menus, and for anything that must happen at least once, it’s exactly right.
