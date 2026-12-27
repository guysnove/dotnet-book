---
chapter: 4
lesson: 3
---

# VS Code and your first app

## Visual Studio Code {: data-t="1858" }

### Visual Studio Code: your workbench

> **Visual Studio Code is a free code editor that works on Windows, macOS and Linux.**
>
> Don’t confuse it with “Visual Studio”, a different and larger program for Windows.

Next, the editor: Visual Studio Code. Visual Studio Code is a free code editor from Microsoft that works on Windows, macOS, and Linux. It’s one of the most popular editors in the world, used for almost every programming language. You could write code in a plain text editor like Notepad, but a code editor colours your code, spots mistakes as you type, suggests what to type next, and runs your program, all in one window. Be careful with the name.

There’s a different, much larger program called just Visual Studio, without the word Code. It’s a powerful tool, but it’s heavier, and mainly for Windows. This book uses Visual Studio Code, because it’s lightweight, and the same on every system.

### Installing Visual Studio Code

- **First, download it:** go to code.visualstudio.com and click the download button for your system.
- **Windows:** run the installer. Tick “Add to PATH” (it is usually ticked already). Or run `winget install Microsoft.VisualStudioCode`.
- **macOS:** open the download, and drag Visual Studio Code into Applications.
- **Linux:** download the .deb file for Ubuntu and open it, or use your software store.

Installing it is straightforward. Go to `code.visualstudio.com`. The website usually detects your system and offers the right download button. On Windows, run the installer, and accept the defaults. Make sure the option called add to PATH is ticked. It usually is. That lets you open VS Code from the terminal by typing `code`. On a Mac, open the downloaded file, and drag Visual Studio Code into your Applications folder. On Ubuntu Linux, download the file ending in `.deb`, and open it to install, or find Visual Studio Code in your software store. And on Windows, the winget package manager works here too: `winget install Microsoft.VisualStudioCode`.

### A first look around VS Code

{{picture 04-029-0 | A simplified illustration of the VS Code window. On the far left are the icons of the activity bar. Next to it is the Explorer, with the files bin, obj, .gitignore, HelloDotnet.csproj and Program.cs. The large area is the editor, with Program.cs open. Below it is the terminal, where dotnet run printed two lines. The blue status bar is at the bottom.}}

Let’s take a tour of the VS Code window. What you see here is a simplified illustration, not a screenshot, so the exact colours and icons on your screen will be a little different. But the layout is the same. On the far left is the activity bar: a column of icons that switch between views, such as your files, search, source control for Git, and extensions. Next to it is the explorer, showing the files and folders of the project you’ve opened. Click a file to open it.

The big area is the editor, where you read and write code. Each open file gets a tab along the top, just like a web browser. Below the editor is the integrated terminal: a real terminal, already in your project’s folder. You can open it from the View menu, or with the keyboard shortcut Control and the backtick key, which is usually just under Escape. And along the bottom, the status bar shows useful information, such as your `git branch` and the language of the current file.

### Install the C# Dev Kit extension

1. **Open Extensions:** click the Extensions icon in the activity bar (or press Ctrl + Shift + X; on a Mac, Cmd + Shift + X).
2. **Search:** type C# Dev Kit.
3. **Install:** choose “C# Dev Kit” by Microsoft and click Install. It also installs the C# extension.
4. **Check:** open any `.cs` file. The code should be coloured, with suggestions as you type.

Extensions add abilities to VS Code. The C# Dev Kit is free for individuals, students and open-source work.

Out of the box, VS Code doesn’t fully understand C#. We add that ability with an extension, a plug-in that adds features to the editor. Click the extensions icon in the activity bar. It looks like four small squares. Or press Control, Shift, and X. On a Mac, Command, Shift, and X. In the search box, type C# Dev Kit. Choose the one called C# Dev Kit, published by Microsoft, and click install. Check the publisher, because there are many extensions with similar names. Installing the Dev Kit also installs the basic C# extension it depends on. To check it worked, open any file ending in `.cs`.

The code should be coloured, and as you type, VS Code should offer suggestions. We’ll try it in a moment. The C# Dev Kit is free for individuals, students, and open source work. Large companies need a Visual Studio subscription for it, but that doesn’t affect you while learning.

### Three settings that help beginners

1. **Auto Save:** choose File, then Auto Save. Your changes are saved automatically.
2. **Open a folder:** always open the project’s folder (File, then Open Folder), not a single file.
3. **Zoom:** Ctrl and = makes the text bigger, and Ctrl and - makes it smaller. On a Mac, use Cmd.

