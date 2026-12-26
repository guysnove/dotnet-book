---
chapter: 10
lesson: 8
---

# Case study: the café in classes

## Case study {: data-t="6411" }

### Case study: Sunny Cafeé’s till as objects

{{picture 10-145-0 | Case study: Sunny Cafeé’s till as objects. MenuItem; Menu; OrderLine; Order; Program.cs; a record: Name and Price; a dictionary that ignores case; TryFind looks items up; an item, a quantity, and a calculated LineTotal; private lines; Add checks 1 to 20 and merges repeats; Total: Receipt; just uses the objects: no rules of its own}}

Time for this chapter’s case study. Sunny Café’s till, which you’ve built in several chapters, rebuilt from classes, each in its own file, in a Models folder. MenuItem is a record, because a menu item is just data: a name and a price. Menu wraps a dictionary that ignores upper and lower case, with a TryFind method. OrderLine is one line of an order: an item, a quantity, and a line total that’s calculated. Order owns a private list of lines.

Its Add method refuses quantities outside 1 to 20 and merges repeated items into one line. It calculates its own total, and prints its own receipt. And `Program.cs` just uses the objects. It contains no rules at all. Every rule lives with the data it protects.

### Objects inside objects

{{picture 10-146-0 | Objects inside objects. Order; OrderLine Quantity = 3, LineTotal = 6.60; MenuItem (record) Coffee, 2.20; Number = 1, Total = 10.35; OrderLine Quantity = 1, LineTotal = 3.75; (record) Cake, 3.75}}

Before the code, here’s how the objects fit together for the order you saw at the start. There’s one Order object. It doesn’t hold prices and names directly. Instead, it has a list of OrderLine objects: one for the coffees, and one for the cake. And each line refers to a MenuItem record, which holds the name and price. Building bigger objects out of smaller ones like this is called composition. An order has lines, a line has an item. It’s usually a better tool than inheritance: an order isn’t a kind of line, it has lines.

When you’re designing, ask: is it a kind of, or does it have? Kind of suggests inheritance. Has suggests composition. And notice how each object answers questions about itself: the line works out its own total, and the order just adds up the lines.

### MenuItem.cs and Menu.cs

{{code 10/CafeClasses/Models/Menu.cs 1-12}}

`MenuItem.cs` is a single line, so I’ll just read it to you: public record MenuItem, with a string Name and a decimal Price. Here’s `Menu.cs`. The dictionary is created with `StringComparer.OrdinalIgnoreCase`. That makes its keys ignore case, so coffee with a small c finds Coffee. Add stores an item under its name. TryFind trims the name and uses TryGetValue, from Chapter 9. The out parameter gives the item back, and the method returns true or false.

So the menu answers the question safely: no exception for a muffin. And Names returns the item names, as an IEnumerable of string: something you can loop over, but not change. The menu’s dictionary stays private.

### OrderLine.cs

{{code 10/CafeClasses/Models/OrderLine.cs 1-16}}

`OrderLine.cs`. An item, which never changes, and a quantity, which only the class can change. LineTotal is calculated from the price and the quantity, so it’s always right. And AddMore adds to the quantity, with plus equals. Remember this line. It’s going to matter.

### Order.cs

{{code 10/CafeClasses/Models/Order.cs 1-16}}

And `Order.cs`, the heart of the till. The list of lines is private. But other code may want to read the lines, for example to show them on a web page. So the Lines property returns them as an IReadOnlyList: you can read every line, but you can’t add or remove one. And Total adds up the line totals with Sum.

{{code 10/CafeClasses/Models/Order.cs 30-45}}

Add starts with the rule: a quantity from 1 to 20. It throws an ArgumentOutOfRangeException, which is the right type when a value is outside the allowed range. Then it looks for an existing line for the same item, with FirstOrDefault, which returns the first match, or null if there’s none. Because MenuItem is a record, `==` compares the name and price. If a line exists, it adds more. Otherwise, it creates a new line.

### Program.cs: using the objects

{{code 10/CafeClasses/Program.cs 1-16}}

And Receipt builds the text with a StringBuilder: an object designed for building up text piece by piece. It’s faster than adding strings together in a loop. The format items line up the columns, as you learned in Chapter 6.

{{code 10/CafeClasses/Program.cs 1-16}}

