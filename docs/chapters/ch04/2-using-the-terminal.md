---
chapter: 4
lesson: 2
---

# Using the terminal

## The terminal {: data-t="823" }

### What is the terminal?

{{picture 04-011-0 | What is the terminal? The terminal lets you talk to your computer by typing. You type a command, press Enter, and the computer replies in text.}}

You’ve already typed two commands. Now let’s understand the terminal properly, because you’ll use it every single day as a developer. The terminal is a program that lets you talk to your computer by typing, instead of clicking. It’s also called the command line, the console, or the shell. These words have slightly different technical meanings, but in everyday conversation, developers use them almost interchangeably. The idea is a simple conversation. You type a command.

You press enter. The computer does it, and replies in text. Then it waits for your next command. Every graphical app you use, with its windows and buttons, is really doing the same kind of thing behind the scenes.

### Why do developers use the terminal?

{{picture 04-012-0 | Why do developers use the terminal? Precise Fast; A command does exactly one clear thing. One line can do what would take many No hunting through menus. clicks. Repeatable Often the only way; Commands can be saved and run again, or Many developer tools, like dotnet and git, shared with your team. are mainly used by typing.}}

Why would anyone type commands, when we have mice and windows? Four reasons. It’s precise. A command does exactly one clear thing. There’s no hunting through menus, and no guessing which button to press. It’s fast. One line can do what would take many clicks. It’s repeatable. Commands can be written down, run again later, or shared with your team, and they’ll do exactly the same thing every time. Instructions in this course are given as commands for exactly this reason: they’re the same for everyone.

And it’s often the only way. Many developer tools, including dotnet and git, are mainly used by typing commands. So learning the terminal isn’t optional. The good news is that you only need a handful of commands to be productive.

### Opening a terminal

