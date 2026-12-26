---
chapter: 9
lesson: 3
---

# Arrays and lists

## Collections {: data-t="2273" }

### Three kinds of collection

{{picture 09-047-0 | Three kinds of collection. Array List Dictionary Values by position, and it Values looked up by a key, A fixed number of values, like a word. can grow and shrink. by position. string[] drinks List<string> orders Dictionary<string, decimal> menu All three can be looped over with foreach, and all three hold values o e type.}}

Now the second half of the chapter: collections. A collection is a single variable that holds many values. You’ve had a preview with arrays in Chapter 8. Here are the three kinds you’ll use all the time. An array holds a fixed number of values, numbered by position, starting at zero. Once it’s created, its size can’t change. A list also holds values by position, but it can grow and shrink. You can add and remove items whenever you like. Lists are the most used collection in C#, by far.

And a dictionary stores pairs: a key and a value. You look values up by their key, the way you look up a word in a real dictionary to find its meaning. A menu, from item name to price, is a perfect example. All three hold values of one type, which you choose, and all three work with foreach. Let’s look at each one.

## Arrays {: data-t="2342" }

### Arrays: a fixed row of numbered boxes

{{code 09/Arrays/Program.cs 1-17}}

Here’s a program called Arrays. Line 2 creates an array of strings with three drinks. The square brackets after string mean: an array of strings. The values go in curly braces. Line 3 creates an array of three decimals, without values yet: new decimal, square bracket, three. Then lines 4 to 6 fill it, by position. Prices, square bracket, zero, is the first box. Positions are also called indexes, and they always start at zero. Length tells you how many items there are. Drinks, zero, is the first.

And the last is at Length minus one, because if there are three items, the positions are zero, one, and two. The for loop visits each position, and because both arrays use the same positions, it can print a drink and its price together. And line 16 creates a new array of four ints without giving values. What’s inside? Let’s see. `string.Join`, on the next line, is a handy method that joins all the items of a collection into one string, with a separator between them.

### Arrays, running

{{output 09/Arrays}}

The real output. Three drinks. The first is coffee, the last is juice. Then the three drinks with their positions and prices. And a new int array of four contains zero, zero, zero, zero. A new array is never empty in the sense of having nothing. Every box gets a default value: zero for numbers, false for bools, and null for strings. That’s different from a single variable, which C# won’t let you read before you give it a value, as you saw in Chapter 6. Arrays are simple and fast, and you’ll see them often.

But their fixed size is a real limitation. Sunny Café doesn’t know in the morning how many orders it will take. For that, you need a list.

### Strings and collections: Split and Join

{{code 09/SplitJoin/Program.cs 1-11}}

Two methods connect strings and collections, and you’ll use them constantly: Split and Join. Split cuts a string into an array of pieces, at every separator. Here, a comma-separated line becomes four parts. This is exactly how simple data files, called CSV files, are read. Distinct, from LINQ, removes duplicates. And `string.Join` does the opposite of Split: it glues a collection back into one string, with a separator. And a useful option: Split with RemoveEmptyEntries ignores the empty pieces you’d otherwise get from extra spaces.

{{output 09/SplitJoin}}

The real output: four parts, the second is cake. Unique: coffee, cake, tea. And four clean words from a messy sentence. When data arrives as text, from a file, a form, or the web, Split is usually the first step in turning it into something your program can work with.

### An array as a lookup table

{{code 09/DayNamesArray/Program.cs 1-13}}

Remember the day names exercise from Chapter 7, with a switch expression of seven rules? Here it is with an array instead. The seven names are in an array, in order. The method DayName checks the range, and then returns the name at position number minus one. Minus one, because the days are numbered from one, but array positions start at zero.

{{output 09/DayNamesArray}}

The real output: Wednesday, Saturday, and not a day, exactly like Chapter 7. When the answers are just values in order, an array is often simpler than a switch, and it’s easy to change: to show the names in Portuguese, you’d just change the array. The array is data, not code.

### Practice: find the bug

