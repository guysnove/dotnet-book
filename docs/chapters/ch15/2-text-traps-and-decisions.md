---
chapter: 15
lesson: 2
---

# Text, traps and decisions

## Text {: data-t="1277" }

### Strings and template literals

{{code 15/Strings/strings.js 1-12}}

Now text, which JavaScript calls strings, like C#. You can write them with double quotes or single quotes: both work the same. Line 6 is the most useful thing in this file: a template literal. It’s written with backticks, the key usually found at the top left of the keyboard, not with quotes. Inside, `${ }` inserts a value, just like the curly braces in C#’s `$` strings. And `price.toFixed(2)` shows the price with two decimals.

Lines 8 to 12 are some string tools. `length`, without brackets, because it’s a property. `toUpperCase`, which gives capital letters. `trim`, which removes spaces at both ends. `includes`, which checks whether one piece of text contains another. And `split`, which cuts text into an array of parts.

{{picture 15-023-0 | Strings and template literals. Terminal real output - Node.js 22.23.4; $ node strings.js; Hi Ana, one coffee is €2.20. COFFEE; Lemon tart; true; [ 'Tea', 'Coffee', 'Cake' ]}}

The real output: Hi Ana, one coffee is €2.20. The length, 6. Coffee in capitals. Lemon tart, with the spaces trimmed. True. And an array of three strings: tea, coffee, cake. Most of these have the same names as in C#, but starting with a lower case letter.

### Try it yourself, in the console

1. **Your name:** `const me = "…";` then `me.length`, `me.toUpperCase()`, `me[0]`.
2. **A sentence:** `` `I have ${2 + 3} cakes` ``. What does the console show?
3. **Split and join:** `"tea,coffee,cake".split(",").join(" and ")`
4. **Predict first:** `"5" * 2`, `"5" + 2`, `"five" * 2`. Then press Enter.

Strings are a good place to practise in the browser’s console.

<details class="answer" markdown="1"><summary>Show the answer</summary>

Predict each answer before you press Enter. Make a const with your name, then ask for its length, its upper case version, and `[0]`, which is its first letter. Type a template literal, with backticks, containing `${2 + 3}`. Split some text at the commas, then join it back together with the word and. And predict three calculations: `"5" * 2`, `"5" + 2`, and `"five" * 2`. If you’re surprised by any answer, the traps in the next section explain why.

</details>

## The traps {: data-t="1413" }

### Trap 1: == and ===

{{code 15/Equality/equality.js 1-14}}

Now JavaScript’s two best-known traps. The first is equality. JavaScript has two operators for checking whether two values are equal: `==`, and `===`. `==` converts the values to the same type before comparing. `===` doesn’t: if the types differ, the answer is false. Let’s compare some values, on lines 2 to 8. Lines 11 to 14 are the second trap: what the plus sign does with text.

{{picture 15-026-0 | Trap 1: == and ===. Terminal real output Node.js 22.23.4; $ node equality.js; 9 == 5 true; == 5 true; false; true; Q false; nuLL == undefined true; nuLL === undefined false; 22}}

Here’s the real output. `5 == 5`: true. `"5" == 5`: also true, because `==` converted the text to a number. With `===`: false, because one is text and one is a number. `0 == ""`: true! With `===`: false. Those `==` results can hide real bugs. So here’s the rule: always use `===`, and its opposite, `!==`, which means not equal. Then the comparison means exactly what it says. The checking tool ESLint, which you’ll meet later, can warn you about it.

### Trap 2: + with text

{{picture 15-027-0 | Trap 2: + with text. Real output - Node.js 22.23.4 (the last four lines of equality.js); console.log("2" + 2); console.log(2 + 2); console.log("2" - 2); console.log(Number("2") + 2)}}

And the last four lines of that output. `"2" + 2` gives `22`! When either side of a plus sign is text, JavaScript joins them as text. C# does the same, by the way, but in C# you rarely have numbers stored as text by accident. In JavaScript, you often do, because everything that comes from a web page, like the value of an input box, is text. Two plus two, both numbers: four, of course.

`"2" - 2` gives 0. Minus only works with numbers, so JavaScript converted the text. Which makes plus and minus behave differently, a classic source of confusion. And the fix: `Number`, with a capital N, converts text to a number, on purpose. `Number("2") + 2` gives 4. Whenever you read a number from a page, convert it with `Number` before doing maths. You’ll see what happens when you forget, on the café’s order form.

### Turning text into numbers, carefully

{{code 15/Parse/parse.js 1-8}}

