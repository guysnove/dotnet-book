---
chapter: 6
lesson: 1
---

# Variables

## A program that calculates {: data-t="109" }

### Where we’re heading: Sunny Café’s bill

{{picture 06-002-0 | Where we’re heading: Sunny Café’s bill. Terminal - real output (answers typed: 3, 2) $ dotnet run Sunny Cafe - new order How many coffees (EUR 2.20 each)? 3 How many cakes (EUR 3.75 each)? 2 Coffee 3 Xx 2.20 = 6.60 Cake 2x 3.75 = 7.50 Subtotal 14.10 VAT 23% 3.24 TOTAL (EUR) 17.34 5 items. Thank you!}}

Here’s where we’re heading. This is this chapter’s case study, a bill calculator for Sunny Café, running for real. It asks how many coffees, and how many cakes. Here, three coffees, and two cakes. Then it calculates everything. Three coffees at two euros 20 is 6.60. Two cakes at 3.75 is 7.50. The subtotal is 14.10. Value added tax, at 23%, which is the standard rate in Portugal, adds 3.24. And the total is 17 34.

Look at the details. Every price has exactly two decimal places. The numbers line up neatly on the right. And it even counts the items. To build this, you need four new skills: storing numbers, calculating with them, converting the user’s text into numbers, and formatting the results. That’s exactly what this chapter teaches, in that order.

## What is a variable? {: data-t="176" }

### A variable is a named box

