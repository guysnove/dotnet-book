---
chapter: 6
lesson: 4
---

# Limits and conversions

## Limits and surprises {: data-t="2873" }

### When numbers go too far

{{picture 06-045-0 | When numbers go too far. Terminal - real output (paths shortened); $ # int big = int.MaxValue; big = big + 1; int.MaxValue + 1 = -2147483648; $ # int a = 10; int b = 0; Console.WriteLine(a / b); Unhandled exception. System.DivideByZeroException: Attempted to divide by zero. at Program.<Main>$(String[] args) in ../Mistakes/Program.cs:line 3; Console.WriteLine(7.0 / 2); Infinity}}

Numbers have limits, and it’s important to know what happens when you go past them. Here are three real experiments. Again, the lines after the hash sign show the code I ran. First: take the biggest possible int, and add one. You might expect an error. But no: the number wraps round, like a car’s mileage counter going back to zero, and becomes the smallest possible int, minus 2 billion. This is called overflow, and by default C# doesn’t warn you.

If your numbers might get that big, use long instead. There’s also a checked keyword that turns overflow into an error, which you can look up later. Second: dividing a whole number by zero. That’s a runtime error, an exception, DivideByZeroException: attempted to divide by zero. The program crashes at that line. In Chapter 7, you’ll learn how to check for zero before dividing. And third: dividing a double by zero doesn’t crash. It gives a special double value called infinity.

Here, it printed the word Infinity. Depending on your computer’s language settings, you might see the infinity symbol instead. So doubles and ints behave differently, even at the edges. The lesson: think about what values your program might meet, not just the normal ones.

### Making overflow an error: checked

{{picture 06-046-0 | Making overflow an error: checked. Terminal real output (path shortened); $ cat Program.cs; int big = int.MaxValue; Console.WriteLine(big + 1); Console.WriteLine(checked(big + 1)); $ dotnet run; -2147483648; EXC Unhandled exception. System.OverflowException: Arithmetic operation resulted in an overflow. at Program.<Main>$(String[] args) in ../Checked/Program.cs:line 4}}

I mentioned the checked keyword. Here it is in a real program. Line 2 adds one to the biggest int normally, and wraps round silently to minus 2 billion. Line 3 does the same calculation inside checked, with brackets. And this time, instead of a wrong number, the program stops with an OverflowException: arithmetic operation resulted in an overflow. A crash sounds worse than a wrong number, but often it’s better. A crash is noticed immediately.

A wrong number can quietly end up in a bank balance. For now, just remember that checked exists. For normal-sized values, int is perfectly safe.

### Comparing doubles safely

{{picture 06-047-0 | Comparing doubles safely. Terminal real output; $ cat Program.cs; double d = 0.1 + 0.2; Console.WriteLine(d == 0.3); Console.WriteLine(Math.Abs(d - 0.3) < 0.000001); $ dotnet run; False; True}}

Because doubles have tiny errors, comparing them with `==` is risky. You saw that 0.1 plus 0.2 is not exactly 0.3. So how do you compare doubles? Here’s the standard technique. Instead of asking: are they exactly equal, ask: are they very close? Subtract one from the other. `Math.Abs` gives the absolute value, which means it removes any minus sign. If the difference is smaller than some tiny amount, they’re equal enough. The real output: `==` says False, but the close-enough test says True. Scientists and game developers do this all the time. And if you use decimal for money, you won’t need it there.

## Converting between types {: data-t="3068" }

### Implicit and explicit conversions

| Implicit (automatic) | Explicit (a cast) |
| --- | --- |
| int to long to double: always safe, nothing is lost | double to int: information may be lost, so you must ask |
| `double d = 7;` | `int i = (int)3.99;` |

Programs constantly need to convert values from one type to another. C# has two kinds of conversion. Implicit conversions happen automatically, when they’re always safe. An int can always fit into a long, or a double, without losing anything. So double `d = 7` just works: seven becomes 7.0. Explicit conversions are needed when information might be lost. Turning 3.99 into an int loses the decimals. C# won’t do that automatically, which is why you got error CS0266 earlier.

If you really want it, you must ask, with a cast: the type you want, in round brackets, in front of the value. Int, in brackets, 3.99. A cast is you telling the compiler: I know information may be lost, do it anyway.

### Conversions: casts and rounding

{{code 06/Conversions/Program.cs 1-9}}

{{output 06/Conversions}}

Here’s a program called Conversions, which tries them out. Lines 2 and 3. An implicit conversion, from int to double. It needs no special syntax. Lines 6 to 8. A cast, from the double 3.99 to an int. And then, for comparison, `Math.Round`, which rounds to the nearest whole number. Math is a class, like Console, full of useful mathematical methods. The real output. `asDouble` is printed as seven, not 7.0, because C# doesn’t show unnecessary zeros for doubles.

But it’s a double now. The cast of 3.99 gives three, not four! A cast just chops off the decimals, exactly like integer division. If you want proper rounding, use `Math.Round`, which gives four. Mixing these up is a classic source of off-by-one errors in prices and totals.

### Text to numbers, and numbers to text

{{code 06/Conversions/Program.cs 11-20}}

Now the most important conversion of all, for programs that talk to people: turning text into numbers. Everything a user types arrives as a string. Even if they type 42 your program receives the characters four and two, not the number. Line 11: a string containing four and two. Line 12 converts it with `int.Parse`. Parse means: read this text, and work out the number it represents. Lines 13 and 14 show why it matters. Number plus one is a number plus a number. Typed plus one is a string plus a number, which, as you saw in Chapter 5, means joining.

Line 16 goes the other way. Every value has a ToString method, which turns it into text. You used it with dates in Chapter 5. And line 19: `decimal.Parse`, for prices. Every number type has its own Parse method.

{{picture 06-051-0 | Text to numbers, and numbers to text. Terminal real output; $ dotnet run; number + 1 = 43; typed + 1 = 421; text has 2 characters; cost * 3 = 7.50}}

The real output. Number plus one is 43: real arithmetic. Typed plus one is 421: the one was joined on to the text. The text version of 42 has two characters. And 2.50 times three is 7.50. Notice that decimal keeps the two decimal places from the original text.

### Every conversion in one table

| From and to | How | Example | If it can’t… |
| --- | --- | --- | --- |
| int to double, long or decimal | Automatic (implicit) | `double d = 7;` | Always works |
| double to int | Cast | `(int)3.99` gives 3 | Decimals are cut |
| double to nearest int | `Math.Round` | `Math.Round(3.99)` gives 4 | Halves go to even |
| string to number | `Parse` | `int.Parse("42")` | FormatException |
| string to number, safely | `TryParse` | `int.TryParse(s, out int n)` | Returns false |
| anything to string | `ToString` or `$"…"` | `42.ToString()` | Always works |

Conversions are easy to mix up, so here they all are in one table. It’s in your practice materials too. Smaller number types to bigger ones: automatic. It always works. Double to int: a cast. The decimals are cut off. Double to the nearest int: `Math.Round`. Halves go to the even number, unless you ask otherwise. You’ll see that surprise in a few minutes. Text to a number: Parse. If the text isn’t a number, it throws a FormatException. Text to a number, safely: TryParse.

If it can’t, it returns false instead of crashing. And anything to text: ToString, or simply interpolation, which calls ToString for you. That always works. If you remember just one thing from this table, remember this: text and numbers are different types, and moving between them needs Parse in one direction and ToString in the other.

### decimal and double don’t mix

{{picture 06-053-0 | decimal and double don’t mix. Terminal - real output (path shortened); $ cat Program.cs; decimal price = 3.50m; double rate = 0.23; decimal vat = price x rate; $ dotnet build; Program.cs(3,15): error CS0019: Operator cannot be applied to operands of type 'decimal' and 'double'; $ # Line 3 changed to: decimal vat = price x (decimal)rate; 0.5060}}

One more conversion rule that surprises people. Ints mix happily with decimals, as you’ll see in the case study. But decimal and double don’t mix at all. Here, a decimal price is multiplied by a double rate. Error CS0019: operator star cannot be applied to operands of type decimal and double. C# refuses, because combining an exact type with an approximate one would quietly bring the approximation into your money. It wants you to decide.

If you really must, cast the double to a decimal, and it works: 0.5060. But the better fix is to make the rate a decimal in the first place, with the m suffix, which is exactly what the case study does. If something is used in money calculations, make it decimal from the start.

### Reading numbers from the user

<div class="pair" markdown="1">
<div markdown="1">

**The pattern used in this chapter’s exercises**

````csharp
int n = int.Parse(Console.ReadLine() ?? "0");
// ReadLine() gives string? (maybe null)
// ?? "0" means: if it's null, use "0"
// int.Parse turns the text into an int
````

</div>
<div markdown="1">

**When the text isn’t a number (real output)**

````csharp
int.Parse("abc")
// Unhandled exception.
// System.FormatException: The input string
// 'abc' was not in a correct format.
````

</div>
</div>

Let’s go back to the line you typed in the exercises, and understand every part. `Console.ReadLine` gives a `string?`: text, or possibly null, as you learned in Chapter 5. The two question marks are the null-coalescing operator. It means: if the value on the left is null, use the value on the right instead. So if ReadLine gives null, we use the text zero. Then `int.Parse` turns the text into an int. So the whole line reads: read a line; if there’s nothing at all, pretend they typed zero; then turn it into a number.

But what if the user types something that isn’t a number, like abc? I tried it. Parse can’t work out a number, so it throws an exception: FormatException, the input string abc was not in a correct format. The program crashes. The same happens if the user just presses enter, because an empty string isn’t a number either. You’ll see that happen for real in the case study.

### Why this matters for web applications

| In a console app | In a web app |
| --- | --- |
| `Console.ReadLine()` gives a string | Everything in a request is text |
| The user types 3 | A form field, or `?quantity=3` in a URL |
| Your code receives `"3"` | The server receives `"3"` |
| You call `int.Parse` yourself | ASP.NET Core converts it for you (Chapter 19), and reports when it can’t |

Text-to-number conversion isn’t just a console problem. It’s at the heart of every web application. In a console app, ReadLine always gives you a string, and you convert it yourself with Parse. On the web, it’s the same. Remember from Chapter 2 that HTTP requests are text. When someone types three into a quantity box on a web form, or a URL contains `?quantity=3`, the server receives the text three. In Chapter 19 you’ll see that ASP.NET Core does the conversion for you, with a feature called model binding, and tells you when the text isn’t a valid number, so you can show the user a friendly message.

But underneath, it’s doing exactly what you learned here: parsing text into typed values. And the region settings issue, commas versus dots, applies there too.

### TryParse: converting without crashing

{{code 06/Conversions/Program.cs 23-23}}

{{output 06/Conversions}}

There’s a safer method, called TryParse. Here’s a first look. You’ll use it properly in the next chapter. `int.TryParse` tries to convert the text. Instead of crashing when it fails, it gives back a bool: true if it worked, false if it didn’t. Here, that answer goes into a variable called ok. The converted number comes out through the second argument, marked with the word out. Out int result means: create an int variable called result, and put the number in it.

The real output: ok is False, because abc isn’t a number, and result is zero. No crash. The program can carry on, and decide what to do. And that’s the missing piece. To decide what to do, for example to print a polite message and ask again, the program needs to make a decision based on that true or false answer. Decisions are exactly what Chapter 7 is about. So for now, we’ll use Parse, and be careful what we type.

### Rounding has a surprise: halves

{{code 06/Rounding/Program.cs 1-10}}

You’ve seen `Math.Round`. But it has a surprise, which is important if you ever handle money. Here’s a program called Rounding. Lines 2 and 3 round 2.4 and 2.6. No surprises there, surely. Lines 4 and 5 round 2.5, and 3.5. Exactly halfway. What would you expect? Line 6 rounds 2.5 again, but with an extra setting: `MidpointRounding.AwayFromZero`. Lines 7 and 8 round a decimal, 2.345, to two decimal places, in both ways.

And lines 9 and 10 use two more methods. `Math.Floor` always rounds down, and `Math.Ceiling` always rounds up. Ceiling is useful for questions like: how many boxes do I need?

### Rounding, running

{{picture 06-058-0 | Rounding, running. Terminal. $ dotnet run; 2; 3; 2; 4; 3; 2.34; 2.35; 2; 3}}

Here’s the real output. 2.4 rounds to two, and 2.6 to three. As expected. But 2.5 rounds to two, and 3.5 rounds to four! Not always up. By default, C# rounds halves to the nearest even number. This is called banker’s rounding, or round half to even. It’s used in statistics and accounting, because always rounding halves up makes totals slowly drift upwards over many numbers. Rounding to the even number balances out. With AwayFromZero, 2.5 rounds to three, the way most of us learned at school.

And for money, the difference shows clearly: 2.345 becomes 2.34 with the default, but 2.35 with AwayFromZero. Which one is right depends on the business, and sometimes on the law. Many tax rules require halves to be rounded up. So if you write code that rounds money, find out the rule, and use the setting that matches it. Finally, Floor of 2.9 is two, and Ceiling of 2.1 is three.

### int?: a number that might be missing

{{code 06/Nullable/Program.cs 1-8}}

{{output 06/Nullable}}

In Chapter 5, you met `string?`: a string that might be null. Numbers can have a question mark too. Why would you need that? Imagine a product rating, from one to five stars. A brand-new product has no rating yet. Zero would be wrong: it would mean a terrible rating. What you need is: no value at all. `int?` is a nullable int. It can hold any int, or null. Line 2 starts it as null. HasValue asks whether it holds a number.

And the `??` operator gives a default for display: if there’s no rating, show zero. Then the product gets a rating of four. The real output: has a rating, False, shown as zero. Then has a rating, True, shown as four. You’ll see nullable types again when you work with databases, where a column can be empty. In TaskFlow, a task’s due date will be optional, so it will be a nullable DateTime: `DateTime?`.

### A warning about commas and dots

> Parse uses your computer’s region settings. In many countries, 2,50 means two and a half, and 2.50 may be rejected.
>
> The examples in this course use a dot. If your computer uses a decimal comma, type a comma when your own program asks for a number. In the boxes of this book, always use a dot.

Here’s an important warning, especially if you live outside the English-speaking world. Different countries write numbers differently. In the United States and the United Kingdom, two and a half is written 2.50. In Portugal, Brazil, Germany, France, and many other countries, it’s written two comma five zero. By default, `double.Parse` and `decimal.Parse` use your computer’s region settings. So on a computer set to Portuguese, typing 2.50 may cause a FormatException, or even be read as a completely different number.

The recordings in this course were made on a computer that uses a dot. So if your computer uses a decimal comma, and a program asks you for a price, type it with a comma. The same settings affect how numbers are printed, as you’ll see in the formatting section. Later, when you build web applications, you’ll learn how to control this properly, because a website may have visitors from every country.

## Guided exercise 3 {: data-t="3915" }

### Exercise 3: tip calculator

1. **Create** a console app called TipCalculator.
2. **Ask twice:** the bill amount, and the tip percentage (for example 15).
3. **Use decimal,** because it’s money: `decimal.Parse(Console.ReadLine() ?? "0")`.
4. **Calculate:** tip = bill × percentage / 100, total = bill + tip.
5. **Print** the tip and the total with two decimal places: `{tip:F2}`.

Guided exercise three combines everything so far. A tip calculator. Create a console app called TipCalculator. Ask for two things: the bill amount, and the tip percentage, as a whole number like 15. Use decimal, because it’s money. Convert both answers with `decimal.Parse`. Calculate the tip: the bill, times the percentage, divided by 100. Then the total: the bill plus the tip. And print the tip and the total, each with two decimal places, using colon F two. Test it with a bill of 48.60, and a 15% tip. You should get a tip of 7.29.

[Write it here and check it](practice.md#tip-calculator){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

Here’s one answer. Two questions, each converted with `decimal.Parse`. The tip, and the total. And the output, with F two.

{{code 06/TipCalculator/Program.cs 1-12}}

{{picture 06-063-1 | Exercise 3: one possible answer. Terminal real output; $ dotnet run (typed: 48.60, 15); Bill amount: 48.60; Tip percentage (for example 10): 15; 7.29; 55.69}}

The real output: a tip of 7.29 and a total of 55.89. 48.60 times 15 is 729, and divided by 100 that is 7.29. Exactly right, with no rounding errors, thanks to decimal. If you used double instead, it would probably still look right here, but on another day, with other numbers, a tiny error could appear.

</details>

## Guided exercise 4 {: data-t="4023" }

### Exercise 4: giving change in coins

1. **Create** a console app called ChangeMaker.
2. **Ask** for the change to give, in cents (an int, for example 385).
3. **Biggest coin first:** `coins = cents / 200;` then `cents = cents % 200;`
4. **Repeat:** do the same for 100, 50, 20 and 10 cents.
5. **Print** how many of each coin, and what’s left over.

Here’s a fourth guided exercise, because division and remainder are so important. A café till must work out which coins to give as change. You’ll write that calculation. Create a console app called ChangeMaker. Ask for the change in cents, as an int. Working in whole cents is a common trick: whole numbers can’t have rounding errors at all. Three euros 85 is 385 cents. Start with the biggest coin, two euros, which is 200 cents. Divide to find how many two euro coins fit.

Then use the remainder to find what’s left to pay. Repeat with one euro, 50 cents, 20 cents, and ten cents. And print how many of each coin, and what’s left over.

[Write it here and check it](practice.md#change-maker){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

Test it with 385.

{{code 06/ChangeMaker/Program.cs 1-16}}

Here’s one answer. Two euro coins: cents divided by 200. Then cents becomes the remainder. The same for each smaller coin. Notice the shortcut, `%=`, which you saw earlier. `cents %= 100` means cents becomes `cents % 100`. And one long line prints the results.

{{picture 06-066-0 | Exercise 4, running. Terminal - real output (typed: 385); $ dotnet run; Change to give, in cents: 385; 2 euro: 1, 1 euro: 1, 50c: 1, 20c: 1, 10c: 1, Left: 5c}}

The real run with 385 cents: one two euro coin, one one euro coin, 1.50, 120, 110, and five cents left over. Let’s check: 200, plus 100, plus 50 plus 20 plus ten, plus five, is 385. Correct. You might notice that the code repeats the same two lines five times, with different numbers. Whenever you see repetition like this, there’s usually a better way. In Chapter 8, you’ll learn loops, and in Chapter 9, lists, and with those, this program shrinks to a few lines, and works for any set of coins.

</details>
