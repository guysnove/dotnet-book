---
chapter: 6
lesson: 3
---

# Arithmetic and rounding

## Arithmetic {: data-t="1613" }

### Arithmetic operators

| Operator | Meaning | Example | Result |
| --- | --- | --- | --- |
| `+` | Add | `7 + 2` | 9 |
| `-` | Subtract | `7 - 2` | 5 |
| `*` | Multiply | `7 * 2` | 14 |
| `/` | Divide | `7 / 2` | 3 (!) |
| `%` | Remainder (“modulo”) | `7 % 2` | 1 |

Now let’s calculate. C# has five arithmetic operators. An operator is a symbol that does something with values. Plus adds. Minus subtracts. Multiplication uses a star, an asterisk, not the letter x, because x could be a variable’s name. Division uses a forward slash. And look at the result. Seven divided by two is three? Not three and a half? That’s not a typo. It’s one of the biggest surprises in programming, and we’ll look at it closely in a moment.

And the percent sign is the remainder operator, also called modulo. `7 % 2` means: divide seven by two, and give me what’s left over. Two goes into seven three times, which makes six, with one left over. So the answer is one. It sounds obscure, but it’s surprisingly useful.

### Arithmetic: the operators in action

{{code 06/Arithmetic/Program.cs 1-12}}

Here’s a program called Arithmetic, which tries every operator. Lines 2 to 6 print the results of the five operators, using seven and two. Line 7 divides 7.0 by two. Notice the point zero. And lines 9 to 12 use division and remainder together, to turn a number of minutes into hours and minutes.

{{picture 06-027-0 | Arithmetic: the operators in action. Text in a terminal window. The text of the lesson describes it.}}

Here’s the real output. Nine, five, 14. Then three, for seven divided by two. One, for the remainder. Then 3.5, for 7.0 divided by two. And 135 minutes is two hours, 15 minutes. Let’s understand each of these.

## Integer division {: data-t="1731" }

### Integer division: whole numbers in, whole number out

<div class="pair" markdown="1">
<div markdown="1">

**int / int: the answer is cut to a whole number**

````csharp
7 / 2    // 3
1 / 3    // 0
-7 / 2   // -3
// The decimals are thrown away, not rounded.
````

</div>
<div markdown="1">

**double / int: if either side has decimals, so does the answer**

````csharp
7.0 / 2        // 3.5
1.0 / 3        // 0.333…
(double)7 / 2  // 3.5
````

</div>
</div>

The rule: if both numbers are whole numbers, the result is a whole number.

Here’s the rule that explains seven divided by two giving three. It’s called integer division. When both numbers are ints, whole numbers, C# does whole-number division, and the result is also an int. Since an int can’t hold three and a half, the decimal part is simply thrown away. Not rounded: thrown away. So seven divided by two is three. One divided by three is zero. And minus seven divided by two is minus three, because the decimals are cut off towards zero. I ran that last one, and it really prints minus three.

If either number has decimal places, the division is done with decimals, and the result has them too. So 7.0 divided by two is 3.5. You can also convert a whole number on purpose, with a cast, which you’ll meet later in this chapter. This catches out experienced programmers, not just beginners. A program that calculates an average, or a percentage, using ints, will quietly give the wrong answer. No error, no warning, just a wrong number. So whenever you see a division, ask yourself: are both sides whole numbers? And is that what I want?

### Where the remainder operator % is useful

| Use of `%` | How it works |
| --- | --- |
| **Splitting units** | 135 minutes: `135 / 60` = 2 hours, `135 % 60` = 15 minutes |
| **Even or odd?** | `n % 2` is 0 for even numbers and 1 for odd numbers (`8 % 2` = 0) |
| **Every Nth item** | `n % 3 == 0` is true for 3, 6, 9… (colour every third table row) |
| **Going round in a circle** | Hours on a clock: `(22 + 5) % 24` = 3, so 5 hours after 22:00 is 03:00 |

