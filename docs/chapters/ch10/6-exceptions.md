---
chapter: 10
lesson: 6
---

# Exceptions

### Exceptions: try, catch and finally

{{code 10/Exceptions/Program.cs 1-16}}

You’ve been throwing exceptions all chapter. Now let’s catch them properly. An exception is an object that describes a problem. When one is thrown, the program stops what it’s doing, and looks for a catch that can handle it. If it finds none, the program crashes. Here’s a program called Exceptions. It splits a 24 euro bill between a number of people, read as text. It tries three inputs: four, the word zero, and the digit zero. Inside try, two things can go wrong. `int.Parse` throws a FormatException if the text isn’t a number. And dividing a decimal by zero throws a DivideByZeroException.

{{code 10/Exceptions/Program.cs 9-24}}

Each catch handles one type of exception. C# checks them in order, and runs the first one that matches. Notice that these catches don’t need the exception object, so there’s no variable name after the type. And finally always runs, whether the try succeeded, or an exception was caught. It’s used for cleaning up: closing a file, or releasing a connection.

{{output 10/Exceptions}}

The real output: four people pay six euros each. Zero, as a word, isn’t a number. And zero as a digit can’t split a bill. Finished trying appears after every one, even the failures. A guideline: catch an exception only when you can do something useful about it, and catch the specific type, never just every exception, which can hide real bugs. And if you can check in advance, with TryParse, do that instead. Exceptions are for situations you can’t prevent.

### CustomException: your own exception type

{{code 10/CustomException/Program.cs 13-27}}

Exceptions are objects, created from classes. So you can create your own exception classes, for problems that are specific to your program. Here’s a program called CustomException. OutOfStockException inherits from Exception, the base class of all exceptions. It adds a property, Available, and passes its message up to Exception’s constructor with base. By convention, exception class names end with the word Exception.

{{code 10/CustomException/Program.cs 3-18}}

Stock’s Take method throws it when someone asks for more than there is. Notice it throws before changing anything, so the stock is never left half-updated.

{{output 10/CustomException}}

And the main code catches exactly that type, and can use its extra property, `ex.Available`, to give a helpful answer.

{{output 10/CustomException}}

The real output: taking one cake works, leaving one. Asking for five is refused: not enough cake, only one left. A custom exception makes the problem’s meaning clear, and carries the details the catcher needs.

### Catch the specific ones first