{{picture 04-013-0 | Opening a terminal. On How to open it What it's called; Right-click the Start button > Terminal (or Windows Terminal, running Windows 11 search "Terminal") PowerShell macOS Cmd + Space, type "Terminal", press Return Terminal, running zsh Ubuntu Linux Ctrl + Alt + T Terminal, running bash; Any of them Inside VS Code: View > Terminal The integrated terminal}}

Here’s how to open a terminal on each system. On Windows 11 right-click the start button and choose Terminal, or search for Terminal. It opens Windows Terminal, which runs a shell called PowerShell. On a Mac, press Command and Space, type Terminal, and press return. The Mac’s shell is called zsh. On Ubuntu Linux, press Control, Alt, and T together. Linux usually uses a shell called bash. And once you’ve installed Visual Studio Code, you can open a terminal right inside it, from the View menu.

You’ll use that one most of the time. The different shells, PowerShell, zsh, and bash, have small differences, but the commands in this course work in all of them, and I’ll point out any differences that matter.

### Files in the terminal and in your file manager are the same files

{{picture 04-014-0 | Files in the terminal and in your file manager are the same files. File manager Terminal; File Explorer, Finder, Files PowerShell, zsh, bash; click to open a folder cd folder; Drag to move file mv file folder/; Right-click > New folder mkdir folder; Make a folder in the terminal, and it appears in File Explorer or Finder straight away. Two views of one filing cabinet.}}

Here’s something that reassures many beginners. The terminal doesn’t have its own secret set of files. It works on exactly the same files and folders you see in File Explorer, Finder, or your Linux file manager. In your file manager, you click to open a folder, drag to move a file, and right-click to make a new folder. In the terminal, you do the same things by typing: cd to open a folder, MV to move a file, and MKDIR to make a new folder. Make a folder in the terminal, and it appears in your file manager straight away. They’re simply two different views of the same filing cabinet. While you’re learning, it’s a great idea to keep both open side by side, and watch your commands take effect.

### Reading the prompt

{{picture 04-015-0 | Reading the prompt. What you see when a terminal opens; Windows (PowerShell): PS C:\Users\Ana>; macOS (zsh): ana@MacBook ~ %; Linux (bash):}}

When a terminal opens, it shows a prompt, a short piece of text that means: I’m ready, type a command. Prompts look slightly different on each system, but they share a useful feature. On Windows, the prompt starts with PS, for PowerShell, then shows the folder you’re currently in: C colon, Users, Ana. Then a greater-than sign, and that’s where you type. On a Mac, you’ll see your username, your computer’s name, a tilde symbol, and a percent sign.

The tilde is shorthand for your home folder. On Linux, it’s similar: user, at, computer name, colon, tilde, and a dollar sign. Notice that every prompt tells you where you are, which folder you’re in right now. That matters, because commands act on the current folder. In the course’s demonstrations, the prompt is shortened to a simple dollar sign. You never type the prompt itself, only what comes after it.

### Windows: PowerShell or Command Prompt?

{{picture 04-016-0 | Windows: PowerShell or Command Prompt? PowerShell Command Prompt (cmd); Use this one Older; avoid for this course; Modern and powerful From the 1980s DOS era; Understands Is, cat, cp, mv, rm, pwd Uses dir, type, copy, move, del; The default in Windows Terminal Many course commands won't work; Prompt starts with PS Prompt has no PS; If your prompt doesn't start with PS, open a new PowerShell tab: click the arrow next to the + in Windows Terminal.}}

Windows users, one important detail. Windows has two different shells, and they understand different commands. PowerShell is the modern one, and it’s the one to use for this course. It understands the commands we use, like LS, cat, CP, MV, RM, and PWD. It’s the default in Windows Terminal, and its prompt starts with the letters PS. Command Prompt, sometimes called cmd, is much older, dating back to the DOS era of the 19 eighties.

It uses different commands, like dir, type, copy, and del, so many commands in this course won’t work there. So check your prompt. If it doesn’t start with PS, you’re probably in Command Prompt. In Windows Terminal, click the small arrow next to the plus button, and open a PowerShell tab instead. Dotnet and git work in both shells, but the file commands don’t.

### The commands you need first

{{picture 04-017-0 | The commands you need first. Command Means Example; pwd Print working directory: where am pwd; Is List what's in this folder Is; cd Change directory: go into a folder cd projects Go up one level, to the parent folder cd.. mkdir Make a new folder mkdir projects; clear the screen (cls also works on; Windows) clear; clear}}

Here are the first six commands you need. You met some of them in Chapter 1. These work in PowerShell, zsh, and bash. PWD, print working directory. It answers: where am I? LS, list. It shows what’s in the current folder. CD, change directory. Cd projects moves you into the projects folder. Cd, space, dot dot. Two dots mean the parent folder, the one above. So this goes up one level. MKDIR, make directory. It creates a new folder.

And clear, which clears the screen when it gets cluttered. On Windows, cls also works. That’s it. With these six, you can move around your computer confidently.

### Moving around: a real session

{{picture 04-018-0 | Moving around: a real session. Terminal - real output (Linux); $ pwd; /home/student; $ mkdir projects; $ cd projects/HelloDotnet; $ pwd; /home/student/projects/HelloDotnet; $ pwd; /home/student/projects}}

Let’s watch these commands in a real session. A few steps were run in a different order when this was recorded, but every output shown is real. Start: where am I? `/home/student`, the home folder. Make a folder called projects. Nothing is printed. In the terminal, silence usually means success. Change directory into projects, slash, HelloDotnet, a folder we’ll create later in this chapter. You can go down several levels at once by joining folder names with slashes. Where am I now? `/home/student/projects/HelLoDotnet`.

The prompt and PWD always agree. Now cd .., up one level. And PWD confirms we’re back in projects. You can always find your way by asking PWD, and listing with LS.

### Absolute and relative paths

{{picture 04-019-0 | Absolute and relative paths. Absolute path Relative path; The full address, from the top Directions from where you are now; /home/student/projects projects/HelloDotnet C:\Users\Ana\projects (the folder above) Works from anywhere (this folder); (your home folder); Like a full postal address vs. "two doors down from here".}}

You’ll see two kinds of path. This distinction will save you a lot of confusion. An absolute path is the full address, starting from the very top: `/home/student/projects`, or on Windows, C:\ Users, and so on. It works from anywhere, because it doesn’t depend on where you are. A relative path gives directions from where you are now. `projects/HelloDotnet` means: from here, go into projects, then HelloDotnet. Some symbols are useful here. Two dots (`..`) mean the folder above.

A single dot means this folder. And tilde means your home folder. It’s like the difference between a full postal address, and saying two doors down from here. Both are useful. But a relative path only works if you start from the right place, which is why checking where you are, with PWD, is such a good habit.

### Four tricks that save hours

{{picture 04-020-0 | Four tricks that save hours. Start typing a folder name, press Tab, and the terminal completes it; Brings back your previous commands, so you don't retype them; Stops a running program (for example, your web server); Folder names with spaces need quotes: cd "My Projects"}}

Four small tricks that will save you hours. Tab completion. Start typing a file or folder name, press the tab key, and the terminal completes it for you. It’s faster, and it prevents spelling mistakes. The up arrow brings back your previous commands, one at a time, so you can run them again without retyping. Control and C stops a running program. When you start a web server later in the course, it keeps running until you press control C.

And quotes. If a folder name contains spaces, put it in quotes, like cd, quote, My Projects, quote. Even better, avoid spaces in folder names for code projects altogether. Developers use dashes, or join words together, like `my-course`.

### Names: capital letters, spaces and hidden files

{{picture 04-021-0 | Names: capital letters, spaces and hidden files. Terminal - real output (Linux); $ cat Notes.txt; cat: Notes.txt: No such file or directory; $ ls -a; .git; .gitignore; HeLLoDotnet.csproj; Program.cs`: Safe names for code: lowercase or CamelCase, no spaces, letters, digits, - and _ only.}}

Three things about names that catch beginners out. First, capital letters. On Linux, file names are case sensitive. The file is called `Notes.txt`, with a small n. Ask for Notes with a capital N, and Linux says: no such file or directory. Windows and mac OS usually ignore case, but the servers that host web applications are very often Linux. A web app that works on your laptop can break on the server because of one capital letter.

So be consistent from the start. Second, hidden files. Names that start with a dot, like `.git` and `.gitignore`, are hidden by default. Plain LS doesn’t show them. LS, dash A, shows all files, including hidden ones. Here, inside HelloDotnet, you can see the `.git` folder where Git keeps its history, and the `.gitignore` file. The single dot and double dot entries are this folder and its parent. On Windows PowerShell, use LS, dash Force, to see hidden items.

And third, safe names for code. Use letters, digits, dashes, and underscores. No spaces, and no other symbols. Many developers use lowercase with dashes, like `my-course`, or capitalised words joined together, like HelloDotnet, which is called Pascal case.

### How does the terminal find a command? The PATH

{{picture 04-022-0 | How does the terminal find a command? The PATH. You type Search the PATH Found it! a list of folders, checked in e.g. C:\Program; order Files\dotnet\dotnet.exe; Installers add their folder to PATH. Terminals read PATH when they open, which is why a new terminal is needed after installing.}}

Here’s a question that explains the most common installation problem. When you type dotnet, how does the terminal know where the dotnet program is? You type a command name. The terminal looks through a list of folders called the PATH, one by one, in order, looking for a program with that name. PATH is an environment variable: a setting that programs can read, kept by the operating system. When it finds a match, it runs it. On Windows, that’s usually C colon, Program Files, dotnet, `dotnet.exe`. On the Linux machine used for this course, a command called which shows that dotnet lives in `/user/bin`. Installers add their own folder to the PATH.

But a terminal reads the PATH only when it opens. That’s exactly why a terminal that was already open says command not found, and why opening a new terminal fixes it. Now you know not just the fix, but the reason.

### Creating, copying, moving and deleting files

{{picture 04-023-0 | Creating, copying, moving and deleting files. Task Linux Windows PowerShell; Create an empty file touch notes.txt notes.txt Write text into a file echo "Hi" > notes.txt echo "Hi" > notes.txt Show file cat notes.txt cat notes.txt; Copy cp notes.txt backup.txt cp notes.txt backup.txt Move or rename mv notes.txt old.txt mv notes.txt old.txt Delete (careful!) rm old.txt rm old.txt; Files deleted with rm do NOT go to the Recycle Bin or Trash. Double-check before pressing Enter.}}

Here’s how to work with files. Most commands are the same on every system, with one exception. To create an empty file, Mac and Linux use touch. In PowerShell, use `New-Item`. To write a line of text into a file, echo, the text in quotes, a greater-than sign, and the file name. That works everywhere. Cat shows a file’s contents. CP copies a file. MV moves a file, or renames it. Renaming is just moving a file to a new name in the same folder.

And RM removes, which means deletes, a file. A serious warning about that last one. Files deleted with RM do not go to the recycle bin or the trash. They’re gone. So always double-check the file name, and the folder you’re in, before pressing enter on an RM command.

### Practice session: working with files

{{picture 04-024-0 | Practice session: working with files. Text in a terminal window. The text of the lesson describes it.}}

Let’s see those file commands in a real session. Everything here was actually run. Create a practice folder, and go into it. Write a line of text into a new file called `notes.txt`, using echo and the greater-than sign. The greater-than sign means: send the output into this file, instead of the screen. Cat shows the file’s contents. There’s our sentence. Copy the file to `backup.txt`, and list the folder. Two files now. Rename the backup to `old-notes.txt`, using move, and list again. Same two files, but one has a new name.

And finally, remove old dash notes, and list. Only `notes.txt` remains. Try this exact sequence yourself, in a practice folder. Doing it with your own hands is the fastest way to get comfortable.

### Getting help from the terminal

{{picture 04-025-0 | Getting help from the terminal. Terminal real output (first rows); $ dotnet new List; TempLate Name Short Name Language Tags; ASP.NET Core Empty web Web/Empty; ASP.NET Core Web API webapi [C#] Web/Web API/API; ASP.NET Core Web App (Razor Pages) webapp,razor [C#] Web/MVC/Razor Pages; Blazor Web App blazor [C#]; Console App console Common/Console; dotnet gitignore file gitignore Config; xUnit Test Project xunit Test/xUnit; Most commands explain themselves: dotnet --help, dotnet new --help, git --help}}

Here’s a habit that will serve you for your whole career: when you’re not sure how a command works, ask the command itself. For example, dotnet new list shows every project template the SDK knows about. This is a real, shortened version of its output, with some rows and a little column space removed so it fits here. Look at the short names. Console, which you’re about to use. Webapp, the Razor Pages template you’ll use for TaskFlow in Chapter 17. Webapi, for Chapter 26.

And xUnit, a test project, for Chapter 28. There’s even one called gitignore, which will come in handy very soon. And almost every command explains itself if you add `--help`. Dotnet `--help`, git `--help`, and so on. Reading help output is a skill, and it gets easier with practice.

### Your course folder structure

{{picture 04-026-0 | Your course folder structure. A good Layout for this course; projects/ (in your home folder); practice/ SmaLl experiments and exercises; HeLLoDotnet/ today's first app}}

Let’s agree on a simple folder layout for the course, so your work stays organised. Make a folder called projects in your home folder. Inside it, a practice folder, for small experiments and exercises from each chapter. A HelloDotnet folder, for the first app you’ll create in a few minutes. Actually, dotnet will create this folder for you. And later, from Chapter 17, a TaskFlow folder for the main course project. Keeping things organised like this from day one will make your life much easier. Professional developers keep every project in its own folder, and so will you.
