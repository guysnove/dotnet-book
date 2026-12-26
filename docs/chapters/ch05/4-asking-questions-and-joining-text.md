---
chapter: 5
lesson: 4
---

# Asking questions and joining text

## Asking questions {: data-t="2642" }

### Programs that listen

> Console.ReadLine() waits for the user to type a line and press Enter, then gives you what they typed.
>
> To use the answer later, you keep it in a variable: a named box that holds a value.

So far, our programs only talk. They print the same thing every time. Now let’s make a program that listens. `Console.ReadLine` is the opposite of WriteLine. When the program reaches it, the program pauses, and waits. The user types something and presses enter. Then ReadLine gives the program whatever they typed, as a string. But the program needs somewhere to keep that answer, so it can use it later. That somewhere is called a variable.

A variable is like a labelled box. You give the box a name, and you put a value inside it. Later, you use the name, and you get the value back. Chapter 6 is all about variables, so here we’ll just use the simplest kind: a box that holds a string.

### Greeter: a program that asks two questions

{{code 05/Greeter/Program.cs 1-10}}

Here’s a program called Greeter. It asks two questions, and replies using the answers. Let’s read it line by line. Line 2 uses `Console.Write`, not WriteLine, to ask the question. That’s deliberate. Write stays on the same line, so the user types their answer right after the question mark, which looks natural. Notice the space after the question mark, so the answer doesn’t touch it. Line 3 is the new part. Let’s read it from right to left, because that’s the order it happens in. `Console.ReadLine` waits for the user’s answer.

The equals sign then puts that answer into a variable called name. And the word string, at the start, says what kind of value this box holds: text. The question mark after string means: this box is allowed to be empty, in a special way that I’ll explain in a moment. Lines 5 and 6 do the same for the city. Another question, another variable, this one called city. The empty line 4 is just for readability. Blank lines don’t change what the program does.

And the last three lines use the answers. Line 8 joins strings together with plus signs. Line 9 uses a dollar sign and curly braces. Line 10 does something clever with the length of the name. We’ll look at each of these properly in a moment. First, let’s see it run.

### Greeter, running

{{picture 05-037-0 | Greeter, running. Terminal - real output (answers typed: Ana, Lisbon); $ dotnet run; What is your name? Ana; Which city do you Live in? Lisbon; Hello, Ana! So you Live in Lisbon, Ana. Nice! Your name has letters.}}

Here’s a real run. The program printed the first question, and waited. I typed Ana, and pressed enter. Then it asked the second question, and waited again. I typed Lisbon. And then it replied. Hello, Ana. So you live in Lisbon, Ana. Nice. Your name has three letters. The program used my answers, and if you run it and type your own name, it’ll use yours. For the first time, the program’s output depends on its input. That’s the moment a program becomes genuinely useful.

### Naming variables: rules and habits

| Rule or habit | Good | Not allowed or not good |
| --- | --- | --- |
| Letters, digits and `_` only | `city2` | `my-city` (a dash is minus) |
| Can’t start with a digit | `name1` | `1name` |
| Can’t be a C# keyword | `className` | `class` |
| Case-sensitive | `name` and `Name` are different |  |
| Habit: camelCase | `favouriteFood` | `favouritefood`, `FAVOURITE_FOOD` |
| Habit: describe the contents | `customerName` | `x`, `thing`, `data2` |

You’ve now named a few variables: name, city, and soon customer and drink. Let’s look at the rules for naming them, and the habits professional developers follow. Names can contain letters, digits, and underscores. Not spaces, and not dashes. A dash means minus in C#. A name can’t start with a digit. City two is fine. One name is not. A name can’t be one of C#’s own keywords, words like class, if, or string, which already have a special meaning. Names are case-sensitive, just like everything else. Name with a small n and Name with a capital N are two completely different variables.

And now two habits. In C#, local variables are written in camel case: the first word starts with a small letter, and each following word starts with a capital, like `favouriteFood`. The capitals look like the humps of a camel. And choose names that describe what the variable holds. Customer name tells the reader exactly what’s inside. X, thing, or data two tell them nothing. A good name is like a good comment, built right into the code.

### What naming mistakes look like

