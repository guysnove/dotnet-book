---
title: Home
hide: [navigation, toc]
---

<div class="hero" markdown="1">

# Learn C# by running it, right here

This free book starts from zero and ends with TaskFlow, a complete web application. This is a real program. Change the text, then run it.
{ .lead }

<pre id="first-program">
Console.Write("What is your name? ");
string name = Console.ReadLine() ?? "";

Console.WriteLine($"Hello, {name}! This program runs in your browser.");

for (int cup = 1; cup <= 3; cup++)
{
    Console.WriteLine($"Coffee number {cup} is ready.");
}
</pre>

<a class="btn" id="start" href="chapters/ch01/">Start with chapter 1</a>

</div>

## How to use this book { #how }

- **Run the C# programs on the page.** You can change them, and answer the questions they ask. You do not need to install anything for this.
- **Step through a program.** You see which line runs next, and how each variable changes.
- **Change the web pages** in chapters 11 to 15, and see the result at once.
- **Try each exercise first.** The answers stay closed until you open them.
- **Choose your own path.** The [learning graph](learning-graph.md) shows what to learn before each idea.
- **Stuck?** Look at the [common questions](questions.md), such as “What does this error mean?”
- **Take the quiz** at the end of each chapter. [Your review](review.md) then shows which questions to repeat.

From chapter 16 on, you build web servers. Those programs need a real computer, so you run them on your own. The lessons show the real results.

## Chapters { #chapters }

{{contents}}

Your progress is saved only in this browser. Nothing is sent anywhere.
{ .small }
