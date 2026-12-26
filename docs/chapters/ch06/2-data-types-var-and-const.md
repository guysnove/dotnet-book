---
chapter: 6
lesson: 2
---

# Data types, var and const

## Data types {: data-t="647" }

### Why does every value have a type?

| What the type decides | Why it matters |
| --- | --- |
| **Memory** | The type says how much memory the box needs: a whole number needs less than a long sentence. |
| **Meaning** | The type says what the bits mean: 01000001 could be 65 or the letter A. |
| **Safety** | The type says what’s allowed: you can multiply numbers, but not names. |

C# is statically typed: every variable’s type is fixed when you write the code, and the compiler checks it.

Every value in C# has a type. Why? Three reasons. Memory. The type tells the computer how much memory the box needs. A small whole number needs only a few bytes. A long sentence needs many more. Meaning. Remember from Chapter 1 that memory only holds ones and zeros. The same pattern of bits could mean the number 65 or the letter capital A. The type tells the computer how to interpret those bits. Safety.

The type says what you’re allowed to do with the value. You can multiply two numbers. Multiplying two names makes no sense, so C# won’t let you try. C# is a statically typed language. That means every variable’s type is fixed when you write the code, and the compiler checks every use of it, before the program runs. That’s a big part of why C# is popular for large, serious applications like banking systems. Many mistakes are caught before any customer ever sees them.

### The types you’ll use most

| Type | Holds | Example | Use it for |
| --- | --- | --- | --- |
| `int` | Whole numbers, about ±2.1 billion | `29` | Counts, ages, quantities |
| `long` | Much bigger whole numbers | `8_100_000_000` | Very large counts |
| `double` | Numbers with decimals (approximate) | `12.75` | Measurements, science |
| `decimal` | Numbers with decimals (exact) | `3.50m` | Money, always |
| `bool` | true or false | `true` | Yes/no answers |
| `char` | One single character | `'A'` | Letters, symbols |
| `string` | Text of any length | `"Lisbon"` | Names, messages |

Here are the seven types you’ll use most often. There are others, but these cover almost everything in this course. Int, short for integer, holds whole numbers, from about minus 2.1 billion to plus 2.1 billion. It’s the default choice for counting things: ages, quantities, scores. Long holds much bigger whole numbers, for when 2 billion isn’t enough, like the world’s population. The underscores in the example are just for readability. C# ignores them, the same way we write commas in big numbers. Double holds numbers with decimal places, like 12.75. It’s very fast, and fine for measurements, but it’s approximate, as you’ll see shortly. Decimal also holds numbers with decimal places, but exactly.

Decimal values are written with a letter m at the end. Use decimal for money, always. You’ll see why later in this chapter. Bool, short for Boolean, holds just true or false. It’s named after George Boole, a nineteenth-century mathematician who studied logic. Char holds one character, such as a letter or a digit, written in single quotes. That’s why single quotes around a whole word gave an error in Chapter 5. And string, which you already know, holds text of any length, in double quotes.

### Types: one of each

{{code 06/Types/Program.cs 1-17}}

Here’s a program called Types, which creates one variable of each type, and prints them. Lines 2 to 8 declare the variables. Look at how each value is written. Plain whole numbers for int and long. A decimal point for double. A decimal point and the letter m for decimal. The word true for bool. Single quotes for char. And double quotes for string. The way a value is written in code is called a literal, and the type of literal must match the type of the variable.

Lines 10 to 16 print each one with interpolation, lined up with spaces. And line 17 uses two special values that every int knows about: `int.MinValue` and `int.MaxValue`, the smallest and largest numbers an int can hold.

### Types, running

{{output 06/Types}}

Here’s the real output. Let’s notice a few details. The long is printed without underscores. They were only there to help you read the code. The decimal is printed as 3.50, keeping the two decimal places we wrote. A decimal remembers how many decimal places it was given. The bool is printed as True, with a capital T, even though we wrote true in small letters in the code. That’s just how C# displays it.

And the range of an int: from minus 2 billion, 147 million, and so on, to plus 2 billion, 147 million. These odd-looking limits come from the fact that an int is stored in 32 bits. You don’t need to remember them. Just remember that int is for normal-sized whole numbers, and long is there if you need more.

### Practice: which type would you choose?

Let’s practise choosing types. For each value, decide which type you’d use, before I reveal the answers.