{{picture 05-039-0 | What naming mistakes look like. Terminal real compiler output (paths shortened); $ cat Program.cs; string? name = "Ana"; Console.WriteLine( "One" ); $ dotnet build; Program.cs(1,9): warning CS0219: The variable 'name' is assigned but its value is never used; Program.cs(2,25): error CS0103: The name 'nmae' does not exist in the current context; $ # and with string? 1name = "Ana"; Program.cs(1,9): error CS1001: Identifier expected; $ # and with string? class = "Ana"; Program.cs(1,15): error CS1001: Identifier expected; Plus Six more errors}}

Here’s what naming mistakes look like, for real. I wrote name in the variable, but nmae, misspelled, inside the braces. The compiler gives two messages. An error: the name nmae does not exist in the current context. That’s the same error as a lowercase console, and it almost always means a typo. And a warning: the variable name is assigned, but its value is never used. Of course, because the line that was meant to use it has a typo.

The two messages together point straight at the problem. With a name that starts with a digit, one name, the compiler says: identifier expected. Identifier is the technical word for a name in code. So it’s saying: I expected a valid name here. It also printed a second error, which I’ve left out here. And using the keyword class as a name confuses the compiler badly. It printed seven errors, and most of them make no sense at all, because the compiler thought you were starting to write a class. That’s a good lesson in itself: when you see lots of strange errors at once, look for one simple mistake near the first one.

## Joining text {: data-t="3007" }

### Two ways to build a sentence from pieces

<div class="pair" markdown="1">
<div markdown="1">

**Concatenation (+) joins strings end to end**

````csharp
"Hello, " + name + "!"
// Hello, Ana!
// Easy to forget the spaces.
````

</div>
<div markdown="1">

**Interpolation drops values into a template**

````csharp
$"So you live in {city}, {name}."
// So you live in Lisbon, Ana.
// Reads like the final sentence.
````

</div>
</div>

Most modern C# code uses interpolation. Know both, prefer interpolation.

Greeter built sentences in two different ways. Both are worth knowing. The first is called concatenation, which means joining strings end to end. The plus sign joins them. So, the string Hello comma space, plus the value in name, plus an exclamation mark, gives Hello, Ana, exclamation mark. Notice the quotes go around the fixed text, but not around name. Name is a variable, so we want its value, not the word name. The downside of concatenation is that it’s easy to forget spaces, and with many pieces it gets hard to read.

The second is called string interpolation. You put a dollar sign right before the opening quote. Then, inside the string, anything in curly braces is replaced by its value. So, So you live in, curly city, comma, curly name, becomes So you live in Lisbon, Ana. It reads almost exactly like the final sentence, so it’s easier to get right. Most modern C# code uses interpolation, and so will this book. But you’ll see concatenation in older code, and it’s useful for simple joins, so it’s good to recognise both.

### A first look at numbers and strings together

{{code 05/NumbersPreview/Program.cs 1-6}}

{{output 05/NumbersPreview}}

Before we move on, here’s a puzzle that catches out almost every beginner, and it’s a nice preview of Chapter 6. The plus sign means two different things in C#. Watch. Line 2. Three plus four, with no quotes. These are numbers, so plus means addition. It prints seven. Line 3. Three in quotes, plus four in quotes. These are strings, text that happens to contain digits. So plus means concatenation, joining. It prints three four, 34. Not seven.

Line 4 is the sneaky one. Total colon, plus three, plus four. The computer works from left to right. First it joins the string Total with three, giving the string Total three. Then it joins that string with four. Result: Total 34. Probably not what you wanted. Line 5 fixes it with brackets. Just like in maths, brackets are worked out first. Three plus four is seven, and then it’s joined to the string. Total seven.

And line 6 uses interpolation. The sum inside the curly braces is worked out first, and the result is dropped into the string. Total seven again. Here’s the real output, confirming all five. The lesson: when numbers and text meet, check your output carefully, and prefer interpolation. In Chapter 6, you’ll learn exactly how C# decides what plus means.

### Inside the curly braces

{{code 05/Greeter/Program.cs 10-10}}

{{output 05/Greeter}}

Let’s look at that last line more closely, because it shows that curly braces can hold more than just a variable name. Inside the braces is `name?.Length`. Length is a property of a string. A property is a piece of information that something knows about itself. Every string knows its own length, the number of characters in it. So `name.Length` is three, for Ana. And the question mark before the dot is a safety check. It means: if name is empty in that special way, don’t try to get its length, just use nothing. We’ll see why that matters in a moment.

A very common mistake is forgetting the dollar sign. Without it, the string is just a normal string, and the curly braces are printed literally, braces and all. So if you ever see curly braces in your output, check for a missing dollar sign.

### StringTools: things every string can do

{{code 05/StringTools/Program.cs 1-8}}

Strings can do much more than tell you their length. Here’s a program called StringTools that shows four useful abilities. Each one is a method or property, used with a dot after the string. Line 3 reads a word from the user, into a variable called word. `.ToUpper` gives a copy of the string in capital letters. `.ToLower` gives a copy in small letters. `.Trim` gives a copy with any spaces removed from the start and the end. I’ve put square brackets around it in the output, so we can see exactly where the string begins and ends.

And `.length`, which you already know. Each one has the question mark before the dot, because word might be null. Notice the brackets after ToUpper, ToLower, and Trim. They’re methods, actions, so they need brackets, even with nothing inside. Length is a property, a piece of information, so it has no brackets.

### StringTools, running

{{picture 05-044-0 | StringTools, running. Terminal - real output (typed: two spaces, Hello There, two spaces); $ dotnet run; Type a word: There; Shouting: HELLO THERE; Whispering: hello there; Tidied: [Hello There]; Length: 15}}

Here’s a real run. I typed two spaces, Hello There, and two more spaces, on purpose. Shouting gives HELLO THERE in capitals, and whispering, hello there in small letters. Both still have the extra spaces around them. Tidied, between the brackets, shows Hello There with the spaces gone from both ends. The space in the middle stays, because Trim only removes spaces at the edges. That’s really useful for user input, because people often type an accidental space.

And the length is 15: 11 characters for Hello There, plus the four spaces. Notice one more important thing. ToUpper and the others give you a new copy. They don’t change the original string. In C#, strings never change once they’re created. You’ll learn why that matters in Chapter 6.

## Empty answers {: data-t="3393" }

### What if the user types nothing?

| When the user presses Enter straight away (real output) | `string?` and null: a box that might hold nothing at all |
| --- | --- |
| What is your name? | `""` is an empty string: text with no characters |
| Which city do you live in? | null means no value at all, not even empty text |
| Hello, ! | ReadLine can return null (for example, when the input ends) |
| So you live in , . Nice! | `string?` says: this might be null |
| Your name has 0 letters. |  |

Here’s an important question that real programs must always think about. What if the user doesn’t type anything? I ran Greeter again, and just pressed enter at both questions. Here’s the real output. Hello, comma, exclamation mark. So you live in comma, dot, nice. Your name has zero letters. The program didn’t crash, but the output looks broken. That’s because the answers were empty strings, text with zero characters. In Chapter 7, you’ll learn how to check for this, and ask again.

There’s a second, stranger kind of nothing, called null. An empty string is a box that contains text with no characters in it. Null means the box has no value at all. `Console.ReadLine` can return null in some situations, for example when the input comes from a file and the file has ended. The question mark in `string?` tells the compiler: I know this variable might be null. And then the compiler helps you handle it safely, which is what the question mark in `name?.Length` was doing.

### Your first real warning: CS8600

{{picture 05-046-0 | Your first real warning: CS8600. Terminal real output (paths shortened, some lines omitted); $ cat Program.cs; string? name = Console.ReadLine(); Console.WriteLine(); $ dotnet build; Program.cs(1,15): warning CS8600: Converting null Literal or possible null value to non-nullable type. Mistakes ->; Build succeeded. 1 Warning(s); Error(s)}}

What happens if you leave the question mark out? Here’s a real experiment. I wrote `string name = Console.ReadLine()`, with no question mark, and built it. The build succeeded, with one warning and zero errors. It’s warning CS8600: converting null literal or possible null value to non-nullable type. In plain words: ReadLine might give you null, but you’ve said this box can never hold null. That might cause a problem later. The fix is simply to add the question mark: `string?`.

This feature is called nullable reference types. It’s switched on in every new project, by the line Nullable enable in the project file, which you saw in Chapter 4. It’s there to catch one of the most common bugs in all of programming: using something that turns out to be null. You’ll get better at handling null throughout the book. For now, when you read a line with ReadLine, use `string?`.

## Guided exercise 3 {: data-t="3541" }

### Exercise 3: three questions

1. **Create** a new console app called Questions.
2. **Ask** your name, your favourite food, and a place you’d like to visit.
3. **Store:** keep each answer in its own `string?` variable.
4. **Reply:** print at least two sentences using interpolation: `$"…{food}…"`.
5. **Test:** run it twice with different answers, and once pressing Enter with no answer.

Guided exercise three. You’ll write a program that asks three questions. Create a new console app called Questions. Ask the user for their name, their favourite food, and a place they’d like to visit. Use `Console.Write` for each question, so the answer appears on the same line. Keep each answer in its own variable, with `string?`. Give the variables clear names, like name, food, and place. Print at least two sentences that use the answers, with string interpolation.

For example: Ana, I hope you eat pizza in Tokyo one day. Then test it. Run it twice with different answers. And once, press enter without typing anything, so you see what happens. Testing with unusual input is a real professional habit.

[Write it here and check it](practice.md#three-questions){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

How did it go? The most common problems with this exercise are a missing dollar sign, so the braces are printed, and a misspelled variable name inside the braces, which gives the error, the name does not exist in the current context. If you got either of those, you now know exactly what they mean. A complete solution is on the [practice page](practice.md).

{{code 05/Questions/Program.cs 1-13}}

Here’s one possible answer to exercise three. Three questions, each with Write, and each answer stored in its own `string?` variable, with a clear name: name, food, and place. An empty line, to separate the questions from the reply. And two interpolated sentences. The second one even mixes interpolation with an escape sequence, to put the word hello in quotes. Different techniques combine without any trouble.

{{picture 05-049-0 | Exercise 3, running. Terminal - real output (typed: Ana, pizza, Tokyo); $ dotnet run; What's your name? Ana; What's your favourite food? pizza; Where would you like to visit? Tokyo; Ana, I hope you eat pizza in Tokyo one day. Travel tip: say "hello" to the locals in!}}

And here’s a real run, answering Ana, pizza, and Tokyo. Each answer appears exactly where it was meant to. Notice how small this program is, just 13 lines, and yet it feels like a real conversation. That’s the power of input and output. If your version works, commit it to Git: git init, git add dot, and git commit with a message. It’s good practice, and you’ll have a record of your progress through the book.

</details>
