---
chapter: 9
lesson: 1
---

# Methods and return values

## Code you can reuse, data you can keep {: data-t="111" }

### Where we’re heading: a till that remembers every order

{{picture 09-002-0 | Where we’re heading: a till that remembers every order. Terminal - real output (answers typed after each prompt) $ dotnet run Customer 1 (type 'done' to finish the order, 'close' to end the day) item: coffee how many coffee? 2 item: cake how many cake? 1 item: done 2 x coffee 4.40 1 x cake 3675) Total: 3). als) === End of day === Order 1: 8.15 Order 2: 5.40 2 orders, takings 13.55, average 6.78, biggest 8.15}}

Here’s where we’re heading: this chapter’s case study, the next version of Sunny Café’s till. Look at what’s new. The barista types the names of items, like coffee and cake, and the till looks up their prices on a menu. One customer can order any number of different items. And each order prints its own small receipt. And at the end of the day, the till lists every single order, not just the totals. That’s the promise from Chapter 8: the till now remembers. Inside, it uses a dictionary for the menu, lists for the orders, and several small methods, each with one job. By the end of the chapter, you’ll understand every line of it.

## Methods {: data-t="161" }

### Why methods? The copying problem

{{picture 09-003-0 | Why methods? The copying problem. Copy and paste A method the same lines in many places write it once, give ita name The ask-until-valid loop, copied for every question e int coffees = Readint('Coffees? ', 0, 20); e Fix a bug? Fix it in every copy e Fix a bug once: every use is fixed e Miss one copy? The bug stays e The name says what it does e Long programs, hard to read e@ Short programs that read like a story}}

Why do we need methods? In Chapter 8, the day till asked for coffees and cakes with two almost identical validation loops. If the café added tea and juice, that would be four copies. That’s the copying problem. With copy and paste, every fix must be made in every copy. Miss one, and the bug stays there. And the program gets long and repetitive, which makes it hard to read and easy to break. A method solves this.

You write the code once, give it a name, like ReadInt, and then use it wherever you need it, with one line. Fix a bug in the method, and every use is fixed at once. And the name tells the reader what the code does, without making them read how. Remember the principle from Chapter 8: don’t repeat yourself. Methods are the main tool for following it.

### Methods you’ve already been using

{{picture 09-004-0 | Methods you’ve already been using. You wrote class Method What it does Console.WriteLine('Hi') Console WriteLine Prints a line int.Parse('42') int Parse Turns text into a number Math.Round(2.345m, 2) Math Round Rounds a number name.ToUpper() string ToUpper Returns a capitalised copy DateTime.IsLeapYear(2024) DateTime IsLeapYear Answers true or false}}

You’ve actually been using methods since Chapter 5. Every one of these is a method that somebody at Microsoft wrote, so that you could use it with one line. `Console.WriteLine`: the class Console, the method WriteLine. It takes a string, and prints it. `int.Parse` takes text, and returns a number. `Math.Round` takes a number and a count of decimal places, and returns the rounded number. ToUpper is a little different: it’s called on a particular string, `name.ToUpper`.

It works on that string, and returns a new one. You’ll learn why some methods are called on a class, and others on a value, in Chapter 10. And `DateTime.IsLeapYear` answers a question with true or false. You never had to see how any of these work inside. You just used their names. That’s exactly what your own methods will let you, and your teammates, do.

### FirstMethod: naming a piece of code

{{code 09/FirstMethod/Program.cs 1-13}}

Here’s your first method, in a program called FirstMethod. Look at the bottom first, lines 8 to 13. That’s the method. Line 8 is its header: static void PrintBanner, and empty brackets. The body, between curly braces, prints a three-line banner. Defining a method like this doesn’t run it. It just teaches the program a new command. Line 2 runs it. PrintBanner, brackets, semicolon. This is called calling the method. When the program reaches this line, it jumps into the method, runs its body, and then comes back, and carries on with the next line.

