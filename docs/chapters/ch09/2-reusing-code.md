---
chapter: 9
lesson: 2
---

# Reusing code

### Readint: the ask-until-valid loop, written once

{{code 09/ReadIntMethod/Program.cs 2-17}}

Now, the promise from Chapter 8: the ask-until-valid loop, written once, and reused with one line. Here’s ReadIntMethod. The method ReadInt takes three parameters: the question to ask, the smallest allowed value, and the biggest. It returns an int. Inside is the same while true loop from Chapter 8. Ask, try to parse, and check the range. But there’s no break here. Instead, when the answer is valid, return value. Return leaves the loop and the method at the same time, and hands the number back. That’s the cleaner way out that I mentioned in Chapter 8.

Notice that the error message uses min and max, so it always describes the right range. And now look at the top. Three questions, three lines. Each one asks, validates, and repeats as needed, with a different question and range. Compare that with the two copied loops in the day till. This is what methods are for.

### Readint, running

{{picture 09-020-0 | Readint, running. Terminal - real output (typed: 3, x, 25, 2, 5); dotnet run; How many coffees? 3; How many cakes? x; Please enter a whole number from 0 to 20. How many cakes? 25; Please enter a whole number from 0 to 20. How many cakes? 2; Table number? 5; Table 5: 3 coffee(s), 2 cake(s)}}

A real run. Three coffees, accepted first time. For cakes, x, then 25: both refused, with the right range in the message. Then two. And the table number, five, from 1 to 12. Same method, three different questions, all validated. From now on, whenever this course needs a number from the user, it’ll use ReadInt, and you’ll find it in the practice code, ready to copy into your own projects.

### Same types, wrong order

{{code 09/SwappedArgs/Program.cs 1-12}}

Here’s a method bug the compiler can’t catch. ApplyDiscount takes an amount and a percentage, both decimals. What if a call passes them the wrong way round? The method: amount minus amount times percent divided by a hundred. A 10% discount on 40 euros should give 36. Line 5 passes percent first, then total. The compiler is perfectly happy, because both are decimals. Line 6 passes them in the right order. And line 7 uses named arguments, which you’ll learn about in a moment: amount colon, percent colon. With names, the order doesn’t matter, and the meaning is obvious.

{{output 09/SwappedArgs}}

The real output: the wrong order gives six euros, a 90% discount, and the café loses money. The right order, and the named version, both give 36. When a method has several parameters of the same type, it’s easy to mix them up. Good parameter names, named arguments, and testing with known answers are your protection.

### Optional parameters and named arguments

{{code 09/OptionalNamed/Program.cs 1-9}}

{{output 09/OptionalNamed}}

Two more features that make methods pleasant to use. Here’s a program called OptionalNamed. Look at the last parameter on line 6: int `Quantity=1`. That’s an optional parameter, with a default value. If the caller doesn’t give a quantity, it’s one. So line 2 can leave the quantity out completely: one coffee. Line 3 gives the quantity by name: quantity, colon, two. That’s a named argument. It makes the call easier to read, because you can see what the two means.

And line 4 names every argument, which means they can even come in a different order. Price first, then item. The real output: one coffee, two cakes, and three teas, all from the same method. You’ll see named arguments a lot in ASP.NET Core, where methods often have many optional settings.

### Same name, different parameters?

