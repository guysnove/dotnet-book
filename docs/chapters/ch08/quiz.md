---
chapter: 8
---

# Quiz and summary for chapter 8

## Quiz

{{quiz}}

## What to remember

### What you learned in this chapter

{{picture 08-106-0 | What you learned in this chapter. while repeats while a condition is true; do-while runs at least once; for counts: start; condition; step; foreach visits every item in a collection; break leaves a loop; continue skips to the next iteration; Accumulators: create before, update inside, use after; Avoid infinite loops and off-by-one errors; test with 0, many}}

Let’s sum up. A while loop repeats while its condition is true, and a do while loop runs its body at least once. A for loop is built for counting, with a start, a condition, and a step on one line. A foreach loop visits every item in a collection, safely. Break leaves a loop, and continue skips to the next iteration. Accumulators collect results: create them before the loop, update them inside, and use them after.

And watch out for infinite loops and off-by-one errors, by testing every loop with zero, one, and many items. With decisions and loops, you can now write the logic of almost any program.

### Looking ahead: loops in disguise

{{code 08/LinqPreview/Program.cs 1-8}}

{{output 08/LinqPreview}}

Before we finish, a glimpse of the future. Once you understand loops, C# offers shortcuts for the most common ones. Here’s the total of three orders, calculated with a foreach loop and an accumulator, exactly as you learned in this chapter. And here’s the same total in one word: `orders.Sum`. Also Count and Max. These come from a part of .NET called LINQ, short for Language Integrated Query, which you’ll meet in Chapter 9 and use heavily with databases from Chapter 23. Inside, Sum is a loop with an accumulator, just like yours.

The real output: the same 45.10 both ways, plus a count of three and a maximum of 24 45. Why learn the long way first? Because when a shortcut doesn’t do what you expect, you need to understand the loop underneath. And many problems don’t fit a ready-made shortcut. You’ll also see loops inside web pages: in Chapter 20, a foreach written inside HTML will turn a list of tasks into rows of a table.

### Words to know from this chapter

{{picture 08-108-0 | Words to know from this chapter. Word Meaning; Loop Code that repeats while a condition is true; Iteration One trip through the loop's body; Counter A variable that counts iterations, like i; Accumulator A variable that collects a result: total, count, biggest Infinite loop A loop whose condition never becomes false Off-by-one error A loop that runs one time too many or too few break continue Leave the loop skip to the next iteration; Nested loop A loop inside another loop}}

And the key words from this chapter. A loop: code that repeats while a condition is true. An iteration: one trip through the body. A counter: a variable that counts iterations. An accumulator: a variable that collects a result. An infinite loop: one whose condition never becomes false. An off-by-one error: one iteration too many or too few. Break and continue: leave the loop, or skip to the next iteration. And a nested loop: a loop inside a loop.

