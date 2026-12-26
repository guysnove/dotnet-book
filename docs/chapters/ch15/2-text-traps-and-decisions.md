---
chapter: 15
lesson: 2
---

# Text, traps and decisions

## Text {: data-t="1277" }

### Strings and template literals

{{code 15/Strings/strings.js 1-12}}

Now text, which JavaScript calls strings, like C#. You can write them with double quotes or single quotes: both work the same. Line 6 is the most useful thing on this picture: a template literal. It’s written with backticks, the key usually found at the top left of the keyboard, not with quotes. Inside, dollar and curly braces insert a value, just like C#’s dollar strings. And `price.toFixed` two shows the price with two decimals.

Lines 8 to 12 are some string tools. Length, without brackets, because it’s a property. `toUpperCase`. Trim, which removes spaces at both ends. Includes, which checks whether one piece of text contains another. And split, which cuts text into an array of parts.

{{picture 15-023-0 | Strings and template literals. Terminal - real output - Node.js 22.23.4 $ node strings.js Hi Ana, one coffee is €2.20. 6 COFFEE Lemon tart true [ 'Tea', 'Coffee', 'Cake' ]}}

The real output: Hi Ana, one coffee is two euros 20. Six. Coffee in capitals. Lemon tart, with the spaces trimmed. True. And an array of three strings: tea, coffee, cake. Most of these have the same names as in C#, but starting with a lower case letter.

### Try it yourself, in the console

{{picture 15-024-0 | Try it yourself, in the console. const me = - .'; then me.length, me.toUpperCase(), @ Your name me[0] @ Asentence ‘| have $(2 + 3) cakes’ — what does the console show? ® Splitandjoin 'tea,coffee,cake'.split(',').join(' and ') 4) Predict first '5'*2,'5' +2, 'five' * 2 —then press Enter}}

Strings are a good place to practise in the browser’s console.

<details class="answer" markdown="1"><summary>Show the answer</summary>

Predict each answer before you press Enter. Make a const with your name, then ask for its length, its upper case version, and square brackets zero, which is its first letter. Type a template literal, with backticks, containing two plus three, inside dollar and curly braces. Split some text at the commas, then join it back together with the word and. And predict three calculations: the text five times two, the text five plus two, and the word five times two. If you’re surprised by any answer, look back at the traps in the next few minutes.

</details>

## The traps {: data-t="1413" }

### Trap 1: == and ===

{{code 15/Equality/equality.js 1-14}}

Now JavaScript’s two best-known traps. The first is equality. JavaScript has two operators for checking whether two values are equal: double equals, and triple equals. Double equals converts the values to the same type before comparing. Triple equals doesn’t: if the types differ, the answer is false. Let’s compare some values, on lines 2 to 8. Lines 11 to 14 are the second trap: what the plus sign does with text.

{{picture 15-026-0 | Trap 1: == and ===. Terminal - real output - Node.js 22.23.4 $ node equality.js 5 == 5 true 'O' == 5 true 'O' === 5 false QO == '' true 0 === '' false null == undefined true null === undefined false 22 4 0 4}}

Here’s the real output. `5 == 5`: true. The text five, double equals the number five: also true, because double equals converted the text to a number. With triple equals: false, because one is text and one is a number. Zero double equals empty text: true! With triple equals: false. Those double equals results can hide real bugs. So here’s the rule: always use triple equals, and its opposite, exclamation mark double equals, which means not equal. Then the comparison means exactly what it says. The checking tool ESLint, which you’ll meet later, can warn you about it.

### Trap 2: + with text

{{picture 15-027-0 | Trap 2: + with text. Real output - Node.js 22.23.4 (the last four lines of equality.js) $ console.Llog('2' + 2) 22 $ console.Llog(2 + 2) 4 $ console.Llog('2' - 2) 0 $ console. Log(Number('2') + 2) 4}}

And the last four lines of that output. The text two, plus the number two: 22! When either side of a plus sign is text, JavaScript joins them as text. C# does the same, by the way, but in C# you rarely have numbers stored as text by accident. In JavaScript, you often do, because everything that comes from a web page, like the value of an input box, is text. Two plus two, both numbers: four, of course.

The text two, minus two: zero. Minus only works with numbers, so JavaScript converted the text. Which makes plus and minus behave differently, a classic source of confusion. And the fix: Number, with a capital N, converts text to a number, on purpose. Number of the text two, plus two: four. Whenever you read a number from a page, convert it with Number before doing maths. You’ll see what happens when you forget, on the café’s order form.

### Turning text into numbers, carefully

{{code 15/Parse/parse.js 1-8}}

Since every value from a page is text, it’s worth knowing exactly how the conversion behaves. This file tries some awkward cases. Line 2: Number, on five pieces of text. Line 3: two other functions, parse int and parse float, which read a number from the start of the text. Line 4: checking for NaN. And lines 7 and 8: rounding.

{{picture 15-029-0 | Turning text into numbers, carefully. Terminal - real output - Node.js 22.23.4 $ node parse.js 12 NaN 0 © NaN 12 2 2.5 true false 2.35 1.00 2 3 3 -2 101}}

{{picture 15-029-1 | QUICK CHECK - 10F 2. An input box is empty. What is Number(box.value) 9 © nan @o &) undefined D ) An error}}

The real output. Number of 12 is 12. 12 p x is NaN: Number is strict. But empty text and spaces both become zero! That’s why the café’s first total showed zero euros for an empty quantity box. And one comma five is NaN, because JavaScript always uses a dot for decimals, even where people write a comma. Parse int of 12 p x is 12: it stops at the first non-digit. Parse int of 2.9 is two: it ignores the decimals. `parseFloat` reads 2.5.

