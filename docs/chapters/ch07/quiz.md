---
chapter: 7
---

# Quiz and summary for chapter 7

## Quiz

{{quiz}}

## What to remember

### What you learned in this chapter

- `if` runs a block when a condition is true; `else` when it’s false.
- else if chains are checked top to bottom, and the first true one wins.
- `&&` and `||` combine conditions, and stop early (short-circuit).
- Guard clauses: `TryParse`, range checks and `return`. Never trust input.
- switch for exact values; switch expressions to choose a value.
- `?:` for two-way choices. Test at the boundaries.

Let’s sum up. If runs a block of code when a condition is true, and else runs a different block when it’s false. Else if chains handle several possibilities. They’re checked from top to bottom, and the first true condition wins, so order matters. And and or combine conditions, and they stop early when the answer is already known. Guard clauses, with TryParse, range checks, and return, protect your program from bad input. Never trust input.

A switch statement chooses actions based on exact values, and a switch expression chooses a value, with patterns like ranges and the discard. And the conditional operator chooses between two values in a single line. Above all, test every decision at its boundaries, because that’s where decision bugs live.

### Words to know from this chapter

| Word | Meaning |
|---|---|
| Condition | An expression that is true or false |
| Block | Statements between `{` and `}` |
| else if chain | Several conditions, checked in order; the first true one wins |
| Short-circuit | `&&` and `||` skip the right side when the answer is known |
| Guard clause | An early check that stops when something is wrong |
| switch expression | Chooses a value from rules: `x switch { … }` |
| Pattern | A shape to match: `< 4`, `>= 0 and <= 100`, `null`, `"Sat" or "Sun"`, `_` |
| Boundary value | A value exactly at the edge of a rule: test it! |

And here are the key words from this chapter. A condition: an expression that’s true or false. A block: statements between curly braces. An else if chain: several conditions, checked in order, where the first true one wins. Short-circuit: and and or skipping the right side when the answer is already known. A guard clause: an early check that stops when something is wrong. A switch expression: chooses a value from a list of rules.

A pattern: a shape a value can match, like a range, null, or a list of values. And a boundary value: a value exactly at the edge of a rule. Always test those.