And the same method is called three times, on lines 2, 4, and 6, between other statements. Three banners, from one definition. Methods can go at the bottom of a program with top-level statements, after all the other statements. These are called local functions. In Chapter 10, you’ll put methods inside classes instead, but the idea is the same.

### FirstMethod, running

{{picture 09-006-0 | FirstMethod, running. Terminal - real output $ dotnet run Order 1: 2 coffees Onder 2: 1 cake}}

The real output: the banner, order one, the banner again, order two, and the banner a third time. Now imagine the café changes its name. With the banner copied three times, you’d change three places. With a method, you change one line inside it. That’s the benefit, even in a program this small. And you’ve already been calling methods since Chapter 5: `Console.WriteLine` is a method someone else wrote, and `int.Parse` is another. Now you can write your own.

### Reading a method header

{{picture 09-007-0 | Reading a method header. Part Meaning Example static static It can only use its own parameters and variables return type What kind of value it gives back; void means void, int, decimal nothing What it does, in PascalCase, usually starting with hame PrintBanner, ReadInt a verb ( parameters ) The inputs it needs, each with a type and a name (string name, int min) The statements that run when it's called ( ) ( body )}}

Every method header has the same parts. Let’s name them. Static. For a method like these, written at the bottom of a program, static means: this method can only use its own parameters and its own variables, not the variables of the code around it. That keeps each method independent, which is good practice, and you’ll see the real error message for breaking this rule later. In Chapter 10, static also appears inside classes, with a related meaning.

The return type: the kind of value the method gives back when it finishes. Void means it gives nothing back. It just does something, like printing. The name. Method names in C# use PascalCase: every word starts with a capital, including the first. And a good method name usually starts with a verb, because a method does something: `PrintBanner`, Read int, Calculate total. The parameters, in brackets: the inputs the method needs. Empty brackets mean it needs nothing. And the body, in curly braces. Let’s look at parameters next.

## Parameters {: data-t="477" }

### Parameters: giving a method what it needs

{{code 09/Parameters/Program.cs 1-15}}

A method becomes much more useful when you can give it information. Here’s a program called Parameters. Line 7: static void Greet, and in brackets, string name. That declares a parameter: a variable called name, of type string, which the method can use in its body. It’s like an empty box that gets filled each time the method is called. Lines 2 and 3 call Greet with different values: Ana, and Ben. The value you pass in a call is called an argument.

So name is the parameter, and Ana is the argument. Each call fills the box with a different value. A method can have several parameters, separated by commas. PrintLine takes a char and an int, and prints that character that many times. When you call it, the arguments go in the same order: the star, then 20.

{{picture 09-009-0 | Parameters: giving a method what it needs. Terminal - real output $ dotnet run Welcome to Sunny Cafe, Ana! Welcome to Sunny Cafe, Ben! KKKKKKKKKKKKKKEKKKEKE}}

The real output: two different welcomes from one method, a line of 20 stars, and a line of ten dashes. One method, many uses, because the parameters change what it does.

## Return values {: data-t="557" }

### Return values: methods that give back an answer

{{code 09/ReturnValues/Program.cs 2-17}}

Many methods calculate something and give the answer back. Here’s a program called ReturnValues, using Sunny Café’s prices again. Line 12: static decimal LineTotal. Decimal, instead of void, is the return type. It promises that this method gives back a decimal. Line 14 keeps the promise with the word return: work out quantity times price, and send it back to whoever called the method. And line 2 uses the answer. Decimal `coffee = LineTotal`, three, 2.20.

The call is replaced by the value it returns, 6.60 which is stored in coffee. A method call that returns a value can be used anywhere a value can: in a variable, in a calculation, or inside curly braces in a string. Line 17 is a shorter way to write a method whose body is a single expression. An arrow, then the expression, and no return keyword. This is called an expression-bodied method. And look at line 8: Vat is called right inside the interpolation.

{{output 09/ReturnValues}}

The real output: coffee 6.60 cake 7.50 VAT 3.24 and the total 17 34, the same numbers as the bill in Chapter 6, now calculated with methods. And 2026 is not a leap year. We’ll look at that method next.

### Practice: predict the output

{{code 09/PredictCalls/Program.cs 1-9}}

Let’s practise reading method calls. Three tiny methods at the bottom: Add, Double, and Say. Predict all five lines of output. Watch the calls inside calls: the inner call always happens first.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 09/PredictCalls/Program.cs 1-9}}