{{picture 06-003-0 | A variable is a named box. A variable is a named place in memory that holds one value. The value can change; the name and the type can't. type name = value; for example: int cups = 3;}}

Let’s start with variables, properly this time. You met them briefly in Chapter 5. A variable is a named place in the computer’s memory that holds one value. Remember from Chapter 1 that memory is like a huge set of numbered boxes. A variable gives one of those boxes a name, so you don’t need to know its number. The value inside the box can change while the program runs. That’s why it’s called a variable: its value can vary.

But two things never change: its name, and its type, which is the kind of value it’s allowed to hold. Here’s the pattern for creating one. First the type, then the name, then an equals sign, then the value, and a semicolon. For example: int `cups = 3`. Int means a whole number. So this creates a box called cups, which can only hold whole numbers, and puts three inside it. Creating a variable is called declaring it, and giving it its first value is called initialising it.

### What the computer does with int cups = 3;

{{picture 06-004-0 | What the computer does with int cups = 3;. 1. Reserve memory 2. Remember the name 3. Store the value an int needs 4 bytes (32 bits) 'cups' now means that place 3, in binary: 00000000 ... 00000011 When the program ends, that memory is given back. Variables only last while the program runs.}}

What actually happens inside the computer when that line runs? Three things. First, the program reserves some memory. How much depends on the type. An int always takes four bytes, which is 32 bits. Second, the name cups is linked to that place in memory. From now on, whenever your code says cups, the program goes to that place. Third, the value three is stored there, in binary, just as you learned in Chapter 1: lots of zeros, then one one.

And one important consequence. Memory is temporary. When the program ends, all its variables disappear, and the memory is given back. That’s why Sunny Café’s bills vanish when the program closes. To keep information permanently, a program must save it somewhere, like a file or a database. You’ll learn to use databases in Chapter 22.

### Boxes: creating and changing variables

{{code 06/Boxes/Program.cs 1-13}}

Here’s a small program called Boxes, which shows everything you can do with a variable. Line 2 declares a variable called cups, of type int, and initialises it to three. Line 3 prints it. Line 5 changes it. Notice there’s no int this time. The variable already exists, so we just use its name, an equals sign, and the new value. The old value, three, is thrown away, and five goes in. This is called assignment.

If you wrote int again, the compiler would complain that cups already exists. You’ll see that error in a moment. Line 8 is the one that confuses everyone at first. `cups = cups` plus one. In maths, that’s impossible. But in C#, the equals sign doesn’t mean is equal to. It means: work out the right-hand side, then put the result into the box on the left. So the computer reads cups, which is five, adds one, and stores six back in cups. Read the equals sign as becomes: cups becomes cups plus one.

And lines 11 to 13 show that assigning copies a value. `moreCups` gets a copy of the value in cups, six. Then cups is set to zero. Does that change more cups? Let’s see.

### Boxes, running

{{output 06/Boxes}}

Here’s the real output. Cups three. Cups now five. After one more, six. And the last line: cups is zero, but more cups is still six. When you assign one number variable to another, the value is copied, like photocopying a note and putting the copy in a different box. Changing the original afterwards doesn’t touch the copy. Keep that in mind, because in Chapter 10 you’ll meet objects, which behave differently, and this difference matters a lot.

### The words for what you can do with a variable

{{picture 06-007-0 | The words for what you can do with a variable. Word Meaning Example Declare Create the variable: give ita type anda name int cups; Initialise Give it its first value int cups = 3; Assign Put a new value in (no type this time) cups = 5; Read / use Use the current value in an expression cups +1 Expression Anything that produces a value cups*2+1}}

Let’s name these ideas properly, because you’ll hear these words constantly. Declare: create the variable, by giving it a type and a name. You can declare without a value: int cups, semicolon. Initialise: give it its first value. Usually you declare and initialise on the same line. Assign: put a new value into an existing variable, with no type in front. Read, or use: use the current value, for example in a calculation. And an expression is anything that produces a value: a number, a variable, or a calculation like cups times two plus one. Wherever C# expects a value, you can write an expression, and it gets worked out first.

### Two variable mistakes the compiler catches

{{picture 06-008-0 | Two variable mistakes the compiler catches. Terminal - real compiler output (paths shortened, warnings omitted) $ cat Program.cs int cups; Console.WriteLine(cups); $ dotnet build Program.cs(2,19): error CS0165: Use of unassigned local variable ‘cups' $ cat Program.cs string name = 'Ana'; int name = 5; $ dotnet build Program.cs(2,5): error CS0128: A local variable or function named 'name' is already defined in this sc…}}

Here are two variable mistakes, and the real errors they produce. First, using a variable before giving it a value. Cups is declared, but it’s empty, and the next line tries to print it. Error CS0165: use of unassigned local variable cups. C# refuses to let you read a box you’ve never filled. In some older languages, you’d get whatever random value happened to be in that memory, which causes very confusing bugs. C# protects you from that.

Second, declaring the same name twice. Here, name is declared as a string, and then again as an int. Error CS0128: a local variable named name is already defined in this scope. Each name can only be declared once in the same part of the program. If you want to change the value, just assign it, without the type. And if you need a different kind of value, use a different name. The compiler also printed some warnings, which I’ve left out to keep this readable.

### Where a variable lives: scope

{{picture 06-009-0 | Where a variable lives: scope. Terminal - real output (path shortened) $ cat Program.cs int total = 10; ( int bonus = 5; total = total + bonus; ) Console.WriteLine(total) ; Console.WriteLine(bonus) ; $ dotnet build Program.cs(7,19): error CS0103: The name 'bonus' does not exist in the current context $ # after deleting the last line: dotnet run a5)}}

The last error mentioned something called scope. Let’s see what that means, because it will matter a lot in the next few chapters. Here, total is declared at the top. Then there’s a pair of curly braces, which make a block. Inside the block, a variable called bonus is declared, and added to total. After the block, we print total, and then try to print bonus. The real result: error CS0103, the name bonus does not exist in the current context.

A variable only exists inside the block where it was declared, from its declaration to the closing curly brace. That region is called its scope. Outside the block, bonus is gone. But total was declared outside the block, so it’s visible both outside and inside. When I deleted the last line, the program ran and printed 15: the block could see and change total. You won’t write blocks on their own like this very often.

But in the next chapters, every if statement and every loop has a block, and this rule decides which variables you can use where. When you get the name does not exist error, and the spelling is correct, check the curly braces.