Three small settings and habits that help a lot when you’re starting out. Turn on auto save, from the File menu. Then your changes are saved automatically. Forgetting to save, and then wondering why your program didn’t change, is one of the most common beginner mistakes. An unsaved file shows a small dot on its tab. Always open the project’s folder, using File, Open Folder, rather than opening a single file. VS Code understands your project much better when it can see the whole folder. From a terminal that’s already in the folder, you can also type `code .`, where the dot means this folder.

And zoom. Control with `=` makes everything bigger, and Control with `-` makes it smaller. On a Mac, use Command. Make the text comfortable to read. There’s no prize for squinting.

### Keyboard shortcuts worth learning first

| Action | Windows and Linux | macOS |
| --- | --- | --- |
| Command Palette: find any command | Ctrl + Shift + P | Cmd + Shift + P |
| Quick Open: jump to a file by name | Ctrl + P | Cmd + P |
| Save | Ctrl + S | Cmd + S |
| Comment or uncomment a line | Ctrl + / | Cmd + / |
| Show or hide the terminal | Ctrl + backtick | Ctrl + backtick |
| Start running (with the debugger) | F5 | F5 |

VS Code has hundreds of keyboard shortcuts. You don’t need most of them. Here are six worth learning first. The command palette: Ctrl + Shift + P, or Command + Shift + P on a Mac. It’s a search box for every command in VS Code. If you forget where something is, search for it here. Quick open: Ctrl + P. Type part of a file’s name, and jump straight to it. In big projects, this saves a lot of clicking. Save: Ctrl + S. Comment or uncomment a line: Ctrl + `/`.

It adds or removes the two slashes at the start of the line. Very handy when experimenting. Show or hide the terminal: Ctrl and the backtick key, on every system. And F5 starts running your program with the debugger, a tool that lets you pause your program and look inside it while it runs. You’ll learn to use it properly in Chapter 10.

### First-time quirks, and making VS Code yours

| What you meet | What to do |
| --- | --- |
| macOS warns: “Downloaded from the internet. Are you sure?” | choose Open; it’s a one-time safety check |
| “Do you trust the authors of the files in this folder?” | choose Yes for your own projects |
| You want other colours | Command Palette, then “Color Theme”: choose light or dark |
| The text is too small | Settings (Ctrl + comma), then search “font size” |

A few things you’ll meet the first time you use VS Code, and a couple of ways to make it comfortable. On a Mac, the first time you open VS Code, macOS may warn that it was downloaded from the internet, and ask if you’re sure. Choose open. It’s a one-time safety check for any new app. When you open a folder, VS Code may ask: do you trust the authors of the files in this folder?

For your own projects, choose yes. For code downloaded from strangers, choosing no is a sensible safety feature, because some extensions can run code from a project. To change the colours, open the command palette and search for colour theme. Pick light or dark, whichever is easier on your eyes. The pictures in this book show a dark editor, but there’s no right answer. And to change the editor’s font size permanently, open settings with Ctrl and the comma key, and search for font size. A comfortable editor makes long study sessions much more pleasant.

### How VS Code helps you write C#

- **Colours:** keywords, text and numbers are coloured, so code is easier to read.
- **Suggestions:** type `Console.` and a list of options appears (IntelliSense).
- **Squiggles:** a red underline is an error; hover to read why. Yellow or green is a warning.

The Problems panel (View, then Problems) lists every error and warning in your project.

Once the C# Dev Kit is installed, VS Code helps you in three big ways, even before you run anything. Colours. Different kinds of words are coloured differently: keywords, text in quotes, numbers, and names. This is called syntax highlighting, and it makes code much easier to read. It also helps you spot mistakes, like a missing quote, because the colours suddenly look wrong. Suggestions. Type Console followed by a dot, and a list appears, showing everything you could type next, with short descriptions. Microsoft calls this IntelliSense. It’s like autocomplete on your phone, but for code. Press tab or enter to accept a suggestion.

And squiggles. A red wavy underline means the editor has found an error. Hover your mouse over it, and a message explains what’s wrong. Yellow or green underlines are warnings: not errors, but worth a look. And the problems panel, from the View menu, lists every error and warning in your whole project in one place. Get into the habit of keeping it at zero.

## Your first .NET app {: data-t="2426" }

### Create a new console app

