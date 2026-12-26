---
chapter: 7
lesson: 4
---

# Short choices and TaskFlow’s status

## The conditional operator ?: {: data-t="2736" }

### Ternary: a one-line choice between two values

{{code 07/Ternary/Program.cs 1-9}}

{{output 07/Ternary}}

Here’s the last decision tool, for small choices between two values. It’s called the conditional operator, and it’s often called the ternary operator, because it has three parts. Here’s a program called Ternary. Look at line 3, inside the curly braces. In brackets: a condition, `items = 1`. Then a question mark, then the value to use if it’s true: item. Then a colon, then the value if it’s false: items. Read it as: is items one?

If so, item, otherwise, items. This solves a tiny but very common problem: one item, two items. Getting singular and plural right makes a program feel polished. Line 5 does the same after changing items to three. And line 8 uses it to choose a string, and store it in a variable. If it’s over 25 degrees, iced coffee weather, otherwise hot coffee weather. The real output: you have one item, you have three items, and iced coffee weather, because 31 is over 25. Use the conditional operator for short, simple choices between two values.

If you need to run statements, or there are more than two options, or the line gets long, use if or switch instead. Clarity always wins.

### TaskFlow preview: priority labels, and a warning about nesting ?:

{{code 07/PriorityLabel/Program.cs 1-16}}

Here’s another TaskFlow preview, which also shows one way not to use the conditional operator. In TaskFlow, each task will have a priority stored as a number, one, two, or three. But users want to see words and colours. The first switch expression turns the number into a label: one is High, two is Medium, three is Low. And a second switch expression turns the label into a colour. One decision feeds into the next. Splitting decisions into small, named steps like this keeps each one simple.

{{code 07/PriorityLabel/Program.cs 5-20}}

Now line 19. It’s legal to put a conditional operator inside another one. Is score more than eight? Great. Otherwise, is it more than five? Good. Otherwise, keep going. It works, but it’s hard to read, and it gets worse with every extra level. If you find yourself nesting question marks, use a switch expression or an else if chain instead.

{{output 07/PriorityLabel}}

The real output. Priority one is High, shown in red. I also ran it with priority three, and got Low, shown in grey. And the nested version gives good, which is correct, but you had to think hard to check it. Code that makes the reader think hard is code that will eventually hide a bug.

### Which decision tool should I use?

