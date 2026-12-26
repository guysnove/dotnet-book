---
chapter: 6
lesson: 5
---

# Comparing and formatting

## Worked example {: data-t="4173" }

### Worked example: a parking meter

{{code 06/ParkingMeter/Program.cs 1-13}}

Let’s work through one more complete example together, because it combines several ideas in a clever way. A car park charges one euro 50 for every started hour, and the first ten minutes are free. So 75 minutes means 65 charged minutes, which is two started hours. Two constants: the `PricePerHour`, as a decimal, and the free minutes, as an int. Read the minutes parked. Line 8 subtracts the free minutes. But what if someone parked for only eight minutes? Eight minus ten is minus two, and a negative charge makes no sense. `Math.Max` of zero and the result picks whichever is bigger, so the answer can never go below zero. That’s a neat way to set a lower limit without a decision.

Line 9 is the clever part. We need to round up to whole hours: 65 minutes must become two hours. Integer division always rounds down. But if you add 59 before dividing by 60 any leftover minute pushes the result up to the next hour. 65 plus 59 is 124, divided by 60 is two. Exactly 60 minutes plus 59 is 119, divided by 60 is still one. This add-then-divide trick is a classic way to round up with whole numbers. And line 10 multiplies an int by a decimal, giving the price as a decimal.

### ParkingMeter, tested four ways