And finally `Program.cs`. It builds the menu, creates order one, and works through four requests: two coffees, a cake, another coffee with a capital C, and a muffin.

{{code 10/CafeClasses/Program.cs 19-34}}

For each, it asks the menu. If the item is found, it adds it to the order. The exclamation mark after item tells the compiler: TryFind returned true, so item isn’t null here.

{{output 10/CafeClasses}}

Then it prints the receipt, and tests the rule by adding zero teas.

{{output 10/CafeClasses}}

The real output, which you saw at the start of the chapter. The muffin isn’t on the menu. The two coffee requests are merged into three coffees, 6.60. One cake. Ten 35 in total. And the zero teas are refused. Notice how short and readable `Program.cs` is. It reads almost like a description of what happens at the till.

### The project’s files

{{picture 10-156-0 | The project’s files. Terminal real output (bin and obj folders not shown); $ find. -type f sort; ./CafeClasses.csproj; ./Models/Menu.cs; ./Models/MenuItem.cs; ./Models/Order.cs; ./Models/OrderLine.cs; ./Program.cs}}

Here’s the case study’s folder, listed for real. The project file, `Program.cs`, and a Models folder with one file per type. When the project grows, you’ll know exactly where to look. A problem with the menu? `Menu.cs`. A problem with order totals? `Order.cs` or `OrderLine.cs`. In VS Code, you can also press F12 on any class name to jump straight to its file. TaskFlow will have this same layout, with Models, and later folders for pages and data.

### Looking inside objects with the debugger

{{picture 10-157-0 | Looking inside objects with the debugger. Terminal real netcoredbg session (paths shortened, one long line shortened with ...); $ break Order.cs:37; Breakpoint 1 at Order.cs:37; run; Not on the menu: muffin; stopped, reason: breakpoint 1 hit; frame = Order.Receipt() at .../Models/Order.cs:37; $ print Total; Total: 10.35; $ print Lines; Lines = {List<CafeClasses.Models.OrderLine>}: Count = 2,}}

A debugger is also a great way to understand code, not just to fix it. Here’s a real session on the working till, paused at the start of Receipt. Total is 10.35. And even though Total is a calculated property, the debugger worked it out for us. The private list of lines has a count of two. The debugger can see private members: privacy protects your object from other code, not from you while you debug. The real output of this line was very long, so I’ve shortened it.

{{picture 10-158-0 | Looking inside objects with the debugger. Terminal real netcoredbg session (paths shortened, one long line shortened with ...); $ print; Lines[0] = {CafeClasses.Models.OrderLine}: {Item = {CafeClasses.Models.MenuItem}, Quantity = 3, LineTotal = 6.60, }; $ print Lines[0].Item; Lines[0].Item = {CafeClasses.Models.MenuItem}: {EqualityContract = {System.RuntimeType}, Name = "Coffee", Price = 2.20, } }}

The first line holds a menu item, a quantity of three, and a line total of 6.60. And inside that, the `MenuItem` record: Coffee, 2.20. The EqualityContract is something C# adds to every record, to make equality work. You can ignore it. VS Code shows exactly the same information, in the Variables panel, as a tree you can expand.

### A bug report: the coffee went missing

{{picture 10-159-0 | A bug report: the coffee went missing. Terminal. $ dotnet run; Not on the menu: muffin; Order 1; 1 x Coffee 2.20; 1 x Cake 3.75; Total: 5.95; Refused: Quantity must be from 1 to 20. (Parameter 'quantity')}}

Now imagine a colleague made a small change, and a customer complains: they ordered three coffees, and the receipt says one. This is a project called CafeClassesBug: the same till, with exactly one character changed somewhere. Here’s its real output. One coffee, 2.20 and a total of 5.95. Let’s follow the routine. Reproduce: done, it happens every time. Expect: three coffees, 6.60. Narrow: the coffees were merged wrongly, so the problem is probably where an existing line gets more added. That’s line 26 of `Order.cs`. Let’s put a breakpoint there.

### Debugging the till

{{picture 10-160-0 | Debugging the till. Terminal real netcoredbg session (paths shortened, start-up messages omitted); $ break Order.cs:26; Breakpoint 1 at Order.cs:26; $ run; stopped, reason: breakpoint 1 hit; frame = Order.Add() at .../Models/Order.cs:26; $ print existing.Quantity; existing.Quantity = 2; $ print quantity; quantity = 1}}