```text
$ cd projects
$ dotnet new console -o HelloDotnet
The template "Console App" was created successfully.

Processing post-creation actions...
Restoring /home/student/projects/HelloDotnet/HelloDotnet.csproj:
  Determining projects to restore...
  Restored /home/student/projects/HelloDotnet/HelloDotnet.csproj (in 217 ms).
Restore succeeded.
$ cd HelloDotnet
$ ls
HelloDotnet.csproj
Program.cs
obj
```

Now the exciting part. Let’s create your first .NET application. In your terminal, go into your projects folder: `cd projects`. Now type: `dotnet new console -o HelloDotnet`. Let’s break that down. `dotnet` is the SDK’s command. `new` means: create a new project. `console` is the template, the starting point: a console app, a program that runs in the terminal, with no windows or web pages. And `-o HelloDotnet` means: put the output in a new folder called HelloDotnet.

The SDK replies that the template was created successfully, and that it restored the project, which means it prepared everything the project needs. Move into the new folder. And list what’s inside. Three things: a file called `HelloDotnet.csproj`, a file called `Program.cs`, and a folder called `obj`. Let’s look at what each one is.

### Program.cs: your program

```csharp
// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
```

`Program.cs` is your program: C# source code. The template created a tiny one, just two lines. The first line is a comment, a note for humans, pointing to a web page with more information. And the second line is the whole program: `Console.WriteLine("Hello, World!");`. It writes the words Hello, World! in the terminal. Writing hello world is a tradition going back decades. It’s the first program almost every programmer writes, in almost every language. Today, you join that tradition.

### HelloDotnet.csproj: the project file

{{code 04/HelloDotnet/HelloDotnet.csproj 1-10}}

The file ending in `.csproj` is the project file. It describes the project to the .NET SDK. You’ll rarely edit it by hand, but it’s good to know what it says. `OutputType`, set to `Exe`, means this project produces a program you can run. `TargetFramework`, set to `net10.0`, means this program is built for .NET 10. `ImplicitUsings`, set to `enable`, saves you from writing some common lines at the top of every file. And `Nullable`, set to `enable`, turns on extra safety checks that help catch a common kind of bug.

You’ll learn about both later. As for the obj folder, and the bin folder that will appear soon: they hold files the SDK generates while building your program. You never edit them, and you never need to save them, because they can always be recreated.

### Run it!

```text
$ dotnet run
Hello, World!
```

Now, the moment of truth. Inside the HelloDotnet folder, type `dotnet run`, and press enter. And there it is: Hello, World! Your computer just built a C# program from source code, and ran it. Behind the scenes, `dotnet run` first built the program, translating your C# into a form the .NET runtime can execute, just as we described in Chapter 1, and then ran it. Congratulations. You are now officially someone who has written and run a .NET program.

### What dotnet run does, step by step