{{picture 07-057-0 | Which decision tool should I use?. Situation Best tool Example Do something, or not if if (total >= 15) (... ) Two different actions if / else adult > open account, else > refuse Several ranges if / else if / else score > grade Many exact values, run statements switch statement menu choice > action Choose a value by value or range switch expression age > ticket price Choose between two values count == 1? 'item': 'ite…}}

You now know six ways to make decisions. Here’s a guide to choosing between them. To do something or nothing, a plain if. For two different actions, if and else. For several ranges, like scores or temperatures, an else if chain. For many exact values where you need to run statements, like a menu, a switch statement. To choose a value based on exact values or ranges, a switch expression. And to choose between just two values, inside a line, the conditional operator. Often more than one tool would work. Pick the one that makes the code easiest to read. In C#, that very often means a switch expression for choosing values, and if for choosing actions.

### Questions beginners often ask

{{picture 07-058-0 | Questions beginners often ask. How many else ifs is too many? Can a condition call a method? Yes, if it returns a bool: If a chain compares one value with many name.StartsWith('A'), int.TryParse(...), options, a switch is usually clearer. DateTime.IsLeapYear‘(...). Is return the same as break? Should every if have an else? No. break leaves a switch (or a loop). return No. Add else only when something different leaves…}}

Here are four questions that beginners often ask about decisions. How many else ifs is too many? There’s no fixed number. But if a chain keeps comparing the same value with a list of options, a switch is usually clearer. Can a condition call a method? Yes, as long as the method returns a bool. StartsWith, TryParse, and `DateTime.IsLeapYear` all do. That’s very common. Is return the same as break? No. Break leaves a switch statement, or, as you’ll see next chapter, a loop. Return leaves the whole program, at least in a program with top-level statements.

In Chapter 9, you’ll see that inside a method, return leaves just that method. And should every if have an else? No. Only add an else when something different really needs to happen. An empty else, or one that repeats what would have happened anyway, is just clutter.

### Why the brackets around ?: inside { }

{{picture 07-059-0 | Why the brackets around ?: inside { }. Real compiler output (path shortened, first two of four errors) $ # Console.WriteLine($'(count == 1 ? 'item' : 'items')'); Program.cs(2,20): error CS8076: Missing close delimiter ')' for interpolated expression started with '('. Program.cs(2,22): error CS8361: A conditional expression cannot be used directly in a string interpolation because the ':' ends the interpolation. Paren…}}

You may have noticed that in the Ternary program, the conditional operator inside the curly braces was wrapped in round brackets. Here’s why. I removed the brackets and built it. Four errors, and the second one explains everything: CS8361, a conditional expression cannot be used directly in a string interpolation, because the colon ends the interpolation. Parenthesize the conditional expression. Remember the colon in curly price colon F two? Inside interpolation braces, a colon starts a format.

So C# thinks the colon of the conditional operator is the start of a format. The fix is exactly what the message says: put round brackets around the whole conditional expression.

### Write conditions people can read

{{picture 07-060-0 | Write conditions people can read. Hard to read Easy to read the reader must decode it named steps, one idea each if (1(t >= 8 & t < 19) || d == 6 || d bool isWeekend = = == 7 && !(t >= 9 & t < 17)) day is 6 or 7; = int opens = isWeekend ? 9 8; int closes = isWeekend ? 17 19) 5 bool isOpen = hour >= opens && hour < closes; if (!isOpen) (.. )}}

{{picture 07-060-1 | Practice: which tool would you use?}}

One last piece of advice about conditions, which professional developers care about a lot: readability. On the left is a single condition that tries to decide whether the café is closed. It might even be correct, but nobody can tell at a glance. In fact, it has a bug. I tested it, and on a Saturday it says closed at every hour, even at ten in the morning. Can you see why? If finding the bug is hard, that’s exactly the problem. On the right, the same logic is broken into named steps, exactly like the opening hours exercise. `isWeekend`. Opens. Closes. `isOpen`. Each line holds one idea, and each name says what it means.

The final if reads like English: if not open. When a condition gets long, give its parts names. It costs a few lines, and saves hours of confusion.

### Practice: which tool would you use?

{{picture 07-061-0 | Practice: which tool would you use?. ? Show '1 task' or '3 tasks'}}

Quick practice. For each of these five situations, which decision tool would you choose?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 07-061-1 | Practice: which tool would you use?. ? Show '1 task' or '3 tasks' Turn a country code (PT, ES, FR...) into a country name switch expression Refuse a quantity that isn't a number if + TryParse (guard) Keyboard menu: each option runs several statements switch statement Shipping price by weight band (0-2 kg, 2-5 kg, 5+ kg) switch expression or else if}}

Singular or plural: the conditional operator. Two values, one tiny choice. A country code to a country name: a switch expression. Many exact values, each giving a value. Refusing a quantity that isn’t a number: an if with TryParse, as a guard clause. A keyboard menu where each option does several things: a switch statement. And a price by weight band: a switch expression with relational patterns, or an else if chain. Both are fine. Choose the one you find easiest to read. There’s often more than one good answer.

</details>

## Guided exercise 3 {: data-t="3236" }

### Exercise 3: day names with a switch expression

{{picture 07-062-0 | Exercise 3: day names with a switch expression. Create A console app called DayName Ask For a day number: 1 = Monday ... 7 = Sunday W Switch expression 1 'Monday', 2 > 'Tuesday', _ => 'nota day Weekend? bool isWeekend = day is 6 or 7; then an if Test 3,6 and 9}}

Guided exercise three practises the switch expression. Create a console app called DayName. Ask for a day number, where one is Monday and seven is Sunday. Use a switch expression to turn the number into the day’s name. The rules are exact values this time, not ranges: one arrow Monday, two arrow Tuesday, and so on. And the discard, underscore, for anything else: not a day. Then decide whether it’s the weekend. Here’s a new piece of syntax to try: day is six or seven.

The word is checks a value against a pattern, and or combines patterns. It’s a neat way to write: day equals six, or day equals seven. If it’s the weekend, print a message. Test it with three, six, and nine.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 07/DayName/Program.cs 4-19}}

Here’s one answer. The switch expression: seven exact values, and the discard. Notice the semicolon after the closing curly brace. The whole switch expression is part of one statement, string name equals, so it needs a semicolon at the end, which is easy to forget. The pattern check with is and or.

{{code 07/DayName/Program.cs 8-23}}

And the output, with an if for the weekend message.

{{picture 07-065-0 | Exercise 3, running. Terminal - real output (three separate runs) $ dotnet run Day number (1 = Monday ... 7 = Sunday): 3 Day 3 is Wednesday. $ dotnet run Day number (1 = Monday ... 7 = Sunday): 6 Day 6 is Saturday. Weekend! Sunny Cafe opens at 09:00. $ dotnet run Day number (1 = Monday ... 7 = Sunday): 9 Day 9 is not a day.}}

The real runs. Three is Wednesday. Six is Saturday, and the weekend message appears. And nine: day nine is not a day. The discard caught it. It reads a little oddly, though. Day nine is not a day. Can you improve it? For example, by checking the range first, with a guard clause, and printing a clearer message. That’s a good extra exercise.

</details>

## Guided exercise 4 {: data-t="3367" }

### Exercise 4: is Sunny Café open?

{{picture 07-066-0 | Exercise 4: is Sunny Café open?. Ask and validate A day (1-7) and an hour (0-23), each with TryParse and a range check Weekend? bool isWeekend = day is 6 or 7; Choose the hours Weekdays 08:00-19:00, weekends 09:00-17:00 (use ?:) Decide Open if hour >= opens && hour < closes Test Wed 8, Wed 19, Sat 8, Sun 16, day 9, hour 25}}

Here’s a fourth guided exercise, combining validation, patterns, the conditional operator, and if. Sunny Café wants a sign that says whether it’s open. Ask for a day from one to seven, and an hour from 0 to 23. Validate both, with TryParse and a range check. You can use the is pattern for the range. Work out whether it’s the weekend. Choose the opening hours with the conditional operator. Weekdays are 8 to 19, which is seven in the evening. Weekends are 9 to 17.

The café is open if the hour is at least the opening hour, and before the closing hour. Think about that carefully: at exactly 19 o’clock, on a weekday, is it open? And test these six cases.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 07/OpeningHours/Program.cs 3-18}}

Here’s one answer. Two guard clauses, each combining TryParse with a range pattern. The weekend check, and the conditional operator choosing the hours.

{{code 07/OpeningHours/Program.cs 12-27}}

And the decision. Greater than or equal to the opening hour, and strictly less than the closing hour. So at 19 o’clock exactly, the café has just closed. The colon 0 format prints the hour with two digits, so eight becomes 8.

{{picture 07-069-0 | Exercise 4, running. Terminal - real output (six separate runs; # shows day and hour typed) $ #3, 8 Open! Today's hours: 08:00-19:00 $ #3, 19 closed. Today's hours: 08:00-19:00 $ #6, 8 closed. Today's hours: 09:00-17:00 $ #7, 16 Open! Today's hours: 09:00-17:00 $ #9 Please enter a day from 1 to 7. $ #2, 25 Please enter an hour from 0 to 23.}}

The real results. Wednesday at eight: open. Wednesday at 19: closed, exactly at the boundary. Saturday at eight: closed, because weekends open at nine. Sunday at 16: open. And the invalid inputs are refused: day nine, and hour 25. Notice that the program stopped at the day, and never asked for the hour, thanks to the first guard clause. If yours matches all six, well done. This is exactly the logic behind the open now label on a map app.

</details>

## Decisions in TaskFlow {: data-t="3519" }

### TaskStatus: the decision TaskFlow makes for every task

{{code 07/TaskStatus/Program.cs 1-16}}

Let’s look ahead to the course project. TaskFlow will show each task with a status: done, overdue, due today, and so on. That’s a decision, and here it is, as a small program called TaskStatus. It uses the DateTime type from Chapter 6. The data: today’s date, a due date of the second of November, and a done flag. The due date is a nullable DateTime, because, as you learned, not every task has a deadline.

The first check: if the task is done, nothing else matters. Its status is just Done. Putting this first is an important design choice. A finished task should never be shown as overdue. Next: due is null means there’s no deadline. Is null is the recommended way to check for null in modern C#.

{{code 07/TaskStatus/Program.cs 13-28}}

Then: due before today means overdue, and we calculate by how many days. `due.Value` gets the actual date out of the nullable. That’s safe here, because we’ve already checked that it isn’t null. Then due today, and finally, due in a number of days.

{{output 07/TaskStatus}}

The real output: overdue by two days. In Chapter 24, this exact logic will decide which tasks TaskFlow shows in red. You’re already writing the kind of code a real web application needs.

### TaskStatus, tested with every kind of task

{{picture 07-073-0 | TaskStatus, tested with every kind of task. Real output - # shows the values set in the code before each run $ # due = 2 Nov, isDone = true Done $ # due = null, isDone = false No deadline $ # due = 4 Nov (today), isDone = false Due today $ # due = 7 Nov, isDone = false Due in 3 day(s)}}

A decision with five branches needs at least five tests. You’ve seen overdue. I changed the values at the top of the program, and ran it four more times. A task that’s done, with a due date in the past, shows Done, not overdue. The order of the checks protected us. No due date: No deadline. And no crash, even though due is null, because the null check comes before anything uses `due.Value`. Due on the fourth, which is today in this program: Due today.

And due on the seventh: due in three days. Every branch has now been run at least once. Testers call that full branch coverage, and it’s a good minimum standard for any decision you write.

## Worked example {: data-t="3673" }

### Worked example: a password checker

{{code 07/PasswordCheck/Program.cs 4-19}}

Let’s work through one more complete example, which combines almost everything from this chapter. It’s a password checker, like the hint you see on a sign-up page. The rule we’ll use is the one many security experts recommend today: length matters most. At least 12 characters, and not a well-known common password. First, three bools, each answering one question: is it long enough? Does it contain a space? And is it one of two very common passwords?

The first common check ignores case, so capital letters don’t sneak past it. Naming each check like this makes the decisions below read like plain English. Then the decision, in a carefully chosen order. Empty first. Common second. A common password is bad however long it is, so this check must come before the length check.

{{code 07/PasswordCheck/Program.cs 14-29}}

Too short third. It even calculates how many characters are missing, and uses the conditional operator to write character or characters correctly. And otherwise, it’s strong. The conditional operator adds a little extra praise for a passphrase with spaces, because several random words are both long and easy to remember. In Chapter 25, you’ll see that ASP.NET Core Identity has its own password rules that you can configure, but the decisions behind them look a lot like these.

### PasswordCheck, tested

{{picture 07-076-0 | PasswordCheck, tested. Terminal - real output (seven separate runs; # shows what was typed) $ # (nothing) Please type a password. $ # sunny Too short: add 7 more characters. $ # sunnycafe20 Too short: add 1 more character. $ # sunnycafe202 Strong enough. $ # PASSWORD123456 Too common - attackers try this one first. $ # Sunny2026Lisbon Strong enough. $ # coffee cake and tea Strong (a passphrase with spaces - great!)}}

Seven real runs. Sunny: too short, add seven more characters. Sunny cafe 20 11 characters: add one more character, singular. The conditional operator got the grammar right. Sunny cafe 202 exactly 12 characters: strong enough. The boundary works. Password 123456, in capitals: too common. It’s 14 characters long, so if the length check had come first, it would have been accepted. The order of the checks really matters. And the last two are strong, with extra praise for the passphrase.

A real password checker would use a long list of known common passwords, not just two. Storing and searching a list needs collections, which are coming in Chapter 9.

## Common mistakes {: data-t="3834" }

### Mistake 1: = instead of ==

{{picture 07-077-0 | Mistake 1: = instead of ==. Terminal - real compiler output (path shortened, a warning omitted) $ cat Program.cs int age = 20; if (age = 18) ( Console.WriteLine('Exactly 18'); ) $ dotnet build Program.cs(2,5): error CS0029: Cannot implicitly convert type 'int' to 'bool'}}

Now let’s make the classic decision mistakes on purpose, and see what really happens. Mistake one: a single equals sign in a condition. `age = 18`, with one equals sign, is an assignment. It puts 18 into age, and its result is 18 an int. But if needs a bool. So: error CS0029, cannot implicitly convert type int to bool. In some other languages, like C and JavaScript, this mistake isn’t an error, and it causes really nasty bugs. C# catches it for you. When you see cannot convert int to bool in an if, look for a missing equals sign.

### Mistake 2: a semicolon after if

{{picture 07-078-0 | Mistake 2: a semicolon after if. Terminal - real output $ cat Program.cs int age = 10; if (age >= 18); ( Console.WriteLine('Adult'); ) $ dotnet build Program.cs(2,15): warning CS0642: Possible mistaken empty statement $ dotnet run Adult}}

Mistake two is sneakier. A semicolon at the end of the if line. This builds, with just a warning: CS0642, possible mistaken empty statement. The semicolon ends the if right there. So the if controls an empty statement, nothing at all. And the block underneath isn’t part of the if any more. It’s just a block that always runs. And here’s proof. Age is ten, but the program prints Adult! This is exactly why you should never ignore warnings. The compiler spotted the bug before it ran, and politely told us. No semicolon after if, else, or switch lines.

### Mistake 3: no braces, and misleading indentation

{{picture 07-079-0 | Mistake 3: no braces, and misleading indentation. Terminal - real output $ cat Program.cs int x = 2; if (x > 3) Console.WriteLine('big'); Console.WriteLine('really big'); $ dotnet run really big}}

Mistake three is the reason this course always uses braces. Without braces, an if controls only the single next statement. Look at the indentation. It looks as if both lines belong to the if. But they don’t. Only the first one does. X is two, which isn’t bigger than three, so big is skipped. But really big is printed anyway, because it’s not part of the if at all. Indentation means nothing to the compiler. Only braces define a block.

A bug exactly like this, in Apple’s software in 2014, became famous as the goto fail bug, and it weakened the security of millions of devices. So: always use braces.

### Mistakes 4 and 5: switch fall-through, and a path with no value

{{picture 07-080-0 | Mistakes 4 and 5: switch fall-through, and a path with no value. Real compiler output - # shows the code built $ # case 'Mon': Console.WriteLine('Start of the week'); (no break) # case 'Fri': .. Program.cs(4,5): error CS$0163: Control cannot fall through from one case Label ('case 'Mon':') to another $ # if (score >= 90) ( grade = 'A'; ) else if (score >= 80) ( grade = 'B'; ) # Console.WriteLine (grade) ; Program.cs(…}}

Two more mistakes the compiler catches. Forgetting break at the end of a case: error CS0163, control cannot fall through from one case label to another. In some languages, the program would silently carry on into the next case. C# refuses, so this bug can’t happen. And a decision where one path forgets to give a variable a value. Here, grade gets a value for 90 or more, and for 80 or more, but there’s no else.

If the score is 70, grade is never set. The compiler notices that a path exists where grade is empty, and reports CS0165, use of unassigned local variable. The fix is an else branch, or giving the variable a starting value.

### Mistakes 6 and 7: chained comparisons, and missing switch cases

{{picture 07-081-0 | Mistakes 6 and 7: chained comparisons, and missing switch cases. Real output - # shows the code - lines shortened and wrapped $ # if (0 <a < 10) Program.cs(2,5): error CS0019: Operator '<' cannot be applied to operands of type 'bool' and ‘int' $ # string size = n switch ( < 3 => 'small', < 10 => 'medium' ); with n = 50 warning CS8509: The switch expression does not handle all possible values of its input type (it is …}}

And two final mistakes. In maths, you can write zero is less than a, which is less than ten. In C#, you can’t. The compiler works out zero less than a first, which gives a bool, true. Then it tries true less than ten, which makes no sense. Error CS0019. The correct way is: a greater than zero, and, a less than ten. Two comparisons, joined with and. And a switch expression without a discard.

The compiler warns: CS8509, the switch expression is not exhaustive, and it even gives an example: the pattern ten is not covered. I ignored the warning, and ran it with 50. The program crashed with a SwitchExpressionException: unmatched value was 50. One more reason to read every warning, and to always end a switch expression with a discard.

### A friendly message, or an exception?

{{picture 07-082-0 | A friendly message, or an exception?. Show a message Throw an exception for mistakes users make for things that should never happen e Typing 'two' instead of 2 e A negative age reaching the price code e Ascore of 150 e A switch with no matching rule e Anempty form field e A bug in your own code e Expected, normal, often e Unexpected, rare, must be noticed}}

You’ve now seen two ways for a program to react to a problem: printing a friendly message, and throwing an exception. When should you use which? Show a message for mistakes that users make. Typing a word instead of a number, a score out of range, an empty field. These are normal. They happen all the time, and the user can fix them. Crashing would be rude. Throw an exception for situations that should never happen if the rest of the program is correct.

A negative age reaching the price calculation means the validation was skipped somewhere: a bug. Hiding it would be worse than stopping, because the program would carry on with nonsense. In web applications, ASP.NET Core catches exceptions and shows an error page, while logging the details for developers, as you’ll see in Chapter 21. So: validate user input with messages, and use exceptions for bugs and impossible situations.
