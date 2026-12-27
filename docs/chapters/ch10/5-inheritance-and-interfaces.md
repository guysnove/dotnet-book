---
chapter: 10
lesson: 5
---

# Inheritance and interfaces

## Inheritance {: data-t="4027" }

### Inheritance: a Drink is a kind of Product

{{code 10/Inheritance/Program.cs 13-28}}

Sunny Café sells drinks and food. Both have a name and a price. But drinks have a size in millilitres, and food can be vegetarian. Writing two separate classes would repeat the name and price. Inheritance lets one class build on another. Here’s a program called Inheritance. Product is the base class, with Name, Price, and Describe. The word virtual on Describe means: classes that inherit from me are allowed to replace this method.

{{code 10/Inheritance/Program.cs 35-50}}

Line 28: `class Drink : Product`. Read the colon as: is a kind of. A Drink is a kind of Product. It gets Name, Price, and Describe automatically, and adds Millilitres. Its constructor passes the name and price up to Product’s constructor, with `: base(…)`. `base` means: my parent class.

{{output 10/Inheritance}}

And Drink overrides Describe. It calls `base.Describe` to get the parent’s text, then adds the size. Food does the same, adding a V for vegetarian.

{{output 10/Inheritance}}

Now the clever part. The list on line 2 holds Products. But it contains two Drinks and a Food. That’s allowed, because they’re kinds of Product. And when the loop calls Describe, each object runs its own version. The real output proves it: millilitres for the drinks, a V for the cake. One loop, different behaviour. That’s called polymorphism, Greek for many shapes.

### Payments: abstract classes and is

{{code 10/Payments/Program.cs 12-27}}

Two more inheritance tools you’ll see. Here’s a program called Payments. Payment is marked abstract. An abstract class is a base class that’s incomplete on purpose: you can never create a plain Payment, only a cash payment or a card payment. Its Describe method is abstract too: it has no body, and every class that inherits must provide one.

{{code 10/Payments/Program.cs 20-35}}

Its constructor is protected, which means only classes that inherit from Payment can call it, through base.

{{code 10/Payments/Program.cs 22-37}}

CashPayment adds the amount given, and calculates the change. CardPayment stores the last four digits of the card. Each provides its own Describe.

{{code 10/Payments/Program.cs 5-20}}

And line 11 uses `is`, with a pattern. `p is CashPayment cash` means: if this payment is really a cash payment, give me it as a variable called cash, so I can use its Change property. A plain Payment has no Change.

{{output 10/Payments}}

The real output: 20 euros cash, given 25, so five euros change. And a card payment of 14.10. I also built two mistakes. Writing `new Payment(…)` gives error CS0144: cannot create an instance of the abstract type. And a class that inherits without writing Describe gives CS0534: does not implement inherited abstract member. Again, the compiler enforces the design.

### ObjectBase: where ToString comes from

{{code 10/ObjectBase/Program.cs 1-17}}

Earlier, I said every object has a ToString method. Where does it come from? From inheritance. Every class in C# inherits from a class called object, even if you don’t write a colon. Here’s a program called ObjectBase. Plain is an empty class. Named overrides ToString. Neither one says it inherits from anything.

{{output 10/ObjectBase}}

The real output. Plain’s ToString, inherited from object, just prints the class name. Named’s own ToString replaces it. GetType, also inherited from object, tells you the real type of any object at runtime. And `p is object` is true: every object is an object. That’s why you can override ToString in any class: it’s virtual in object, the parent of them all.

### One call, many shapes: polymorphism

{{picture 10-097-0 | One call, many shapes: polymorphism. foreach (Product in menu) p.Describe(); a Drink a Food; Drink.Describe() Food.Describe() Drink.Describe() Coffee: EUR 2.20 (250 ml) Cake: EUR 3.75 (V) Tea: EUR 1.80 (300 ml)}}

Let’s picture what happened in the Inheritance program, because this idea, polymorphism, is at the heart of object-oriented programming. The loop only knows it has Products. It writes `p.Describe`, once. At runtime, .NET looks at the real type of each object. The first is a Drink, so Drink’s Describe runs. The second is a Food, so Food’s version runs. And the third is a Drink again. The same line of code behaves differently, depending on the object. That means you can add a new kind of product, say a Snack, with its own Describe, and the loop doesn’t change at all. Interfaces work exactly the same way, as you’ll see next with discounts.

## Interfaces {: data-t="4357" }

### Interfaces: a promise, kept in different ways

{{code 10/Interfaces/Program.cs 10-25}}

Inheritance shares code between closely related classes. But sometimes very different classes just need to promise the same abilities. For that, C# uses interfaces. Here’s a program called Interfaces. Lines 15 to 19 define an interface called IDiscount. By convention, interface names start with a capital I. It contains no code at all: just a promise. Anything that is an IDiscount will have a Name, and an Apply method that takes an amount and returns a new amount.

