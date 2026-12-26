---
chapter: 10
---

# Quiz and summary for chapter 10

## Quiz

{{quiz}}

## What to remember

### What you learned in this chapter

{{picture 10-195-0 | What you learned in this chapter. class is a blueprint; objects are created from it with new; Properties, constructors and methods keep data and rules together; Encapsulation: private data, changed only through methods; static belongs to the class; classes are reference types; null means no object; records compare values; Enums for fixed choices; inheritance shares code; interfaces are promises; Exceptions, stack traces and the debugger help you find the real cause}}

Let’s sum up a big chapter. A class is a blueprint, and objects are created from it with new. Properties, constructors, and methods keep an object’s data and its rules together. Encapsulation keeps data private, and only lets it change through methods that check the rules. And static means something belongs to the class as a whole, not to each object. Classes are reference types: variables hold arrows to objects. Null means an arrow to nothing.

And records are small data types that compare by value. Enums give you a fixed set of named choices. Inheritance lets classes share code. And interfaces are promises that different classes can keep in their own way. And when things go wrong, exceptions describe the problem, stack traces show where it happened, and the debugger lets you watch your program, line by line, until you find the real cause. You also wrote TaskFlow’s very first class: TaskItem.

### How these ideas appear in ASP.NET Core

{{picture 10-196-0 | How these ideas appear in ASP.NET Core. Model classes Interfaces Enums with rules a task store you can swap Priority as a drop-down; Exceptions Debugger Records error pages, not crashes pause a web request data sent to and from pages}}

Everything in this chapter will come back when you build TaskFlow with ASP.NET Core. Here’s a preview of where. Model classes, like TaskItem, describe your application’s data and protect its rules. Interfaces describe services, such as storing tasks, so you can swap a simple list for a database later. Enums become choices on web pages, like a priority drop-down. Exceptions are caught by ASP.NET Core and turned into error pages, instead of crashing the whole website.

The debugger works on web applications too: you can pause in the middle of a web request, and inspect it. And records are a neat way to describe data sent between the browser and the server. So this chapter isn’t just about C#. It’s the foundation of the whole web application.

### This chapter’s words

{{picture 10-197-0 | This chapter’s words. Word Meaning; Encapsulation Hiding data; changing it only through methods with rules Reference type A variable holds an arrow to an object (classes); Value type A variable holds the value itself (int, decimal, structs) null A reference to no object at all; Inheritance A class built on another: "is a kind of"; Polymorphism One call, different behaviour for each type; Composition Objects made of other objects: "has a"; Breakpoint step Pause at line run one line at a time}}

And here are this chapter’s key words, in one place. They’re also in your materials, as a glossary. Encapsulation: hiding data, and changing it only through methods with rules. A reference type: the variable holds an arrow to an object. Classes are reference types. A value type: the variable holds the value itself, like int, decimal, or a struct. Null: a reference to no object at all. Inheritance: a class built on another, for is a kind of. Polymorphism: one call, with different behaviour for each type. Composition: objects made of other objects, for has a. And a breakpoint pauses at a line, while stepping runs one line at a time.

### Your practice materials for this chapter

{{picture 10-198-0 | Your practice materials for this chapter. Exercises Quiz; The three guided exercises, the library challenge, Practice A and B, and two debugging hunts: DebugMe and LibraryBug. The five questions from the course plus more, with answers and explanations. Solutions Code and resources; Every program from this chapter, the debugger commands used, and links to the official docs. Every solution as a runnable project, with its real output.}}

Here’s what’s waiting in your practice materials for this chapter. The exercises: the three guided exercises, the library challenge, the two independent practice exercises, and two debugging hunts, DebugMe and LibraryBug. Try the hunts in VS Code, with real breakpoints. Don’t read the answers first. A quiz, with the questions from this chapter and more, each with an explanation. Solutions, as projects you can run, with their real output, so you can compare yours. And all the code from this chapter, the debugger commands I used, and links to Microsoft’s official documentation on classes, records, interfaces, exceptions, and debugging in VS Code. This was a big chapter. Take your time with it: everything that follows builds on these ideas.