{{picture 04-039-0 | Four steps. 1, restore: gather what the project needs. 2, compile: check and translate the C#. 3, write HelloDotnet.dll in the bin folder. 4, run: the runtime executes it.}}

It’s worth understanding what `dotnet run` did, behind that one line of output. Four steps. One, restore: make sure everything the project depends on is available. Two, compile: check your C# for errors, and translate it. If there’s a mistake, it stops here, and tells you where. Three, write the result: a file called `HelloDotnet.dll`, in the bin folder. That’s why the bin folder appears after your first run. And four, run: the .NET runtime loads that file, and executes it, starting at the first line of `Program.cs`. All of that happened in a second or two. And it happens every time you type `dotnet run`, so you always run the latest version of your code.

### Change it, and run it again

{{code 04/HelloDotnet/Program.cs 1-3}}

{{output 04/HelloDotnet}}

Let’s make it yours. Open the HelloDotnet folder in VS Code, open `Program.cs`, and edit it. Here, the comment now says my first .NET program, and there’s a new line that writes a second sentence. Put your own name in. Notice the details on the new line: Console, a dot, WriteLine, an opening bracket, the text in double quotes, a closing bracket, and a semicolon at the end. C# is fussy about these details, and you’ll learn exactly why in Chapter 5. Save the file, unless auto save is on, and run `dotnet run` again, in VS Code’s terminal. Both lines appear, in order, top to bottom. You changed the instructions, and the computer followed the new ones. That’s programming.

### Building without running: dotnet build

```text
$ dotnet build
  Determining projects to restore...
  Restored /home/student/projects/HelloDotnet/HelloDotnet.csproj (in 167 ms).
  HelloDotnet -> /home/student/projects/HelloDotnet/bin/Debug/net10.0/HelloDotnet.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.58
```

There’s a related command you’ll use often: `dotnet build`. It builds your program, checking it for errors, without running it. Look at the output. It restored the project, and then produced a file called `HelloDotnet.dll`, inside `bin/Debug/net10.0`. That DLL file is your built program, ready for the .NET runtime. Then it reports: build succeeded, with zero warnings and zero errors. When you make a mistake in your code, this is where the SDK will tell you, with the file name and line number of the problem. You’ll practise reading those messages in Chapter 5.

### dotnet watch: re-run automatically when you save

```text
$ dotnet watch run
dotnet watch  Hot reload enabled. For a list of supported edits, see https://aka.ms/dotnet/hot-reload.
dotnet watch  Press Ctrl+R to restart.
dotnet watch  Building /home/student/projects/HelloDotnet/HelloDotnet.csproj ...
dotnet watch  Build succeeded: /home/student/projects/HelloDotnet/HelloDotnet.csproj
Hello, World!
My name is Ana and I'm learning C#.
dotnet watch  [HelloDotnet (net10.0)] Exited
dotnet watch  Waiting for a file to change before restarting ...
```

Stop watching with Ctrl + C. You’ll use `dotnet watch` a lot with web apps, from Chapter 17.

Typing `dotnet run` after every change gets repetitive. There’s a helpful alternative: `dotnet watch`. `dotnet watch run` builds and runs your program, just like `dotnet run`. Our program printed its two lines and finished. But look at the last line: waiting for a file to change before restarting. `dotnet watch` keeps watching your project. Each time you save a change, it rebuilds and runs again, automatically. In the real terminal, these lines also have small coloured icons, which I’ve removed here so they display clearly. To stop watching, press Ctrl + C. `dotnet watch` really shines with web applications, where it can even update a running web page as you edit. You’ll use it a lot from Chapter 17.

### Tip: use two terminals

- **Terminal 1, the running app:** `dotnet watch run` keeps your program (later, your web server) running here.
- **Terminal 2, everything else:** `git status`, `git commit`, `ls` and so on, without stopping the app.

In VS Code, click + in the terminal panel to open another terminal. Switch between them in the list on the right.

A small tip that makes life easier, especially once you’re building web applications. Use one terminal for your running app. When you start `dotnet watch run`, or later, a web server, that terminal is busy until you stop it. And use a second terminal for everything else: Git commands, listing files, and so on, without stopping your app. In VS Code, click the plus button in the terminal panel to open another terminal. They’re listed on the right of the panel, and you can click to switch between them.

### Two error messages you’ll probably see

```text
$ dotnet run
Couldn't find a project to run. Ensure a project exists in /home/student/projects,
or pass the path to the project using --project.
$ dotnt --version
bash: line 1: dotnt: command not found
```

Error messages are not your enemy. They’re the computer trying to help you. Here are two you’ll almost certainly see, and they’re both real. First: `dotnet run`, typed in the wrong folder, here, in projects instead of `projects/HelloDotnet`. The message says: couldn’t find a project to run, ensure a project exists in `/home/student/projects`. Read it carefully, and it tells you exactly what’s wrong. You’re in the wrong folder. Fix: cd into the project folder, and try again.

Second: a typing mistake, `dotnt` instead of `dotnet`. The shell says: command not found. Fix: check your spelling. On Windows, PowerShell says something similar: the term is not recognized as a name of a cmdlet, function, script file, or executable program. If you see that for dotnet even when you’ve spelled it correctly, it usually means the terminal was opened before the SDK was installed. Close it, and open a new one.

### Reading a compiler error

```text
$ dotnet build
  Determining projects to restore...
  All projects are up-to-date for restore.
/home/student/projects/Oops/Program.cs(1,27): error CS1002: ; expected
Build FAILED.
    0 Warning(s)
    1 Error(s)
```

Here’s one more error, a very common one, and it’s worth learning to read it now. In a small project called Oops, I deliberately left out the semicolon at the end of the first line, and ran `dotnet build`. This is the real output, with the project path at the end of the error line removed to make it fit. Read the error line from left to right. First, the file: `Program.cs`. Then, in brackets, `(1,27)`: line 1, column 27. That’s exactly where the semicolon should be.

Then error CS1002, the error’s code number, which you can search for online. And finally the message: semicolon expected. The compiler is telling you exactly what’s missing, and exactly where. Then: build failed, one error. Add the semicolon, build again, and it succeeds. Every compiler error has this same shape: file, line, column, code, message. You’ll see many of them, and in Chapter 5, you’ll practise fixing them on purpose.

{{ask ch4-error}}
