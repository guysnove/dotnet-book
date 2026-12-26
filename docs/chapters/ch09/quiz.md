---
chapter: 9
---

# Quiz and summary for chapter 9

## Quiz

{{quiz}}

## What to remember

### What you learned in this chapter

{{picture 09-144-0 | What you learned in this chapter. A method is named, reusable code: parameters in, a return value out; Methods get copies of values; return new values instead of changing inputs; Good methods: one job, a verb name, short, no surprises; Arrays: fixed size, by index. Lists: grow and shrink; Dictionaries: look values up by key; use TryGetValue; LINQ: Where, Select, OrderBy, Sum, Count, Any...}}

Let’s sum up. A method is a named, reusable piece of code. Parameters bring information in, and a return value sends an answer out. Methods get copies of values, so return new values instead of trying to change the caller’s variables. Good methods have one job, a clear verb name, are short, and do exactly what their name says. Arrays hold a fixed number of values by index. Lists can grow and shrink, and they’re what you’ll use most. Dictionaries look values up by key. Use TryGetValue when a key might be missing.

And LINQ lets you filter, transform, sort, and total collections in a single line. With methods and collections, you can now organise both your code and your data.

### Your journey so far: Chapters 5 to 9

{{picture 09-145-0 | Your journey so far: Chapters 5 to 9. Ch5 Ch6 Ch7; statements, input, types and output calculations; methods, collections; decisions loops}}

Before the summary words, let’s look back at how far you’ve come in five chapters. Chapter 5: statements, input, and output. Chapter 6: types, and calculations with them. Chapter 7: decisions. Chapter 8: loops. And Chapter 9: methods and collections. Sunny Café’s till grew from a program that printed a receipt for one person, to one that serves a whole day of customers, with a menu, validated input, receipts, and a report. These are the core skills of programming, and they’re the same in almost every language. From here on, the course builds on them, first with objects, and then with the web.

### Words to know from this chapter

{{picture 09-146-0 | Words to know from this chapter. Word Meaning; Method A named, reusable piece of code; Parameter argument The input variable in the header the value passed in a call; Return value The answer a method gives back (void: none); Overloading Several methods with one name and different parameters (in classes) Array List Values by position: fixed size can grow and shrink; Dictionary Values looked up by a unique key; LINQ Methods like Where, Select, OrderBy, Sum for asking questions about collections; Lambda A tiny nameless method: > > 10}}

And the key words from this chapter. A method: a named, reusable piece of code. A parameter is the input variable in the header. An argument is the value passed in a call. A return value: the answer a method gives back. Void means none. Overloading: several methods with one name and different parameters, inside classes. Arrays and lists hold values by position. Arrays have a fixed size, lists can grow and shrink. A dictionary looks values up by a unique key. LINQ: methods for asking questions about collections. And a lambda: a tiny method without a name, used inside LINQ.

### Patterns you now know

{{picture 09-147-0 | Patterns you now know. Pattern What it's for; Ask until valid Never accept bad input; ask again; Deal with problems first, then return or Guard clause; stop The Try pattern Return a bool, give the result through out Accumulator Collect a total, count or biggest in a loop; Counting with a; Dictionary How many of each thing'; Flag Carry a yes/no decision out of a loop; Where you saw it; Readint; Describe, TryReadTable; TryParse, TryGetValue; PrintReceipt; WordCount; closing, found}}

Over the last few chapters, you’ve learned a set of patterns: small, reusable ways of solving common problems. Programmers recognise them instantly in each other’s code. Here they are together. Ask until valid: never accept bad input, ask again. ReadInt. The guard clause: deal with the problems first, and return early, so the main logic stays simple. The Try pattern: return true or false, and give the result through an out parameter. TryParse, TryGetValue, and your own TryReadTable.

The accumulator: collect a total, a count, or the biggest value as a loop runs. Counting with a dictionary: how many of each thing. And the flag: a bool that carries a decision out of a loop, like closing in the fixed till, or found in Chapter 8. When you face a new problem, ask yourself: is this one of the patterns I already know? Very often, it is, and the solution is already half written.