The real session. A breakpoint on `Order.cs`, line 26, and run. It pauses there when the second coffee request arrives. The existing line has a quantity of two, and we’re adding one. So far, so good. The answer should become three.

{{picture 10-161-0 | Debugging the till. Terminal real netcoredbg session (paths shortened, start-up messages omitted); $ step; stopped, reason: end stepping range; frame = OrderLine.AddMore() at .../Models/OrderLine.cs:15; $ print Quantity; Quantity = 2; finish; stopped, reason: end stepping range; frame = Order.Add() at .../Models/Order.cs:26; $ print existing.Quantity; existing.Quantity = 1}}

Step, which is step into, takes us inside AddMore, in `OrderLine.cs`, line 15. Quantity is still two. Finish is step out: it completes AddMore, and returns to `Order.cs`. And now `existing.Quantity` is one! It should be three. AddMore is the culprit. Looking at line 15 of `OrderLine.cs` in the bug version, it says `Quantity = quantity`, instead of `+=`. It replaces the quantity instead of adding to it. One missing plus sign. Put it back, and the till prints three coffees again. Notice how encapsulation helped: because quantities can only change inside OrderLine, there was exactly one place to look.

### The till’s test plan, run for real

{{picture 10-162-0 | The till’s test plan, run for real. Test Expected CafeClasses CafeClassesBug; one line: 3 x Coffee; coffee x2, then Coffee x1 6.60 3 x Coffee 6.60 1x Coffee 2.20 muffin Not on the menu Not on the menu Not on the menu Total of the order 10.35 10.35 5.95; Add tea with quantity Refused Refused Refused}}

Here’s the till’s test plan, with real results from both versions. Notice how a written plan makes a bug obvious. Merging two coffee requests: the working till gives three coffees. The buggy one gives one. A muffin is refused by both: the bug doesn’t affect the menu. The total: 10.35, versus 5.95. And zero teas are refused by both. So the plan narrows the bug down too: only the merge test fails, which points straight at the code that merges lines.

In Chapter 9 you ran a test plan like this by hand. Later in the course, you’ll turn plans like this into automated tests that run in seconds.

### Extending the till: IDiscount.cs

{{code 10/CafeDiscounts/Models/IDiscount.cs 1-16}}

Finally, let’s see how well this design copes with a change. The owner wants a 10% discount for staff. Here’s the extended project, CafeDiscounts, with a new file: `IDiscount.cs`. An interface with a name, and an AmountOff method that works out how much to take off a subtotal. NoDiscount takes nothing off.

{{code 10/CafeDiscounts/Models/IDiscount.cs 13-28}}

PercentDiscount checks its percentage in the constructor, and rounds the amount off to cents. Here I chose `MidpointRounding.AwayFromZero`, which rounds halves up, like most people expect on a receipt, instead of the banker’s rounding you saw earlier.

### Extending the till: the Order changes

{{code 10/CafeDiscounts/Models/Order.cs 3-18}}

And here’s what changed in `Order.cs`. Only a few lines. Subtotal is the old total. Discount is a property of type IDiscount, starting as NoDiscount, so existing orders behave exactly as before. And Total is now the subtotal minus the discount’s amount off. The order doesn’t know or care which kind of discount it has. It only relies on the promise.

{{code 10/CafeDiscounts/Models/Order.cs 37-52}}

And the receipt shows the subtotal and discount lines, only when something is taken off.

### Extending the till, running

{{output 10/CafeDiscounts}}

The real output. Order one has no discount, and looks exactly as before: 10.35. Order two, for a member of staff: two teas and two cakes, 11.10. 10% off is one euro 11 giving 9.99. Adding a whole new feature took one new file and a few changed lines, and `Program.cs` just sets `second.Discount`. A happy hour discount, or a loyalty card, would be one more class each. That’s what good object-oriented design buys you: change in one place, without breaking the rest.

### Design review: what could still be better?

{{picture 10-168-0 | Design review: what could still be better? Program.cs picks them; the till should assign the next number itself; Order both calculates and formats; a separate printer; Receipt formatting; class could format; if the menu price changes, old orders should keep the; Price changes price that was paid; everything disappears when the program ends: that needs; Savi files or a database}}

