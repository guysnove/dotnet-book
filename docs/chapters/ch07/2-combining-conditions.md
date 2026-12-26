---
chapter: 7
lesson: 2
---

# Combining conditions

### Login: && and || in real conditions

{{code 07/Login/Program.cs 2-17}}

Real decisions often depend on more than one thing. Here’s a simple login program, which combines conditions with the logical operators from Chapter 6. One important warning before we start: real applications never store passwords in their code like this. That would be a serious security hole. In Chapter 25, you’ll learn how ASP.NET Core stores passwords safely. This is only a teaching example. Two constants hold the saved username and password. Line 6 reads the username, uses `??` to turn null into an empty string, and trims spaces off both ends.

So a user who accidentally types a space still gets in. Line 10 compares the usernames, ignoring the difference between capital and small letters. `string.Equals`, with `StringComparison.OrdinalIgnoreCase`, does that. It’s the right way to compare text that people type, when case doesn’t matter, like usernames and email addresses. Line 11 compares the passwords exactly, with two equals signs. Passwords are case-sensitive, so capital letters matter. And line 13: if the user is OK and the password is OK, welcome them. Both must be true.

{{code 07/Login/Program.cs 9-24}}

Line 17: otherwise, if the user is empty, or the password is empty, ask them to fill in both fields. One being empty is enough. And finally, if neither of those is true, the details are simply wrong.

### Login, running three times

{{picture 07-021-0 | Login, running three times. Terminal - real output (three separate runs) $ dotnet run Username: ANA Password: Sunny2026 Welcome back, ANA! $ dotnet run Username: ana Password: sunny2026 Wrong username or password. $ dotnet run Username: Password: Please fill in both fields.}}

Three real runs. First, I typed ANA in capitals, with spaces around it, and the correct password. Welcome back. The spaces were trimmed, and the capitals were ignored, for the username. It says ANA, because it prints what the user typed, trimmed. A friendlier program might print the saved name instead. Second, the right username, but the password typed in small letters. Wrong username or password. Passwords are compared exactly. And notice the message doesn’t say which one was wrong. That’s deliberate, and it’s standard practice: telling an attacker that the username exists, but the password is wrong, gives them useful information.

And third, I just pressed enter twice. Please fill in both fields. Three different paths, three different messages, all from one if, else if, else chain.

### TextChecks: decisions about text

{{code 07/TextChecks/Program.cs 5-20}}

Many decisions in web applications are about text: names, emails, search words. Here’s a program called TextChecks, with four useful string checks. `string.IsNullOrWhiteSpace` is true if the text is null, empty, or only spaces. It’s the best single check for: did the user really type something? Then we trim the name. A length check: is it too long for the receipt? An Equals check, ignoring case, for a reserved word.

{{code 07/TextChecks/Program.cs 13-28}}

And StartsWith, also ignoring case, checks how the text begins. There are also EndsWith and Contains. Each of these returns a bool, so it fits straight into an if.

### TextChecks, running

{{picture 07-024-0 | TextChecks, running. Terminal - real output (five separate runs) $ dotnet run # three spaces You didn't type a name. $ dotnet run # ADMIN That name is reserved. $ dotnet run # dr Silva Welcome, dr Silva. Nice to see a doctor here! $ dotnet run # Ben Welcome, Ben! $ dotnet run # Maximilian Alexander Hamilton That name is too long for the receipt.}}

Five real runs. Three spaces: you didn’t type a name. Admin in capitals, with spaces: reserved, because we trimmed it and ignored case. Dr Silva gets the doctor greeting, and Ben gets the normal welcome. And the long name is refused. But think about the StartsWith rule for a moment. What would happen with the name Drew? It starts with DR, so Drew would be greeted as a doctor! The code does exactly what it says, not what we meant.

A better rule would check for DR followed by a dot or a space. Rules about text are full of surprises like this, which is why real applications test them with many different examples.

### How && and || decide (and when they stop early)

{{picture 07-025-0 | How && and || decide (and when they stop early). Expression Result Note true && true true && needs both sides to be true true && false false false && ... false Right side is never checked: the answer is already known false || true true || needs at least one side to be true true true || ... Right side is never checked true false ! flips the value}}

Here’s how and and or decide, in one table. There’s one detail here that’s important for writing safe conditions. And, two ampersands, is true only when both sides are true. And here’s the detail. If the left side of and is false, C# doesn’t even look at the right side, because the answer must be false whatever it says. This is called short-circuit evaluation. Or, two vertical bars, is true if at least one side is true.

And if the left side of or is true, the right side is skipped, because the answer must be true. And not flips true to false and false to true. Why does short-circuiting matter? Because you can put a safety check on the left. For example: b is not zero, and a divided by b is more than two. If b is zero, the division on the right never happens, so there’s no crash. You’ll use this pattern with TryParse in a moment.

### Saying “not” correctly

{{code 07/Negation/Program.cs 1-13}}

Turning a condition around, saying not, is surprisingly easy to get wrong. Here’s a real example. To enter a concert, you need a ticket and an ID. `canEnter` is: `hasTicket`, and has ID. This person has a ticket, but no ID. So when should we refuse them? When they can’t enter: not, in brackets, `hasTicket` and has ID. And here’s the same thing written differently: not `hasTicket`, or, not has ID. In words: refuse if they’re missing the ticket, or missing the ID.

Notice that and became or. When you push a not inside brackets, and turns into or, and or turns into and. This rule is called De Morgan’s law, after a nineteenth-century mathematician.

{{output 07/Negation}}

The real output shows both forms give True, and the refusal message appears. The very common mistake is writing not `hasTicket` and not has ID, which would only refuse people who have neither, and let in someone with a ticket but no ID. When a negated condition matters, test it with each combination of true and false.

### Practice: work out each condition

{{picture 07-028-0 | Practice: work out each condition. Your answer Real result a =4,b = 9, ok = false}}

Let’s practise. A is four, b is nine, and ok is false. Work out whether each of these five conditions is true or false. The last one has a trap: and is worked out before or, just like multiplication before addition.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 07-028-2 | Practice: work out each condition. a= 4,b = 9, ok = false Your answer Real result a>3&&b>10 false a>3||b>10 true lok && a == true (a> 3 &&b > 3) false a>5||b>5&&ok false}}

