---
chapter: 5
lesson: 5
---

# Two styles of program

## Command-line arguments {: data-t="3712" }

### Another kind of input: arguments

{{code 05/ArgsDemo/Program.cs 1-6}}

There’s one more way to give a program input: typing words after the command that starts it. These words are called command-line arguments. You’ve already used plenty of them. In dotnet new console, the words new and console are arguments to the dotnet program. In your own program, the arguments arrive in a ready-made variable called args. Args is an array, which is a numbered list of strings. `args.Length` is how many there are. And args, square bracket, zero, is the first one. Programmers count from zero, so the first item in a list is number zero, the second is number one, and so on.

You’ll learn much more about arrays in Chapter 9. The word if, and the curly braces, make line 5 run only when there’s at least one argument. That’s a decision, and decisions are the topic of Chapter 7. I’ve included it here because, as you saw a few minutes ago, asking for args zero when there are no arguments crashes the program. This line protects against that.

### Passing arguments with dotnet run --

{{picture 05-051-0 | Passing arguments with dotnet run --. Terminal real output; $ dotnet run; You gave me 0 argument(s). $ dotnet run -- Ana Lisbon; You gave me 0 argument(s). The first one is: Ana; dotnet run -- "Ana Lisbon"; You gave me 0 argument(s). The first one is: Ana Lisbon}}

Here’s ArgsDemo running for real. With no arguments, it says: you gave me zero arguments. And it doesn’t crash, thanks to that if. To pass arguments to your own program through dotnet run, you type two dashes, and then the arguments. The two dashes mean: everything after this is for my program, not for dotnet. So `dotnet run -- Ana Lisbon` gives two arguments. Spaces separate them. And the first one is Ana. If you want a space inside a single argument, use quotes. `dotnet run -- "Ana Lisbon"` gives just one argument, and it’s Ana Lisbon, the whole thing. That’s the same rule you learned for folder names with spaces in Chapter 4.

### Console input today, web input soon

{{picture 05-052-0 | Console input today, web input soon. Console app (now) Web app (from Chapter 17); the user types in a terminal the user uses a browser; Questions: Console.ReadLine() A form the user fills in; Words after the command: args Values in the URL, like 7name=Ana; Answer: Console.WriteLine(...) Answer: an HTML page or JSON; Same idea: input > processing > output. Only the doors in and out change.}}

You might be wondering what any of this has to do with web applications. The answer is: almost everything. In a console app, input arrives in two ways: answers to questions, through ReadLine, and words after the command, through args. And the output is text, written with WriteLine. In a web app, which you’ll start building in Chapter 17 input arrives from a form the user fills in, or from values in the URL, like `?name=Ana`, which you saw in Chapter 2.

And the output is a web page, or data in JSON format. But the middle part, the processing, is written in exactly the same C#, with the same strings, variables, and interpolation. Only the doors in and out change. That’s why we’re learning with console apps first. They let you focus on the language itself, without the extra complexity of browsers and servers.

## Two styles of program {: data-t="3918" }

### Top-level statements and the classic Main method

{{code 05/ClassicMain/Program.cs 1-10}}

{{output 05/ClassicMain}}

Before the case study, there’s one thing you must know about, because you’ll meet it in books, tutorials, and older projects. The programs in this chapter use top-level statements. You just write statements in `Program.cs`, and they run, top to bottom. This has been possible since C# nine, and it’s what dotnet new console gives you. Before that, every C# program needed the structure you see here. I created a project called ClassicMain with exactly this code.

Line 2 is a namespace, which is like a family name for your code. Line 4 declares a class, called Program. The curly braces on lines 5 and 10 mark where the class begins and ends. And inside the class, a method called Main, which is where the program starts. Its own curly braces contain the statements. Your statements went in here, on line 8. It runs perfectly in .NET 10 and prints Hello from Main.

Here’s the interesting part. The two styles produce the same thing. With top-level statements, the compiler quietly writes the class and the Main method for you, and puts your statements inside. You actually saw evidence of this earlier. Remember the crash message, which said: at Program dot, angle bracket, Main, angle bracket, dollar? That’s the name of the Main method the compiler generated for our top-level statements. So if you see the classic style somewhere, don’t be confused. It’s the same program, written the long way.

### Why Console works without “using System;”

{{picture 05-054-0 | Why Console works without “using System;”. What you'll see at the top of older files; System; Console.WriteLine("!"); // In the project file; <ImplicitUsings>enable</ImplicitUsings>; // adds using System; and a few others for you.}}

One more thing you’ll see in older code, and you might as well understand it now. Many C# files start with lines like using System, semicolon. Dot NET contains thousands of classes, so they’re organised into groups called namespaces, a bit like folders. Console lives in a namespace called System. A using line says: I want to use things from this namespace, without typing its name every time. Without it, you’d have to write System dot `Console.WriteLine`.

So why have our programs worked without it? Because of a setting in the project file, which you saw in Chapter 4: ImplicitUsings, enable. It quietly adds using System, and a handful of other common namespaces, to every file in the project. So you can just write Console. If you add using System yourself, nothing breaks. It’s simply not needed. Later in the course, you’ll add using lines for namespaces that aren’t included automatically, for example for the database tools in Chapter 23.

When VS Code shows that a name doesn’t exist, and you know you’ve spelled it correctly, a missing using line is often the reason. VS Code’s light bulb can add it for you.