{{picture 10-114-0 | Catch the specific ones first. Real compiler output - # shows the code built (long line wrapped) $ # catch (Exception) (.. ) followed by catch (FormatException) ( .. ) Program.cs(3,8): error CS0160: A previous catch clause already catches all exceptions of this or of a super type ('Exception')}}

One rule about the order of catch blocks. Every exception class inherits from Exception. So a catch for Exception catches everything. If you put it first, the more specific catches after it could never run. The compiler refuses that, with error CS0160: a previous catch clause already catches all exceptions of this type. I built this for real. Always put the most specific catches first. And as you learned, catching plain Exception is rarely a good idea, except at the very top of a program, to log a problem before it ends.

### StackTraces: where did it go wrong?

{{code 10/StackTraces/Program.cs 1-17}}

When an exception isn’t caught, .NET prints a stack trace. Learning to read one will save you hours. Here’s a program called StackTraces, with a deliberate bug. The main code calls PrintReceipt with coffee and cake. PrintReceipt calls PriceOf for each item. And PriceOf looks the item up in a dictionary. But the dictionary only contains coffee. Looking up cake with square brackets throws an exception, as you learned in Chapter 9.

### Reading the stack trace

{{picture 10-116-0 | Reading the stack trace. Terminal - real output (paths shortened, long lines wrapped) $ dotnet run Printing the receipt... coffee: 2.20 Unhandled exception. System.Collections.Generic.KeyNotFoundException: The given key 'cake' was not present in the dictionary. at System.ColLections.Generic.Dictionary 2.get_Item(TKey key) at Program. <<Main>$>g__Price0f|0_1(String item) in .../StackTraces/Program.cs:line 16 at Progra…}}

The real output. Coffee printed fine. Then: unhandled exception, KeyNotFoundException. The given key, cake, was not present in the dictionary. The first lines tell you what went wrong. Then come the at lines: the stack trace. Read it from the top down. Each line is one method that was running, with the most recent first. The first line is inside .NET’s own Dictionary code. You can usually skip lines that aren’t in your files. The next line is yours: PriceOf, in `Program.cs`, line 16. That’s where the failing lookup happened.

The odd name, with angle brackets and g underscore underscore, is just how .NET names a local function inside top-level statements. Look for the part you recognise, PriceOf. Below it: PriceOf was called by PrintReceipt, at line 9. And PrintReceipt was called by Main, the top-level statements, at line 3. So the stack trace is the whole chain of calls, a breadcrumb trail from the crash all the way back to the start. The fix depends on what you want. Perhaps cake should be in the menu. Or perhaps PriceOf should use TryGetValue, and report an unknown item politely.

The stack trace doesn’t fix the bug, but it tells you exactly where to look. Always read the first line of yours, and the exception’s message, before changing anything.

### Bubbling: how an exception travels

{{code 10/Bubbling/Program.cs 1-16}}

A stack trace shows the chain of calls. Here’s how an exception travels along that chain. This program is called Bubbling. The main code calls PlaceOrder with minus two, inside a try.

{{code 10/Bubbling/Program.cs 17-32}}

PlaceOrder calls CheckQuantity inside a try with a finally, but no catch.

{{output 10/Bubbling}}

And CheckQuantity throws.

{{output 10/Bubbling}}

The real output. CheckQuantity throws. The exception leaves CheckQuantity immediately. PlaceOrder has no catch, so it leaves PlaceOrder too, skipping its next line, but its finally runs on the way out. It reaches the main code, which has a matching catch, so it’s caught there. And the program carries on. This is called bubbling up. An exception rises through the methods until something catches it. If nothing does, the program crashes, and you get a stack trace. That’s why you don’t need a try and catch in every method. Catch where you can actually do something useful, often near the top, where you can show a message to the user. ASP.NET Core does this for you on every web request, which you’ll see later in the course.

### Exceptions you’ll meet most often

{{picture 10-121-0 | Exceptions you’ll meet most often. ArgumentException A method was given a bad value ArgumentNullException ..given null where it needs an object ArgumentOutOfRangeException ..given a number outside the allowed range InvalidOperationException Not allowed right now, in this object's state NullReferenceException Used an object through a null reference KeyNotFoundException A dictionary key isn't there FormatException Text…}}

Here are the exceptions you’ll meet most often. When you throw one yourself, pick the type that best matches the problem. ArgumentException: a method was given a bad value. ArgumentNullException: a method was given null, where it needs a real object. ArgumentOutOfRangeException: a number outside the allowed range, like a quantity of zero. InvalidOperationException: the action isn’t allowed in the object’s current state, like withdrawing more than the balance. NullReferenceException: you used an object through a null reference.

You never throw this one yourself. It always means a bug to fix. KeyNotFoundException: a dictionary key that isn’t there. FormatException: text that couldn’t be parsed. And IndexOutOfRangeException: an array index outside the valid range. Lists throw ArgumentOutOfRangeException for the same mistake, as you saw in Chapter 9.

### Prevent it, or catch it?

{{picture 10-122-0 | Prevent it, or catch it?. Prevent Catch check first try and catch e int.TryParse(text, out int n) e A file was deleted while you read it e dictionary.TryGetValue(key, out v) e@ The network or database is down e if (list.Count > 0) ... e A library throws, and you can recover e Normal, expected situations e Rare situations you can't check for}}

One last guideline about exceptions: should you prevent a problem, or catch it? If you can check in advance, check. TryParse, TryGetValue, and checking a count are clearer and faster than catching exceptions. A user typing a word instead of a number is completely normal, so handle it as normal. Catch exceptions for situations you can’t check in advance: a file deleted while you’re reading it, or a database that’s down. These are exceptional, which is where the name comes from.

In this chapter’s Exceptions program, I caught a FormatException to show how catching works. In real code, `int.TryParse` would be the better choice there.

### Pausing when an exception is thrown

{{picture 10-123-0 | Pausing when an exception is thrown. Terminal - real netcoredbg session (paths and long lines shortened with ...) $ catch throw x* Catchpoint 1 (throw) $ run Printing the receipt... coffee: 2.20 stopped, reason: exception received, name: System.Collections.Generic.KeyNotFoundException, exception: The given key 'cake' was not present in the dictionary.}}

A stack trace tells you where a crash happened, but by then the program has stopped, and all its variables are gone. A debugger can pause at the very moment an exception is thrown, while everything is still there to inspect. Here’s a real session on the StackTraces program. Catch throw, star, means:

<details class="answer" markdown="1"><summary>Show the answer</summary>

Run, and it pauses with the KeyNotFoundException, before anything has crashed.

{{picture 10-124-0 | Pausing when an exception is thrown. Terminal - real netcoredbg session (paths and long lines shortened with ...) $ backtrace #0: System. ThrowHelper. ThrowKeyNotFoundException<string>() #1: System.Collections.Generic.Dictionary<string, decimal>.get_Item() #2: Program.<<Main>$>g__PriceOf|@_1() at .../StackTraces/Program.cs:16 #3: Program.<<Main>$>g__PrintReceipt|0_9() at .../StackTraces/Program.cs:9 #4: Program.<Main…}}

Backtrace shows the same chain as the stack trace: two lines inside .NET, then PriceOf, PrintReceipt, and the main code. We’re paused inside .NET’s code, where our variables aren’t visible. Frame two moves to PriceOf, our own method. Now item is cake. And the menu dictionary has a count of one: it only contains coffee. The cause is clear in seconds. In VS Code, the Breakpoints panel, in Run and Debug, has options for this, such as breaking on all exceptions. And clicking a line in the Call Stack panel is the same as the frame command: it shows that method’s variables.

</details>