Then: is NaN gives true. But NaN, triple equals, NaN, is false! NaN is never equal to anything, even itself, so always test with `Number.isNaN`. And the last two lines. Two point 345, `toFixed` two, gave 2.35. But one point 005 gave 1.00, not 1.01, because one point 005 is really stored as slightly less. And `Math.Round` of minus 2.5 is minus two. More reasons to count money in whole cents, where none of this can happen.

### QUICK CHECK - 10F 2

{{picture 15-030-0 | QUICK CHECK - 10F 2. An input box is empty. What is Number(box.value) 9 © nan rc) undefined D An error Empty text (and text of only spaces) converts to 0, so check for empty boxes yourself.}}

Two quick checks on that. First: an input box is empty. What is Number, of the box’s value?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Zero. Empty text converts to zero, as you just saw for real. So check for an empty box yourself, before converting.

</details>

### QUICK CHECK - 2 OF 2

{{picture 15-031-0 | QUICK CHECK - 2 OF 2. How do you test whether x is NaN? A) xX === NaN rB x == NaN NaN is never equal to anything, even itself. typeof NaN is 'number'.}}

Second: how do you test whether a value is NaN? C. `Number.isNaN`. Comparing with triple equals is always false, and typeof NaN is, strangely, number.

## Decisions {: data-t="1730" }

### if, truthy and falsy, and switch

{{code 15/Conditions/conditions.js 1-16}}

Decisions look almost exactly like C#. Lines 1 to 9: a function, which you’ll learn properly in a moment, containing if, else if, and else, exactly as in C#, using triple equals.

{{code 15/Conditions/conditions.js 16-31}}

Lines 15 to 19 show something new. In C#, an if needs a true or false value. In JavaScript, you can put any value in an if. Some values count as false: these are called falsy. Everything else counts as true: truthy. This loop tests nine values, using the question mark and colon operator, which works as in C#.

{{picture 15-034-0 | if, truthy and falsy, and switch. Terminal - real output - Node.js 22.23.4 $ node conditions.js Nothing ordered A normal order A big order! 0 is falsy ''is falsy null is falsy undefined is falsy NaN is falsy false is falsy '0' is truthy [] is truthy 1 is truthy €2.70}}

And lines 21 to 31: switch, with case, break, and default, just like C#.

The real output. Nothing ordered, a normal order, a big order. Then the falsy values: zero, empty text, null, undefined, NaN, and false. That’s the complete list worth remembering. But the text zero, in quotes, is truthy, because it isn’t empty. And so is an empty array. Those two often surprise people. Finally, the switch printed two euros 70, for a large size.

### Missing values: ?. and ??

{{code 15/Nullish/nullish.js 1-14}}

Two small operators help a lot with missing values, which are common when data comes from forms or servers. C# has both of them, with the same symbols. Lines 1 and 2: one order has a customer object, the other doesn’t. Line 5 reads the customer’s name with a `?.`. That’s optional chaining: if the part before it is null or undefined, the whole expression is simply undefined, instead of a type error. Line 6 tries it on the order without a customer.

Line 9 adds two question marks: the nullish coalescing operator. It means: if the left side is null or undefined, use the right side instead. Here, guest. And lines 12 to 14 compare it with the double bar, or, which you used for the loyalty card’s preview. With a quantity of zero.

{{picture 15-037-0 | Missing values: ?. and ??. Terminal - real output - Node.js 22.23.4 $ node nullish.js Ana undefined guest with ||: 1 with ??: 0}}

The real output. Ana. Undefined, with no crash. Guest. Then the difference: with the double bar, zero became one, because zero is falsy. With two question marks, zero stayed zero, because zero isn’t null or undefined. So when zero, or empty text, is a real answer, use the two question marks.

### Loops

{{code 15/Loops/loops.js 1-14}}

{{picture 15-038-1 | Loops. Terminal - real output - Node.js 22.23.4 $ node Loops.js Cup number 1 Cup number 2 Cup number 3 Sponge Lemon tart Carrot cake Selling one, 2 left Selling one, 1 left Selling one, 0 left}}

Loops, too, will look familiar. Lines 1 to 3: a for loop, exactly like C#’s, but with let instead of int. Lines 5 to 8: for, const cake, of cakes. This is JavaScript’s version of foreach. Be careful with the word: it’s of, not in. JavaScript also has a for in loop, which does something different, and is a common mistake. And lines 10 to 14: a while loop, with stock minus minus, as in C#.

### QUICK CHECK - 10F 2

{{picture 15-039-0 | QUICK CHECK - 10F 2. Which loop goes through every item of an array called cakes? A) for (const cake in cakes) B for (const cake of cakes) rc) foreach (var cake in cakes) D cakes.loop(cake)}}

The real output: cup numbers one, two, three. The three cakes. And the stock going down from two left, to zero left.

{{picture 15-040-0 | QUICK CHECK - 10F 2. Which loop goes through every item of an array called cakes? A) for (const cake in cakes) rc) foreach (var cake in cakes) D cakes.loop(cake) for...of gives each item. for...in gives the indexes (as text). foreach is C#.}}

Two quick checks before we move on. First: which loop goes through every item of an array called cakes?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. For, const cake, of cakes. With in, you’d get the positions, not the cakes. And C is C#.

</details>

### QUICK CHECK - 2 OF 2

{{picture 15-041-0 | QUICK CHECK - 2 OF 2. Which of these values is truthy? @o rB '' (empty text) O~ Only 0, '', null, undefined, NaN and false are falsy. Any non-empty text is truthy.}}

Second: which of these values is truthy? C. The text zero. It isn’t empty, so it’s truthy, as the real output showed. The number zero, empty text, and null are all falsy.
