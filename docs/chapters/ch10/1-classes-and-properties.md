---
chapter: 10
lesson: 1
---

# Classes and properties

## Your own types {: data-t="121" }

### Where we’re heading: a till built from objects

{{picture 10-002-0 | Where we’re heading: a till built from objects. Terminal. $ dotnet run; Not on the menu: muffin; Order 1; 3 x Coffee 6.60; 1 x Cake 3.75; Total: 10.35; Refused: Quantity must be from 1 to 20. (Parameter 'quantity')}}

Here’s where we’re heading: this chapter’s case study, Sunny Café’s till rebuilt from objects. On the outside, it looks similar to Chapter 9. Inside, it’s organised completely differently. There’s a Menu object that knows the items, and refuses a muffin. An Order object that collects lines, merges the two separate coffee requests into one line of three coffees, adds up its own total, and prints its own receipt. And when someone tries to add zero teas, the order itself refuses. No other part of the program can put an order into a broken state. That’s the big idea of this chapter. Instead of data in one place, and the code that works on it scattered everywhere else, each object keeps its data and its rules together. That’s exactly how TaskFlow will be built, from Chapter 17 onwards.

### Why create your own types?

| Loose values and tuples (what we’ve done so far) | A class (data and rules together) |
| --- | --- |
| `(string Item, int Quantity)` has no rules | An Order with lines, Number and Total |
| Anyone can set a quantity of -5 | Add refuses a quantity below 1 |
| Totals calculated in many places | Total is calculated in exactly one place |
| Easy to mix up which value is which | Names say what everything means |

Why create your own types at all? Tuples worked in Chapter 9, didn’t they? Tuples are fine for small groups of values. But they have no rules. Nothing stops a quantity of minus five. The total gets calculated wherever someone needs it, perhaps slightly differently each time. And in a big program, it becomes hard to remember which value means what. A class bundles data and rules together. An Order has lines, a number, and a total.

Its Add method refuses bad quantities. Its Total is calculated in exactly one place. And every property has a clear name. The type itself becomes a description of part of your business. That’s why real applications are made of classes: customers, orders, products, tasks, users.

### A class is a blueprint, an object is a thing built from it

{{picture 10-004-0 | A class is a blueprint, an object is a thing built from it. class MenuItem the blueprint: Name and Price; coffee cake tea Name = "Coffee", Price = 2.20 Name = "Cake", Price = 3.75 Name = "Tea", Price = 1.80}}

Two words are at the heart of this chapter: class and object. Let’s get them clear. A class is a blueprint. It describes what every menu item will have: a name and a price. Like a cookie cutter, or an architect’s plan for a house. A class on its own holds no real data. An object is a real thing built from that blueprint, with its own values. You create one with the word new. Coffee is one object: name Coffee, price 2.20. Cake is another object from the same class, with different values.

And tea is a third. One class, as many objects as you like. Each object is also called an instance of the class. You’ve been doing this for a while without the words: every new List of string created a new object from the List class.

## Your first class {: data-t="306" }

### FirstClass: designing a MenuItem

{{code 10/FirstClass/Program.cs 1-17}}

Here’s your first class, in a program called FirstClass. Look at the bottom first. The word class, then the name, MenuItem, in PascalCase, and curly braces. Inside: two fields. A field is a variable that belongs to the object. Each MenuItem object will have its own Name and its own Price. Public means that code outside the class can use them. Classes go after the top-level statements, just like methods did. Line 2 creates an object: MenuItem `coffee = new` MenuItem, with brackets.

The type of the variable is the class you just designed. New builds a fresh object in memory, and coffee now refers to it. Lines 3 and 4 set that object’s fields, with a dot. `coffee.Name = "Coffee"`. The dot means: inside this object, exactly as it did for `Console.WriteLine`. Lines 6 to 8 create a second, separate object, cake, with its own values. And the last two lines read the values back.

### FirstClass, running

{{output 10/FirstClass}}

The real output: coffee costs 2.20 cake costs 3.75. Two objects, each keeping its own data. This works, but it has the same weakness as tuples: anyone can set Price to minus five, or forget to set the name at all. Public fields like these are actually rare in real C# code. In the next few minutes, you’ll replace them with properties and a constructor, which let the class protect its own data. That’s the difference between a bag of values and a real object.

### The words of object-oriented programming

| Word | Meaning | Example |
| --- | --- | --- |
| Class | A blueprint for a type of object | `class MenuItem { … }` |
| Object / instance | A thing created from a class, with its own values | `new MenuItem()` |
| Field | A variable that belongs to an object | `public decimal Price;` |
| Property | A field with built-in get and set (coming next) | `Price { get; set; }` |
| Method | Something an object can do | `cake.PriceWithVat()` |
| Member | Any field, property or method of a class |  |

