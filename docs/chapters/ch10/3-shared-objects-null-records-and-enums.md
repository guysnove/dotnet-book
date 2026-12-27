---
chapter: 10
lesson: 3
---

# Shared objects, null, records and enums

## Reference types {: data-t="2226" }

### ReferenceTypes: copies and shared objects

{{code 10/ReferenceTypes/Program.cs 1-16}}

Now, something that surprises almost every beginner, and causes real bugs: what happens when you copy an object. Here’s a program called ReferenceTypes. First, with ints. `y = x` copies the value five into y. Then y becomes 99. `x` is still five. Two separate boxes. No surprise. Now with objects. Line 8: `second = first`. You might expect a copy of the counter. Then `second.Count` becomes 99.

{{code 10/ReferenceTypes/Program.cs 8-23}}

And line 12 passes first to a method called AddTen, which adds ten to the count of whatever counter it’s given. And line 16 compares the counters with `==`. Third is a brand new counter, also holding 99.

{{output 10/ReferenceTypes}}

The real output. The ints behaved as expected: five and 99. But `first.Count` is 99 too! Changing second changed first. After AddTen, first is 109. `first == second` is true. But `first == third` is false, even though both hold the same number. The next diagram explains why.

### Variables hold a reference: an arrow to the object

{{picture 10-049-0 | Variables hold a reference: an arrow to the object. another Counter; Count = 99; first points to Counter object a reference Count = 109; points; points to; second a reference; third a reference}}

A class is a reference type. A variable of a class type doesn’t hold the object itself. It holds a reference: think of it as an arrow, or an address, pointing to the object somewhere in memory. New Counter created one object, and first holds an arrow to it. `second = first` copied the arrow, not the object. Now two arrows point at the same counter. So changing the count through second changes the one and only object, and first sees it too. Passing first to AddTen copies the arrow again, so the method changed that same object. That’s how it got to 109.

Third points to a different object, which just happens to hold the same number. For classes, `==` asks: do these two arrows point to the same object? Not: do they hold the same values. So `first == third` is false. Ints, decimals, bools, and dates are value types: the variable holds the value itself, so copying copies the value. Strings are reference types, but they can never be changed, and their `==` compares the text, so they behave like values. Remember this diagram whenever two parts of your program seem to be changing each other’s data.

### Practice: predict the output

{{code 10/SharedInList/Program.cs 1-16}}

Let’s check that idea with a prediction. This program puts cups on a shelf. Line 3 adds the same cup twice, then a new cup for Ben. Line 5 changes the owner of the first cup on the shelf. What are the four lines of output?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 10/SharedInList/Program.cs 1-16}}

The list doesn’t hold three cups. It holds three arrows. The first two arrows point to the same cup object, Ana’s cup. So changing `shelf[0]` changes that one object, and `shelf[1]` sees the change too.

{{code 10/SharedInList/Program.cs 1-16}}

The real output: Carla, Carla, Ben. And ReferenceEquals, which asks whether two references point to exactly the same object, says true. If you predicted Carla, Ana, Ben, that’s the most common answer, and exactly the misunderstanding this section is about.

{{output 10/SharedInList}}

Can you create your own value type? Yes, with a struct. Here’s a program called StructCopy, with a struct and a class that look identical. PointS is a struct, and PointC is a class. Same two properties.

</details>

### StructCopy: value types you can define

{{code 10/StructCopy/Program.cs 7-22}}

The program copies each one, and changes the copy’s X to 99.

{{code 10/StructCopy/Program.cs 1-16}}

{{output 10/StructCopy}}

The real output. With the struct, `a` is still one: the `=` copied the whole value. With the class, `c` changed too: the `=` copied the arrow. Int, decimal, bool, and DateTime are all structs inside .NET, which is why they behave like values. For your own types, you’ll use classes and records almost all the time. Structs are for tiny values, like a point, and you don’t need to write them yet. But now you know why the two kinds behave differently.

{{sim refs}}

## Null {: data-t="2541" }

### NullRef: a reference to nothing

{{code 10/NullRef/Program.cs 1-12}}

If a variable holds an arrow, what if the arrow points nowhere? That’s called null: a reference to no object at all. Here’s a program called NullRef. FindSpecial returns a menu item only on Friday. On any other day, it returns null. The question mark after MenuItem, on lines 2 and 7, says: this might be null. It’s a warning label for the reader, and for the compiler. Line 3 checks `special is not null`. That’s the safe, simple test.