{{code 10/Interfaces/Program.cs 22-37}}

Three classes keep that promise, each in its own way. NoDiscount returns the amount unchanged. PercentDiscount takes off a percentage, rounded to cents. FixedDiscount takes off a fixed amount, but never goes below zero, thanks to `Math.Max`. The part `: IDiscount` means: this class implements the interface. If a class forgets one of the promised members, the build fails.

{{output 10/Interfaces}}

In PercentDiscount, notice `this.percent` on line 30. This means: the object itself. It separates the field called percent from the parameter with the same name.

{{output 10/Interfaces}}

And the loop treats all three the same way: as IDiscounts. The real output: 24.45, 22.01, and 23.45. 10% of 24.45 is 2.445, which `Math.Round` makes 2.44, using banker’s rounding, as you saw in Chapter 7. Interfaces are everywhere in ASP.NET Core. Later in the book, TaskFlow will have an interface for storing tasks, and the web pages will only know about that interface. That will let you swap a simple list for a real database, without changing a single page. Keep this idea in mind: code that depends on a promise, not on a particular class.

### Sorting: keeping a promise .NET defines

{{code 10/Sorting/Program.cs 6-21}}

.NET itself defines many interfaces, and when your class implements one, .NET’s own code can work with it. Here’s a program called Sorting. MenuItem implements `IComparable<MenuItem>`. That interface promises one method: CompareTo, which compares this item with another, and returns a negative number if this one comes first, zero if they’re equal, and a positive number if it comes after. Here, items are compared by price, using decimal’s own CompareTo. And if the other item is null, this one comes after it.

Now line 9 can simply call `menu.Sort`. List’s Sort method doesn’t know anything about menu items. It just knows that they keep the IComparable promise, so it can ask any two of them which comes first.

{{output 10/Sorting}}

The real output: tea, coffee, cake, cheapest first. Of course, for one-off sorting, LINQ’s OrderBy from Chapter 9 is often simpler. But this shows the real power of interfaces: code written years ago, by someone else, working with a class you wrote today.

### .NET interfaces you’ve already met

| Interface | Promises | Where you saw it |
| --- | --- | --- |
| `IEnumerable<T>` | You can loop over me with foreach | every LINQ method; Menu.Names |
| `IReadOnlyList<T>` | You can read my items by index, but not change them | Order.Lines |
| `IComparable<T>` | I can be compared, so I can be sorted | Sorting |
| `IDisposable` | Call Dispose when you’ve finished with me | files and databases, later |

You’ve already met several of .NET’s own interfaces without noticing. `IEnumerable<T>` promises: you can loop over me with foreach. Lists, arrays, and dictionaries all keep that promise, which is why LINQ works on all of them. LINQ’s methods are written for IEnumerable, not for any particular collection. IReadOnlyList promises that you can read items by index, but not change them. You’ll see it protecting the order’s lines in the case study. IComparable, which you just implemented.

And IDisposable promises a Dispose method, for objects that hold things like open files or database connections, which must be released. You’ll meet it when TaskFlow talks to a database. Interfaces are how all of .NET fits together.

### class, record, interface or enum?

| Use a… | When | Example |
| --- | --- | --- |
| class | It has behaviour and changes over time | Order, BankAccount, TaskItem |
| record | It’s a small piece of data that shouldn’t change | MenuItem, Address |
| enum | It’s one of a fixed set of choices | TaskPriority, DayOfWeek |
| interface | Different classes must offer the same abilities | IDiscount, a task store |
| base class | Several classes share real code and data | Product for Drink and Food |

You now know five ways to define a type. Here’s a quick guide to choosing. A class, when it has behaviour and its state changes over time. An order, a bank account, a task. A record, for small pieces of data that shouldn’t change after they’re created. An enum, for one of a fixed set of choices. An interface, when different classes must promise the same abilities. And a base class, when several classes really share code and data.

A tip from experience: beginners often overuse inheritance. If you’re unsure, prefer an interface, or simply put one object inside another. Inheritance chains several levels deep become hard to change.

### Interface or abstract class?

| Interface (`interface IDiscount`) | Abstract class (`abstract class Payment`) |
| --- | --- |
| Only a promise: names and types | Can contain real code and data |
| A class can implement many interfaces | A class can inherit from only one class |
| Unrelated classes can share it | For closely related kinds of one thing |
| The usual choice in ASP.NET Core | Shares code, like Amount |

Interfaces and abstract classes can look similar: both describe members that other classes must provide. So which should you use? An interface is only a promise. A class can implement as many interfaces as it likes, and completely unrelated classes can share one. That flexibility is why ASP.NET Core uses interfaces almost everywhere. An abstract class can also contain real code and data, like the Amount property all payments shared. But a class can only inherit from one class. Use it when you have closely related kinds of one thing that really share code. If you’re unsure, start with an interface.