{{ask ch6-types}}

<details class="answer" markdown="1"><summary>Show the answer</summary>

The number of tasks: int. It’s a whole number, and nobody has 2 billion tasks. A product’s price: decimal. Money is always decimal. Today’s temperature: double. It has decimals, and a tiny rounding error in the fifteenth decimal place doesn’t matter for a weather report. Whether a user is logged in: bool. There are only two possible answers. A user’s email address: string. It’s text. And a phone number: string, not int! This one catches many people out.

You never add or multiply phone numbers. A phone number can start with a zero, or a plus sign, which a number type would lose or reject. And it’s often too long for an int anyway. The rule of thumb: if you’ll never do arithmetic with it, it’s probably text. The same goes for postal codes and credit card numbers.

</details>

### char: a letter that’s secretly a number

{{code 06/Chars/Program.cs 1-11}}

Remember from Chapter 1 that letters are stored as numbers? The char type lets you see that for yourself. Line 2 stores the letter capital A in a char. Line 3 puts that char into an int. C# allows this automatically, because every char really is a number. Line 6 adds one to the letter, and casts the result back to a char. Line 10 gets one char out of a string, using square brackets with a position. Position zero is the first character.

You’ll see this square bracket idea again with lists, in Chapter 9. And line 11 uses `char.IsDigit`, which asks whether a character is a digit.

{{output 06/Chars}}

The real output: capital A is stored as 65 exactly the number you saw in Chapter 1. The next letter, 66, is capital B. The first char of Hi is H. And seven, as a character, is a digit: True. A string is really a sequence of chars, one after another.

### One symbol, two chars

{{code 06/EmojiLength/Program.cs 1-3}}

A char is a little smaller than you may think. Exactly, it holds one UTF-16 code unit: a number from 0 to 65,535. That is enough for the letters of most languages. But there are more symbols in the world than that, so an emoji needs two chars. Predict what this program prints, then run it.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{output 06/EmojiLength}}

The letter A is one char, but the emoji is two. So `Length` counts chars, not the symbols you see. For names and prices this makes no difference. It matters when you take a text apart, one char at a time.

</details>

### Writing numbers in code: literals and suffixes

{{code 06/Literals/Program.cs 1-14}}

Here are some more ways to write numbers in code. You’ll meet all of these in real projects. Underscores, to make long numbers readable. 1 million is much easier to read as `1_000_000`. An L at the end marks a long literal. It’s optional here, because the variable is already a long, but you’ll see it in other people’s code. Scientific notation, with the letter e. Three e eight means three times ten to the power of eight: 300 million, the speed of light in metres per second.

And 1.5 e minus three means 1.5 divided by 1,000. Scientists and engineers use this a lot. The m suffix for decimal, which you know. And the f suffix, for a type called float. Float is a smaller, less precise version of double. You’ll rarely need it in web development, but it’s common in games and graphics.

{{output 06/Literals}}

And the real output. Notice that the underscores and suffixes have gone. They’re only for writing code. Three e eight is printed in full, as 300 million, and 1.5 e minus three as 0.0015.

### When the type doesn’t match