Integer division and the remainder work beautifully together. Here are four common uses of the remainder operator. Splitting units. 135 divided by 60 is two, the whole hours. And `135 % 60` is 15 the minutes left over. That’s exactly what our program did. The same idea turns seconds into minutes, or cents into euros and cents. Even or odd. A `number % 2` is zero if the number is even, and one if it’s odd. `8 % 2` is zero, so eight is even. Every Nth item.

`number % 3 == 0` is true for three, six, nine, and so on. Web pages use this idea to colour every other row of a table, or to start a new row of products every four items. And going round in a circle, like a clock. 22 plus five is 27, and `27 % 24` is three. So five hours after ten in the evening is three in the morning. The remainder wraps the number back round.

## Order of operations {: data-t="1898" }

### Which part is worked out first?

{{code 06/Arithmetic/Program.cs 14-15}}

{{output 06/Arithmetic}}

When an expression has several operators, which one goes first? C# follows the same rules you learned in maths at school. Two plus three times four. Multiplication comes before addition, so three times four is done first, giving 12, and then two is added. The answer is 14 not 20. If you want the addition first, use brackets. Two plus three, in brackets, times four, is five times four, which is 20. And the real output confirms it: 14 and 20.

The full rule is: brackets first, then multiplication, division, and remainder, from left to right, then addition and subtraction, from left to right. But you don’t need to memorise it. Here’s a professional tip: if you’re not sure, add brackets. They never hurt, and they make your intention clear to anyone reading the code.

### Practice: predict the output

{{code 06/Predict/Program.cs 1-8}}

Here’s a prediction exercise, to test everything about operators so far. A is ten, and b is four. Predict each of the six lines of output. Watch out for integer division, the remainder, brackets, and strings.

{{ask ch6-predict}}

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 06/Predict/Program.cs 1-8}}

Line 3: ten divided by four, both ints. Integer division: two, not 2.5. Line 4: `10 % 4`. Four goes into ten twice, which is eight, leaving two. Line 5: b is cast to a double first, so the division keeps its decimals: 2.5. The cast applies only to b, and that’s enough. Line 6: multiplication first. Four times two is eight, plus ten is 18. Line 7: the string a, plus ten, gives the string a ten, then plus four gives a 104. Joining, not adding, because the first thing was a string. And line 8: is a greater than b? True. Is b greater than five? False. True and false is false.

{{output 06/Predict}}

Here’s the real output, confirming all six. Two, two, 2.5, 18 a 104 and False. If you got all six, you really understand operators.

</details>

### Shortcuts: compound assignment, ++ and --

{{code 06/Arithmetic/Program.cs 17-22}}

{{output 06/Arithmetic}}

Changing a variable based on its own value is so common that C# has shortcuts for it. Score starts at ten. `score += 5` means that score becomes score plus five. Now it’s 15. This is called compound assignment. `score -= 2`: now 13. `score *= 2`: now 26. There’s also `/=` and `%=`. And `score++` adds exactly one. Now 27. There’s also `--`, which subtracts one. Adding one to something is called incrementing, and subtracting one is decrementing.

You’ll use `++` all the time in Chapter 8, for counting in loops. The real output: `score = 27`. Exactly as we worked out.

### X++ Or ++X?

{{code 06/PlusPlus/Program.cs 1-8}}

{{output 06/PlusPlus}}

You’ll see `++` written in two ways: after the variable, and before it. On a line of its own, they do exactly the same thing. They only differ when used inside a bigger expression. Here’s a real test. `a++`, with the plus signs after, is called post-increment. It gives you the old value first, and then adds one. So b gets five, and then a becomes six. `++` c, with the plus signs before, is pre-increment.

It adds one first, and then gives you the new value. So c becomes six, and d gets six. The real output confirms it. A six, b five. C six, d six. My advice: avoid using `PlusPlus` inside bigger expressions. Put it on its own line, where the two forms are identical, and nobody has to think about it. Clear code beats clever code.

## Guided exercise 1 {: data-t="2193" }

### Exercise 1: temperature converter