One. A greater than three is true, b greater than ten is false. True and false: false. Two. The same parts with or: true or false is true. Three. Not ok is true, `a =4` is true. True. Four. Inside the brackets, both are true, so and is true. Not true is false. And five. And goes first: b greater than five is true, ok is false, so that part is false. Then a greater than five, which is false, or false: false.

If you read it left to right, you might have got a different answer. When you mix and and or, add brackets to make your meaning clear. I checked all five answers by running them in a small program.

</details>

### Nested decisions: an if inside an if

{{picture 07-029-0 | Nested decisions: an if inside an if. A nested decision, and the same logic with && if (isMember) ( if (total > 20) ( Console.WriteLine('Member with a big order: double points!'); fp Ip // The same decision, flattened with &€& if (isMember && total > 20) ( Console.WriteLine('Member with a big order: double points!'); )}}

You can put an if inside another if. This is called nesting. Here, the outer if checks whether the customer is a member. Only if they are, the inner if checks whether the order is over 20 euros. So the message only appears when both are true. But that’s exactly what and means. So the same decision can be written flat, with one if and two ampersands. It’s shorter, and easier to read. Nesting is useful when the inner part has its own else branches, or when the outer block does other work too.

But deeply nested code, with ifs inside ifs inside ifs, quickly becomes hard to follow. Programmers call the shape it makes the arrow, because the code drifts further and further to the right. Two ways to avoid it: combine conditions with and, or deal with the problem cases first and stop early, which you’ll see with the till.

## Guided exercise 1 {: data-t="1610" }

### Exercise 1: even or odd, positive or negative

{{picture 07-030-0 | Exercise 1: even or odd, positive or negative. Create A console app called EvenOdd Ask For a whole number, and convert it with int.Parse Even or odd? Use % 2 and one if/else Sign A second decision: positive, negative, or zero (if / else if / else) Test 7,-4 and 0}}

Time for guided exercise one. Create a console app called EvenOdd. Ask the user for a whole number, and convert it. Decide whether it’s even or odd, using the remainder operator from Chapter 6, and one if, else. Then make a second, separate decision: is it positive, negative, or zero? That needs three paths, so use if, else if, else. Test it with seven, minus four, and zero. Zero is the interesting one. Is zero even? Is it positive?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 07/EvenOdd/Program.cs 2-16}}

Here’s one possible answer. It already uses something you’re about to learn: TryParse inside an if. I’ll explain that properly in the next section. For now, read it as: if the text isn’t a whole number, say so, and stop. The first decision. A `number % 2` equals zero means even. Notice the two equals signs: we’re asking a question, not assigning.

{{code 07/EvenOdd/Program.cs 14-29}}

And the second decision, with three paths. Greater than zero, less than zero, or else, which can only be zero.

{{picture 07-033-0 | Exercise 1, running. Terminal - real output (three separate runs) $ dotnet run Whole number: 7 7 is odd. It's positive. $ dotnet run Whole number: -4 -4 is even. It's negative. $ dotnet run Whole number: 0 0 is even. It's zero.}}

The real runs. Seven is odd, and positive. Minus four is even, and negative. Notice that the remainder trick works for negative numbers too: minus `4 % 2` is zero. And zero is even, because `0 % 2` is zero, and it’s neither positive nor negative, so the final else catches it. If you wrote only two branches, positive and negative, zero would have been reported as one of them, wrongly. Edge cases like zero are exactly where decision bugs hide.

</details>

### Halfway check: four quick questions

{{picture 07-034-0 | Halfway check: four quick questions. Qa x is 5. What does if (x > 3) (A) else if (x > 1) (B ) run? Is false && (10 / O > 1) a crash? Why or why not? © «2 © 2: Rewrite !(a > 5 || b > 5) without the ! QO a Why does this course always use ( ) with if?}}

Let’s check what’s stuck so far. Four quick questions. One. X is five. If x is greater than three, run A, else if x is greater than one, run B. Which runs? Two. Is false, and ten divided by zero greater than one, a crash? Why or why not? Three. Rewrite: not, a greater than five or b greater than five, without the not. Four. Why does this course always use curly braces with if?

<details class="answer" markdown="1"><summary>Show the answer</summary>

The answers. One: only A. Five is greater than one too, but the first true condition wins, so B is skipped. Two: no crash. And stops at false, so the division never happens. Although, to be precise, ten divided by zero written with plain numbers is caught by the compiler itself, as a division by a constant zero. With variables, short-circuiting is what saves you. Three: a less than or equal to five, and, b less than or equal to five.

The not flips each comparison, and or becomes and. Four: because without braces, only the next single statement is controlled, whatever the indentation suggests.

</details>
