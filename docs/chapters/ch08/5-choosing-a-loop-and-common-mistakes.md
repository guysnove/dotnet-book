---
chapter: 8
lesson: 5
---

# Choosing a loop, and common mistakes

## Choosing a loop {: data-t="3311" }

### Which loop should I use?

{{picture 08-072-0 | Which loop should I use?. Situation Best loop Example for Repeat a known number of times for (int i = 1; i <= 10; i++) Visit every item in a collection foreach foreach (char c in word) Repeat until something happens while while (guess != secret) Run at least once, then maybe repeat do-while a menu Ask until the input is valid while (true) + AskUntilValid break}}

You now know four loops. Here’s how to choose. When you know how many times to repeat, use for. When you want every item in a collection, use foreach. It’s the simplest and safest. When you repeat until something happens, and you don’t know when, use while. When the body must run at least once, like a menu, use do while. And for asking until the input is valid, while true with a break is a clear, common pattern.

In practice, foreach and for are the loops you’ll use most in web applications, because web applications spend most of their time working through lists: lists of tasks, products, orders, and users.

### TaskFlow preview: looping over dates

{{code 08/NextSevenDays/Program.cs 1-10}}

Here’s a TaskFlow preview: a seven-day view, showing which day a task is due. A for loop counts days from zero to six. Each iteration adds d days to the start date, with AddDays from Chapter 6. So day zero is the start date itself, and day six is six days later. The conditional operator adds a marker when the day is the due date. And the format, three d’s, two d’s, three M’s, prints the short day name, the day number, and the short month name.

{{output 08/NextSevenDays}}

The real output: a week starting on Wednesday the fourth of November, with the task marked as due on Saturday the seventh. The day names depend on your computer’s language settings, like the number formats in Chapter 6. Calendar pages on real websites are built with loops exactly like this one.

### How fast is a loop?

{{code 08/LoopSpeed/Program.cs 1-10}}

{{output 08/LoopSpeed}}

Just for fun: how fast is a loop? This program adds up the numbers from zero to a hundred million minus one, and times itself with a Stopwatch, a class from .NET for measuring time. The sum is stored in a long, because the answer is far too big for an int. Remember int’s limit of about 2 billion from Chapter 6. With an int, the sum would overflow silently. I ran it with dotnet run, `-c`, Release, which builds an optimised version of the program.

The real result: a hundred million additions in about a fifth of a second. A second run took a little longer, because this computer was busy with other work, so times like these always vary. Loops are fast. When a program is slow, the cause is almost never a simple loop. It’s usually waiting for something: the network, a disk, or a database. You’ll learn to find those bottlenecks later in the course.

### Loops and decisions together: counting grades

{{code 08/GradeCounts/Program.cs 1-17}}

Most real loops contain decisions. Here’s a teacher’s tool that counts how many students got each grade. It brings together the grades from Chapter 7 and the loops from this chapter. Eight scores in an array, and five counters, one per grade, declared on one line. You can declare several variables of the same type at once, separated by commas. For each score, a switch statement with relational patterns decides which counter to increase. Each case is written on one line, with its break.

{{output 08/GradeCounts}}

The real output: eight students, two A’s, one B, two C’s, two D’s, and one F. Let’s check one: the A’s are 95 and 91. Correct. Loop over the data, decide about each item, and count or total the results. That pattern is at the heart of every report a web application ever produces.

### TaskFlow preview: counting overdue tasks

{{code 08/OverdueCount/Program.cs 10-25}}

One last TaskFlow preview. The dashboard will show how many tasks are overdue. Here’s that calculation, with five due dates in an array. Two accumulators: a count of overdue tasks, and the most days late. For each due date: if it’s before today, count it, work out how many days late it is, and keep the biggest.

{{output 08/OverdueCount}}

The real output: two of five tasks are overdue, and the latest is seven days late. The 20 eighth of October is seven days before the fourth of November. Correct. The fourth of November itself isn’t counted, because a task due today isn’t late yet. In Chapter 24, the dates will come from a database instead of an array, but this loop will barely change.

### When for beats foreach: finding the warmest day

{{code 08/WeekTemps/Program.cs 1-17}}

Here’s an example where for is the better choice. We have a week of temperatures in one array, and the day names in another. We want the average, and the name of the warmest day. The loop counts i from zero while less than the length. Because we have the position i, we can use it in both arrays: temps at i, and later, days at the same position. Inside, add to the sum, and if this temperature beats the warmest so far, remember its position, not its value.

{{output 08/WeekTemps}}