{{picture 06-068-0 | ParkingMeter, tested four ways. Terminal - real output (four separate runs) $ dotnet run # 8 Charged time: 0 min -> 0h To pay: EUR 0.00 $ dotnet run # 70 Charged time: 60 min -> 1h To pay: EUR 1.50 $ dotnet run # 75 Charged time: 65 min -> 2 h To pay: EUR 3.00 $ dotnet run # 130 Charged time: 120 min -> 2 h To pay: EUR 3.00}}

I tested it with four carefully chosen values. The number after each hash sign is what I typed, and I’ve left out the question line to save space. Eight minutes: inside the free period. Zero charged, nothing to pay. `Math.Max` did its job. 70 minutes: exactly 60 charged minutes, one hour, 1.50. This is an edge case, exactly on the boundary, and it’s correct: one hour, not two. 75 minutes: 65 charged, so two started hours, three euros.

And 130 minutes: exactly 120 charged, two hours, three euros. Notice how the test values were chosen: one below the limit, one exactly on a boundary, one just over a boundary, and one more on a boundary. Bugs love boundaries. Testing right at the edges, and one step either side, is one of the most effective habits a developer can have.

## Comparing values {: data-t="4350" }

### Comparison operators: questions with true/false answers

{{picture 06-069-0 | Comparison operators: questions with true/false answers. Operator Asks Example Result == i 17 == 17 true Equal to? l= Not equal to? 17 != 17 false <> Less than? Greater than? 12.5 < 20 true <= >= Less / greater than or equal to? 17 >= 18 false = puts a value in a box. == asks w wo values are equal. Mixing them up is a classic mistake}}

Now, bool values. Where do true and false come from? Mostly from comparisons. A comparison operator asks a question about two values, and the answer is a bool. Two equals signs ask: are these equal? 17 equals equals 17 is true. Exclamation mark, equals, asks: are these different? 17 is not different from 17 so that’s false. Less than, and greater than, work as in maths. 12.5 is less than 20: true. And less than or equal, greater than or equal. 17 is not greater than or equal to 18: false. Be very careful with the equals sign.

One equals sign means assignment: put this value in the box. Two equals signs ask a question: are these the same? Confusing them is one of the most common mistakes in programming, in every language. Luckily, C# usually catches it with a compiler error.

### Compare: storing answers in bool variables

{{code 06/Compare/Program.cs 1-16}}

Here’s a program called Compare. It’s about whether someone can buy something at a shop. An age of 17 and a balance of 12.50. Four comparisons, printed directly. Line 10 stores the answer to a comparison in a bool variable called isAdult. Bool variables are often named like questions: is something, has something, can something. Line 11 does the same for hasMoney. Lines 12 to 14 combine bools with logical operators. Two ampersands mean and: true only if both sides are true. Two vertical bars mean or: true if at least one side is true.

And an exclamation mark in front means not: it flips true to false, and false to true. And line 16 compares two strings: Tea with a capital T, and tea in small letters.

### Compare, running

{{output 06/Compare}}

Here’s the real output. 17 is not 18 or more: False. `age == 17`: True. Age is not 17: False. The balance is under 20: True. `isAdult` and `hasMoney`: False, because isAdult is false, and and needs both. `isAdult` or `hasMoney`: True, because hasMoney is true, and or needs just one. Not isAdult: True. And Tea with a capital T is not equal to tea in small letters. String comparison is case-sensitive, just like C# itself.

That matters a lot when checking things users type, like email addresses. Right now, these true and false values are just printed. In Chapter 7, they’ll control what your program does: if the customer is an adult, sell the item, otherwise, refuse. That’s where bools become powerful.

### Strings never change

{{picture 06-072-0 | Strings never change. Terminal - real output $ cat Program.cs string s = 'tea'; s.ToUpper(); Console.WriteLine(s); s = s.ToUpper(); Console.WriteLine(s); $ dotnet run tea TEA}}

In Chapter 5, I promised to explain something about strings: they never change. Here’s a real experiment that shows what that means. Line 2 calls ToUpper on s, but doesn’t store the result anywhere. Line 3 prints s. Line 4 calls ToUpper again, and this time assigns the result back to s. Line 5 prints it. The output: tea, in small letters, then TEA, in capitals. The first ToUpper did make a capital-letter copy, but nobody kept it, so it was thrown away, and s was untouched. Strings in C# are immutable, which means they can’t be changed once created. Methods like ToUpper, Trim, and Replace always give you a new string.

If you want to keep it, you must store it, like line 4 does. Forgetting this is a very common bug: the code runs, but nothing seems to happen.

### More string methods: searching and slicing

{{code 06/StringMethods/Program.cs 1-13}}

Since strings are values you’ll use constantly, here are a few more of their methods. This program cleans up and examines an email address, the kind of thing a sign-up page does. The email has stray spaces, and a mix of capitals. Line 4 chains two methods: Trim removes the spaces, and then ToLower makes it all small letters. Each method returns a new string, so you can call the next method on it straight away.

The result is stored in clean. Line 7 asks whether it contains an at sign. Line 9 finds the position of the at sign with IndexOf. Positions count from zero. Lines 11 and 12 use Substring to cut out pieces. Substring with two numbers means: start at this position, and take this many characters. With one number, it means: start here and take everything to the end. And line 13 replaces every dot with the word dot, in spaces.

### StringMethods, running

{{output 06/StringMethods}}

Here’s the real output. The cleaned address, with no spaces and all small letters. Its length, 23 characters. It contains an at sign. The at sign is at position 11 counting from zero. So the first 11 characters, positions zero to ten, are the user name: `ana.learner`. And everything after position 11 is the domain: `example.com`. Finally, the version with the dots replaced. Real sign-up pages clean up email addresses like this before saving them, so that a user who types spaces or capitals can still log in later.

You don’t need to memorise these methods. In VS Code, type a string variable’s name and a dot, and IntelliSense lists every method a string has, with a short description of each.

## Formatting numbers {: data-t="4748" }

### Formatting: making numbers look right

{{code 06/Formatting/Program.cs 1-13}}

Calculating the right number is half the job. The other half is displaying it nicely. Here’s a program called Formatting. Three values: a price of 3.5, a ratio of two thirds, and a visitor count of over a million. Inside the curly braces, after the value, a colon and a format code control how the value is shown. F two means fixed-point, with two decimal places. F three means three. N zero means a number with thousands separators, and zero decimal places. P one means a percentage, with one decimal place.

It multiplies by 100 for you. Line 12 shows alignment. A comma and a number after the value set the width of the space it takes up. A negative number, like minus eight, means left-aligned. A positive number means right-aligned, which is what you want for columns of numbers. And you can combine width and format: price, comma eight, colon F two. And line 13 uses three more methods from the Math class: Max, the bigger of two numbers; Sqrt, the square root; and Pow, a number raised to a power. Two to the power of ten.

### Formatting, running

{{picture 06-076-0 | Formatting, running. Terminal - real output (this computer: dot for decimals, comma for thousands) $ dotnet run B05) So BG) 0. 6666666666666666 0.667 1,234,567 23.7 % [Tea ll 3.50] Max: 9, Sqrt: 4, Pow: 1024}}

