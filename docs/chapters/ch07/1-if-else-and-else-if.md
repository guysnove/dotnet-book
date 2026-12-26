---
chapter: 7
lesson: 1
---

# if, else and else if

## Programs that choose {: data-t="112" }

### Where we’re heading: a till that thinks

{{picture 07-002-0 | Where we’re heading: a till that thinks. Terminal - real output (three separate runs); $ dotnet run # 3 coffees, 2 cakes, Loyalty card; Subtotal: 14.10; Discount: 1.41 (loyalty card 10%); Thank you! $ dotnet run # 6 coffees, 3 cakes, no card; Subtotal: 24.45; Discount: 1.00 (big order, EUR 1 off); Total: 23.45; Free cookie with this order! $ dotnet run # typed "two" for coffees; How many coffees? two; Please enter a whole number of or more.}}

Here’s where we’re heading: the new version of Sunny Café’s till, this chapter’s case study. I ran it three times, with different answers. I’ve cut the questions from the first two runs to save space. In the first run, the customer has a loyalty card, so they get 10% off: 141. In the second run, there’s no card, but the order is over 20 euros, so the till takes one euro off instead. And because the total is 15 euros or more, it prints: free cookie with this order. Same program, different results, because it made decisions.

And in the third run, someone typed the word two, instead of the number. In Chapter 6, that crashed the program. Now, the till says: please enter a whole number of zero or more. No crash. By the end of this chapter, you’ll have written every line of this program yourself.

### A decision splits the path

{{picture 07-003-0 | A decision splits the path. Is age 18 or more? a condition: true or false; true: open an account this block runs; "Thank you for visiting." both paths join again; false: say sorry or this block runs}}

Here’s the idea of a decision, as a picture. Programmers call a picture like this a flowchart. The program reaches a question, which we call a condition. A condition is anything that’s either true or false. You learned to write them in Chapter 6, with comparison operators. Here: is the age 18 or more? If the answer is true, the program takes one path: open an account. If it’s false, it takes the other path: say sorry. Exactly one of the two paths runs, never both, and never neither.

And afterwards, both paths join up again, and the program carries on as normal, top to bottom. That’s all a decision is: a fork in the road, and a meeting point after it. Now let’s write it in C#.

### Decisions are everywhere in web applications

| The website asks | What it does |
|---|---|
| **Logged in?** | Show the dashboard, or send the visitor to the login page |
| **Does the page exist?** | Send it with status 200, or reply 404 Not Found (Chapter 2) |
| **Is the form valid?** | Save the data, or show the form again with error messages |
| **Is the task overdue?** | Show it in red in TaskFlow, or in the normal colour |

Before we write any code, let’s see why decisions matter so much for web development. Every one of these is a decision that a real web application makes, many times a second. Is the visitor logged in? If so, show their dashboard. If not, send them to the login page. Does the requested page exist? If so, send it with status 200. If not, reply 404 not found, exactly as you saw in Chapter 2. Is the form valid?

If so, save the data. If not, show the form again, with error messages explaining what to fix. And in TaskFlow: is this task overdue? If so, show it in red. Every one of these is written with exactly the tools you’ll learn in this chapter: if, else, and switch. The web framework supplies the information, and your decisions choose what happens.

## if and else {: data-t="300" }

### AgeCheck: your first if/else

{{code 07/AgeCheck/Program.cs 1-14}}

Here’s that flowchart as a real program, called AgeCheck. Lines 2 and 3 ask for the age, and convert it to an int, the way you learned in Chapter 6. Line 5 is the decision. The word if, then the condition in round brackets: `age >= 18`. The brackets around the condition are required. Lines 6 to 8 are the block that runs if the condition is true. A block is a group of statements between curly braces.

Notice the statements inside are indented, pushed four spaces to the right. The computer doesn’t need that, but humans do. It makes the structure visible at a glance. Line 9 is the word else, which means: otherwise. Lines 10 to 12 are the block that runs when the condition is false. And line 14 is outside both blocks, so it always runs, whichever path was taken. Notice there’s no semicolon after the if line, or after else. Those lines aren’t complete statements on their own. They introduce the block that follows. You’ll see later what happens if you add a semicolon there by mistake.

### AgeCheck, running three times

{{picture 07-006-0 | AgeCheck, running three times. Terminal real output (answers typed: 25, 16, 18); $ dotnet run; How old are you? 25; You can open an account. Thank you for visiting. dotnet run; How old are you? 16; Sorry, you must be 18 or older. Thank you for visiting. $ dotnet run; How old are you? 18; YoU can open an account. Thank you for visiting.}}

Here are three real runs. 25: the condition is true, so we get, you can open an account. Then the thank-you line. 16: the condition is false, so the else block runs: sorry, you must be 18 or older. And then the same thank-you line. And 18 exactly. This is the important test. Is 18 greater than or equal to 18? Yes, so the account can be opened. If I’d written greater than, without the equals sign, an eighteen-year-old would have been refused. That’s a classic bug, called an off-by-one error.

Whenever you write a condition with a number in it, test the number itself, and one either side. Here: 17, 18 and 19.

### if without else, and one-line blocks

<div class="pair" markdown="1">
<div markdown="1">

**if on its own: do something extra, or nothing**

```csharp
if (total >= 15)
{
    Console.WriteLine("Free cookie!");
}
// no else: if false, skip the block
```

</div>
<div markdown="1">

**Always use braces, even for a single statement**

```csharp
if (isMember)
{
    discount = 0.10m;
}
// braces make the block's end obvious
```

</div>
</div>

Two more things about if. You don’t always need an else. Sometimes you just want to do something extra when a condition is true, and nothing otherwise. Here: if the total is 15 or more, print free cookie. If it isn’t, the block is skipped, and the program simply carries on. And a style rule that this course follows: always use curly braces, even when the block has only one statement. C# does allow you to leave them out for a single statement, and you’ll see that in other people’s code.

But it’s the cause of a famous kind of bug, which I’ll show you, for real, in the common mistakes section. Braces make it completely clear where the block ends.

### Debugging a decision: print the conditions

{{picture 07-008-0 | Debugging a decision: print the conditions. Terminal - real output; $ cat Program.cs # (first Lines); decimal subtotal = 20.00m; bool isMember = false; const decimal BigOrderLimit = 20.00m; if (isMember subtotal > BigOrderLimit) "Discount applied" .. }; else "No discount" .. }; $ dotnet run; isMember = False; subtotal > BigOrderLimit = False; subtotal >= BigOrderLimit = True; No discount}}

When a decision doesn’t do what you expected, how do you find out why? The same trick as in Chapter 6: print the values. Here’s a real example. A customer spent exactly 20 euros, and complains they didn’t get the big order discount. So, before the if, I printed each part of the condition. `isMember`: False. Subtotal greater than the limit: False. And for comparison, subtotal `>=` limit: True. Now the reason is obvious. 20 is not greater than 20.

The rule says over 20 euros, so the program is right, and the customer is wrong. But if the owner meant 20 euros or more, the code needs greater than or equal. Printing the conditions turns a mystery into a one-line fix, or a conversation with the customer.

## else if: more than two paths {: data-t="548" }

### Grades: choosing one of several options

{{code 07/Grades/Program.cs 2-17}}

What if there are more than two possibilities? A school turns a score from 0 to 100 into a grade: A, B, C, D, or F. For that, you chain decisions together with else if. Here’s a program called Grades. Line 5 declares a string variable called grade, without a value yet. The decisions below will fill it in. Line 6: if the score is 90 or more, the grade is A. Line 10: else if the score is 80 or more, the grade is B.

Here’s the key idea. This line is only checked if the first condition was false. So by the time we get here, we already know the score is below 90. That’s why we don’t need to write: score at least 80 and below 90.

{{code 07/Grades/Program.cs 12-27}}

The same pattern continues: 70 or more is C, 50 or more is D. And the final else catches everything left over: below 50 is F. C# checks the conditions from top to bottom, and stops at the first one that’s true. Only that one block runs. All the others are skipped. Finally, line 27 prints the grade. Because every path gives grade a value, the compiler is happy that grade is never empty when it’s printed. That’s important, and you’ll see what happens when one path forgets, in the mistakes section.

### Grades, tested at the boundaries

{{picture 07-011-0 | Grades, tested at the boundaries. Terminal - real output (six separate runs; questions shortened); $ dotnet run # 95; Grade: A; dotnet run # 90; Grade: A; dotnet run # 85; Grade: B; $ dotnet run # 72; Grade: C; $ dotnet run # 50; Grade: D; $ dotnet run # 49; Grade: F}}

Here are six real runs. The number after each hash sign is the score I typed. 95 is an A. 90 exactly on the boundary, is also an A, because the condition says 90 or more. 85 is a B. 72 is a C. 50 on the boundary, is a D. And 49 just below it, is an F. Notice how the test values were chosen: values inside each range, and values exactly on the boundaries.

If a boundary is wrong, this is where you’ll catch it. A useful exercise: what does this program do with a score of 150, or minus ten? It happily gives an A, and an F. The program trusts its input completely. Real programs must check that input makes sense, and you’ll learn how in a few minutes.

### Planning tests for a decision

| Test value | Why this value? | Expected |
|---|---|---|
| 95 | Comfortably inside the A range | A |
| 90 | Exactly on the A boundary | A |
| 89 | Just below the A boundary | B |
| 50 | Exactly on the D boundary | D |
| 49 | Just below the lowest boundary | F |
| -10, 150, abc | Invalid input: should be refused | message |

Let’s make that testing idea systematic. Before testing a decision, professional developers write a small test plan like this. For each test value, they write why it was chosen, and the answer they expect, before running anything. A value comfortably inside a range. A value exactly on a boundary. A value just below that boundary. Together, these two prove the boundary is in the right place. The same for the lowest boundary. And invalid input, which should be refused. Our Grades program fails that last row: it gives an A to a score of 150. Let’s fix that next, using a guard clause and a neater way to write the grades. Writing the expected answer first is important.

If you only look at the output afterwards, it’s very easy to convince yourself that whatever came out was correct.

### GradesSafe: validation, and the grades as a switch expression

{{code 07/GradesSafe/Program.cs 2-16}}

Here’s an improved version, called GradesSafe. It uses two ideas you’ll learn properly later in this chapter, so think of this as a preview. Line 3 is a guard clause. If the text isn’t a whole number, or the score is less than zero or more than a hundred, print a message and stop. The part score is less than zero or more than a hundred is a pattern, a compact way to check a range, which you’ll meet again soon.

And lines 9 to 16 replace the whole else if chain with a switch expression. The same rules, in the same order, in eight lines instead of 20. Each line reads like the rule itself: 90 or more, A.

### GradesSafe, tested with invalid input

{{picture 07-014-0 | GradesSafe, tested with invalid input. Terminal real output (four separate runs); $ dotnet run; Score 150; Please enter a whole number from 0 to 100. $ dotnet run; Score (0-100): -10; Please enter a whole number from 0 to 100. $ dotnet run; Score (0-100): abc; Please enter a whole number from 0 to 100. $ dotnet run; Score (0-100): 85; Grade: B}}

And now every row of the test plan passes. 150 minus ten, and abc are all refused, with the same clear message. And 85 is still a B. When you improve code like this, always re-run the old tests too, to make sure you haven’t broken what used to work. That’s called regression testing.

### Order matters in an else-if chain

<div class="pair" markdown="1">
<div markdown="1">

**Correct order: most demanding condition first**

```csharp
if (score >= 90) A
else if (score >= 80) B
else if (score >= 70) C
// 95 gives A
```

</div>
<div markdown="1">

**Wrong order: a general condition swallows the rest**

```csharp
if (score >= 70) C
else if (score >= 80) B
else if (score >= 90) A
// 95 gives C and never reaches A
```

</div>
</div>

{{code 07/BugHunt/Program.cs 1-16}}

Because C# stops at the first true condition, the order of an else if chain really matters. In the correct order, the most demanding condition comes first: 90 or more. A score of 95 matches it, and gets an A. Now look at the wrong order, with 70 or more first. A score of 95 is 70 or more, so the first condition is true. It gets a C, and the program never even looks at the other conditions.

The B and A branches can never run for anyone, because every score of 80 or 90 is also 70 or more. The compiler won’t warn you about this. It’s a logic error, and only testing will find it. So when your ranges overlap like this, put the most specific condition first.

### Bug hunt: two decision bugs

{{code 07/BugHunt/Program.cs 1-16}}

Here’s a bug hunt. A cinema’s rules are: children up to 12 pay 4.50 people 65 and over pay five euros, and everyone else pays nine. This program is supposed to follow those rules, but it has two bugs. Read it carefully, and find both.

[Repair it here and check it](practice.md#bug-hunt){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 07/BugHunt/Program.cs 1-16}}

Bug one is the order. Age greater than 12 is checked first. Everyone over 12 matches it, including every senior. So the senior branch can never run. It’s the wrong-order problem from a moment ago. Bug two is the boundary. The rule says 65 and over, but the code says greater than 65. Even in the right order, a sixty-five-year-old would pay full price. When I ran this program with age 65 it printed nine euros. Both bugs gave the same wrong answer, which is why bugs like these can hide for a long time.

{{code 07/BugHuntFixed/Program.cs 1-16}}

Here’s the fixed version. The most specific rule comes first: 65 or more, with greater than or equal. Then over 12. Then everyone else, which can only be 12 or under.

{{picture 07-018-0 | Bug hunt: fixed, and tested at the boundaries. Terminal - real output; $ dotnet run (four runs, with age set to 65, 12, 13 and 64); Age 65: EUR 5.00; Age 12: EUR 4.50; Age 65: EUR 9.00; Age 65: EUR 9.00}}

And I tested it at every boundary, by changing the age and running it four times. 65: five euros. 12: 4.50. 13: nine. 64: nine. Every boundary is now correct.

</details>

{{sim boundary}}