{{code 09/DayNameBug/Program.cs 1-10}}

Here’s the same method with one character missing. Can you find the bug, and predict what happens for day one, and day seven?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 09/DayNameBug/Program.cs 1-10}}

{{code 09/DayNameBug/Program.cs 1-10}}

{{output 09/DayNameBug}}

The bug is on line 9: names, square bracket, number, instead of number minus one. Day one returns position one, which is Tuesday. And day seven asks for position seven, which doesn’t exist, because the positions only go up to six. The real output: day one is Tuesday, wrong, and day seven crashes with index out of range. Two different symptoms, one off-by-one cause. Whenever humans count from one and arrays count from zero, look for the minus one.

And notice that the range check on line 8 passed. The check was right, the conversion was wrong. Testing the first and last values, one and seven, found both symptoms immediately.

</details>

### Counting from the end, and slices

{{code 09/IndexRanges/Program.cs 1-7}}

{{output 09/IndexRanges}}

Two modern shortcuts for arrays, which also work with strings. Here’s a queue of customers. A hat symbol, then a number, counts from the end. Hat one is the last item, hat two the second to last. No more Length minus one. Two dots make a range, a slice of the array. One dot dot four means: from position one, up to but not including position four. Leave out the start to begin at the beginning, or the end to go to the end.

The real output: first Ana, last Eva, second to last Dave. Positions one to three: Ben, Carla, Dave. The first two: Ana and Ben. From position three: Dave and Eva. Notice that the end of a range is not included, just like a for loop with less than.

### Useful helpers for arrays

{{code 09/ArrayMethods/Program.cs 1-15}}

Arrays don’t have methods like Add, but .NET has a class called Array full of helpers for them. Here are the most useful ones. `Array.Sort` sorts the array itself, in place. `Array.Reverse` reverses it. `Array.IndexOf` finds a position, like a list’s IndexOf. And Contains, from LINQ, works on arrays too. And if you need to add items after all, ToList makes a list from the array. The list is a new collection, so the original array is unchanged.

{{output 09/ArrayMethods}}

The real output: sorted, reversed, 88 at position one in the reversed array, no 50 and the list with a hundred added on the end. Notice that Sort and Reverse changed the array itself, while ToList made something new. Knowing which methods change a collection, and which create a new one, avoids a lot of confusion.

## Lists {: data-t="2801" }

### Lists: a collection that grows and shrinks

{{code 09/Lists/Program.cs 1-16}}

Here’s a program called Lists. Line 2 creates an empty list of strings. List, then the type of item in angle brackets, then the variable name, equals, new List of string, and brackets. The angle brackets mean: a list of this type. A list of strings can only hold strings, which keeps it safe. Add puts a new item at the end. Four orders are added, including coffee twice. Lists can hold duplicates. And Count, not Length, gives the number of items. Remove takes out the first matching item. Insert puts an item at a position, here zero, the very front, and moves everything else along. Contains asks whether an item is in the list. IndexOf gives the position of the first match.

{{code 09/Lists/Program.cs 7-22}}

Sort puts the items in order, alphabetically for strings. And a list works with foreach, exactly like an array.

### Lists, running

{{output 09/Lists}}

The real output, line by line. Four orders: coffee, cake, tea, coffee. After removing cake and inserting juice at the front: juice, coffee, tea, coffee. It contains tea. The first coffee is at position one, because juice is now at position zero. Sorted: coffee, coffee, juice, tea. And the foreach prints each one. This is the collection you’ll use most. In TaskFlow, a list of tasks. In a shop, a list of products in a basket. Whenever you don’t know in advance how many items there will be, use a list.

### The list methods you’ll use most

{{picture 09-061-0 | The list methods you’ll use most. You write It does Example result list. Add(x) Adds x at the end Count goes up by 1 list.Remove(x) Removes the first x; returns true if found true / false list.RemoveAt(i) Removes the item at position i list.Insert(i, x) Puts x at position i others move along list. Contains(x) Is x in the list? true / false list. IndexOf(x) Position of the first x, or -1 1, or -1 list.Count How many i…}}

