---
chapter: 9
lesson: 4
---

# Dictionaries

### Dictionaries: look it up by name

{{code 09/Dictionaries/Program.cs 2-17}}

Now dictionaries. Sunny Café’s menu is a list of names with prices. With arrays, you’d need two separate arrays and matching positions, like the temperatures and days in Chapter 8. A dictionary keeps each name and its price together, as a pair. Here’s a program called Dictionaries. Line 2: Dictionary, and in angle brackets, two types. The first is the type of the keys, string, the item names. The second is the type of the values, decimal, the prices. Inside the curly braces, each entry is written as the key in square brackets, equals, the value.

Line 9 looks up a value by its key: menu, square bracket, tea. It looks like an array index, but instead of a position, you use the key. The answer is tea’s price. Line 10 adds a new entry, juice. Line 11 uses the same syntax with a key that already exists, coffee. That doesn’t add a second coffee: it replaces the old price. Every key in a dictionary is unique. A foreach over a dictionary gives you pairs. Each pair, a KeyValuePair, has a Key and a Value.

{{code 09/Dictionaries/Program.cs 14-29}}

And lines 19 to 27 show the safe way to look something up when you’re not sure it exists: TryGetValue. It works just like TryParse. It returns true or false, and if it finds the key, the value comes out through the out variable. And line 29 looks up muffin with square brackets, which isn’t on the menu. Let’s see what happens.

### Dictionaries, running

