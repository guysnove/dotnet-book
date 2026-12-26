---
chapter: 15
lesson: 3
---

# Functions, arrays and objects

## Functions {: data-t="2000" }

{{code 15/Functions/functions.js 1-16}}

Next, functions: JavaScript’s version of methods. Here are the main ways to write them. Lines 2 to 4: the word function, a name, the parameters in brackets, and a body in curly braces. No return type, and no parameter types. Return works as in C#. Line 5 calls it: 20 euros, with a 10% tip. Lines 8 to 12: a parameter with a default value, friend, used when no value is passed. C# has these too, as optional parameters.

Line 15 is an arrow function: a shorter way to write a small function. N, then an arrow, made of an equals sign and a greater than sign, then the result. It means: take n, and give back n times two. It’s stored in a const called double, and called on line 16. C#’s lambdas look very similar.

{{code 15/Functions/functions.js 10-25}}

Lines 19 to 22 show that functions are values. Apply twice receives a function, called fn, and calls it twice. Line 22 passes double, without brackets: the function itself, not its result. You’ll use this idea constantly, because events and array methods both work by passing functions. And line 25 calls `priceWithTip`, with only one argument. C# would refuse to compile that. JavaScript runs it, and the missing tip percent is undefined.

{{picture 15-044-0 | Functions. Terminal - real output - Node.js 22.23.4 $ node functions.js 22 Hello, Ben! Hello, friend! 42 20 NaN}}

The real output. 22. Hello Ben. Hello friend, the default. 42. 20: five doubled, then doubled again. And the last line: NaN, not a number, because 20 times undefined isn’t a number. No error, no warning. Just a wrong answer, which is the kind of bug that’s hardest to find.

### Arrow functions, in detail

{{code 15/Arrows/arrows.js 1-15}}

Arrow functions are everywhere in modern JavaScript, and their short forms confuse many beginners, so here they are side by side. All four functions on lines 2 to 9 do exactly the same thing: add 23% VAT to a price in cents. Lines 2 to 4: a normal function. Lines 5 to 7: an arrow function with curly braces. Inside braces, you need return, as usual. Line 8: when the body is a single expression, you can leave out the braces and the word return.

The expression’s value is returned automatically. And line 9: with exactly one parameter, the brackets around it are optional too. Many teams keep the brackets anyway, for consistency.

{{code 15/Arrows/arrows.js 8-23}}

Line 14 is the classic mistake: curly braces, but no return. Line 18: to return an object from a short arrow function, wrap it in round brackets, otherwise its curly braces would look like a function body. Inside, name, comma, cents is a shortcut for name colon name, cents colon cents. And line 22: no parameters, empty brackets.

{{picture 15-047-0 | Arrow functions, in detail. Terminal - real output - Node.js 22.23.4 $ node arrows.js 271 271 271 271 undefined ( name: 'Tea', cents: 180 ) 08:00}}

The real output: 271 four times: all four are the same. Then undefined, from the broken one. Then the object, with name tea and cents 180. And eight o’clock. When an arrow function returns undefined unexpectedly, check for braces without a return.

## Arrays {: data-t="2244" }

### Arrays, and their most useful methods

{{code 15/Arrays/arrays.js 1-15}}

Arrays are JavaScript’s lists. Unlike C# arrays, they can grow and shrink, like a C# List. Here’s a menu: an array of four objects, written in square brackets. Each object, in curly braces, has a name, a price, and whether it’s vegetarian. Line 8: length, the number of items. Line 9: square brackets and an index, starting from zero, then `.name`. Now the methods you’ll use most. Each takes a function, usually an arrow function. Map, on line 11, makes a new array by changing every item: here, from each menu item to just its name. Filter, on line 14, keeps only the items for which the function returns true: the vegetarian ones.

{{code 15/Arrays/arrays.js 11-26}}

Find, on line 17, gives back the first item that matches: the one named tea. Reduce, on line 20, combines all the items into one value. It starts with zero, and for each item, adds its price to the running sum. And lines 23 to 26: push adds to the end, and includes checks whether an item is there.