Line 4 uses two handy operators. `?.` means: if special is null, don’t try to get the name, just give null. And `??` means: if the left side is null, use the right side instead. So this prints the name, or “no special today”. Line 5 uses an exclamation mark after special. It tells the compiler: trust me, this isn’t null. That silences the warning. But it’s a lie today, and lies have consequences.

### NullRef, running

{{picture 10-056-0 | NullRef, running. Terminal real output (file path shortened); $ dotnet run; Found a special? False; Safe: no special today; Unhandled exception. System.NuLLReferenceException: Object reference; not set to an instance of an object. at Program.<Main>$(String[] args) in .../NuLLRef/Program.cs:line 5}}

The real output. No special found. The safe line prints no special today. And the unsafe line crashes, with a NullReferenceException: Object reference not set to an instance of an object. In plain words: you tried to use an object through an arrow that points to nothing. And the last line tells you exactly where: `Program.cs`, line 5. This is probably the most common crash in all of C#. The defence is what you’ve just seen. Mark things that might be null with a question mark. Read the compiler’s warnings, rather than silencing them with an exclamation mark. And check with `is not null`, `?.`, or `??` before you use the object.

### The compiler warned us first

{{picture 10-057-0 | The compiler warned us first. Real build output (path shortened); $ # Console.WriteLine(special.Name); without the! Program.cs(3,19): warning CS8602: Dereference of a possibly null reference. $ dotnet run; Unhandled exception. System.NuLLReferenceException: Object reference; not set to an instance of an object. at Program.<Main>$(String[] args) in .../NuLLWarnings/Program.cs:line 3}}

Here’s something important. Without the exclamation mark, the compiler would have warned you. This is a project called NullWarnings, with the same code, but no exclamation mark. Building it shows warning CS8602: dereference of a possibly null reference. Dereference means: follow the arrow to the object. It’s only a warning, so the program still builds and runs. And it crashes, exactly where the warning said. The compiler knew, because FindSpecial is declared to return a MenuItem with a question mark. That’s why the question marks matter: they let the compiler find null bugs before your users do. Treat null warnings as errors. In fact, many teams make the build fail on them.

## Records {: data-t="2728" }

### Records: data types in one line

{{code 10/Records/Program.cs 1-10}}

{{output 10/Records}}

Sometimes a type is just data: a name and a price, and nothing else. For that, C# has records. Here’s a program called Records. Line 10 is the whole type. It has the word `record`, the name, and the properties in brackets. In one line, C# creates a constructor, read-only properties, a ToString, and value-based equality. Lines 4 and 5 print a record and compare two records. Line 7 uses the word `with`: make a copy of a, with a different price. Records can’t be changed after they’re created, so `with` is how you get a modified version.

The real output. ToString was written for you: MenuItem, with its Name and Price. `a == b` is true. Unlike a class, records compare their values, not their arrows. And the copy is 2.40 while a is still 2.20. Use a record for small pieces of data that should never change, like a menu item, a price, or an address. Use a class for things with behaviour that change over time, like an order or a bank account.

### class or record: what’s different?

|  | class | record |
| --- | --- | --- |
| `==` compares | the reference: the same object? | the values: same Name and Price? |
| `ToString()` | the type name, unless you override it | every property, written for you |
| Changing it | usually through methods | make a copy with `with` |
| Good for | things with behaviour: Order, Account | data: MenuItem, Address, Money |

{{code 10/PredictEquality/Program.cs 2-17}}

Here’s the difference between a class and a record, side by side. `==`. For a class, it asks: is this the same object? For a record: do these hold the same values? ToString. A class prints its type name, unless you override it. A record prints every property for you. Changing it. A class usually changes through its own methods. A positional record like this one can’t be changed at all, so you make a modified copy using `with`.

And what they’re good for. Classes for things with behaviour and changing state. Records for data. In the case study, the menu item is a record, and the order is a class. That’s a very common combination.

### Practice: predict the comparisons

{{code 10/PredictEquality/Program.cs 2-17}}

A prediction, to lock in the difference. ItemClass is a class and ItemRecord is a record, each holding a name and a price. Four lines print true or false. Predict all four.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 10/PredictEquality/Program.cs 2-17}}

Line 7 compares two classes with the same values. They’re two separate objects, so false. Line 8 compares two records with the same values. Records compare values, so true. Line 11 asks whether the basket contains a brand new record holding tea at 1.80. Contains uses the same equality, so true. With classes, it would be false, which surprises a lot of people.