Here are the words of object-oriented programming, which you’ll hear constantly from now on. A class: a blueprint. An object, also called an instance: a thing created from a class with new, with its own values. A field: a variable that belongs to an object. A property: the C# way to expose an object’s data, which you’ll meet next. A method: something an object can do, like calculate its price with tax. And a member: any of these. Fields, properties, and methods are all members of a class.

### Finding classes: nouns and verbs

1. **Describe it:** “A customer orders coffee and cake. The order has lines. The till prints a receipt.”
2. **Nouns become classes:** customer, order, line, menu item, receipt.
3. **Describing words become properties:** a name, a price, a quantity, a total.
4. **Verbs become methods:** add an item, calculate the total, print the receipt.
5. **Rules become checks:** “a quantity must be from 1 to 20” goes inside the class.

Before writing more code, a question every beginner asks: how do I know which classes to create? Here’s a simple, reliable trick that professionals use too. Describe what happens in plain sentences, as if you were explaining it to a friend. A customer orders coffee and cake. The order has lines. The till prints a receipt. The nouns, the things, are candidates for classes: customer, order, line, `MenuItem`, receipt. Not every noun becomes a class.

The receipt, for example, could just be text that the order produces. But it’s a good start. Describing words, like a name, a price, a quantity, or a total, become properties. Verbs, the actions, become methods: add an item, calculate the total, print the receipt. Ask: which object should do this? Usually it’s the object that owns the data the action needs. The order owns the lines, so the order calculates the total. And rules, like a quantity must be from 1 to 20 go inside the class that owns that data, so they can never be skipped.

You’ll see this exact design in the case study, and it’s how you’ll design TaskFlow too: a task has a title and a due date, and can be marked done.

### You’ve been using classes all along

| Type you’ve used | What it really is |
| --- | --- |
| `List<string>`, `Dictionary<string, decimal>` | Classes from .NET (generic: you choose the item type) |
| `string` | A class whose objects can never be changed |
| `int`, `decimal`, `bool`, `DateTime` | Structs: value types |
| `Console`, `Math` | Static classes: only static members |
| `FormatException`, `ArgumentException` | Classes that inherit from Exception |

Before we go on, here’s something that might surprise you. You’ve been using classes since Chapter 5. They were written by the .NET team, with exactly the tools you’re about to learn. List and Dictionary are classes. The type in angle brackets makes them generic: the same class works for any item type you choose. That’s why new List of string creates an object. String is a class too, but a special one: once a string object is created, it can never be changed. ToUpper gives you a new string. Int, decimal, bool, and DateTime are structs, which are value types.

You’ll see what that means later in this chapter. Console and Math are static classes, holding only static members. That’s why you never write new Console. And the exceptions you’ve seen, like FormatException, are classes that inherit from a class called Exception. By the end of this chapter, every row of this table will make complete sense.

## Properties {: data-t="636" }

### Properties: data with rules

{{code 10/Properties/Program.cs 20-35}}

In C#, an object’s data is normally exposed through properties, not public fields. A property looks like a field from the outside, but it can run code when it’s read or changed. Here’s a program called Properties. Line 22 is the simplest kind: an auto-property. Name, then get, semicolon, set, semicolon, in curly braces. Get means it can be read. Set means it can be changed. C# creates a hidden field to hold the value for you. Most properties you’ll write look exactly like this.

Lines 24 to 35 are a full property, with a rule. The value is kept in a private field called price, on line 20. Private means only code inside the class can touch it. The get part just returns the field. The set part runs whenever someone assigns a new price. The new value arrives in a special variable called value. If it’s negative, the property throws an exception and refuses. Otherwise, it stores it. So it’s now impossible to give a menu item a negative price.

{{code 10/Properties/Program.cs 1-16}}

And look at line 2: new MenuItem, then curly braces with Name and Price. That’s an object initializer: create the object and set its properties in one statement. Lines 8 to 15 try to set a negative price, inside try and catch. Try means: attempt this. Catch means: if an ArgumentException happens, run this block instead of crashing. You’ll learn try and catch properly later in this chapter.

### Properties, running

{{output 10/Properties}}

The real output. Tea at 1.80. A new price of 1.95 is accepted. Minus one is refused, with the property’s own message: a price can’t be negative. And the price is still 1.95. The object protected itself. No matter where in a large program someone tries to set a negative price, this one rule, in one place, stops them. That’s the main reason to use properties.

### Kinds of property you’ll see

