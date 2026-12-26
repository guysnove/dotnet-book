---
chapter: 10
lesson: 7
---

# Debugging

### Guessing versus looking

{{picture 10-125-0 | Guessing versus looking. Debugging by guessing; change something, run, hope; Read the code and imagine what happens Add Console.WriteLine everywhere Change things until it seems to work; Never quite sure why it was wrong; Debugging with a debugger; pause, look, understand; Pause the program at any line See every variable's real value Run one line at a time; Find the exact line where reality differs}}

Now, the second big topic of this chapter: debugging. A bug is a mistake that makes a program do the wrong thing. Every programmer writes bugs, every day. What separates beginners from professionals is how quickly they find them. Most beginners debug by guessing. They read the code, imagine what it does, change something, and run it again. Or they scatter WriteLine calls everywhere, to print values. That sometimes works. But often you fix the symptom, without ever understanding the cause.

A debugger is a tool that lets you pause your program at any line, while it’s running. Then you can look at the real value of every variable, run one line at a time, and follow the program into methods. Instead of imagining what your program does, you watch what it actually does. The bug is wherever what you expected and what really happened first differ.

### The debugger’s vocabulary

{{picture 10-126-0 | The debugger’s vocabulary. Word; Breakpoint; Start debugging; Step over Step into Step out; Continue; Call stack; Means; A line where the program will pause; Run the program with the debugger attached; Run this line, then pause on the next one; If this line calls a method, go inside it Finish this method, pause back in the caller Run until the next breakpoint, or the end; The chain of method calls that led here; VS Code key; (or click the margin) FS; F10; F11; Shift+F11; a panel}}

Here’s the debugger’s vocabulary. The names are almost the same in every debugger, in every language. A breakpoint is a line where the program will pause. In VS Code, you click in the margin to the left of a line number, and a red dot appears. Or you press F9. Start debugging runs your program with the debugger attached. In VS Code, F5. Step over runs the current line, then pauses on the next. If the line calls a method, the method runs completely, without stopping. F10. Step into is the same, except that if the line calls one of your methods, you go inside it, and pause on its first line. F11.

Step out finishes the current method, and pauses back where it was called from. Shift and F11. Continue runs normally until the next breakpoint, or the end of the program. F5 again. And the call stack shows the chain of method calls that led to where you are: a live version of the stack trace you read earlier.

### Debugging in VS Code: what you’ll see

{{picture 10-127-0 | Debugging in VS Code: what you’ll see. breakpoint click left of the line number: a red dot appears; Run and Debug F5; the first time, choose C# and your project if asked Paused the current line is highlighted in yellow, and a toolbar appears at the top Variables panel on the left: every local variable and its value right now; Watch and Call Stack type an expression to watch it; see which methods led here; Hover hover over any variable in the code to see its value}}

Here’s what debugging looks like in VS Code, with the C# Dev Kit from Chapter 3. This screen is a description, not a recording: menus can move a little between versions. After this, I’ll show you a real debugging session, recorded with a command-line debugger, so you can see the real values. Click to the left of a line number. A red dot appears: that’s your breakpoint. Press F5, or open the Run and Debug view on the left, and click its button.

The first time, VS Code may ask you to choose C#, and which project to run. When the program reaches the breakpoint, it pauses. The line about to run is highlighted, and a small toolbar appears, with buttons for continue, step over, step into, step out, restart, and stop. On the left, the Variables panel shows every local variable and its current value. Objects can be expanded with a little arrow, to see their properties. This is where your ToString overrides pay off. Below it, the Watch panel lets you type any expression, like total plus one, and see its value change as you step.

And the Call Stack panel shows which methods led here. And you can simply hover your mouse over a variable in the code to see its value. That’s all you need to begin. Now let’s find a real bug.

### BuggyTotal: 6.60 + 7.50 should be 14.10

{{code 10/BuggyTotal/Program.cs 1-14}}

Here’s a program called BuggyTotal. It adds up two order lines: 6.60 and 7.50. The total should be 14.10. OrderTotal loops over the amounts and adds each to the total. It looks reasonable. Can you see the bug? Even if you can, pretend you can’t. We’ll use the debugger to find it, the way you’d find a bug in a thousand lines of code.

### BuggyTotal, running

{{output 10/BuggyTotal}}

The real output: 7.50. Not 14.10. Somehow, 6.60 went missing. Time to look inside.

### Pausing at a breakpoint

{{picture 10-130-0 | Pausing at a breakpoint. Terminal - real netcoredbg session (paths shortened, start-up messages omitted); $ break Program.cs:11; Breakpoint 1 at Program.cs:11; $ run; stopped, reason: breakpoint 1 hit; frame = OrderTotal() at .../BuggyTotal/Program.cs:11; $ print i; i=1; $ print total; total = 0; $ print amounts[i]; amounts[i] = 7.50}}

Here’s a real debugging session, using a free command-line debugger called netcoredbg. The commands are typed, but they do exactly what VS Code’s buttons do. First: set a breakpoint on line 11, the line that adds to the total. Run. The program starts, and pauses at the breakpoint, inside OrderTotal, at line 11. This is the very first time the loop body runs. Now ask questions. What’s i? One. Hmm. Interesting. What’s total? Zero, as expected.

And what’s amounts of i, the amount about to be added? 7.50. That’s the second amount. The very first time we add something, we’re adding the second line. So 6.60 is being skipped: the loop starts at one, but arrays start at zero. We’ve found the bug, by looking, not guessing.

### Call stack and stepping

{{picture 10-131-0 | Call stack and stepping. Terminal - real netcoredbg session (paths shortened, start-up messages omitted); backtrace; #0: OrderTotal() at .../BuggyTotal/Program.cs:11; #1: <Main>$() at .../BuggyTotal/Program.cs:3; $ next; stopped, reason: end stepping range; frame = OrderTotal() at .../BuggyTotal/Program.cs:12; $ next; stopped, reason: end stepping range; frame = OrderTotal() at .../BuggyTotal/Program.cs:9; $ print total; Total: 7.50}}

Let’s see a few more tools while we’re paused. Backtrace shows the call stack: we’re in OrderTotal, at line 11, which was called from the main code at line 3. Next is step over. It runs line 11, and pauses on line 12, the closing brace of the loop. Next again goes back to line 9, the for line, where `i++` runs and the condition is checked again. Total is now 7.50. And because i becomes two, which isn’t less than the length, the loop is about to end.

{{picture 10-132-0 | Call stack and stepping. Terminal - real netcoredbg session (paths shortened, start-up messages omitted); $ continue; Total: 7.50; stopped, reason: exited, exit-code: 0}}

Continue lets the program finish, and it prints 7.50 as before. The fix is one character: `int i = 0`. The fixed version, in this chapter’s solutions, prints 14.10. One more tip: in VS Code, you could also have added a watch on amounts of i, and watched it change at every step.

### ConditionalBreak: one bad order in a hundred

{{code 10/ConditionalBreak/Program.cs 1-14}}

What if the bug only shows up on the 70 third time round a loop? Stepping 72 times would be painful. Here’s a program called ConditionalBreak, which adds up a hundred orders. One of them, set on line 7, is a broken minus 50 which I’ve added on purpose. In real life, you wouldn’t know which one.

{{output 10/ConditionalBreak}}

The day total is 738 which looks plausible. But someone checking the till says it’s too low. Let’s ask the debugger to stop only when an order is negative.

### A conditional breakpoint

{{picture 10-135-0 | A conditional breakpoint. Terminal - real netcoredbg session (paths shortened, start-up messages omitted); $ break Program.cs:12 if orders[i] < 0; Breakpoint 1 at Program.cs:12; $ run; stopped, reason: breakpoint 1 hit; frame = <Main>$() at .../ConditionalBreak/Program.cs:12; $ print i; 1 = 72; $ print orders[i]; orders[72] = -50.00m; $ print total; total = 571.00}}

The real session. The breakpoint on line 12 has a condition: if orders of i is less than zero. The program only pauses when that’s true. Run. It races through the first 72 orders without stopping, and pauses once. I is 72 and that order is minus 50. Found it, in one step. And the total so far is 571. In VS Code, you do the same by right-clicking the red dot, choosing Edit Breakpoint, and typing the condition.

There’s also a logpoint: a breakpoint that doesn’t pause, but prints a message, like a WriteLine you don’t have to add to your code and remember to remove. Both are worth knowing when you debug loops.

### A breakpoint inside a property

{{picture 10-136-0 | A breakpoint inside a property. Terminal real netcoredbg session (paths shortened, start-up messages omitted); $ break; Breakpoint 1 at Program.cs:29; $ run; stopped, reason: breakpoint 1 hit, times= 1; frame = MenuItem.set_Price() at .../Properties/Program.cs:29; $ print value; value = 1.80; $ backtrace; #0: MenuItem.set_Price() at .../Properties/Program.cs:29; #1: Program.<Main>$() at .../Properties/Program.cs:2}}

Breakpoints work inside properties too, which is a great way to answer the question: who is changing this value? Here’s a real session on the Properties program from earlier, with a breakpoint on line 29, the check inside the Price setter. It stops in `set_Price`. That’s the real name .NET gives a property’s set part. Value is 1.80. And backtrace shows who called it: line 2, the object initializer. So the breakpoint caught the very first time the price was set.

{{picture 10-137-0 | A breakpoint inside a property. Terminal - real netcoredbg session (paths shortened, start-up messages omitted); $ continue (twice); Tea: 1.80; New price: 1.95; stopped, reason: breakpoint 1 hit, times= 3; $ print value; value = -1; $ print price; price = 1.95; $ next; stopped, reason: end stepping range; frame = MenuItem.set_Price() at .../Properties/Program.cs:30}}

I pressed continue twice, which I’ve combined into one line here to save space: the second stop was for 1.95. The third stop is the one we care about. Value is minus one, and the private field price is still 1.95. Next moves to line 30, inside the if, because minus one is less than zero. One more step would throw the exception. If a value in your program changes unexpectedly, a breakpoint in its setter, plus backtrace, tells you exactly which line changed it. That’s another reason to use properties rather than public fields: a field has no setter to put a breakpoint in.

### A debugging routine that works

{{picture 10-138-0 | A debugging routine that works. Step What to do; 1. Reproduce Find the exact input that shows the bug, every time; 2. Expect Write down what should happen, with real numbers; 3. Narrow Put a breakpoint where the wrong value is produced 4. Look Step and compare each value with what you expected 5. Fix one thing Change only the line that causes it, then run again; 6. Keep a test Keep the input that failed, and check it after every change}}

Here’s a debugging routine that works for any bug, in any program. Reproduce: find exactly which input shows the bug, every time. A bug you can’t reproduce is very hard to fix. Expect: write down what should happen, with real numbers. 14.10, not 7.50. Without an expectation, you can’t spot the difference. Narrow: put a breakpoint close to where the wrong value is produced. If you don’t know where, start early, and step forward. Look: step through, and compare each value with what you expected.

The first place they differ is your bug. Fix one thing: change only the line that causes it, then run again. Changing several things at once makes it impossible to know which one helped. And keep a test: keep that failing input, and check it after every future change, so the bug never sneaks back. In Chapter 9, you saw a test plan catch a real bug. Later in the course, you’ll write automated tests that do this for you.

## Debugging exercise {: data-t="6108" }

### Your turn: DebugMe

{{code 10/DebugMe/Program.cs 1-15}}

Your turn to debug. Here’s a program called DebugMe. It works out the average of three scores: seven, eight, and eight. That’s 23 divided by three, which is about 7.67.

{{output 10/DebugMe}}

But the real output says 7.00. Use the routine. You know the input, and what you expect. Put a breakpoint inside Average, and look at the values. Open the DebugMe project from this chapter’s code in VS Code, and try it.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{output 10/DebugMe}}

{{output 10/DebugMe}}

{{picture 10-141-2 | DebugMe: what the debugger shows. Terminal - real netcoredbg session (paths shortened, start-up messages omitted); $ break Program.cs:13; Breakpoint 1 at Program.cs:13; $ run; stopped, reason: breakpoint 1 hit; frame = Average() at .../DebugMe/Program.cs:13; $ print sum; sum = 23; $ print values; values = {int[3]}: {[0] = 7, [1] = 8, [2] = 8, }; $ print sum / 3; sum / 3 = 7; $ print sum / 3.0; sum / 3.0 = 7.666666666666667}}

Here’s my real session. A breakpoint on line 13, the division, and run. Sum is 23. Correct. And values holds seven, eight, and eight. Also correct. So the problem must be on this line. The debugger can work out expressions for you. This small command-line debugger couldn’t evaluate `values.Length`, so I typed three instead. Sum divided by three is seven. Not 7.67! But sum divided by 3.0 is seven point 667.

{{picture 10-142-0 | DebugMe: what the debugger shows. Terminal - real netcoredbg session (paths shortened, start-up messages omitted); $ next; stopped, reason: end stepping range; frame = Average() at .../DebugMe/Program.cs:14; $ print result; result = 7}}

Step over the line, and result is seven. You’ve seen this in Chapter 6: dividing an int by an int gives an int, and throws away the fraction. Storing it in a double afterwards is too late. The fix: convert to double before dividing. Double in brackets, before sum, divided by `values.Length`. The fixed project, DebugMeFixed, prints 7.67, for real. Notice the bug wasn’t where the wrong number was printed. It was three lines earlier, inside a method. The debugger took us straight there.

</details>

## Debugging {: data-t="6251" }

### More debugging habits

{{picture 10-143-0 | More debugging habits. the first line of an error or exception, slowly, before; Read the message anything else; describe each line to someone, or a rubber duck; the bug; Explain it out loud often appears; Make it smaller remove code until the bug disappears; the last removal is the; clue if you use WriteLine, print names and values: "i=3; Print with purpose total=7.50"; Take abreak fresh eyes find in minutes what tired eyes miss for hours}}

And a few more habits that experienced developers rely on, alongside the debugger. Read the message. The first line of an error or exception, read slowly, answers more questions than anything else. Beginners often skip straight past it. Explain it out loud. Describe what each line does, to a colleague, or even to a rubber duck on your desk. Programmers really do this. It’s called rubber duck debugging, and it works, because explaining forces you to stop assuming. Make it smaller. Remove code, piece by piece, until the bug disappears.

The last thing you removed is your clue. Print with purpose. Printing values is still useful, especially when a debugger isn’t available. Print names and values together, like `i=3, total=7.50`, and remove the prints when you’re done. And take a break. Fresh eyes really do find in minutes what tired eyes miss for hours.

### Debugging questions beginners ask

{{picture 10-144-0 | Debugging questions beginners ask. Question; My breakpoint is never hit. Why? The red dot is hollow or grey; Can change a value while paused? Does debugging slow the program? Will this work for web apps? Answer; That line never runs, or you used dotnet run instead of F5; The code isn't built yet, or the file isn't part of the project; Yes, in VS Code's Variables panel; useful to test an idea A little, while paused or stepping; it's for development only; Yes: TaskFlow's pages can be paused and inspected the same way}}

And finally, some questions beginners often ask when they first use a debugger. My breakpoint is never hit. Why? Either that line never runs, which is itself a clue worth investigating, or the program was started with dotnet run in the terminal, which doesn’t attach the debugger. Start it with F5. The red dot is hollow, or grey. That usually means the debugger can’t match the line to the built program: the code hasn’t been built since you changed it, or the file isn’t part of the project you’re running. Can I change a value while paused? Yes.

In VS Code, you can edit a variable’s value in the Variables panel, and carry on. It’s a quick way to test an idea, like: would it work if this were zero? Does debugging slow the program down? A little, while you’re paused or stepping. That’s fine, because it’s only for development. And will this work for web applications? Yes. When TaskFlow is a website, you’ll put breakpoints in the code that handles a page, open the page in a browser, and the program will pause right there, with the request’s data ready to inspect.
