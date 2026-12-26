---
chapter: 6
---

# Quiz and summary for chapter 6

## Quiz

{{quiz}}

## What to remember

### What you learned in this chapter

- A variable is a named box with a fixed type; `=` means “becomes”.
- int, long, double, decimal, bool, char, string; var and const.
- `+ - * / %`, order of operations, `+=`, `++`.
- Integer division cuts decimals; money is always decimal.
- Casts, `Math.Round`, `Parse`, `ToString`, `TryParse`, `??`.
- Comparisons and `&& || !` give bools; formats like `{x,8:F2}`.

Let’s sum up. A variable is a named box in memory, with a fixed type. The equals sign means becomes. You know the main types: int, long, double, decimal, bool, char, and string. And you can let the compiler infer the type with var, or lock a value with const. You can calculate with the five arithmetic operators, control the order with brackets, and use the shortcuts `+=` and `++`. You know the two big traps: integer division throws away decimals, and money must always be decimal.

You can convert between types: with casts, rounding, Parse, ToString, and TryParse, and you understand the `??` operator. And you can compare values to get bools, combine them with and, or, and not, and format numbers neatly. That’s a lot. These are the building blocks of every calculation any program ever does.

### Words to know from this chapter

| Word | Meaning |
| --- | --- |
| Declare / assign | Create a variable / put a new value in it |
| Data type | The kind of value a variable holds: int, decimal, bool… |
| Literal | A value written directly in code: `42`, `3.5m`, `'A'`, `"Hi"` |
| Operator | A symbol that works on values: `+ - * / % == && …` |
| Integer division | int / int: the decimals are thrown away |
| Cast | An explicit conversion: `(int)3.99` |
| Parse | Turn text into a number: `int.Parse("42")` |
| Immutable | Can’t be changed once created (strings) |

And here are the key words from this chapter, for review. Declare and assign: create a variable, and put a new value in it. A data type: the kind of value a variable holds. A literal: a value written directly in code. An operator: a symbol that works on values. Integer division: dividing two ints, which throws away the decimals. A cast: an explicit conversion, written with the type in brackets. Parse: turning text into a number.

And immutable: can’t be changed once created, like strings. If any of these is unclear, go back to that section, or look it up on the [practice page](practice.md).