{{picture 10-168-1 | Question: Why could the CafeClassesBug bug only be inside OrderLine? A) Because OrderLine is the smallest file. B) Because Quantity has a private set, so only OrderLine's code can change it. C) Because the debugger only works in OrderLine. D) Because records can't have bugs.}}

No design is ever finished. Professional teams regularly review their code and ask: what could still be better? Here’s a short design review of our till. Order numbers. `Program.cs` picks them, so two orders could get the same number. The till should assign the next number itself, perhaps with a static counter, like the Ticket class. Receipt formatting. Order both calculates totals and formats text. If you later need a receipt as a web page, you’d want the formatting in a separate class, so Order only deals with the business rules. Price changes. Each line refers to the `MenuItem` record. Because records can’t change, a new price would be a new record, so old orders keep their old price.

That’s a good property of our design, and it’s worth knowing it’s there on purpose. And saving. Everything disappears when the program ends. That needs files or a database, which you’ll learn later in the course, for TaskFlow. Reviewing like this isn’t criticism. It’s how you decide what to improve next.

### QUICK CHECK - CASE STUDY

{{picture 10-169-0 | Question: Why could the CafeClassesBug bug only be inside OrderLine? A) Because OrderLine is the smallest file. B) Because Quantity has a private set, so only OrderLine's code can change it. C) Because the debugger only works in OrderLine. D) Because records can't have bugs. Note: Encapsulation limits where a value can change, and so where a bug can be.}}

A quick check on the case study. Why could the wrong quantity only have been caused by code inside OrderLine?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Because Quantity has a private set, only OrderLine’s own code can change it. Encapsulation doesn’t just prevent bugs: it limits where a bug can be hiding, which makes debugging much faster.

</details>

## Challenge {: data-t="7306" }

### Challenge: a small library