{{picture 09-024-0 | Same name, different parameters? Real compiler output (path shortened); $ # three methods all called PrintPrice, at the bottom of Program.cs; Program.cs(11,13): error CS0128: A Local variable or function named 'PrintPrice' is already defined in this scope; Program.cs(16,13): error CS0128: A local variable or function named 'PrintPrice' is already defined in this scope; Program.cs(3,1): error CS1501: No overload for method 'PrintPrice' takes 2 arguments}}

Could we have several methods with the same name, but different parameters? One PrintPrice for an amount, another for an amount and a currency, and another for a quantity and a unit price? In C#, that’s called overloading, and you’ve used it already: `Math.Round` can be called with one argument, or two. So I tried it with three methods at the bottom of a program. And here’s the real result: errors. CS0128: a local function named PrintPrice is already defined. Methods written at the bottom of a program with top-level statements, local functions, can’t be overloaded. Each must have its own name. It’s a rule of that particular kind of method, and it’s useful to know, because the error message is confusing at first.

### Overloading inside a class

{{code 09/OverloadsInClass/Program.cs 7-22}}

Overloading does work for methods inside a class. Here’s a small preview of Chapter 10, with the same three methods inside a class called Prices. Static class Prices, and curly braces, create a class: a named container for methods. Inside, three methods all called Print, each with different parameters. The word public means they can be used from outside the class.

{{code 09/OverloadsInClass/Program.cs 1-16}}

The calls use the class name, a dot, and the method name: `Prices.Print`. That’s exactly the pattern of `Console.WriteLine` and `Math.Round`. Now you know what that dot means: the method Print, inside the class Prices.

{{output 09/OverloadsInClass}}

And C# picks the right overload from the arguments. One decimal: the first. A decimal and a string: the second. An int and a decimal: the third. The real output shows all three. In Chapter 10, you’ll write many classes, and this will feel natural.

### A method gets a copy

{{code 09/ValueCopies/Program.cs 1-16}}

Here’s an important detail about parameters, which surprises many beginners. This program passes a variable to a method that changes its parameter. Cups is three. AddOne is called with cups. Inside, `n++`, and it prints n. Then line 4 prints cups. Will it be three, or four?

{{output 09/ValueCopies}}

The real output: inside the method, n is four. But afterwards, cups is still three! When you pass a number to a method, the method gets a copy of the value, just like assigning one variable to another in Chapter 6. Changing the copy doesn’t change the original. So how should a method produce a new value? Return it, and let the caller decide what to do with it. That’s line 6: `cups = AddOneAndReturn`, of cups.

And now cups is four. This makes methods predictable: a method can’t secretly change your variables. In Chapter 10, you’ll see that objects behave differently, which is exactly why this difference matters.

### Each method has its own variables

{{code 09/MethodScope/Program.cs 1-10}}

{{output 09/MethodScope}}

Here’s a related rule about variables inside methods. Both the main program and the method ShowTotal have a variable called total. Is that a problem? The main program’s total is a hundred. Inside the method, a completely separate variable, also called total, is five. The real output: inside, five. Outside, a hundred. A method’s variables are local to it. They’re created when the method starts, and they disappear when it returns. So two methods can use the same names without any risk of interfering with each other. That’s another reason methods make large programs safer: what happens inside a method stays inside it, unless it’s returned.

### Writing your own Try method with out

{{code 09/TryReadTable/Program.cs 7-22}}

You’ve been using `int.TryParse` since Chapter 6, with that mysterious out keyword. Now you can write a method like it yourself. Here’s TryReadTable, which checks whether some text is a valid table number from 1 to 12. The header: it returns a bool, true for success, and it has an out parameter called table. Out means: this parameter isn’t an input, it’s a second output. The method must give it a value before it returns.

So the first line sets table to zero. Then two guard clauses return false if the text isn’t a number, or is out of range. And if everything’s fine, set table, and return true.

{{output 09/TryReadTable}}

The caller uses it exactly like TryParse: if TryReadTable, text, out int table. The real output: five is table five. 15 and seven, the word, are not valid. The Try pattern, return a bool and give the result through out, is used all over .NET. Now you know how it works inside.

### What makes a good method?

{{picture 09-033-0 | What makes a good method? One job If you need "and" to describe it, it may be two methods; + acts on: ReadInt, PrintReceipt, CalculateVat; Short Usually fits on one screen; long methods hide bugs; Inputs in, answer out Take what you need as parameters; return the result; No does what its name says, and nothing else}}

You now know how to write methods. Here’s how to write good ones. These five guidelines are followed by professional developers everywhere. One job. A method should do one thing. If you need the word and to describe it, read the numbers and print a report, it’s probably two methods. A clear name, usually a verb plus what it acts on. ReadInt. PrintReceipt. CalculateVat. A reader should know what it does without opening it. Short. Most good methods fit on one screen. Long methods are hard to understand and easy to break. Inputs in, answer out. Take what you need as parameters, and return the result, instead of reaching out to change things around you.

That’s what static encourages, as you saw. And no surprises. A method called CalculateVat should `CalculateVat`, not also print something, or change a price. When methods follow these rules, a program reads like a list of clear steps, and each step can be tested on its own, which you’ll do in Chapter 28.

### Naming conventions in C#

{{picture 09-034-0 | Naming conventions in C#. Thing Style; Methods PascalCase, a verb; Methods returning bool Is Has Can... Parameters and local; camelCase, a noun variables; Constants PascalCase; classes (Chapter 10) PascalCase, noun; Examples; PrintReceipt, CalculateVat; IsLeapYear, HasDiscount, CanOrder; quantity, unitPrice, dayOrders; VatRate, MaxAttempts; MenuItem, Prices}}

{{picture 09-034-1 | Practice: improve these method names. Unclear name Why it's unclear Better}}

C# developers follow shared naming conventions, so that code written by anyone in the world looks familiar. Here are the ones you need now. Methods use PascalCase, and usually start with a verb. Methods that return a bool usually start with Is, Has, or Can, so a call reads like a question: if IsLeapYear, year. Parameters and local variables use camelCase, and are usually nouns: quantity, unit price. Constants use PascalCase. And classes, coming next chapter, are PascalCase nouns. These aren’t rules the compiler enforces.

Your code will run with any names. But every professional team follows them, and VS Code will even suggest corrections. Following them from the start makes your code look professional.

### Practice: improve these method names

{{picture 09-035-0 | Practice: improve these method names. Unclear name Why it's unclear Better; Says nothing about what it does PrintDailyReport()}}

Practice. Here are four unclear method names. For each one, think about why it’s unclear, and suggest a better name.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 09-035-1 | Practice: improve these method names. Unclear name Why it's unclear Better; Says nothing about what it does PrintDailyReport() Calc2(a, b) Calc what? And what are a and b? LineTotal(quantity, price) Check(n) Check for what? What does it return? IsValid Table(n); data() A noun, small letter, no meaning ReadOrders()}}

Do stuff says nothing at all. If it prints the day’s report, call it PrintDailyReport. Calc two, a, b. Calculate what? And what are a and b? LineTotal, quantity, price, says everything. Check, n. Check for what? Does it print, or return something? IsValidTable makes it clear that it returns true or false, and what it’s checking. And data, with a small letter, is a noun, so it doesn’t sound like an action, and it breaks the PascalCase convention. ReadOrders. Good names are the cheapest documentation there is. Spend a few seconds choosing them, and you’ll save your future self, and your teammates, much more time.

</details>

### Where methods live in a real project

{{picture 09-036-0 | Where methods live in a real project. In real projects, methods live inside classes, and classes live in their own files. That's Chapter 10. Today's local functions at the bottom of Program.cs are perfect for learning, scripts and small tools.}}

A word about where methods live in real projects. The methods in this chapter sit at the bottom of `Program.cs`, as local functions. That’s perfect for learning, and for small programs and tools. But in a real application, with hundreds of methods, they’re organised into classes, and each class usually lives in its own file. TaskFlow will have files like `TaskItem.cs`, and `TaskService.cs`, each holding the methods for one part of the application. The good news is that everything you’ve learned about methods carries straight over: parameters, return values, good names, one job each.

The only change is where you write them, and a couple of new keywords, like public, that control who can use them. That’s exactly where Chapter 10 begins.

### Practice: write the method header

{{picture 09-037-0 | Practice: write the method header. A table with two columns: what the method should do, and a good header.}}

Practice. For each of these four descriptions, write just the method header: return type, name, and parameters.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 09-037-2 | Practice: write the method header. What the method should do; Print a welcome for a customer's name; Calculate the area of a rectangle; Say whether a number is positive; Turn a price into a label like "EUR 2.20"; A good header; static void PrintWelcome(string name); static double Area(double width, double height); static bool IsPositive(int n); static string FormatPrice(decimal price)}}

Print a welcome: it prints, so it returns nothing, void. It needs the name, a string. The area of a rectangle: it returns a number, a double, and needs a width and a height. Whether a number is positive: it answers yes or no, so bool, and the name starts with Is. And turning a price into a label: it takes a decimal and returns a string. Designing the header first, before writing the body, is a great habit. If you can’t decide on the inputs and the output, you don’t yet understand what the method should do.

</details>

### A method that does too much

{{picture 09-038-0 | A method that does too much. One big method; reads, calculates, prints, all at once; static void DoOrder() ask for coffees validate; ask for cakes validate; subtotal, VAT, total; print 6 lines; Small methods; each with one job; int coffees = ReadInt("Coffees? 0, 20); int cakes = ReadInt("Cakes? 0, 20); decimal subtotal = Subtotal(coffees, cakes); PrintBill(subtotal)}}

Here’s what breaking the one-job rule looks like, and how to fix it. On the left, one big method called DoOrder. It asks questions, validates them, calculates, and prints. The name says nothing specific, and to change one detail, you have to read and understand all of it. And none of it can be reused: if another part of the program needs to read a number, it can’t use DoOrder. On the right, the same work, as small methods with one job each. ReadInt is used twice. Subtotal can be tested on its own with known numbers. PrintBill only prints.

And the four lines read like a description of what happens. When you notice a method growing long, or needing the word and to describe it, split it. You’ll see exactly this kind of split in the refactored bill, in a few minutes.

## Guided exercise 1 {: data-t="1993" }

### Exercise 1: three small methods

{{picture 09-039-0 | Exercise 1: three small methods. Max static int Max(int a, int b): returns the bigger number; IsEven static bool IsEven(int n): true for even numbers; ToFahrenheit static double ToFahrenheit(double celsius): the Chapter 6 formula; Print Max(4, 9), Max(-2, -7), IsEven(10), IsEven(7), Write at least one of them as an expression-bodied method, with; Try}}

Guided exercise one: write three small methods, each with one job. Max, which takes two ints and returns the bigger one. IsEven, which takes an int, and returns true if it’s even. And ToFahrenheit, which takes a temperature in Celsius, as a double, and returns it in Fahrenheit, with the formula from Chapter 6. Call each of them and print the results. Test Max with two negative numbers too. And try writing at least one of them as an expression-bodied method, with the arrow.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 09/MaxOfTwo/Program.cs 1-14}}

Here’s one answer. Max uses the conditional operator from Chapter 7: if a is bigger, return a, otherwise b. IsEven and ToFahrenheit are expression-bodied: one line each. IsEven simply returns the result of the comparison, `n % 2 == 0`. There’s no need for an if that returns true or false. The comparison already is true or false.

{{output 09/MaxOfTwo}}

The real output: nine, minus two, which is the bigger of two negative numbers, True and False, and 70.7 Fahrenheit, exactly as in Chapter 6. Small methods like these are easy to test, and once they work, you never have to think about how they work again.

</details>

### Refactoring: Chapter 6’s bill, now with methods

{{code 09/CafeBillMethods/Program.cs 1-16}}

Here’s a real-world habit: improving old code, without changing what it does. That’s called refactoring. This is CafeBill from Chapter 6, refactored into methods. The main part is now just seven lines. Read the quantities, calculate the subtotal, print two lines, and print the totals. It reads like a summary of what the program does.

{{code 09/CafeBillMethods/Program.cs 20-35}}

ReadInt replaces the `int.Parse` lines, and fixes the Chapter 6 crash at the same time. It asks again on bad input. PrintLine prints one product line. The two lines in the original, which were almost identical, are now one method used twice.

### The refactored bill, running

{{picture 09-044-0 | The refactored bill, running. Terminal real output (typed: 3, two, 2); $ dotnet run; How many coffees? 3; How many cakes? two; PLease enter a whole number of or more. How many cakes? 2; Coffee 2.20 = 6.60; Cake 2 x 3.75 = 7.50; Subtotal 14.10; VAT 23% 3.24; TOTAL (EUR) 17.34}}

And PrintTotals does the tax and the last three lines.

And the real output: exactly the same bill as in Chapter 6, 17 34, with one improvement. The word two no longer crashes the program. When you refactor, always check that the output is unchanged. Here, it’s identical, line for line. That comparison, the same input giving the same output before and after a change, is the simplest kind of regression test, which you met in Chapter 7. In Chapter 28, you’ll automate it.

### Halfway check: four quick questions

{{picture 09-046-0 | Halfway check: four quick questions. What's the difference between a parameter and an argument? static int Square(int n) — what must its body contain? What does return do, besides giving back a value? Rewrite as one line: static int Square(int n) return}}

We’re halfway through. Four quick questions about methods. One. What’s the difference between a parameter and an argument? Two. A method is declared static int Square, int n. What must its body contain? Three. What does return do, besides giving back a value? Four. Rewrite Square as a one-line, expression-bodied method.

<details class="answer" markdown="1"><summary>Show the answer</summary>

The answers. One: a parameter is the variable in the method’s header, like n. An argument is the actual value passed in a call, like five. Two: a return statement that gives back an int, on every path. Three: it leaves the method immediately. Four: static int Square, int n, arrow, n times n. If those felt easy, you’re ready for collections.

</details>
