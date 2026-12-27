---
chapter: 10
lesson: 2
---

# Methods and encapsulation

## Object methods {: data-t="1134" }

### ObjectMethods: objects that do things

{{code 10/ObjectMethods/Program.cs 12-27}}

Objects can also have methods that use their own data. Here’s a program called ObjectMethods. Describe, PriceWithVat, and IsCheaperThan are methods inside the class. Notice that they don’t have the word static, and they use Name and Price directly. Each one works on the data of the particular object it’s called on. Line 26 is special. Every object in C# has a method called ToString, which turns it into text. Override means: replace the standard version with mine. The standard version would just print the class name, MenuItem, which isn’t helpful.

{{code 10/ObjectMethods/Program.cs 1-16}}

And the calls: `cake.Describe`, `cake.PriceWithVat`, and so on. And line 7 just passes cake to WriteLine, which calls ToString automatically.

{{output 10/ObjectMethods}}

The real output: Cake costs EUR 3.75. With VAT, 4.61. Not cheaper than three. And the last line, the cake’s name and price, comes from ToString. Overriding ToString is one of the most useful habits: it makes your objects readable in output, and in the debugger, as you’ll see later.

### Finally: what static means

{{code 10/StaticVsInstance/Program.cs 9-24}}

Since Chapter 9, I’ve been promising to explain the word static. Here it is. This program has both static and non-static members in one class. Name and Price have no static. They’re instance members: every object has its own copy. Coffee’s name, tea’s name. Created is static. There’s only one Created, shared by the whole class, not one per object. The constructor adds one to it, every time any MenuItem is created. And FormatEuro is a static method. It doesn’t use any particular object’s data, so it belongs to the class itself.

{{code 10/StaticVsInstance/Program.cs 1-16}}

Look at how they’re used. Instance members are reached through an object: `a.Name`. Static members are reached through the class name: `MenuItem.Created`, `MenuItem.FormatEuro`. That’s exactly why it’s `Console.WriteLine` and `Math.Round`: static methods called on a class. And why it’s `name.ToUpper()`: an instance method called on a particular string.

{{output 10/StaticVsInstance}}

The real output: Coffee and Tea, two items created, and EUR 2.50. So, the rule: static means it belongs to the class as a whole. Not static means it belongs to each object. And the static you’ve written on local functions? There, it means the function can’t use the surrounding variables. Same word, related idea: no hidden connection to anything else.

### StaticClass: a class that’s only helpers

{{code 10/StaticClass/Program.cs 1-13}}

Sometimes a class has no data of its own at all: it’s just a home for related helper methods. Like Math, or Console. You can make one yourself, with a static class. Here’s a program called StaticClass. Line 6: `static class Tax`. Every member must then be static too. There will never be a Tax object, just the class. Line 8 is a constant, written with const: a value fixed when the program is built, which can never change. Constants are automatically static.

And two helper methods, one that adds VAT to a net price, and one that works out how much of a gross price was VAT.

{{output 10/StaticClass}}

They’re used through the class name, just like `Math.Round`. The real output: ten euros net is 12.30 gross, of which 2.30 is VAT, at a rate of 23%. If you try to write `new Tax()`, the build fails with two errors: CS0723, cannot declare a variable of static type, and CS0712, cannot create an instance of the static class. I tried it.

### Expression-bodied members and this

| You write | Means the same as |
| --- | --- |
| `public decimal Total => a + b;` | `public decimal Total { get { return a + b; } }` |
| `public string Describe() => $"…";` | `public string Describe() { return $"…"; }` |
| `public void MarkDone() => IsDone = true;` | `public void MarkDone() { IsDone = true; }` |
| `this.percent = percent;` | the field percent = the parameter percent |

You’ll see a lot of arrows in this chapter’s classes. They’re a shorter way of writing members whose body is one expression. Here’s how to read them. A property with an arrow is a calculated, read-only property. It’s the same as a get that returns the expression. A method with an arrow returns the expression, like a short return statement. And for a void method, the arrow just runs the expression. Nothing is returned. And the word this means: the current object. It’s mostly used when a parameter has the same name as a field, to say which one you mean.

You’ll meet it in the Interfaces program. Use arrows for short members, and normal curly braces when a body needs more than one line or a check.

### Practice: predict the tickets

{{code 10/PredictStatic/Program.cs 10-25}}

Let’s practise static and instance members with a prediction. A Ticket class has a static Issued counter, and each ticket has its own Number and Name. Three tickets are created, and the program prints two of them, then the counter. Predict the three lines.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 10/PredictStatic/Program.cs 10-25}}

There’s only one Issued, shared by all tickets. The constructor adds one to it first, and then uses it to work out this ticket’s number. So Ana’s ticket is 101, Ben’s is 102, and Carla’s is 103. And each ticket keeps its own number, even though Issued keeps changing afterwards, because the number was copied into the ticket’s own property.

{{output 10/PredictStatic}}

