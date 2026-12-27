---
chapter: 7
lesson: 3
---

# Checking what people type

## Validating input {: data-t="1845" }

### SafeNumber: checking input instead of crashing

{{code 07/SafeNumber/Program.cs 1-17}}

Now, the fix for Chapter 6’s crash. In Chapter 6, you met TryParse, which returns true or false instead of crashing. With if, we can finally act on that answer. Here’s a program called SafeNumber. Line 3 reads the answer, as text. Line 5 is the important one. Read it from the inside out. `int.TryParse` tries to convert the text. If it works, it returns true, and the number goes into a new variable called coffees.

If it fails, it returns false. The exclamation mark in front flips the answer. So the whole condition means: if the text is not a valid whole number. In that case, line 7 prints a friendly message, which even shows the user what they typed. And line 8 says `return`. In a program with top-level statements, return means: stop the program here. Nothing below it runs. Line 11 is a second check. The text was a number, but is it a sensible number? Less than zero, or more than 20 is refused. Checking that a value is within allowed limits is called a range check.

And only if both checks pass do we reach line 17, and use the number. Notice the shape of this program. Each problem is dealt with first, and the program stops early. The normal, happy path is left at the bottom, not nested inside several ifs. These early checks are often called guard clauses, because they guard the code below them.

### SafeNumber, tested with good and bad input

{{picture 07-036-0 | SafeNumber, tested with good and bad input. Terminal - real output (four separate runs); $ dotnet run; How many coffees? 3; OK: 3 coffee(s), EUR 6.60; $ dotnet run; How many coffees? three; Sorry, "three" is not a whole number. $ dotnet run; How many coffees? 50; Please order between 0 and 20 coffees. dotnet run; How many coffees? Sorry, "" is not a whole number.}}

Four real runs. Three coffees: everything is fine, 6.60. The word three: not a whole number, and the program says so politely. No crash. 50: a valid number, but outside the allowed range. And just pressing enter, which crashed CafeBill in Chapter 6. Now it gets a polite message too. This is input validation, and it’s one of the most important habits in all of programming, especially on the web, where anyone in the world can send your application anything at all. The rule is: never trust input. Check it, and decide what to do when it’s wrong.

### On the web: never trust the browser

| Checks in the browser | Checks on the server |
|---|---|
| JavaScript and HTML attributes (Chapters 12 and 15) | C# in ASP.NET Core (Chapters 19 and 27) |
| Fast, friendly feedback while typing | Run on every request, always |
| Easy to switch off or bypass | Can’t be bypassed by the user |
| A convenience, not protection | This is the real protection |

Input validation becomes even more important when you move to the web, so here’s a preview of a rule you’ll hear many times in this book. Web pages can check input in the browser, with HTML and JavaScript, which you’ll learn in Chapters 12 and 15. That gives fast, friendly feedback while the user types. But the browser is on the user’s computer. Anyone can switch those checks off, or send a request to your server without using your page at all.

So the server must always check everything again, in C#, with exactly the kind of guard clauses you’ve just written. That’s the real protection. In Chapter 19, ASP.NET Core will help you validate form data, and in Chapter 27, on security, you’ll see what can go wrong when a server trusts its input. The habit you’re building today, never trust input, is one of the most important habits in web development.

### Why not just ask again?

> **Stopping with a message is better than crashing. Asking again is better still, and needs a loop.** In Chapter 8 you’ll wrap this check in a loop, so the till keeps asking until it gets a valid number.

You might be thinking: stopping the whole program because of one typo is a bit harsh. A real till would just ask again. You’re right. Stopping with a clear message is much better than crashing. But asking again is better still. To ask again, the program has to go back up and repeat the question, possibly several times, until the answer is valid. That’s a loop, and loops are exactly what Chapter 8 is about.

In Chapter 8, you’ll wrap this exact check in a loop, and the till will keep asking until it gets a valid number. So everything you write in this chapter will be reused there. Decisions and loops always work together.

## Guided exercise 2 {: data-t="2121" }

### Exercise 2: weather advice

1. **Create** a console app called WeatherAdvice.
2. **Validate** with `double.TryParse`. Print a message and return if it fails.
3. **Four ranges:** below 0 freezing, below 15 cold, below 25 pleasant, otherwise hot.
4. **Order:** use an else-if chain, lowest first.
5. **Test the boundaries:** -3, 0, 14.9, 15, 30, and the word “warm”.