1. **Create** a console app called TempConverter.
2. **Ask** `"Temperature in Celsius: "` and read the answer.
3. **Convert:** `double celsius = double.Parse(Console.ReadLine() ?? "0");`
4. **Calculate:** Fahrenheit = Celsius × 9 / 5 + 32.
5. **Print** “21.5 C = 70.7 F” with one decimal place: `{fahrenheit:F1}`.

Time for your first guided exercise. You’ll write a temperature converter, from Celsius to Fahrenheit. Create a console app called TempConverter. Ask the user for a temperature in Celsius. The answer is text, so you need to turn it into a number. I’ll explain this line properly later in the chapter. For now, type it exactly as shown: double `celsius = double.Parse`, and inside the brackets, `Console.ReadLine`, two question marks, and zero in quotes. Calculate Fahrenheit, using the formula: Celsius times nine, divided by five, plus 32. Store it in a double variable called fahrenheit.

And print the result with one decimal place. Inside the curly braces, after the variable name, put a colon and F one. That’s a format, which you’ll learn about later too.

[Write it here and check it](practice.md#temp-converter){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

Test it with zero, which should give 32 and 100, which should give 212.

{{code 06/TempConverter/Program.cs 1-7}}

Here’s one possible answer. The question, and the conversion of the answer into a double. The formula. Celsius times nine, divided by five, plus 32. Because celsius is a double, the whole calculation is done with decimals. And the output, with F one for one decimal place.

{{picture 06-037-2 | Exercise 1, running, and a trap. Terminal real output; $ dotnet run; Temperature in Celsius: 0 C = 32.0 F; 21.5 = 70.7 F; # the same formula, written as 9 / 5 celsius + 32}}

Here’s a real run. 21.5 Celsius is 70.7 Fahrenheit. Correct. Now, a trap. Many people write the formula the other way round: nine divided by five, times celsius, plus 32. In maths, that’s the same thing. But I tested it, and with 21.5, it gives 53.5. Wrong! Can you see why? Nine divided by five is done first, and both are ints. So it’s integer division: 1.8 becomes just one. Then one times 21.5, plus 32 is 53.5.

In the first version, celsius times nine came first, which made a double, so the division kept its decimals. The fix is to write 9.0, divided by five. This is exactly the kind of bug that integer division causes, and why you should always test with values where you know the right answer.

</details>

### Halfway check: four quick questions

We’re about halfway through the chapter. Let’s check what’s stuck so far, with four quick questions. Question one. Which of these three lines is wrong? Int `n = 5`. `n = 6`. Int `n = 7`. Question two. What type is the literal 4.0? And 4.0 m? Question three. What is 20 divided by six, with ints? And `20 % 6`? Question four. X is three. After `x *= 2`, and then `x++`, what is x?

{{ask ch6-halfway}}

<details class="answer" markdown="1"><summary>Show the answer</summary>

The answers. One: the third line is wrong, because n is declared twice. The second line is fine; it just assigns a new value. Two: 4.0 is a double, and 4.0 m is a decimal. Three: 20 divided by six is three, with integer division, and `20 % 6` is two, because three sixes are 18, leaving two. Four: three times two is six, plus one is seven. If any of these tripped you up, go back to that section before continuing. The second half of the chapter builds on all of them.

</details>

## Guided exercise 2 {: data-t="2482" }

### Exercise 2: seconds to hours, minutes and seconds

1. **Create** a console app called TimeSplitter.
2. **Ask** `"Number of seconds: "` and convert with `int.Parse(Console.ReadLine() ?? "0")`.
3. **Hours:** use `/` with 3600 (seconds in an hour).
4. **Minutes and seconds:** use `%` and `/` together.
5. **Print** “7384 s = 2 h 3 min 4 s”.

Guided exercise two practises integer division and the remainder together. You’ll turn a number of seconds into hours, minutes, and seconds. Create a console app called TimeSplitter. Ask for a number of seconds, and convert the answer with `int.Parse`, the whole-number version of what you used in exercise one. Work out the hours, using division by 3600 the number of seconds in an hour. Work out the minutes and seconds left over, using the remainder operator, and division. This is the tricky part. Think about it step by step. And print it in this format. 7384 seconds should be two hours, three minutes, and four seconds.

[Write it here and check it](practice.md#time-splitter){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 06/TimeSplitter/Program.cs 1-9}}

{{output 06/TimeSplitter}}

Here’s one answer. Hours: total divided by 3,600. 7384 divided by 3600 is two, with integer division. Minutes: total, percent 3600 gives the seconds left over after the whole hours: 184. Then divide by 60: three minutes. Remainder and division have the same priority, so they’re done from left to right, which is what we want here. Seconds: `total % 60`. Whatever doesn’t fit into a whole minute. Four. And the real output: two hours, three minutes, four seconds. If you got this, you’ve really understood integer division. Programs that display times, durations, and countdowns all use exactly this technique.

</details>

## Debugging a calculation {: data-t="2615" }

### Finding a wrong answer: print the steps

{{code 06/Average/Program.cs 1-13}}

Here’s a debugging technique you can use right now. When a calculation gives the wrong answer, print the intermediate values, one step at a time, to find where it goes wrong. This program calculates the average of three scores: seven, eight, and eight. The correct average is 7.67. Step one: add up the scores, and print the sum. Step two: divide by three, and store the result in a double, which can hold decimals. So it should be fine. Shouldn’t it?

And lines 12 and 13 do the same division a second time, but by 3.0 instead of three. Let’s see what all three lines print.

{{output 06/Average}}

The real output says the sum is 23. Correct. But the average is seven. Wrong! Because we printed both steps, we know the sum is fine, so the bug must be in the division. And now you can see it: sum is an int, and three is an int. So it’s integer division, giving seven, and only then is seven stored in the double. Storing the result in a double doesn’t help. The decimals were already lost.

The fixed version divides by 3.0. Now it’s a double division, giving 7.66 repeating, printed as 7.67 with F two. Printing intermediate values like this is the simplest form of debugging, and professional developers still use it every day. In Chapter 10, you’ll learn to use the debugger, which lets you pause a program and look at every variable without changing the code.

## double vs. decimal {: data-t="2726" }

### Money: why 0.1 + 0.2 is a problem

{{code 06/Money/Program.cs 1-7}}

{{output 06/Money}}

Now, the promised explanation of why money uses decimal. Here’s a program called Money. It adds 0.1 and 0.2, once as doubles, and once as decimals. Line 2 adds them as doubles. Line 3 adds them as decimals, with the m suffix. Lines 4 and 5 print both results. And lines 6 and 7 ask: is the result exactly 0.3? The `==` sign means: are these equal? You’ll learn more about it shortly. Here’s the real output, and it surprises everyone. As a double, 0.1 plus 0.2 is 0.30000000000000004. Not exactly 0.3!

And so the question, is it exactly 0.3, gets the answer False. As a decimal, it’s exactly 0.3, and the answer is True.

### Why the difference?

| `double` | `decimal` |
| --- | --- |
| Stores numbers in binary (base 2) | Stores numbers in base 10 |
| 0.1 can’t be written exactly in binary | 0.1 is stored exactly |
| Like 1/3 = 0.3333… in decimal | Matches how people write money |
| Tiny errors, very fast | Exact, a little slower |
| Fine for measurements, science, graphics | Use for prices, balances, totals |

A rounding error of 0.00000000000000004 per sale adds up across millions of sales.

Why does this happen? A double stores numbers in binary, base two, because that’s what processors are built for. And here’s the problem: 0.1 can’t be written exactly in binary. It’s like trying to write one third in our normal decimal numbers: 0.333…, forever. You have to stop somewhere, so there’s a tiny error. That makes doubles very fast, and fine for things like measurements, science, and graphics, where a tiny error doesn’t matter.

A decimal stores numbers in base ten, the way people write them. So 0.1 is stored exactly. It’s a little slower, but for money, exactness matters more than speed. A tiny error might seem harmless. But a bank or a shop processes millions of transactions, and customers and tax authorities expect every cent to be right. So the rule is simple, and every professional C# developer follows it: money is always decimal. The TaskFlow project doesn’t handle money, but you’ll use decimal for prices in the case study, and later for shop examples.

{{sim money}}