Line 2: Add of two and three is five. Then Double of five is ten. When calls are nested, they’re worked out from the inside out, just like brackets in maths. Line 3: Say prints Middle, in square brackets.

{{code 09/PredictCalls/Program.cs 1-9}}

{{output 09/PredictCalls}}

Line 4: Double of one is two, Double of two is four, and Add of two and four is six. The real output: Start, ten, Middle, six, End. Notice too that the method definitions at the bottom didn’t print anything by themselves. Code inside a method only runs when it’s called.

</details>

### Methods calling methods

{{code 09/Nesting/Program.cs 1-11}}

{{output 09/Nesting}}

Methods can call other methods. That’s how big programs are built: big jobs made of smaller jobs. Here’s a program called Nesting. The main program makes one call: OrderTotal, three coffees and two cakes. OrderTotal calls LineTotal twice, adds the results, and then calls Vat. It doesn’t need to know how those work. It just uses them. And the two small methods do the detailed work. The real output: 17 34, the same as the bill in Chapter 6.

When the program runs, it goes from the main program into OrderTotal, then into LineTotal and back, LineTotal again and back, Vat and back, and finally back to the main program. The computer keeps track of where to return to with something called the call stack, which you’ll see in the debugger in Chapter 10.

### return can leave early

{{code 09/ReturnValues/Program.cs 19-24}}

{{code 09/LeapTrace/Program.cs 1-11}}

Here’s the leap year method from the last program. It’s the Chapter 7 challenge, turned into a method. It takes a year, and returns a bool: true or false. Line 21: if the year divides by 400 return true. The word return doesn’t just give back a value. It also leaves the method immediately. Nothing below it runs. So these early returns work like the guard clauses in Chapter 7, but for a method. Line 22: otherwise, if it divides by a hundred, return false.

And line 23: otherwise, it’s a leap year if it divides by four. Every path through the method returns a value. That’s required: if you declare a return type, every path must end with a return. You’ll see the error for forgetting this in the mistakes section. This is a big improvement over the challenge version. Anyone can now write IsLeapYear, of 2024, without knowing, or caring, how the rule works. The method hides the details behind a clear name. That’s called abstraction, and it’s how large programs stay understandable.

### Practice: which return runs?

{{code 09/LeapTrace/Program.cs 1-11}}

Practice tracing returns. For each of these four years, which return line runs, and what’s the answer?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 09/LeapTrace/Program.cs 1-11}}

1900: it doesn’t divide by 400 but it does divide by a hundred, so the second return runs: false. 2000: it divides by 400 so the very first return runs: true. The other lines never run.

{{output 09/LeapTrace}}

2024 and 2026 both reach the last line. 2024 divides by four, true. 2026 doesn’t, false. And the real output agrees. Notice that the order of the checks matters, exactly like the else if chains in Chapter 7: the most specific rule, 400, comes first.

</details>

### What happens during a method call

{{picture 09-018-0 | What happens during a method call. 1. The call argumen 2. The method run$sue do 3. Back with the answer decimal coffee = LineTotal(3, quantity = 3, price = 2.20 > return 6.60 coffee = 6.60, carry on 2.20m);}}

Let’s slow down a single method call, to see exactly what happens. One: the program reaches the call, LineTotal, three, 2.20. It pauses the current line. Two: it jumps into the method. The arguments are copied into the parameters, in order: quantity becomes three, and price becomes 2.20. The body runs, and reaches return, with 6.60. Three: the program jumps back to exactly where it left off. The call is replaced by the returned value, 6.60 which goes into coffee.

And the program carries on with the next line. Every method call, however complicated, follows these three steps. When you use the debugger in Chapter 10, you’ll be able to watch them happen, one line at a time.