The real output: ticket 101 for Ana, ticket 103 for Carla, and three issued. If you got that right, you understand static. This is also roughly how a simple database gives each new row an id, which you’ll see properly in the database chapters.

</details>

## Guided exercise 1 {: data-t="1556" }

### Exercise 1: a Book class

1. **Properties:** Title, Author and Year, each with just `{ get; }`.
2. **Constructor:** `Book(string title, string author, int year)` sets all three.
3. **Method:** `int AgeIn(int year)` returns how old the book is.
4. **ToString:** override it: `"Clean Code" by Robert C. Martin (2008)`.
5. **Use it:** create two books, print them, and print one book’s age in 2026.

Guided exercise one: your own class, from scratch. Create a class called Book, with three read-only properties: Title, Author, and Year. Give it a constructor that takes all three and sets them. Add a method called AgeIn, which takes a year and returns how old the book is in that year. Override ToString, so a book prints nicely, with its title in quotes, the author, and the year in brackets. Then create two books, print them, and print one book’s age in 2026.

[Write it here and check it](practice.md#book-class){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 10/Book/Program.cs 10-25}}

Here’s one answer, with two real programming books. The three properties, set once in the constructor. AgeIn: the year asked about, minus the book’s Year. Notice the capital Y: the property, not the parameter. And ToString, with escaped quotes around the title.

{{output 10/Book}}

The real output: both books printed nicely by ToString, and The Pragmatic Programmer is 27 years old in 2026. If your class worked first time, congratulations: you’ve designed your first type.

</details>

## Encapsulation {: data-t="1652" }

### Encapsulation: the object guards its own data

| Open data: anyone can change anything | Encapsulated: change only through methods |
| --- | --- |
| `order.Lines.Add(("Tea", -3, 1.80m))` | `order.AddLine("Tea", 3, 1.80m)` |
| `order.Total = 0` (now it’s wrong) | Total is calculated, never set |
| Rules repeated wherever data changes | Rules live in one place: the class |
| One mistake anywhere breaks the order | A broken order can’t be created |

Now for one of the big ideas of object-oriented programming: encapsulation. It’s a long word for a simple idea. Imagine an order whose list of lines is public, and whose total is a normal property anyone can set. Any code, anywhere in the program, could add a line with a quantity of minus three, or set the total to zero. Every place that changes an order would need to remember every rule. In a big program, someone, someday, will forget. Encapsulation means hiding an object’s data inside it, and only allowing changes through its own methods.

The list is private. The only way to add a line is AddLine, which checks the quantity. The total is calculated from the lines, so it can never be wrong. The rules live in one place, and a broken order simply can’t exist. Think of a cash machine: you can’t reach in and take the money, you have to go through the buttons, and the buttons enforce the rules.

### Encapsulation: an Order that protects itself

{{code 10/Encapsulation/Program.cs 20-35}}

Here’s that idea in real code: a program called Encapsulation. Line 20 is the private list of lines. Private means no code outside the Order class can see it, let alone change it. Readonly means the variable will always refer to this same list. And notice new, with empty brackets: when the type is already written on the left, C# lets you leave it out on the right. Number is set once, in the constructor.

LineCount and Total use the arrow, so they’re calculated every time they’re read. Total uses Sum, from Chapter 9, on the lines: quantity times unit price for each, added up. And AddLine is the only door in. It refuses a quantity below one by throwing an exception. Only if the check passes does it add the line.

{{code 10/Encapsulation/Program.cs 1-16}}

At the top, the program creates order 42, adds three lines, and tries to add zero teas.

{{output 10/Encapsulation}}

The real output: order 42, three lines, total 10.35. And the zero teas are refused. The program outside the class can use an order, but it can’t break one.

### Read-only from the outside

{{picture 10-037-0 | Read-only from the outside. Real compiler output - # shows the code built (long line wrapped); $ # order.Lines.Add(new OrderLine(new MenuItem("Tea", 1.80m), -3)); Program.cs(3,13): error 'IReadOnlyList<OrderLine>' does not contain a definition for; 'Add' and no accessible extension method 'Add' accepting a first argument of type; could be found (are you missing a using directive or an assembly; reference?)}}

A common question: what if other code needs to see an order’s lines, for example to show them on a web page? Making the list public would undo all our protection. The case study, later in this chapter, solves it with a property of type IReadOnlyList: a view of the list that can be read, but not changed. Here’s what happens if code outside tries to sneak in a line with a quantity of minus three through that property. I built it for real, against the case study’s Order class. Error CS1061: IReadOnlyList doesn’t contain a definition for Add.

The only way in is still the Add method, with its checks. You get to share the data without sharing control of it.

### Access modifiers: who can see a member?

| Modifier | Who can use it | Use it for |
| --- | --- | --- |
| `public` | Any code, anywhere | What the object offers: AddLine, Total |
| `private` | Only code inside the same class | The object’s internal data: lines |
| `internal` | Any code in the same project | Helpers you don’t want to publish |
| `protected` | The class and classes that inherit from it | Coming up, with inheritance |
| (nothing) | Members are private by default | Be explicit: write private |

Public and private are called access modifiers. They decide who can see a member. Here are the ones you’ll meet. Public: any code, anywhere, can use it. This is what an object offers to the world. Private: only code inside the same class. This is for the object’s own internal data. Internal: any code in the same project. Useful in bigger solutions with several projects. Protected: the class itself, and classes that inherit from it.

You’ll see inheritance shortly. And if you write nothing, a class member is private. It’s good practice to write private anyway, so the reader doesn’t have to remember the rule. A good habit: make everything private, then make public only what other code truly needs.

## Guided exercise 2 {: data-t="1922" }

### Exercise 2: a BankAccount that can’t be broken

1. **Properties:** `Owner { get; }`, and Balance and TransactionCount with `{ get; private set; }`.
2. **Deposit:** refuse amounts of zero or less (ArgumentException).
3. **Withdraw:** refuse zero or less, and refuse more than the balance (InvalidOperationException).
4. **Count:** every successful deposit or withdrawal adds 1 to TransactionCount.
5. **Test:** deposit 100, withdraw 30, then try withdrawing 500 and depositing -5.

Guided exercise two: a bank account that can’t be broken. Banks are the classic example of encapsulation, because nobody should be able to just set their own balance. Give the class an Owner, set in the constructor, and a Balance and TransactionCount, which anyone can read but only the class can change. That’s private set. Deposit refuses amounts of zero or less, by throwing an ArgumentException. Withdraw refuses zero or less too, and also refuses taking out more than the balance.

For that one, throw an InvalidOperationException, which means: this action isn’t allowed in the object’s current state. Each successful deposit or withdrawal adds one to the transaction count. Then test it: deposit a hundred, withdraw 30, and try two things that should be refused. Wrap each risky call in try and catch, like the Properties program did.

[Write it here and check it](practice.md#bank-account){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

Here’s one answer. Balance and TransactionCount have private set. Outside code can read them, but the only way to change them is through Deposit and Withdraw. Deposit checks first, then changes the balance and the count. Checking first is important: if the check fails, nothing has been changed.

{{code 10/BankAccount/Program.cs 15-30}}

Withdraw has two checks. And the second one’s message includes the current balance, which helps whoever sees it.

{{code 10/BankAccount/Program.cs 2-17}}

Lines 7 to 11 put each risky call in a try and catch on one line. That’s fine for very short blocks.

{{output 10/BankAccount}}

The real output: Ana has 70 euros after two transactions. The 500 withdrawal is refused, with the balance in the message. The minus five deposit is refused. And the balance is still 70. Try writing `account.Balance = 1000000` in your own copy: the build fails, because the setter is private. The compiler itself enforces your rules.

</details>

## Encapsulation {: data-t="2091" }

### Questions beginners often ask

| Question | Short answer |
| --- | --- |
| Field or property? | Private data: a field. Anything public: a property. |
| Why not make everything public? | Then nothing protects the object’s rules. |
| Throw an exception, or return false? | Programming mistakes: throw. Normal outcomes: return. |
| How many classes is too many? | One clear job per class; split when one grows two jobs. |
| Do I need a class for everything? | No: a few lines of logic can stay in a method. |

Let’s pause for some questions beginners often ask at this point. Field or property? Private data, used only inside the class, can be a field. Anything other code can see should be a property. That way, you can add a check later without changing the code that uses it. Why not make everything public? Because then nothing protects the object’s rules, and you lose the whole benefit of a class. Should a method throw an exception, or return false?

A useful rule: if it’s a programming mistake, like a negative quantity from code, throw. If it’s a normal outcome a user can cause, like a book already being borrowed, return a result, and let the program decide what to say. How many classes is too many? Give each class one clear job. When a class starts doing two different jobs, that’s the moment to split it. And do you need a class for everything? No. A few lines of logic can stay in a method. Classes are for things with data and rules that belong together.

## Guided exercise 2 {: data-t="2169" }

### BankAccount: the test plan, run for real

| Test | Expected | Real result |
| --- | --- | --- |
| Deposit 100, withdraw 30 | Balance 70.00, 2 transactions | balance 70.00, 2 transactions |
| Withdraw 500 | Refused; balance unchanged | Not enough money: balance is 70.00. |
| Deposit -5 | Refused | A deposit must be more than zero. |
| Balance afterwards | Still 70.00 | Balance is still 70.00 |
| `account.Balance = 1000000m` | Doesn’t build | error CS0272 (set accessor is inaccessible) |

When you build a class with rules, it’s worth writing a little test plan, and checking every rule. Here’s the bank account’s, with the real results. The normal case: a deposit and a withdrawal leave 70 euros, after two transactions. Withdrawing too much is refused, and the balance is unchanged. A negative deposit is refused. The balance is still 70 afterwards: failed actions changed nothing. And setting the balance directly doesn’t even build. I tried it, and got error CS0272, which you’ll see again in the common mistakes. Every rule tested, every result real. Notice that we tested the failures, not just the success. That’s where most bugs hide.