Here are the list members you’ll use most, in one table. It’s in your practice materials too. Add, at the end. Remove, the first matching item. It returns true if it found something to remove, and false if not, which is handy for messages. RemoveAt and Insert work with positions. Contains answers yes or no. IndexOf gives a position, or minus one if the item isn’t there. Minus one is a common way for methods to say: not found. Count is a property, so no brackets.

And square brackets with a position read an item, or change it, exactly like an array. With these eight, you can do almost anything with a list.

### Practice: trace this list

{{code 09/TraceList/Program.cs 1-7}}

Practice. A queue starts with Ana and Ben. Follow each line, and write down what the list contains after it. Then predict the two output lines.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 09/TraceList/Program.cs 1-7}}

{{code 09/TraceList/Program.cs 1-7}}

{{output 09/TraceList}}

Add Carla at the end: Ana, Ben, Carla. Insert Dave at position one: Ana, Dave, Ben, Carla. Remove Ana: Dave, Ben, Carla. Add Ben again at the end: Dave, Ben, Carla, Ben. So the count is four. Position one is Ben, and IndexOf Ben gives the first Ben’s position, one. The real output agrees. Tracing collections on paper, like this, is the best way to get comfortable with them.

</details>

### Removing items safely

{{code 09/ListPitfalls/Program.cs 1-13}}

There’s one rule about lists that catches everybody once. This program removes the zero quantities from a list, in two different ways. The first way: a for loop that goes backwards, from the last position to the first, and removes zeros with RemoveAt. Why backwards? Because removing an item moves every item after it one place to the left. Going backwards, those moved items have already been checked, so nothing is skipped. The second way: a foreach loop that removes an item while it’s visiting the list. Let’s see what happens.

### Changing a list inside foreach

{{picture 09-064-0 | Changing a list inside foreach. Terminal - real output (path shortened, long line wrapped) $ dotnet run Without zeros: 2, 3, 1 Unhandled exception. System. InvalidOperationException: Collection was modified; enumeration operation may not execute. at System.Collections.Generic.List*1.Enumerator.MoveNext() at Program.<Main>$(String[] args) in ../ListPitfalls/Program.cs:line 10}}

The real output. The backwards for loop worked: two, three, one. But the foreach crashed with an InvalidOperationException: collection was modified, enumeration operation may not execute. Enumeration means going through the items one by one. Foreach refuses to carry on once the list has changed underneath it, because it could no longer be sure which item comes next. So the rule is: never add or remove items in a foreach over the same list. Use a backwards for loop, or build a new list with only the items you want to keep. You’ll see a neat way to build that new list with LINQ in a few minutes.

### Two cleaner ways to remove items

{{code 09/RemoveWithLinq/Program.cs 1-8}}

{{output 09/RemoveWithLinq}}

I promised a neater way. Here are two. Line 3 uses LINQ’s Where to build a new list containing only the quantities that aren’t zero. The original list isn’t touched at all. Building a new collection, instead of changing one, is often the safest approach. And line 7: RemoveAll, with a condition, removes every matching item from the list itself, in one call, safely. The real output: before, after, and after RemoveAll, all correct. These two lines replace the backwards loop.

The arrow inside the brackets is a lambda, a tiny method without a name. You’ll learn about it properly in the LINQ section, very soon.

### Shorter ways to create collections

{{code 09/TargetTyped/Program.cs 1-8}}

{{output 09/TargetTyped}}

Writing List of string twice on the same line gets tiring. Modern C# offers shorter ways, and you’ll see all of them in real code. Line 2 is the full form. Line 3 uses var, so the type is written only on the right. Line 4 writes the type only on the left, and uses new with empty brackets. That’s called target-typed new. And lines 5 and 6 use square brackets: a collection expression, a recent addition to C#, which works for lists and arrays.

The real output confirms they all work. Which should you use? Any of them. Teams usually pick one style and stick to it. In this course, I’ll mostly use the full form while you’re learning, because it shows every part.