Guided exercise two puts validation and else if together. Create a console app called WeatherAdvice. Ask for a temperature, and validate it with `double.TryParse`, so decimals are allowed. If it fails, print a message and return. Then give advice for four ranges: below zero is freezing. Below 15 is cold. Below 25 is pleasant. And anything else is hot. Use an else if chain. This time, the ranges go upwards, so check the lowest one first. Think about why that works. And test the boundaries: minus three, zero, 14.9, 15, 30, and the word warm. Before running each one, predict the answer.

[Write it here and check it](practice.md#weather-advice){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

Here’s one answer. The guard clause: if the text isn’t a number, say so and stop.

{{code 07/WeatherAdvice/Program.cs 1-16}}

{{code 07/WeatherAdvice/Program.cs 8-23}}

And the chain. Below zero first. Then below 15: by now we know it’s not below zero, so this means zero up to just under 15. Then below 25. And else, 25 or more. Because each condition is a less-than, checking the lowest first gives the right answer. If the conditions were greater-than, you’d check the highest first, like the grades.

{{picture 07-042-0 | Exercise 2, tested at the boundaries. Terminal - real output (six separate runs; questions shortened); dotnet run # -3; Freezing! Stay inside with a hot chocolate. $ dotnet run # 0; Cold. Take a warm coat. dotnet run # 14.9; Cold. Take a warm coat. dotnet run # 15; Pleasant. A Light jacket is enough. $ dotnet run # 30; Hot! Drink plenty of water. $ dotnet run # warm; Please type a number.}}

The real results. Minus three: freezing. Zero: cold, not freezing, because zero is not below zero. Is that what the exercise intended? It said below zero is freezing, so yes. But this is exactly the kind of question you should ask a real customer: does zero count as freezing? Boundaries need to be agreed, not guessed. 14.9: cold. 15: pleasant. The boundary works. 30: hot. And the word warm: please type a number. All six behave as designed.

</details>

## switch {: data-t="2267" }

### MenuSwitch: choosing by exact value

{{code 07/MenuSwitch/Program.cs 6-21}}

When you’re comparing one value against a list of exact possibilities, like menu options, an else if chain gets repetitive: `if (choice == 1)`, `else if (choice == 2)`, and so on. C# has a neater tool for this: the switch statement. Here’s a program called MenuSwitch. Line 6: switch, and in brackets, the value to look at: choice. Then a list of cases. Each one is the word `case`, a value, and a colon. If choice is the string “1”, the statements under this case run: starting a new order. Every case ends with the word break, which means: this case is finished, jump to the end of the switch.

In C#, break is required. You can’t accidentally fall through into the next case, as you’ll see in the mistakes section. Cases two and three work the same way. Lines 17 and 18 show a useful trick. Two case labels, one after the other, share the same code. So zero and the letter q both mean quit.

{{code 07/MenuSwitch/Program.cs 9-24}}

And default is the switch’s version of else. It runs when none of the cases match. It’s good practice to always include one, to handle unexpected values.

### MenuSwitch, running

{{picture 07-045-0 | MenuSwitch, running. Terminal - real output (three separate runs; menu line shortened); $ dotnet run; Choose: 2; Coffee 2.20 Cake 3.75 Tea 1.80; $ dotnet run; Choose: q; Goodbye! $ dotnet run; Choose: 7; Unknown option: 7}}

Three real runs. Choosing two shows the menu. Choosing q says goodbye, thanks to the shared case labels. And seven isn’t a valid option, so default runs: unknown option seven. This is the shape of almost every text menu, and it’s also how a web application decides which page to show for a URL. In Chapter 18, you’ll see that ASP.NET Core does this routing for you, but the idea is the same: look at a value, and choose what to do.

## switch expressions {: data-t="2394" }

### TicketPrice: a switch expression

{{code 07/TicketPrice/Program.cs 1-15}}

Very often, the point of a decision is to choose a value: a price, a label, a colour. For that, modern C# has a shorter form: the switch expression. Here’s a cinema `TicketPrice` program. Line 5 starts with `decimal price = age switch`. The value comes first, then the word switch, then curly braces with a list of rules. The whole thing produces one value, which goes into price. Each rule is a pattern, an arrow made of an equals sign and a greater-than sign, and the result. These are relational patterns: less than four, less than 13, and 65 or more. Rules are checked from top to bottom, and the first match wins, just like else if.

So under 4 is free, 4 to 12 is 4.50, and 65 and over is five euros. The underscore is called the discard pattern. It means: anything else. It’s the switch expression’s version of default. Every switch expression should have one, or the compiler warns you. Line 7 handles impossible input. A negative age makes no sense, so instead of choosing a price, it throws an exception: it stops the program with an error message. Throwing an exception is how code says: something is wrong, and I refuse to continue. Later in the book, you’ll learn to catch exceptions and handle them gracefully.

And line 14 uses the conditional operator, which I’ll explain in a moment, to show the word “free” instead of zero euros.

### switch statement or switch expression?

<div class="pair" markdown="1">
<div markdown="1">

**A switch statement runs statements for each case**

```csharp
switch (choice)
{
    case "2":
        ShowMenu…;
        break;
    default: …
}
```

</div>
<div markdown="1">

**A switch expression produces one value**

```csharp
string name = day switch
{
    1 => "Monday",
    2 => "Tuesday",
    _ => "not a day"
};
```

</div>
</div>

You’ve now seen both kinds of switch side by side, so let’s compare them. A switch statement runs statements. Each case can do several things, print, calculate, change variables, and ends with break. Use it when each option needs to do something different. A switch expression produces a value. Each rule is a pattern, an arrow, and a result, separated by commas, and the whole thing ends with a semicolon. Use it when the point of the decision is to choose a value: a name, a price, a colour. It’s shorter, and the compiler checks that every possibility is covered. In modern C# code, switch expressions are very common, and you’ll use them a lot in TaskFlow.

### TicketPrice, tested five ways

{{picture 07-048-0 | TicketPrice, tested five ways. Terminal real output (five separate runs; path shortened); $ dotnet run # 2; Ticket: free; $ dotnet run # 8; Ticket: EUR 4.50; dotnet run # 30; Ticket: EUR 9.00; $ dotnet run # 70; Ticket: EUR 5.00; $ dotnet run -1; Unhandled exception. System.ArgumentException: Age can't be negative; at Program.<Main>$(String[] args) in ../TicketPrice/Program.cs:line 7}}

Five real runs. Two years old: free. Eight: 4.50. 30: the normal price, nine euros, from the discard rule. 70: five euros. And minus one: the program stops with an ArgumentException, and our own message: age can’t be negative, on line 7. For a console program, this is fine. In a web application, you’d validate the input first, with TryParse and a range check, and show a friendly message, so the exception would never be reached. Exceptions are for situations that should never happen if the rest of the code is correct.

### Patterns with is: ranges, null and lists of values

{{code 07/Patterns/Program.cs 1-13}}

The patterns you used in switch expressions also work with the word `is`, anywhere you need a bool. They make many conditions shorter and clearer. Here’s a program called Patterns. `score is >= 0 and <= 100`. That’s a range check in one readable expression. Compare it with `score >= 0 && score <= 100`, which repeats score twice. `is null`, and `is not null`, check for null. You’ll see `is null` again in TaskStatus. And a list of values joined with or: is `c` one of these five vowels?

{{output 07/Patterns}}

The real output: 105 isn’t valid, 87 is. Nickname is null. And e is a vowel. Patterns are a modern C# feature, and you’ll find them more and more in professional code. Use whichever form reads most naturally to you.

### Several values, one result

{{code 07/DayType/Program.cs 1-11}}

One more switch expression trick. Several values can share one result, using `or` between patterns. Here’s a program called DayType. Line 2 is a loop, called foreach, which you’ll learn in the next two chapters. For now, just read it as: do the block below four times, once for each of these four day names. Inside is the switch expression. `"Sat" or "Sun"` gives weekend. The five weekdays, joined with `or`, give weekday. And the discard gives unknown.

{{output 07/DayType}}

The real output: Mon is a weekday, Sat and Sun are weekend, and XYZ is unknown. Compare this with the switch statement, where you stacked case labels to share code. The switch expression does the same thing in a single line per result.