{{picture 15-050-0 | Arrays, and their most useful methods. Terminal - real output - Node.js 22.23.4 $ node arrays.js 4 Coffee [ 'Coffee', 'Tea', ‘Bacon roll', 'Cake' ] [ 'Coffee', 'Tea', 'Cake' ] ( name: 'Tea', price: 1.8, vegetarian: true ) 12.25 [ 'Coffee', 'Cake' ] true}}

The real output. Four. Coffee. The four names. The three vegetarian ones: coffee, tea, and cake. The whole tea object. The total, 12.25. And the order array, with true, because it includes cake. If you used LINQ in C#: map is like Select, filter is like Where, find is like FirstOrDefault, and reduce is like Aggregate.

### More array tools

{{code 15/Arrays2/arrays2.js 1-17}}

A few more array tools you’ll meet often. Line 4: sorting numbers properly, with the comparing function a minus b, which you saw in the prediction quiz. The three dots in square brackets make a copy first, because sort changes the array it’s called on. Line 8: `forEach` runs a function for every item. The second parameter is the index. Line 11: some asks whether at least one item matches, and every asks whether all of them do.

Line 14: `indexOf` finds an item’s position, and slice copies part of an array: from index one, up to but not including index three. And line 17: map turns each price into text, and join glues the texts together, with a separator.

{{picture 15-052-0 | More array tools. Terminal - real output - Node.js 22.23.4 $ node arrays2.js [ 1.8, 2.2, 3.75, 4.5 ] original: [ 3.75, 2.2, 1.8, 4.5 ] 9 5.75 1 2.2 21.8 $4.5 true true 2 [ 2.2, 1.8 ] €3.75 | €2.20 | €1.80 | €4.50}}

The real output: the sorted copy, from 1.8 to 4.5, and the original, unchanged. Then each index and price. True, true: one price is over four, and all are over one. Two, and the slice: 2.2 and 1.8. And one line of formatted prices, separated by bars.

### Destructuring and spread

{{code 15/Destructuring/destructuring.js 2-16}}

And two pieces of modern syntax that you’ll see in almost every JavaScript file today, so it’s worth recognising them. Line 4 is destructuring: curly braces on the left of the equals sign. It creates two variables, title and priority, from the task’s properties with the same names. Line 8 does the same with an array, using square brackets: by position. First is coffee, and second is tea. The rest is ignored. Lines 12 to 16 use destructuring in a parameter, with a default value for due. Functions that take an object of options often look like this.

{{code 15/Destructuring/destructuring.js 6-21}}

And line 20 uses spread, the three dots, to build a new array from an old one, plus one more item.

{{picture 15-055-0 | Destructuring and spread. Terminal - real output - Node.js 22.23.4 $ node destructuring.js Call supplier - High Coffee Tea Call supplier (due 2026-11-05) Plan lunch (due no date) [ 'Coffee', 'Tea', 'Cake' ]}}

The real output: call supplier, high. Coffee, tea. Call supplier, due the fifth of November. Plan lunch, due no date, the default. And the three items.

### Putting it together: today’s sales report

{{code 15/SalesReport/report.js 1-15}}

Let’s put arrays, objects, and functions together in one small, realistic program: a sales report for the café’s day. Lines 2 to 10 are today’s orders: an array of objects, each with a time, an item, a price in cents, and how it was paid. Line 11 is a tiny arrow function that formats cents as euros, so the rest of the code stays short.

{{code 15/SalesReport/report.js 16-31}}

Line 14: the total takings, with reduce. Lines 18 and 19: filter the card payments, then count them, and add them up. Lines 22 to 26 count how many of each item were sold, into an object. For each order, look up the current count for that item, using two question marks to start from zero if there isn’t one yet, and add one. This counting pattern is extremely common.

{{picture 15-058-0 | Putting it together: today’s sales report. Terminal - real output - Node.js 22.23.4 $ node report.js Total: €19.70 Paid by card: 5 orders, €15.60 ( Coffee: 3, Croissant: 1, 'Lemon tart': 1, 'Soup of the day': 1, Tea: 1 ) Most expensive: Soup of the day €5.90 Before noon: Coffee, Croissant, Coffee, Lemon tart}}

And lines 29 to 31: sort a copy, from the highest price, with b minus a, and take the first. Then the orders before noon: filter by time, comparing the times as text, which works because they’re written with two digits, then map to the names, and join them.

The real output. Total: 19 euros 70. Paid by card: five orders, 15 euros 60. The counts: three coffees, and one of everything else. Most expensive: soup of the day, five euros 90. And before noon: coffee, croissant, coffee, lemon tart. Check the total yourself, from the prices: it’s always worth one manual check.

## Objects {: data-t="2632" }

{{code 15/Objects/objects.js 1-16}}

Objects. In C#, you write a class first, then create objects from it. In JavaScript, you can write an object directly, with curly braces: a list of property names and values. This is called an object literal. Line 8 reads a property with a dot. Line 9 shows a second way, with square brackets and the name as text. That’s useful when the name is in a variable. Lines 11 and 12 change a property, and add a completely new one, notes. Objects in JavaScript aren’t limited to the properties they started with.

But wait: task is a const. How can it change? Const means the name task can never point to a different object. The object’s contents can still change.

{{code 15/Objects/objects.js 18-33}}

Lines 16 to 18 show something you know from Chapter 10: objects are shared, not copied. Same task is just a second name for the same object. Changing its title changes task’s title. To make a real copy, line 21 uses the spread syntax: three dots, then task, inside new curly braces. It copies every property into a new object, and then title is replaced.

{{picture 15-062-0 | Objects. Terminal - real output - Node.js 22.23.4 $ node objects.js Write report High ( title: 'Write report', priority: 'High', done: true, due: '2026-11-02', notes: ‘For Maria' Ip Write the final report Write the final report | Another task true false}}

And lines 25 to 33: an object with a method. Inside a method, this means the object itself, so `this.open` is eight.

The real output: Write report. High. The whole object, now with done true, and the new notes property. Write the final report, because the change through same task changed task. Then the copy: the original kept its title, and the copy has another task. And true, false: open at nine, closed at eight in the evening.

### classes, the JavaScript way

{{code 15/Classes/classes.js 1-16}}

JavaScript also has classes, and they’ll look very familiar after Chapter 10. Lines 1 to 5: class, a name, and a constructor. In JavaScript the constructor is always called constructor. There are no field declarations: properties are created by assigning to this, inside the constructor. Lines 7 to 9: a getter, with the word get, like a C# property with only a get. And lines 11 to 13: a to string method, which JavaScript uses when an object is turned into text, just like C#’s ToString.

{{code 15/Classes/classes.js 13-28}}

Lines 16 to 25: inheritance, with the word extends instead of a colon. Super calls the parent’s constructor, like base in C#, and super `.ToString` calls the parent’s version of the method.

{{picture 15-066-0 | classes, the JavaScript way. Terminal - real output - Node.js 22.23.4 $ node classes.js €3.50 Lemon tart (€3.50) Coffee (€2.20), served hot true}}

The real output: three euros 50, from the getter. Lemon tart, three euros 50, from to string. Coffee, two euros 20, served hot: the child class’s version. And true: a drink is a menu item. You won’t need classes often in small page scripts, where plain objects and functions are usually simpler. But it’s good to recognise them.

### JSON: objects as text

{{code 15/Json/json.js 1-10}}

One more thing about objects, because it’s how JavaScript and C# will talk to each other later in the course: JSON. JSON stands for JavaScript Object Notation. It’s a way of writing objects and arrays as plain text, so they can be saved in a file, or sent across the internet. Line 3: `JSON.stringify` turns the order object into a string. Line 7 does the opposite: `JSON.parse` turns the text back into an object, so line 8 can read the first extra. And line 10 adds two more arguments, null and two, which mean: indent with two spaces, so it’s easy to read.

{{picture 15-068-0 | JSON: objects as text. Terminal - real output - Node.js 22.23.4 $ node json.js ('drink':'Coffee','size':'Large','extras':['oat milk'], 'quantity' :2) string oat milk ( 'drink': 'Coffee', 'size': 'Large', 'extras': [ 'oat milk' ], 'quantity': 2 )}}

The real output. Notice how JSON looks almost the same as a JavaScript object, but stricter: property names must be in double quotes. Then string: it really is just text. Oat milk. And the indented version. When you build web APIs in Chapter 26, ASP.NET Core will turn C# objects into exactly this kind of JSON, and JavaScript in the browser will read it.

### Dates and times

{{code 15/Dates/dates.js 1-12}}

One more built-in object you’ll need: Date. TaskFlow’s due dates and the café’s pick-up times both use it. Line 2 creates a fixed date and time: year, month, day, hour, minute. And here’s JavaScript’s most famous date oddity: months count from zero. Ten means November. Days of the month count from one, as normal. Lines 3 and 4 read the parts back. `getDay` is the day of the week, from zero for Sunday. Lines 7 and 8 format the date and time for people, in British English: the weekday, the day, and the month in words, and a two-digit time. And lines 11 and 12 subtract two dates. The answer is in milliseconds, so divide by 60,000 for minutes.

{{picture 15-070-0 | Dates and times. Terminal - real output - Node.js 22.23.4 $ node dates.js 2026 10 5 9 4 Thursday 5 November 09:30 90 minutes}}

The real output: 2026 ten, five, nine. Four, which is Thursday. Thursday fifth November. 930. And 90 minutes. Dates and time zones are genuinely difficult in every language, so for anything serious, like bookings across countries, you’ll let the server and its tested libraries do the work.