{{picture 06-019-0 | When the type doesn’t match. Real compiler output - # shows the code built - long lines wrapped; $ # int cups = "3"; Program.cs(1,12): error CS0029: Cannot implicitly convert type 'string' to 'int'; Program.cs(1,13): error CS0266: Cannot implicitly convert type 'double' to An explicit; conversion exists (are you missing a cast?); decimal price = 3.50m; Program.cs(1,17): error CS0664: Literal of type double cannot be implicitly converted to type; use an 'M' suffix to create a Literal of this type}}

What happens when the value doesn’t match the type? Here are three real errors. I built each one-line program separately. The line after the hash sign shows the code I built. First: int `cups = "3"`, in double quotes. With the quotes, three is a string, text, not a number. Error CS0029: cannot implicitly convert type string to int. Implicitly means automatically. C# won’t automatically turn text into a number, because the text might not be a number at all.

Second: int `total = 3.5`. An int can’t hold decimals. Error CS0266: cannot implicitly convert double to int. An explicit conversion exists. Are you missing a cast? The compiler is offering a hint, and you’ll learn what a cast is shortly. Third: decimal `price = 3.50`, without the m. A number with a decimal point is a double, unless you add the m. Error CS0664, and look how helpful the message is: use an M suffix to create a literal of this type.

The compiler tells you exactly how to fix it. This is the most common mistake people make with decimal, and now you know what it looks like.

## var and const {: data-t="1306" }

### var: let the compiler work out the type

<div class="pair" markdown="1">
<div markdown="1">

**Explicit type: you write the type**

````csharp
decimal price = 3.5m;
int count = 4;
string label = "Tea";
````

</div>
<div markdown="1">

**var: the compiler infers it from the value**

````csharp
var price = 3.5m;  // decimal
var count = 4;     // int
var label = "Tea"; // string
````

</div>
</div>

`var` is still statically typed: the type is fixed. It just saves typing when the type is obvious.

Writing the type every time can feel repetitive, especially when it’s obvious. So C# has a shortcut: the word var. On the left, the type is written explicitly: decimal, int, string. On the right, var is used instead. The compiler looks at the value on the right of the equals sign, and works out the type. 3.5 m is a decimal, so price is a decimal. Four is an int. Tea in double quotes is a string. This is called type inference.

Here’s the important part. Var does not mean the variable can hold anything. The type is still fixed, forever, at the moment it’s declared. Var just saves typing. Because the compiler needs the value to work out the type, var always needs a value. Var x, on its own, is error CS0818: implicitly-typed variables must be initialized. In this course, I’ll use var when the type is obvious from the right-hand side, and write the type when it helps you learn.

### Proof: asking a variable its type

{{picture 06-021-0 | Proof: asking a variable its type. Terminal real output; $ cat Program.cs; var price = 3.5m; var count = 4; var Label = "Tea"; Console.WriteLine(price.GetType()); Console.WriteLine(count.GetType()); Console.WriteLine(Label.GetType()); $ dotnet run; System.Decimal; System. Int32; System.String}}

Don’t just take my word for it. Every value in C# can tell you its type, with a method called GetType. Here’s a real test. Price is a `System.Decimal`. Count is a `System.Int32`. And label is a `System.String`. These are the full .NET names of the types. Int is a C# nickname for `System.Int32`: a 32-bit integer. String is the nickname for `System.String`, and decimal for `System.Decimal`. You’ll see these full names in error messages and documentation, so it’s good to recognise them.

### Practice: which type will var choose?

{{code 06/WhatType/Program.cs 1-13}}

Let’s practise. For each of these six var lines, decide which type the compiler will choose, and what the value will be. Some of them use things we haven’t covered in detail yet, so think carefully.

{{ask ch6-var}}

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 06/WhatType/Program.cs 1-13}}

A: ten divided by four. Both ints, so the result is an int: two. Even with var, integer division still applies. B: ten divided by 4.0. One side is a double, so the result is a double: 2.5. C: x in single quotes, a char. D: x in double quotes, a string. One character of difference in the code, a completely different type. E: 2.5 m, times two. A decimal times an int is a decimal: 5.0. The decimal even keeps one decimal place. F: three is greater than two. A comparison gives a bool: True.

{{output 06/WhatType}}

And here’s the real output, using GetType `.name` to show just the short type name. Int32 Double, Char, String, Decimal, and Boolean. If you got all six, you have a solid feel for types.

</details>

### const: values that must never change

{{picture 06-024-0 | const: values that must never change. From this chapter's case study, and a mistake; const decimal CoffeePrice = 2.20m; const decimal VatRate = 0.23m; VatRate = 0.06m; // error CS0131: The Left-hand side of an; // assignment must be a variable, property or indexer}}

Sometimes a value should never change while the program runs: a price list, a tax rate, the number of minutes in an hour. For these, C# has const, short for constant. Put const in front of the declaration. Constants must be given their value immediately, and by convention their names start with a capital letter, like CoffeePrice and VatRate. If any code later tries to change a constant, the compiler stops it. I really built this, and got error CS0131: the left-hand side of an assignment must be a variable, property, or indexer.

In plain words: a constant isn’t a variable, so you can’t assign to it. Why bother? Two reasons. First, safety: nobody can change the tax rate by accident, halfway through the program. Second, clarity: a named constant like VatRate explains itself, while the number 0.23, scattered through your code, doesn’t. Programmers call unexplained numbers in code magic numbers, and replacing them with named constants is a good habit. And if the tax rate changes, you change one line.
