---
chapter: 1
lesson: 3
---

# Files, folders and programming

## Files and folders {: data-t="1781" }

### Files

> **A file is a named collection of information kept in storage.**
>
> A photo, a song, a document and a program are all files.

Let’s move on to files and folders. As a programmer, you will create, open, and organise files all day long, so it is worth understanding them well. A file is a named collection of information kept in storage. Remember, storage is the filing cabinet, and files are what we keep in it. A photo is a file. A song is a file. A document is a file. And, importantly for us, every program you write will be made of files too. Each file has a name, so you and the computer can find it again.

### Folders organise files into a tree

```text
Documents
├── my-course
│   ├── notes
│   │   └── chapter1.txt
│   └── code
│       └── Program.cs
└── photos
    └── holiday.jpg
```

If you saved hundreds of files in one place, it would quickly become a mess. So we organise them in folders. On some systems, folders are called directories. The two words mean the same thing. A folder can contain files, and it can also contain other folders. Here, the Documents folder contains two folders: my course, and photos. Inside my course, there’s a notes folder and a code folder. And inside those, we finally reach actual files: `chapter1.txt`, and `Program.cs`. Because each folder branches into more folders, this structure is called a tree. It’s like a family tree, or an upside-down real tree, with the main folder at the top. Programming projects are organised exactly like this, and in Chapter 17 you’ll see that a real web application is a tree of folders and files.

### A path is a file’s full address

| What to compare | Windows | macOS and Linux |
| --- | --- | --- |
| It uses | back-slashes and a drive letter | forward slashes, starting at `/` |
| Example | `C:\Users\Ana\Documents` | `/Users/ana/Documents` |
| Another one | `C:\Users\Ana\my-course\notes` | `/home/ana/my-course/notes` |

Read a path like directions: start at the top folder and go down one folder at a time.

Every file has an address that tells the computer exactly where to find it. This address is called a path. A path lists the folders you must go through, from the top, to reach the file. On Windows, paths start with a drive letter, usually C, and the folders are separated with back slashes. So a file might live at C, colon, back slash, Users, back slash, Ana, back slash, Documents, and so on. On mac OS and Linux, paths start with a single forward slash, which means the very top of the tree, and folders are separated with forward slashes. Don’t try to memorise the details. Just read a path like directions.

Start at the top folder, and go down one folder at a time until you reach the file. You will type paths often in the terminal, and you’ll see them in error messages, so being comfortable reading them is genuinely useful.

### File extensions tell you what kind of file it is

| Extension | Kind of file | Opened by |
| --- | --- | --- |
| `.txt` | plain text | any text editor |
| `.jpg`, `.png` | pictures | photo viewer, browser |
| `.mp4` | video | video player |
| `.pdf` | document | PDF reader |
| `.cs` | C# source code | code editor (VS Code) |
| `.html`, `.css`, `.js` | web page files | browser, code editor |
| `.json` | structured data | code editor, programs |

Look at a file name like `chapter1.txt`. The part after the final dot is called the file extension. It tells you, and the computer, what kind of file this is, and which program should open it. Dot TXT means plain text. Just letters, nothing fancy. Any text editor can open it. `.jpg` and `.png` are pictures. `.mp4` is video. In fact, the lesson version of this lesson is an MP4 file. Dot PDF is a document that looks the same on every computer.

Now the ones that matter for us. Dot CS is C# source code. You will write hundreds of these files during this course. `.html`, `.css`, and `.js` are the files that make up web pages. We will learn all three in Part Three of the course. `And.JSON` holds structured data. You’ll meet it when we connect web pages to servers.

### Two things beginners should know about extensions

- **They may be hidden:** Windows and macOS often hide extensions. Turn them on, because programmers need to see them. Windows: File Explorer, View, Show, File name extensions. macOS: Finder, Settings, Advanced.
- **Renaming is not converting:** changing `photo.jpg` to `photo.txt` only changes the label.

Two practical warnings about extensions. First, Windows and mac OS often hide extensions by default, so a file just looks like chapter one, with no `.txt`. As a programmer, you need to see them, because the difference between `Program.cs` and `Program.cs` dot TXT matters a lot. So please turn them on. Second, renaming a file does not convert it. If you rename `photo.jpg` to `photo.txt`, the picture inside is still a picture. You’ve only changed the label, and now the computer will try to open it with the wrong program. To really convert a file, you need a program that rewrites its contents.

Here is how to show extensions. On Windows 11, open File Explorer, click View, then Show, then tick File name extensions. On a Mac, open Finder, choose Settings, then Advanced, and tick Show all filename extensions.

### Demonstration: files and folders in the terminal

```text
$ pwd
/home/student
$ mkdir my-course
$ cd my-course
$ mkdir notes code
$ ls
code
notes
$ echo "Chapter 1: computers follow instructions" > notes/chapter1.txt
$ cat notes/chapter1.txt
Chapter 1: computers follow instructions
```

Let me show you what working with files looks like for a programmer. Instead of clicking with a mouse, we can type commands into a program called the terminal. Everything you see here was actually run on a Linux computer, and the output is real. You’ll install and use your own terminal in Chapter 4, so for now, just watch. The command PWD means print working directory. It answers the question: which folder am I in right now?

The answer is `/home/student`. MKDIR means make directory. So mkdir my course creates a new folder called my course. CD means change directory. It moves us into that new folder. Now we make two folders at once: notes, and code. LS means list. It shows what’s inside the current folder: our two new folders, code and notes. This next line uses the echo command to write a sentence into a brand new file called `chapter1.txt`, inside the notes folder.