## Guided exercise 2 {: data-t="3233" }

### Exercise 2: a list of names

{{picture 09-067-0 | Exercise 2: a list of names. Collect Ask for names until an empty line; add each to a List<string> No duplicates If the name is already in the list (Contains), say so and skip it Remove Ask for one name to remove; say if it wasn't there (Remove returns false) Sort and number Sort, then print 1. Ana 2. Carla ... with a for loop Test Carla, Ana, Ben, Ana (duplicate), then remove Ben}}

Guided exercise two practises lists. Ask for names until the user enters an empty line, and add each one to a list of strings. Refuse duplicates. If a name is already in the list, say so, and skip it. Then ask for one name to remove. Remove returns false if the name wasn’t there, so use that to print a message. Finally, sort the list, and print it as a numbered list, starting from one, not zero. Humans count from one. Test it with Carla, Ana, Ben, Ana again, and then remove Ben.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 09/NameList/Program.cs 2-17}}

Here’s one answer. The collecting loop, with a break on an empty line, and Contains to refuse duplicates. Notice how short each check is when it’s written on one line.

{{code 09/NameList/Program.cs 14-29}}

The removal. Look at line 19: if something was typed, and Remove returned false, print a message. Remove does its work and answers a question at the same time. And sort, then a for loop that prints i plus one, so the numbering starts at one.

{{picture 09-070-0 | Exercise 2, running. Terminal - real output $ dotnet run Name to add (Enter to finish): Carla Name to add (Enter to finish): Ana Name to add (Enter to finish): Ben Name to add (Enter to finish): Ana Ana is already on the List. Name to add (Enter to finish): Name to remove (Enter to skip): Ben 2 name(s): 1. Ana 2. Carla}}

The real run. Carla, Ana, Ben. Ana again is refused. An empty line finishes. Ben is removed. And the result, sorted and numbered: one, Ana. Two, Carla. Notice that Contains is case-sensitive, so ana in small letters would have been added as a different name. How would you fix that? You learned the answer in Chapter 7: compare ignoring case. That’s a good extra challenge.

</details>

### Halfway check: collections

{{picture 09-071-0 | Halfway check: collections. Qa int[] a = new int[3]; What is a[2]? A list has 5 items. What is list.Count after @ 22 list.RemoveAt(0)? © 2: Why can't you call Add on an array? QO au What does list.IndexOf('tea') return if tea isn't there?}}

A quick check on collections. Four questions. One. A new int array of three. What’s at position two? Two. A list has five items. What is Count after RemoveAt zero? Three. Why can’t you call Add on an array? Four. What does IndexOf return when the item isn’t in the list?

<details class="answer" markdown="1"><summary>Show the answer</summary>

The answers. One: zero, the default value for an int. Two: four. Three: because an array has a fixed size. Use a list if you need to add. Four: minus one, meaning not found. Four out of four? Then you’re ready for dictionaries.

</details>

## Guided exercise 4 {: data-t="3420" }

### Exercise 4: a menu lookup method

{{picture 09-072-0 | Exercise 4: a menu lookup method. Menu A Dictionary<string, decimal> that ignores case static string Describe(Dictionary<string, decimal> menu, string Method item, int quantity) Guard If the item isn't on the menu, return a message Answer Otherwise return '2 x coffee = EUR 4.40' Test Coffee (capital C) x 2, tea x 3, muffin x 1}}

Before we look at dictionaries in detail, here’s an exercise to try after you’ve seen the next few minutes.

<details class="answer" markdown="1"><summary>Show the answer</summary>

It combines a method with a dictionary. Create a menu dictionary that ignores capital letters. Write a method called Describe, which takes the menu, an item, and a quantity, and returns a string. If the item isn’t on the menu, return a message saying so. Use TryGetValue. Otherwise, return a description: the quantity, the item, and the cost. And test it with Coffee with a capital C, tea, and a muffin. You’ll see one possible answer after the dictionary section. Pause whenever you’re ready.

</details>