{{picture 10-170-0 | Challenge: a small library. Book; Library; Borrow; Return; PrintAll; Title, BorrowedBy (string?, null when on the shelf), IsAvailable; a private List<Book>, with Add, Borrow, Return and PrintAll; refuse unknown titles and books already borrowed, politely; say who returned it; refuse a book that wasn't borrowed; every book, sorted by title, with who has it}}

This chapter’s challenge: a small library system, with two classes working together. A Book has a title, and a BorrowedBy property, a string with a question mark, which is null while the book is on the shelf. IsAvailable is calculated from it. A Library owns a private list of books, and offers Add, Borrow, Return, and PrintAll. Borrow should refuse a title the library doesn’t have, and a book someone else already has. Return a message, rather than throwing an exception, because these are normal situations at a library desk, not programming errors. Return should say who returned the book, and refuse a book that wasn’t borrowed. And PrintAll lists every book, sorted by title, with who has it. Finding titles should ignore upper and lower case.

<details class="answer" markdown="1"><summary>Show the answer</summary>

The next screen shows what a working solution prints.

Here’s the real output of the solution in your practice materials. Ana borrows Refactoring. Ben can’t, because Ana has it. Design Patterns isn’t in the library. Ana returns it, and then Ben borrows it. And the list at the end, sorted, shows who has what. If yours behaves the same way, well done. Then compare your code with the solution: there’s more than one good design, and comparing is how you learn new ideas.

{{picture 10-172-0 | Challenge: what a solution prints. Terminal. $ dotnet run; Ana borrowed "Refactoring".; "Refactoring" is already borrowed by Ana.; Sorry, we don't have "Design Patterns".; Ana returned "Refactoring".; Ben borrowed "Refactoring".; clean Code available; Refactoring borrowed by Ben; The Pragmatic Programmer available}}

Once you’ve tried the challenge, here’s one solution, so you can compare.

{{code 10/Library/Program.cs 1-16}}

Book. BorrowedBy is a nullable string with a private set. IsAvailable is calculated: available means nobody has it. LendTo and GiveBack are the only ways to change it.

{{code 10/Library/Program.cs 29-44}}

Library’s Borrow first finds the book, then checks two situations, and returns a message for each. Only if both checks pass does it lend the book.

{{code 10/Library/Program.cs 46-61}}

Return remembers who had the book before giving it back, so it can say who returned it. The exclamation mark is safe here, because the line before has already checked that the book is borrowed.

</details>

### A bug in the library

{{picture 10-176-0 | A bug in the library. Terminal. $ dotnet run; Ana borrowed "Refactoring".; "Refactoring" is already borrowed by Ana.; Sorry, we don't have "Design Patterns".; Ana returned "Refactoring".; "Refactoring" is already borrowed by .; clean Code available; Refactoring borrowed by; The Pragmatic Programmer available}}

PrintAll sorts with OrderBy. And Find is private: a helper only the library uses. It compares titles ignoring case. Your solution might look different, and that’s fine, as long as the rules are inside the classes.

Here’s one more bug to hunt: a project called LibraryBug, with one change to the solution. Ana returns the book, but then Ben can’t borrow it. It says: already borrowed by, and then nothing. Expect: after Ana returns it, Ben should be able to borrow it. Narrow: the check that refused Ben is on line 37, the IsAvailable test. A breakpoint there would stop for Ana’s borrow too, so let’s make it conditional: only when the person is Ben.

### Debugging the library

{{picture 10-178-0 | Debugging the library. Terminal real netcoredbg session (paths shortened, start-up messages and one command omitted); $ break Program.cs:37 if person == "Ben"; Breakpoint 1 at Program.cs:37; $ run; Ana borrowed "Refactoring". stopped, reason: breakpoint 1 hit, times= 1; frame = Library.Borrow() at .../LibraryBug/Program.cs:37; $ print book.BorrowedBy; book.BorrowedBy = "Ana"; $ continue; "Refactoring" is already borrowed by Ana. Sorry, we don't have "Design Patterns". Ana returned "Refactoring". … The picture shows more.}}

The real session. The first time Ben tries, Ana has the book, so being refused is correct. Continue. Ana returns the book, and Ben tries again. The breakpoint hits a second time.

{{picture 10-179-0 | Debugging the library. Terminal real netcoredbg session (paths shortened, start-up messages and one command omitted); $ print book.BorrowedBy; book.BorrowedBy = ""; $ print book.IsAvailable; book.IsAvailable = false}}

And look: BorrowedBy is an empty string, two quote marks with nothing between. Not null. So IsAvailable, which checks for null, is false. So GiveBack must be setting BorrowedBy to an empty string, instead of null. In LibraryBug, line 24 says exactly that. An empty string and null are different things: one is a box containing no text, the other is no box at all. Change it back to null, and Ben gets his book. The debugger showed us the exact value that the receipt couldn’t.

## Independent practice {: data-t="7590" }

### Independent practice (in your practice materials)

{{picture 10-180-0 | Independent practice (in your practice materials). A — Shapes; An IShape interface with Name and Area(). Implement Rectangle and Circle, put them in one List<IShape>, and print each area and the total. B — Student scores; A Student class that owns a private list of scores: AddScore refuses anything outside 0-100; Average and Best are calculated, and work with no scores.}}

And two independent exercises, described fully in the practice materials, with solutions. Practice A: shapes. Write an interface called IShape, with a Name and an Area method. Implement it in a Rectangle class and a Circle class. Put several shapes in one list, and print each one’s area and the total. A rectangle whose sides are equal could call itself a square. Practice B: student scores. A Student class owns a private list of scores. AddScore refuses anything outside zero to a hundred. Average and Best are calculated properties. And think about the edge case: what should they return for a student with no scores yet? Without care, that crashes.

### Practice A: one solution (try it first!)

{{code 10/Shapes/Program.cs 5-20}}

If you’d like to check your work, here are solutions to both practice exercises. Try them yourself first: you’ll learn far more from your own attempt, even an unfinished one. Here’s Practice A, shapes. The IShape interface promises a Name and an Area method.

{{code 10/Shapes/Program.cs 16-31}}

Rectangle calculates width times height. And its Name is calculated: if the sides are equal, it calls itself a square. Circle uses `Math.PI` times the radius squared.

{{output 10/Shapes}}

And the main code works with IShapes only, including LINQ’s Sum. The real output: ten, 3.14, nine, and a total of 22.14.

### Practice B: one solution (try it first!)

{{code 10/Student/Program.cs 16-31}}

And Practice B, student scores. The scores list is private, and the calculated properties guard against an empty list. Without the check, LINQ’s Average and Max would throw an InvalidOperationException for a student with no scores. AddScore uses a pattern from Chapter 7: score is less than zero, or greater than a hundred.

{{output 10/Student}}

The real output: Carla’s average is 85 best 95. 140 is refused. And Dan, with no scores, gets zero instead of a crash. Whether zero is the right answer for no scores is a design decision. You could also return a nullable double, and show no scores yet. That’s the kind of question to ask whenever you design a class.

## Common mistakes {: data-t="7758" }

### class mistakes the compiler catches

{{picture 10-186-0 | class mistakes the compiler catches. Real compiler output # shows the code built; $ # a.Balance = 1000000m; where Balance has get; private set; }; Program.cs(2,1): error The property or indexer 'Acc.Balance' cannot be used in; this context because the set accessor is inaccessible; $ Item.Describe() where Describe is not static; Program.cs(1,19): error An object reference is required for the non-static field, method, or property 'Item.Describe()'; $ # class D: IDiscount but D has no Apply method … The picture shows more.}}

Now the common mistakes, made on purpose. Here are six class mistakes, each built for real, with the compiler’s actual message. Long lines are wrapped. First, setting a property whose setter is private, from outside the class. Error CS0272: the set accessor is inaccessible. That’s encapsulation doing its job. Use the class’s methods instead, like Deposit. Calling an instance method through the class name. Error CS0120: an object reference is required. Describe belongs to each object, so you need an object: `cake.Describe`, not `Item.Describe`. Promising an interface, but forgetting one of its members. CS0535: D does not implement interface member Apply.

The message tells you exactly what’s missing. Creating an object without the constructor’s arguments. CS7036. The class insists on a name, so give it one.

{{picture 10-187-0 | class mistakes the compiler catches. Real compiler output - # shows the code built; $ # override string Describe() but the base method isn't virtual; Program.cs(2,38): error 'D.Describe()': cannot override inherited member; 'P.Describe()' because it is not marked virtual, abstract, or override; $ # Item i; Console.WriteLine(i.Name); (forgot new); Program.cs(2,19): error CS0165: Use of unassigned local variable}}

Overriding a method that isn’t marked virtual. CS0506. Add virtual to the base class’s method, if replacing it makes sense. And declaring a variable of a class type, but forgetting new. CS0165: use of unassigned local variable. A class variable is just an arrow, and this one doesn’t point anywhere yet.

### Common mistakes, and how to spot them

{{picture 10-188-0 | Common mistakes, and how to spot them. Mistake What you see Fix; Public fields everywhere Invalid data appears from anywhere private set, methods Expecting = to copy an object Changing one changes "both" It's one object; create a new one Using something that may be null NullReferenceException and is not null Silencing warnings with Crash later, far from the cause Fix the null, don't hide it Catching every exception Bugs disappear silently Catch specific types only Ignoring the stack trace Fixing the wrong place Read the first line that's yours … The picture shows more.}}

And the mistakes that the compiler can’t catch, which are more dangerous. Public fields everywhere, so invalid data can appear from any part of the program. Use properties with private setters, and methods with rules. `Expecting = to` copy an object. It copies the arrow. If you need a separate copy, create a new object, or use a record with with. Using something that might be null, without checking. Silencing null warnings with an exclamation mark, when you aren’t sure.

The crash just happens later, far from the real cause. Catching every exception, so bugs disappear silently instead of being reported. Ignoring the stack trace, and fixing the wrong place. And changing code at random to see what happens. Use the debugger:


### Debugging mistakes

{{picture 10-189-0 | Debugging mistakes. Breakpoint on a blank line or a brace Put it on a line with a statement Stepping into .NET's own code Step over lines that call library methods; Pressing Continue, then wondering where; Set the next breakpoint before continuing it went; Fixing while paused, then confused Stop, fix, rebuild, debug again; Debugging the Release build Debug the normal (Debug) build}}

And a few debugging mistakes that confuse beginners. Putting a breakpoint on a blank line or a brace. The debugger may move it, or never stop. Put breakpoints on lines with real statements. Stepping into library code, and getting lost. Use step over on lines that call .NET’s own methods, like WriteLine. Use step into only for your own methods. Pressing continue, and the program runs to the end. Set the next breakpoint first. Editing code while paused, then being confused that nothing changed.

The running program is the old version. Stop, fix, rebuild, and debug again. And debugging a Release build, which is optimised, so variables can seem to disappear. Normally, dotnet run and F5 use the Debug build, which is exactly what you want. You’ll meet Release builds when we publish TaskFlow.