| You write | Means | Typical use |
| --- | --- | --- |
| `{ get; set; }` | Anyone can read and change it | Simple data |
| `{ get; private set; }` | Anyone can read; only the class can change it | Balance, IsDone |
| `{ get; }` | Set only in the constructor, then never changes | Id, Name |
| `{ get; init; }` | Set only when the object is created | Settings, records |
| `=> expression` | Calculated every time it’s read | Total, LineCount |

Here are the kinds of property you’ll see in real code. Get and set: anyone can read and change it. Good for simple data with no rules. Get and private set: anyone can read it, but only the class itself can change it. A bank balance should look like this: you can see it, but you can only change it through deposits and withdrawals. Get alone: it can only be set in the constructor, and never changes afterwards. Perfect for an id, which must never change. Get and init: it can be set only while the object is being created, for example in an object initializer.

And an arrow with an expression: a calculated property, worked out fresh every time it’s read. An order’s Total is a perfect example, because it can never get out of step with the lines. Choosing the right kind is how you decide which rules your object enforces.

### InitOnly: init and required

{{code 10/InitOnly/Program.cs 1-10}}

{{output 10/InitOnly}}

Let’s see two of those kinds in action: init, and a keyword called required. This program is called InitOnly. Settings has three properties with get and init. They can be set in an object initializer, and never again afterwards. Tables and VatRate have default values after the equals sign, so if you don’t set them, they’re eight and 23%. ShopName also has the word required. That means: whoever creates a Settings object must set this property in the initializer.

Forgetting it is a build error, not a crash later. Line 2 sets the shop name and the tables. The real output: Sunny Cafe has 12 tables, VAT 23%. The P zero format shows a number as a percentage with no decimals. This is an easy way to make objects that are complete when created, and can’t be changed by accident afterwards. ASP.NET Core uses exactly this style for its settings.

### What init and required refuse

{{picture 10-015-0 | What init and required refuse. Real compiler output - # shows the code built (long lines wrapped); $ s.Tables = 20; after the object was created; Program.cs(2,1): error CS8852: Init-only property or indexer 'Settings.Tables' can only be; assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an; 'init' accessor. # new Settings { Tables = 20 without ShopName; Program.cs(1,18): error CS9035: Required member 'Settings.ShopName' must be set in the object; initializer or attribute constructor.}}

And here’s what the compiler says when you break those rules. I built both for real. First, changing Tables after the object was created. Error CS8852: an init-only property can only be assigned in an object initializer, or in a constructor. Second, creating Settings without the required shop name. CS9035: required member ShopName must be set in the object initializer. In both cases, the mistake is caught before the program ever runs. That’s the goal of good class design: make wrong code impossible to build.

## Constructors {: data-t="978" }

### Constructor or object initializer?

| Constructor | Object initializer |
| --- | --- |
| `new MenuItem("Coffee", 2.20m)` | `new MenuItem { Name = "Coffee" }` |
| The values it needs are impossible to forget | Set only what you need, by name |
| It can check values together | Easy to read with many properties |
| The order of arguments matters | Use `required` to insist on a value |
| Best for what an object must have | Best for optional settings |

You’ve now seen two ways to give an object its values: a constructor, and an object initializer. When should you use which? A constructor makes the needed values impossible to forget, because the code won’t build without them. It can check values together, for example that an end date is after a start date. The downside is that you must remember the order of the arguments. Use a constructor for the things an object must have to make sense. An object initializer sets properties by name, so it’s very readable when there are many of them, and you only set the ones you need. With required, it can insist on values too. Use it for optional settings.

And you can combine both, as TaskFlow’s TaskItem will: the constructor takes the id and title, and an initializer sets the optional due date and priority.

### Constructors: every object starts valid

{{code 10/Constructors/Program.cs 9-24}}

With an object initializer, someone could still forget to set the name. A constructor solves that. It’s a special method that runs when an object is created, and it can insist on the values it needs. Here’s a program called Constructors. The constructor, on line 13, looks like a method with the same name as the class, and no return type. It takes a name and a price. It checks them, and if they’re fine, it sets the properties.

Now it’s impossible to create a menu item without a valid name and price. Notice the properties on lines 10 and 11 only have get. They’re set in the constructor, and can never change afterwards. A class can have more than one constructor, as long as their parameters differ. Line 21 is a second constructor with just a name. The part after the colon, this, name, zero m, means: run the other constructor with a price of zero. That avoids repeating the checks.

{{output 10/Constructors}}

And the calls on lines 2 and 3 pass the values in brackets after new. The real output: coffee at 2.20 and water at zero. The constructor is the gatekeeper: every object that exists has passed its checks.