And cat shows the contents of a file. There’s our sentence, safely stored. Notice that every action we took with a command could also be done with a mouse. The terminal is simply a faster, more precise way to give the computer instructions, which is why programmers use it so much.

### The same commands on Windows

| What it does | macOS and Linux | Windows (PowerShell) |
| --- | --- | --- |
| Where am I? | `pwd` | `pwd` |
| List the files | `ls` | `ls` or `dir` |
| Make a new folder | `mkdir notes` | `mkdir notes` |
| Go into a folder | `cd notes` | `cd notes` |
| Show a file | `cat file.txt` | `cat file.txt` |

If you use Windows, don’t worry. The modern Windows terminal, called PowerShell, understands these same common commands. PWD, LS, MKDIR, CD, and cat all work in PowerShell. Windows also has an older command called dir that lists files. There are a few small differences between systems, and I’ll point them out whenever they matter for what we’re doing.

## What programming means {: data-t="2244" }

### What is programming?

> **Programming is writing precise instructions for a computer to follow.**
>
> A set of these instructions is called a program.

We have now seen what a computer is, and how it follows instructions. That leads us straight to the question: what does programming actually mean? Programming is writing precise instructions for a computer to follow. A set of these instructions, put together to do a job, is called a program. And a person who writes programs is called a programmer, a developer, or a software engineer. We’ll talk about the differences between those words in a moment.

### Precision matters: making a cup of tea

**Vague. A person understands this:**

- Make a cup of tea

**Precise. A computer would need this:**

1. Fill the kettle with water
2. Switch the kettle on
3. Wait until the water boils
4. Put one tea bag in a cup
5. Pour the hot water into the cup
6. Wait 3 minutes, then remove the bag

Each step is small, clear, and in the right order. That’s the heart of programming.

Here’s a small thought experiment. Imagine giving instructions to someone who follows them exactly, word for word, with no common sense at all. Like a computer. If you say: make a cup of tea, a person knows what you mean. But a computer has no idea where to start. Where is the water? What is a kettle? How long should it boil? To a computer, you would need something more like this. Fill the kettle with water. Switch the kettle on. Wait until the water boils. Put one tea bag in a cup. Pour the hot water into the cup. Wait three minutes, then remove the bag. Each step is small, clear, and in the right order.

If you swap two steps, say, pouring the water before it boils, you get a bad result. That is the heart of programming: breaking a task into small, precise steps, and putting them in exactly the right order.

### Bugs

> **A bug is a mistake in a program’s instructions.**
>
> Finding and fixing bugs is called debugging. Every programmer does it, every day.

What happens when the instructions are wrong? A mistake in a program’s instructions is called a bug. Engineers were already calling faults bugs long ago, but there is a famous story: in 1947, people working on an early computer found a real moth stuck inside it, and taped it into their logbook as the first actual case of a bug being found. Finding and fixing bugs is called debugging. Please hear this clearly: every programmer creates bugs, every day, including experts with decades of experience. Bugs are not a sign of failure. Debugging is simply part of the job, and you’ll learn powerful tools for it in Chapter 10.

{{ask ch1-path}}

### Sneak peek: real instructions in C#

{{code 01/SneakPeek/Program.cs 1-4}}

{{output 01/SneakPeek}}

Let me show you what precise instructions look like in a real programming language. This is a tiny program written in C#. Don’t worry about understanding every symbol yet. Just notice that it reads a little like English, and that it runs from top to bottom, one line at a time, just like the steps for making tea. Line 1, the gray text, is a comment. It’s a note for humans, and the computer ignores it.

Line 2 tells the computer to write a message on the screen. Line 3 adds three and four together, and remembers the answer under the name apples. And line 4 prints a sentence that includes that remembered answer. Here is what happened when this program was actually run with .NET 10. Exactly the result we expected. Input, process, output, all in four lines. In Chapter 5, you will write and run programs like this yourself.

## What software engineers do {: data-t="2469" }

### Writing code is only one part of the job

{{picture 01-040-0 | A circle of six steps. 1, understand: what problem are we solving? 2, design: plan how it will work. 3, build: write the code. 4, test: check that it works, and fix bugs. 5, release: put it where people can use it. 6, maintain: improve it and fix new problems. Then start again.}}

So what does a software engineer actually do all day? Many people imagine someone typing code non-stop. In reality, writing code is only one part of the job. Most software is built through a cycle of activities like this one. First, understand the problem. Talk to the people who will use the software. What do they need? A hospital might say: patients should be able to book appointments online, and receive a reminder the day before.

Second, design. Plan how the software will work before building it. What screens are needed? What information must be stored? Third, build. Write the code. Fourth, test. Check that the software really works, including in unusual situations, and fix the bugs you find. What happens if two patients try to book the same slot at the same time? Fifth, release. Put the software where people can use it. For web applications, that means putting it on a server on the internet, which is called deploying.

You’ll do that in Chapter 29. And sixth, maintain. Real software keeps changing. Users ask for new features, and new problems appear. So the cycle starts again. Software engineers also spend lots of time working with other people: reviewing each other’s code, discussing designs, and writing documentation. Communication is one of the most valuable skills an engineer can have. This course will give you practice with every stage of this cycle, ending with the capstone project in Chapter 30.