{{picture 09-075-0 | Dictionaries, running. Terminal real output (path shortened, long line wrapped); $ dotnet run; Tea costs 1.80; The menu has 4 items. coffee 2.30; cake 3.75; tea 1.80; juice 2.90; Sorry, we don't sell muffin. Unhandled exception. System.Collections.Generic.KeyNotFoundException: The given key 'muffin' was not present in the dictionary. at System.Collections.Generic.Dictionary 2.get_Item(TKey Key); at Program.<Main>$(String[] args) in ../Dictionaries/Program.cs:line 29}}

The real output. Tea costs 1.80. The menu has four items: coffee, now at 2.30 cake, tea, and the new juice. TryGetValue politely says: sorry, we don’t sell muffin. But the square-bracket lookup on line 29 crashed with a KeyNotFoundException: the given key muffin was not present in the dictionary. So the rule is: use square brackets only when you’re certain the key exists. When the key comes from a user, or from anywhere you don’t control, use TryGetValue, or check first with ContainsKey. It’s the same lesson as Parse and TryParse in Chapter 6: the Try version never crashes.

### A method that looks up the menu

{{code 09/PriceLookup/Program.cs 1-16}}

Methods and dictionaries work well together. Here’s a method called Describe, which takes the menu, an item, and a quantity, and returns a description of the order line. The menu is created with the ignore-case comparer, so Coffee with a capital C is found.

{{code 09/PriceLookup/Program.cs 3-18}}

Inside the method, a guard clause with TryGetValue: if the item isn’t on the menu, return a message straight away. Otherwise, return the description, with the quantity times the price.

{{output 09/PriceLookup}}

The real output: two coffees, 4.40. Three teas, 5.40. And muffin, not on the menu. Notice that the menu is passed to the method as a parameter. That makes the method reusable with any menu, and easy to test with a small test menu.

### Changing every value: a price rise

{{code 09/PriceRise/Program.cs 1-15}}

The café raises every price by 10%. How do you change every value in a dictionary? Line 7 loops over the keys, but look: `menu.Keys.ToList`. That makes a separate list of the keys first. The loop then visits that list, not the dictionary itself, so changing the dictionary inside the loop is safe, just like the rule for lists. For each item, the new price is the old one times 1.1, rounded to cents.

{{output 09/PriceRise}}

The real output: coffee 2.42 cake 4.12 tea 1.98. Look at the cake. 3.75 times 1.1 is four point 125, and it became 4.12 not 413. That’s banker’s rounding again, from Chapter 6. If the café wants halves rounded up, add `MidpointRounding.AwayFromZero`. Every money calculation is a chance for this surprise.

### Array, List or Dictionary?

{{picture 09-081-0 | Array, List or Dictionary? You need... Use; A fixed number of values, by position Array A growing or shrinking sequence List To find a value by a name or id Dictionary; Dictionary of; Many values for each key lists; Example; The 7 days of the week; Today's orders, a task list; Menu: item > price; Customer their orders}}

How do you choose? Here’s a guide. A fixed number of values, by position: an array. The days of the week will always be seven. A sequence that grows or shrinks: a list. That’s most situations. When you need to find a value quickly by a name or an id, a dictionary. Looking up a key is very fast, even with millions of entries, because the dictionary doesn’t search through every item. It goes straight to the right place.

And collections can contain collections. A dictionary from each customer’s name to a list of their orders is perfectly normal. When you meet databases in Chapter 22, you’ll see that tables and lookups by id work in a very similar way.

### The counting pattern: a Dictionary of counts

{{code 09/WordCount/Program.cs 1-15}}

Here’s one of the most useful patterns with dictionaries: counting things. This program counts how many times each word appears in a sentence. The dictionary maps each word to a count. For each word: if it’s already a key, add one to its count. Otherwise, add it with a count of one. That if, else is the counting pattern, and you’ll use it for counting votes, visits, sales per product, errors per page, and much more.

{{code 09/WordCount/Program.cs 5-20}}

And the printing loop sorts the pairs by their value, biggest first, with LINQ, and draws a little bar of stars for each.

{{picture 09-084-0 | The counting pattern: a Dictionary of counts. Terminal. $ dotnet run; the *** 3; cat ** 2; sat * 1; on * 1; mat * 1; and * 1; slept * 1}}

The real output: the appears three times, cat twice, and the other words once each. This is the solution to Practice B, so if you want to try it yourself first, look away now. Notice that the words with the same count keep the order in which they first appeared.

## Guided exercise 3 {: data-t="3900" }

### Exercise 3: a phone book

{{picture 09-085-0 | Exercise 3: a phone book. Start; Ignore case; Look up; Add; Test; A Dictionary<string, string> with three names and numbers; new Dictionary<string, Ask for a name until an empty line; use TryGetValue; If it's missing, ask for the number and save it; ana (small letters), then dave (new), then Dave again}}

Guided exercise three: a phone book, using a dictionary. Start with a dictionary from names to phone numbers, both strings, with three entries. Phone numbers are text, as you learned in Chapter 6. Here’s a useful trick: when you create the dictionary, pass `StringComparer.OrdinalIgnoreCase` in the brackets. Then the keys ignore capital letters, so ana finds Ana. Ask for a name to look up, until an empty line. Use TryGetValue. If the name isn’t there, ask for their number, and save it in the dictionary. Test it with ana in small letters, then a new name, dave, and then Dave with a capital, to check that the new entry is found.

<details class="answer" markdown="1"><summary>Show the answer</summary>

Here’s one answer. The dictionary, created with the ignore-case comparer, and three entries. The numbers are made up for this example.

{{code 09/PhoneBook/Program.cs 1-16}}

The loop, with TryGetValue. Notice `string?` for the out variable. If the name isn’t found, the value is null, and the compiler wants you to know that.

{{code 09/PhoneBook/Program.cs 14-29}}

And when the name is missing, ask for the number, and save it with square brackets, which adds a new entry.

{{picture 09-089-0 | Exercise 3, running. Terminal real output (the phone numbers are made up); $ dotnet run; Look up a name (Enter to quit): ana: +351 912 000 001; Look up a name (Enter to quit): dave isn't in the book. Their number (Enter to skip): +351 912 000 004; Saved. The book now has 4 entries. Look up a name (Enter to quit): Dave: +351 912 000 004; Look up a name (Enter to quit):}}

The real run. Ana, typed in small letters, is found, thanks to the comparer. Dave isn’t in the book, so the program asks for the number and saves it: four entries. And Dave with a capital is found straight away. Of course, when the program closes, the new number is forgotten. Remember: memory is temporary. Saving the phone book permanently needs a file or a database, which you’ll learn later.

</details>

## Dictionaries {: data-t="4037" }

### A dictionary of lists: orders per customer

{{code 09/OrdersPerCustomer/Program.cs 1-16}}

Collections can hold collections. Here, a dictionary maps each customer’s name to a list of their orders. The type reads: a dictionary from string to list of decimal.

{{code 09/OrdersPerCustomer/Program.cs 1-16}}

The method AddOrder: if this customer has no list yet, create an empty one. Then add the amount to their list. This is the same counting pattern as the word counter, but with lists instead of numbers.

{{output 09/OrdersPerCustomer}}

But wait. Earlier, I said a method gets a copy, so it can’t change your variables. Yet AddOrder changes the dictionary! Here’s the difference. For numbers, the method gets a copy of the value. For collections, the method gets a copy of the way to reach the same collection, not a copy of the collection itself. So it can change the collection’s contents. This is exactly the difference between value types and reference types, and Chapter 10 explains it properly.

### Practice: which collection would you use?

{{picture 09-093-0 | Practice: which collection would you use? You need to store... A good choice}}

The real output: Ana has three orders, totalling 22 85, and Ben has one. A shop’s order history, a teacher’s grades per student, and TaskFlow’s tasks per user all have exactly this shape.

Practice. Which collection would you use for each of these?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 09-094-1 | Practice: which collection would you use? The 12 month names string[]; Every message in a chat, as it arrives List<string>; Each country code's country name (PT Portugal) Dictionary<string, string> How many times each product was sold Dictionary<string, int>; Each student's list of scores Dictionary<string, List<int>>}}

The 12-month names: an array of strings. Fixed, and known in advance. Chat messages as they arrive: a list. It keeps growing. Country codes to country names: a dictionary from string to string. Sales per product: a dictionary from string to int, using the counting pattern. And each student’s scores: a dictionary from string to a list of ints. If you got all five, you can choose the right collection for almost any situation.

</details>