Since every value from a page is text, it’s worth knowing exactly how the conversion behaves. This file tries some awkward cases. Line 2: Number, on five pieces of text. Line 3: two other functions, `parseInt` and `parseFloat`, which read a number from the start of the text. Line 4: checking for NaN. And lines 7 and 8: rounding.

{{picture 15-029-0 | Turning text into numbers, carefully. Text in a terminal window. The text of the lesson describes it.}}

The real output. `Number("12")` is 12. `Number("12px")` is `NaN`: `Number` is strict. But empty text and spaces both become zero! That’s why the café’s first total showed zero euros for an empty quantity box. And `1,5` is `NaN`, because JavaScript always uses a dot for decimals, even where people write a comma. `parseInt("12px")` is 12: it stops at the first non-digit. `parseInt("2.9")` is 2: it ignores the decimals. `parseFloat` reads 2.5.

Then: `Number.isNaN` gives true. But `NaN === NaN` is false! NaN is never equal to anything, even itself, so always test with `Number.isNaN`. And the last two lines. `(2.345).toFixed(2)` gave 2.35. But 1.005 gave 1.00, not 1.01, because 1.005 is really stored as slightly less. And `Math.round(-2.5)` is `-2`. More reasons to count money in whole cents, where none of this can happen.

### Quick check

{{ask ch15-nan}}

## Decisions {: data-t="1730" }

### if, truthy and falsy, and switch

{{code 15/Conditions/conditions.js 1-16}}

Decisions look almost exactly like C#. Lines 1 to 9: a function, which you’ll learn properly in a moment, containing if, else if, and else, exactly as in C#, using `===`.

{{code 15/Conditions/conditions.js 16-31}}

Lines 15 to 19 show something new. In C#, an if needs a true or false value. In JavaScript, you can put any value in an if. Some values count as false: these are called falsy. Everything else counts as true: truthy. This loop tests nine values, using the `? :` operator, which works as in C#.

{{picture 15-034-0 | if, truthy and falsy, and switch. Terminal real output Node.js 22.23.4; $ node conditions.js; Nothing ordered; A normal order; A big order! 0 is falsy; Falsy; nuLL is falsy; undefined is falsy; NaN is falsy; false is falsy; is truthy; [] is truthy; 1 is truthy; €2.70}}

And lines 21 to 31: switch, with case, break, and default, just like C#.

The real output. Nothing ordered, a normal order, a big order. Then the falsy values: zero, empty text, null, undefined, NaN, and false. That’s the complete list worth remembering. But the text zero, in quotes, is truthy, because it isn’t empty. And so is an empty array. Those two often surprise people. Finally, the switch printed €2.70, for a large size.

### Missing values: ?. and ??

{{code 15/Nullish/nullish.js 1-14}}

Two small operators help a lot with missing values, which are common when data comes from forms or servers. C# has both of them, with the same symbols. Lines 1 and 2: one order has a customer object, the other doesn’t. Line 5 reads the customer’s name with a `?.`. That’s optional chaining: if the part before it is null or undefined, the whole expression is simply undefined, instead of a type error. Line 6 tries it on the order without a customer.

Line 9 uses two question marks, `??`: the nullish coalescing operator. It means: if the left side is null or undefined, use the right side instead. Here, guest. And lines 12 to 14 compare it with the double bar, `||`, which means “or”, using a quantity of zero.

{{picture 15-037-0 | Missing values: ?. and ?? Terminal real output - Node.js 22.23.4; $ node; Ana; undefined; guest; with: 1; with ??: 0}}

The real output. Ana. Undefined, with no crash. Guest. Then the difference: with `||`, zero became one, because zero is falsy. With `??`, zero stayed zero, because zero isn’t null or undefined. So when zero, or empty text, is a real answer, use `??`.

### Loops

{{code 15/Loops/loops.js 1-14}}

{{picture 15-038-1 | Loops. Terminal real output - Node.js 22.23.4; $ node; Cup number 1; Cup number 2; Cup number 3; Sponge; Lemon tart; Carrot cake; Selling one, 2 left; Selling one, 1 left; Selling one, 0 left}}

Loops, too, will look familiar. Lines 1 to 3: a for loop, exactly like C#’s, but with let instead of int. Lines 5 to 8: `for (const cake of cakes)`. This is JavaScript’s version of `foreach`. Be careful with the word: it’s `of`, not `in`. JavaScript also has a `for…in` loop, which does something different, and is a common mistake. And lines 10 to 14: a while loop, with `stock--`, as in C#.

The real output: cup numbers one, two, three. The three cakes. And the stock going down from two left, to zero left.

### Quick check

{{ask ch15-loop}}