{{output 10/PredictEquality}}

And line 13 compares r1 with a copy whose price was changed to 1.90. Different values, so false. The real output: false, true, true, false.

</details>

## Enums {: data-t="2938" }

### Enums: a fixed set of named values

{{code 10/Enums/Program.cs 8-23}}

How would you store a task’s priority? As a string, “high” or “medium”? Then someone types “hihg”, and nothing notices. As a number? Then nobody remembers what two means. C# has a better tool: an enum, short for enumeration. Here’s a program called Enums. Lines 18 to 23 define it: the word enum, the name Priority, and the allowed values. Each has a number underneath, which I’ve set to one, two, and three.

{{code 10/Enums/Program.cs 2-16}}

Line 2 creates a variable of type Priority. It can only hold one of those three values. `Priority.Hihg` would simply fail to build. Line 3 prints it, and casts it to int, to show the number underneath. Enums work beautifully with switch expressions, from Chapter 7. And `Enum.GetValues` gives you every value, to loop over. And line 16 turns text into an enum, ignoring case. That’s useful when a user types a priority.

{{output 10/Enums}}

The real output: High, stored as three. Each level with its colour. And medium, in lowercase, parsed into Medium. TaskFlow’s tasks will have exactly this Priority enum, and in a later chapter it’ll become a drop-down list on a web page.

### EnumTryParse: reading an enum safely

{{code 10/EnumTryParse/Program.cs 1-16}}

`Enum.Parse` throws an exception if the text isn’t a valid value. When the text comes from a user, use TryParse instead, just like `int.TryParse`. Here’s a program called EnumTryParse. It tries four pieces of text: high, LOW in capitals, urgent, and the digit two. Line 6 is the key. `Enum.TryParse`, ignoring case, with an out variable. And `Enum.IsDefined` checks that the result really is one of the defined values. Why both? Because TryParse also accepts numbers, even numbers like 99 that aren’t defined. IsDefined catches those.

{{output 10/EnumTryParse}}

The real output. High and LOW are recognised, whatever their case. Urgent isn’t a priority, and gets a helpful message listing the choices. And two becomes Medium, because Medium is defined as two. If you’d rather not accept numbers at all, you could check that the text isn’t a number first. That’s a design choice, and it’s yours to make.

## Checkpoint {: data-t="3114" }

### Halfway checkpoint

- A class is a blueprint; `new` creates an object.
- Properties expose data; private set and checks protect it.
- A constructor makes every object start valid.
- static belongs to the class, not to each object.
- Class variables hold references: `=` copies the arrow.
- Records compare values; enums give fixed named choices.

We’re about halfway through the chapter, so let’s check in. If any of these feel shaky, it’s worth reading that part again before going on, because the rest of the chapter builds on them. A class is a blueprint, and new creates an object from it. Properties expose an object’s data. A private set, and checks in a setter, protect it. A constructor makes sure every object starts in a valid state. Static means something belongs to the class as a whole, not to each object. Variables of a class type hold references, so `=` copies the arrow, not the object.

And records compare by value, while enums give you a fixed set of named choices. Next, you’ll put several of these together into TaskFlow’s very first class.

## Enums {: data-t="3174" }

### When a switch forgets a value

{{picture 10-068-0 | When a switch forgets a value. Real build and run output (paths shortened, long lines wrapped); $ # a switch on Priority with cases for Low and Medium, but not High; Program.cs(3,19): warning CS8509: The switch expression does not handle all possible values; of its input type (it is not exhaustive). For example, the pattern 'Priority.High' is not; covered. $ dotnet run; Unhandled exception. System.Runtime.CompilerServices.SwitchExpressionException: Non-exhaustive switch expression failed to match its input. Unmatched value was High. … The picture shows more.}}

Enums and switch expressions have a nice safety net. This project, SwitchWarning, has a switch on Priority with cases for low and medium, but it forgets high. Building it gives warning CS8509: the switch expression does not handle all possible values. It even names the missing one: `Priority.High`. And if you ignore the warning, running it with a high priority crashes, with a SwitchExpressionException: unmatched value was High. I’ve left out one line of .NET’s own internal code from the trace.

The fix is to add the missing case, or a discard arm, `_`, for everything else. When you later add a new value to an enum, these warnings show you every switch that needs updating. Another reason to read warnings.