Here’s the real output. The price on its own: 3.5. With F two: 3.50, which is how prices should look. The ratio on its own: 0.6, six, six, and so on, 16 digits. With F three: zero point 667. Notice that formatting rounds, it doesn’t cut. And the visitors: 1 million, 234,000, 567, with commas, much easier to read. The percentage: 23.7%. In the alignment line, the square brackets show the edges of each space. Tea is on the left of its eight characters, and 3.50 is on the right of its eight. That’s how the case study lines up its columns.

And the Math methods: nine, four, and 1,024. One reminder about region settings. This computer uses a dot for decimals and a comma for thousands. On a computer set to Portuguese or German, the same program prints three comma five zero, and uses dots or spaces between thousands. The percentage might also look slightly different. That’s not a bug, it’s the program respecting the user’s language. There’s also a C format, for currency, which shows your region’s currency symbol. Because it changes from computer to computer, this course writes the currency explicitly instead.

### A type you’ll use in TaskFlow: DateTime

{{code 06/Dates/Program.cs 1-10}}

One more type, because the course project, TaskFlow, will depend on it. TaskFlow is a task manager, and tasks have due dates. Dates and times are stored in a type called DateTime. You used `DateTime.Now` in Chapter 5. Here’s a little more. Line 2 creates a specific date: the year, the month, and the day. The word new creates a new value. You’ll learn exactly what new means in Chapter 10. Line 3 adds ten days, with AddDays.

It handles all the awkward parts for you: months of different lengths, leap years, and so on. Lines 5 and 6 print the dates with a format, and the day of the week. Line 8 subtracts one date from another. The result is a TimeSpan, a type that represents a length of time. Its Days property gives the number of whole days. And line 10 compares dates with greater than, giving a bool: is the twentieth of November after the due date?

{{output 06/Dates}}

The real output shows the dates, that the fourteenth of November 2026 is a Saturday, ten days to finish, and True, it would be overdue. Deciding whether a task is overdue is exactly what TaskFlow will do.

### Looking ahead: the types inside a TaskFlow task

{{picture 06-079-0 | Looking ahead: the types inside a TaskFlow task. A task has... Type Example An id number int 42 A title string 'Write chapter summary' Is it done? bool false A priority, 1to 3 int A due date (optional) DateTime? 2026-11-14, or null A cost estimate (if any) decimal? 120.00m, or null}}

Let’s connect this chapter to the main course project. From Chapter 17, you’ll build TaskFlow, a web application for managing tasks. Here are the values one task will hold, and the types you’d choose for them. Everything in this table uses what you’ve just learned. An id number, to identify each task: an int. A title: a string. Whether it’s done: a bool. A priority from one to three: an int. An optional due date: a nullable DateTime, because not every task has a deadline.

And, if the task has a cost estimate, a nullable decimal, because it’s money, and it’s optional. In Chapter 10, you’ll group values like these into a single object, a task, with a class. And in Chapter 23, Entity Framework will store each one in a database column of the matching type. So the type choices you make really matter: they shape the whole application.