The real output: an average of 18 degrees, and the warmest day was Thursday, at 22. A foreach loop would give us each temperature, but not its position, so we couldn’t find the matching day name. When you need the position, use for. In Chapter 9, you’ll learn better ways to keep related values together, so you won’t need two separate arrays.

## Common mistakes {: data-t="3688" }

### Mistake 1: the infinite loop

{{picture 08-082-0 | Mistake 1: the infinite loop. Terminal - real output (stopped with Ctrl+C) $ cat Program.cs int count = 1; while (count <= 3) ( Console.WriteLine($'Count is (count)'); ) $ dotnet run Count is 1 Count is 1 Count is 1 Count is 1 Count is 1 7 (more than 300,000 Lines in about two seconds) AC}}

Now the common loop mistakes, made on purpose. Mistake one is the most famous: the infinite loop. This loop prints count while count is three or less. But nothing inside the loop ever changes count. It’s always one, so the condition is always true, and the loop never ends. When I ran it, it printed count is one more than 300,000 times in about two seconds, until I stopped it with Control C. That’s how fast a computer is, and why an infinite loop can make a program freeze, or fill a disk with output.

If your program ever seems stuck, press Control C, and then check every loop: does something inside it change the condition, so it can eventually become false? The fix here is count plus plus inside the loop.

### Mistake 2: off by one

{{picture 08-083-0 | Mistake 2: off by one. Terminal - real output (path shortened) $ cat Program.cs int[] prices = ( 2, 4, 6); int total = 0; for (int i = 0; i <= prices.Length; i++) ( total += prices[il]; Ip Console.WriteLine(total); $ dotnet run Unhandled exception. System. IndexOutOfRangeException: Index was outside the bounds of the array. at Program.<Main>$(String[] args) in ../Mistakes/Program.cs:line 5}}

Mistake two is the off-by-one error: a loop that runs one time too many, or one too few. This array has three prices, at positions zero, one, and two, because counting starts at zero. The loop runs while i is less than or equal to the length, which is three. So it tries positions zero, one, two, and three. There is no position three. Crash: index out of range, on line 5. It’s the same exception you saw in Chapter 5 with args.

The fix: i less than `prices.Length`, not less than or equal. That’s why for loops so often start at zero and use less than. They match how positions are numbered. Even better: use foreach, which can’t go out of range.

### Mistakes 3 to 5: semicolons, scope and changing the counter

{{picture 08-084-0 | Mistakes 3 to 5: semicolons, scope and changing the counter. Real output - # shows the code built (paths shortened) $ # for (int i = 1; i <= 3; i++); ( Console.WriteLine('Hello'); ) Program.cs(1,29): warning CS0642: Possible mistaken empty statement Hello $ # for (..) (.. ) Console.WriteLine($'Last: (i)'); Program.cs(5,28): error CSQ0103: The name 'i' does not exist in the current context $ # for (int i = 0; i < 10; …}}

Three more mistakes, built and run for real. A semicolon after the for line. The loop repeats an empty statement three times, and then the block runs once. Hello is printed just once. Same warning as in Chapter 7: possible mistaken empty statement. Using the counter after the loop. The variable i was declared in the for line, so it only exists inside the loop. Error CS0103. If you need the value afterwards, declare the variable before the loop.

And changing the counter inside the body. This loop adds one to i in its body, and again in the for line, so it skips every other number: zero, two, four, six, eight. Sometimes that’s intended, but usually it’s a mistake. Let the for line control the counter, and don’t touch it inside the body.

### Mistake 6: stopping a loop with == on doubles

{{code 08/DoubleLoop/Program.cs 1-11}}

Here’s a sneaky loop bug that connects to Chapter 6. This loop adds 0.1 to x until x equals exactly one. Ten steps, surely. I added a safety counter, so it can’t run forever. The condition: x is not one, and the safety counter is below 15.

{{picture 08-086-0 | Mistake 6: stopping a loop with == on doubles. Terminal - real output $ dotnet run x = 0.1 xX = 0.2 X = 0.30000000000000004 X = 0.9999999999999999 xX = 1.0999999999999999 x = 1.5000000000000002 Stopped by the safety Limit: x never equalled 1.0}}

And the real output, with some lines cut to fit. Remember that doubles can’t store 0.1 exactly. After ten additions, x is zero point 999, not one. The loop sails straight past one, and only the safety limit stops it. Without that limit, this would be an infinite loop. The fix: never use equals or not equals to stop a loop on a double. Use less than, like while x is less than one. Or count with an int, and calculate the double from it.
