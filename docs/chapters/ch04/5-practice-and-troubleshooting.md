---
chapter: 4
lesson: 5
---

# Practice and troubleshooting

## Guided exercises {: data-t="4019" }

### Exercise 1: check your toolkit

Guided exercise one: check your whole toolkit. Open a new terminal and run three commands: `dotnet --version`, `git --version`, and `code --version`.

<details class="answer" markdown="1"><summary>Show the answer</summary>

| Command | What it should print |
| --- | --- |
| `dotnet --version` | 10.0.something |
| `git --version` | git version 2.something |
| `code --version` | VS Code’s version (if “Add to PATH” was ticked) |

`dotnet --version` should print 10.0 and one more number. `git --version` should print `git version 2` and some more numbers. And `code --version` should print VS Code’s version number. If it says command not found, VS Code is probably installed, but wasn’t added to the PATH. On a Mac, open VS Code, press Command + Shift + P, type shell command, and choose install code command in PATH. On Windows, re-run the installer and tick add to PATH.

</details>

### Exercise 2: where am I, and what happens?

Exercise two: paths. Suppose you’re in the folder `/home/ana/projects`. Where do you end up after each command? `cd HelloDotnet`. `cd ..`. `cd ../..`. And `cd ~`. Treat each one as starting from projects.

{{ask ch4-paths}}

<details class="answer" markdown="1"><summary>Show the answer</summary>

| Starting in `/home/ana/projects`, you type | You end up in |
| --- | --- |
| `cd HelloDotnet` | `/home/ana/projects/HelloDotnet` |
| `cd ..` | `/home/ana` |
| `cd ../..` | `/home` |
| `cd ~` | `/home/ana` (your home folder) |

`cd HelloDotnet` goes down into `/home/ana/projects/HelloDotnet`. `cd ..` goes up one level, to `/home/ana`. `cd ../..` goes up two levels, to `/home`. And `cd ~` always goes to your home folder, `/home/ana`, wherever you start from.

</details>

### Challenge: build this folder tree with commands

```text
my-course
├── code
├── exercises
│   └── ch04
│       └── paths.txt
└── notes
    └── ch04.txt
```

A terminal challenge. Using only commands, create this folder tree in your home folder: a `my-course` folder, containing `code`, `exercises`, and `notes` folders. Inside `exercises`, a `ch04` folder with an empty file called `paths.txt`. And inside `notes`, an empty file called `ch04.txt`.

<details class="answer" markdown="1"><summary>Show the answer</summary>

```text
$ find my-course | sort
my-course
my-course/code
my-course/exercises
my-course/exercises/ch04
my-course/exercises/ch04/paths.txt
my-course/notes
my-course/notes/ch04.txt
```

Use `pwd` and `ls` to check your work as you go. Here’s one way. Make `my-course`, and `cd` into it. Make the three folders with one command: `mkdir code exercises notes`. On PowerShell, separate the names with commas instead. Then make the `ch04` folder inside `exercises`, with `mkdir exercises/ch04`. And create the two empty files with `touch` on Mac or Linux, or `New-Item` in PowerShell, giving each file’s relative path. What you see here is the real result of running the model answer, listed with a command called `find`.

If your tree matches, well done. If not, compare carefully, find the difference, and fix it. That’s debugging, and you’re already doing it.

</details>

### Exercise 6: what is each item in the project folder?

Exercise six. Here’s every item in a typical project folder. For each one, say what it is, and whether it should be committed to Git.

{{ask ch4-commit}}

<details class="answer" markdown="1"><summary>Show the answer</summary>

| Item | What it is | Commit it to Git? |
| --- | --- | --- |
| `Program.cs` | your C# source code | yes |
| `HelloDotnet.csproj` | the project file: describes the project | yes |
| `.gitignore` | tells Git what to ignore | yes |
| `bin/` | the built program (generated) | no |
| `obj/` | temporary build files (generated) | no |
| `.git/` | Git’s own history storage | never: it **is** the history |

`Program.cs` is your source code. Yes, commit it. The `.csproj` file describes the project. Yes, commit it. `.gitignore` tells Git what to ignore. Yes, commit it, so everyone on the team ignores the same things. `bin` holds the built program. It’s generated, so no. `obj` holds temporary build files. Also generated, so no. And `.git` is a trick question. It’s Git’s own storage, where the history lives. You never commit it. It is the history. A simple rule: commit what you wrote, not what the tools generate.

</details>

### Exercise 3: a second app, from scratch

Exercise three, putting it all together. Create a second app from scratch, called AboutMe, that prints three lines about you. Then save it with Git.

<details class="answer" markdown="1"><summary>Show the answer</summary>

1. `cd` into your projects folder (check with `pwd`).
2. `dotnet new console -o AboutMe`
3. `cd AboutMe`, then open it in VS Code: `code .`
4. Edit `Program.cs` to print 3 lines about yourself.
5. `dotnet run`, then `git init`, `dotnet new gitignore`, `git add .` and `git commit -m "First version of AboutMe"`.

First, go into your projects folder, and check where you are with `pwd`. Create the app: `dotnet new console -o AboutMe`. Move into it, and open it in VS Code by typing `code .`. Edit `Program.cs`, using three `Console.WriteLine` lines. Don’t forget the quotes, the brackets, and the semicolons. Run it with `dotnet run`. When it works, `git init`, create the `.gitignore` file, `git add .`, and `git commit` with a message. If you got stuck anywhere, that’s exactly what the troubleshooting section is for, coming up next.

</details>

### Exercise 4: fix the broken commands

Exercise four: be the debugger. Each of these commands has a mistake. Find it, and write the corrected command.

{{ask ch4-broken}}

<details class="answer" markdown="1"><summary>Show the answer</summary>

| What was typed | What’s wrong | Fixed |
| --- | --- | --- |
| `dotnet new consle -o Demo` | the template name is misspelled | `dotnet new console -o Demo` |
| `dotnetrun` | a space is missing | `dotnet run` |
| `cd My Projects` | there is a space in the folder name | `cd "My Projects"` |
| `git commit "first"` | `-m` is missing before the message | `git commit -m "first"` |
| `$ dotnet --version` | the prompt (`$`) was typed too | `dotnet --version` |

`dotnet new consle`: the template name is misspelled. It should be `console`. The SDK would tell you no template was found, and might even suggest the right one. `dotnetrun`: it’s typed without a space. Commands and their parts must be separated by spaces. `cd My Projects`: the folder name has a space, so the terminal sees two separate words. Put it in quotes. `git commit`, then a message in quotes: it’s missing `-m`, which tells Git that what follows is the message. Without it, Git gets confused, or opens a text editor and waits for you to type a message there.

And the last one includes the dollar sign from the prompt. Never type the prompt. Spotting small mistakes like these quickly is a real skill, and you just practised it.

</details>

### Exercise 5: three commits

Exercise five: build the Git habit. Using your AboutMe app, make three commits, and practise undoing.

<details class="answer" markdown="1"><summary>Show the answer</summary>

1. In AboutMe, add a line about your favourite food. Save. Then `git status`, `git diff`, `git add .` and `git commit -m "Add favourite food"`.
2. Add a line about a place you’d like to visit. Commit again, with a clear message.
3. Add a silly line, then undo it with `git restore Program.cs`. Check that `git status` is clean.
4. Run `git log --oneline`. You should see 3 commits: your first one and the two new ones.

First, add a line about your favourite food. Save, then `git status`, `git diff`, `git add .`, and `git commit` with the message “Add favourite food”. Reading the diff before every commit is the important part. Second, add a line about a place you’d like to visit, and commit again, with a clear message. Third, add a silly line, and then undo it with `git restore`. Check that `git status` shows no changes. Finally, run `git log --oneline`.

You should see your new commits listed, newest first. If you can do this comfortably, you already know the Git commands that professionals use most often every day.

</details>

## Independent practice {: data-t="4574" }

### Practise on your own

1. **Terminal tour:** using only the terminal, find your Documents folder, list it, and create a folder inside it. Check in your file manager.
2. **README:** add a `README.md` to AboutMe, with a heading, a sentence and “How to run it”. Commit it.
3. **To GitHub:** create an empty private repository on GitHub, and push AboutMe to it (follow the preview steps).

Here’s practice to do on your own, after this chapter. One, a terminal tour. Using only the terminal, navigate to your Documents folder, list what’s in it, and create a new folder there. Then open your file manager, and confirm that the folder really appeared. Two, a README. Add a `README.md` file to your AboutMe project, with a heading, a sentence about the project, and a how to run it section. Commit it. Three, to GitHub. Create an empty, private repository on GitHub called AboutMe, and push your project to it, following the preview steps from earlier.

Then refresh the page on GitHub, and see your files and your README appear. If it doesn’t work the first time, that’s normal, and the [practice page](practice.md) walks through the common problems. As always, detailed instructions, hints, and model answers are on the [practice page](practice.md).

## Troubleshooting {: data-t="4644" }

### Common problems and fixes

| Problem | Likely cause | Fix |
| --- | --- | --- |
| “dotnet: command not found” or “not recognized” | the terminal was opened before installing | close it, and open a new terminal |
| “Couldn’t find a project to run” | the wrong folder | `cd` into the folder with the `.csproj` file |
| My change didn’t appear | the file was not saved | save (or turn on Auto Save), and run again |
| Red squiggles everywhere in VS Code | you opened a file, not the folder; or the extension is missing | File, then Open Folder; install the C# Dev Kit |
| “Permission denied” | installing without administrator rights | use an administrator account, or ask IT |

Here are the problems beginners hit most often in this chapter, and how to fix them. “dotnet: command not found”, or not recognized. Usually the terminal was opened before installing. Close it, and open a new one. If it still fails, restart your computer. Couldn’t find a project to run. You’re in the wrong folder. Use `pwd` and `ls`, and `cd` into the folder that contains the `.csproj` file. My change didn’t appear. The file wasn’t saved. Save it, or turn on auto save, and run again. Red squiggly lines everywhere in VS Code. Often you opened a single file instead of the project folder, or the C# Dev Kit isn’t installed. Open the folder, and check the extension.

And permission denied during installation means you don’t have administrator rights. Use an admin account, or ask your IT department. If you hit something not on this list, copy the exact error message into a search engine. That’s genuinely what professional developers do every day.

### Keeping your tools up to date

| Tool | How it gets updates |
| --- | --- |
| .NET SDK | monthly security updates; on Windows, `winget upgrade Microsoft.DotNet.SDK.10`, or run the latest installer |
| VS Code | updates itself; restart it when it asks |
| Extensions | update automatically by default |
| Git | now and then: run the installer again, or use your package manager |

Updating within .NET 10 should not break your projects. Moving to a new major version is a deliberate choice.

Software tools get updated regularly, mostly to fix security problems. Here’s how to keep yours current, without stress. The .NET SDK gets security updates every month. On Windows, `winget upgrade`, followed by the package’s name, updates it. Or download and run the latest installer from the same page as before. On Linux, your package manager’s normal updates include it. VS Code updates itself. When it says an update is ready, just restart it. Extensions, like the C# Dev Kit, update automatically by default.

And Git updates occasionally. Re-run its installer, or use your package manager. Updates within .NET 10, like going from 10.0.1 to 10.0.2, never break your projects. Moving to a completely new major version, like .NET 11 or 12, is a deliberate decision you’d make later, and the book code is written for .NET 10.

### Your working routine for the rest of the book

1. Open your project folder in VS Code (File, then Open Folder, or `code .`).
2. Open the integrated terminal (Ctrl + backtick).
3. Write a little code, then `dotnet run` (or `dotnet watch run`).
4. Read any error carefully: file, line, message.
5. When something works: `git status`, `git diff`, `git add .`, `git commit`.

Let’s finish the practical part with the routine you’ll follow for every coding session from now on. It’s the same routine professional developers follow. Open your project folder in VS Code. Open the integrated terminal. Write a little code, then run it. Small steps. Don’t write 50 lines and then run them for the first time. Write a few, run, check, and continue. When there’s an error, read it carefully: the file, the line, and the message. It’s almost always telling you exactly what’s wrong.

And when something works, commit it. Status, diff, add, commit. Write a little, run, fix, commit. If you make this rhythm a habit now, every chapter that follows will feel smoother.

### How to get help like a professional

1. **Read it:** read the whole error message, slowly. Most answers are in it.
2. **Search it:** copy the exact message (without your own folder names) into a search engine.
3. **Look in the docs:** the official ones are at learn.microsoft.com/dotnet.
4. **Ask well:** say what you tried, what you expected and what happened, and paste the exact error.

Every developer gets stuck, every day. What separates experienced developers is how they get unstuck. Here’s the process. Step one: read the whole error message, slowly. As you’ve seen in this chapter, error messages usually say exactly what’s wrong, and where. Step two: search for it. Copy the exact message into a search engine, but remove your own folder names and personal details, which make the search less useful. Error codes, like CS1002, are especially good search terms. Step three: check the official documentation, at `learn.microsoft.com/dotnet`. It’s free, detailed, and kept up to date. Each chapter’s resources page lists the relevant sections.

And step four, if you still need help, ask well. Whether you’re asking a classmate, a forum, or an AI assistant, say what you were trying to do, what you expected, what actually happened, and paste the exact error message. A clear question usually gets a good answer quickly, and very often, writing the question clearly helps you spot the answer yourself.

### No laptop? Options for following the book

| You can follow fully | You need another way |
| --- | --- |
| Windows 11 PC or laptop | Tablets and phones |
| Mac (Apple silicon or Intel, recent macOS) | Most Chromebooks (some support Linux) |
| Linux PC (for example Ubuntu 24.04) | Locked school or work PCs |

The other way: cloud environments, such as GitHub Codespaces, run VS Code in your browser. Check their current free limits.

What if you don’t have a computer where you can install software? You can follow this book fully on a Windows 11 computer, a reasonably recent Mac, or a Linux PC. You can’t install these tools on tablets or phones, on most Chromebooks, although some can run Linux apps, or on school and work computers that are locked down. If that’s your situation, one option is a cloud development environment, such as GitHub Codespaces, which runs VS Code and a terminal inside your browser, on a computer in the cloud. Free usage limits change over time, so check the current details before relying on it. The [practice page](practice.md) has more on this.

### Cheat sheet: this chapter’s commands

| Command | What it does |
| --- | --- |
| `pwd` | where am I? |
| `ls` | list the files |
| `cd folder`, `cd ..` | go into a folder, go up |
| `mkdir` | make a new folder |
| `cp`, `mv`, `rm` | copy, move or rename, delete (careful) |
| `dotnet --version` | check that the .NET SDK is installed |
| `dotnet new console -o Name` | create a new console app in the folder Name |
| `dotnet run` | build and run |
| `dotnet build` | only build |
| `dotnet watch run` | run again on every save |
| `git init` | start tracking a project |
| `git status`, `git diff` | what changed? Show the changes |
| `git add .` | stage everything |
| `git commit -m "…"` | save a snapshot |
| `git log --oneline` | show the history |
| `git restore file` | undo changes to a file that are not committed |

Here’s a cheat sheet of every command from this chapter, in one place. You can print this page, or keep it open next to your work. Moving around: `pwd`, `ls`, `cd`, and `cd ..`. Working with files and folders: `mkdir`, `cp`, `mv`, and `rm`, carefully. Checking .NET: `dotnet --version`. Creating an app: `dotnet new console -o`, and a name. Running and building: `dotnet run`, `dotnet build`, and `dotnet watch run`. Starting with Git, and checking changes: `git init`, `git status`, and `git diff`. Saving snapshots: `git add .`, and `git commit -m` with a message.

And looking back or undoing: `git log --oneline`, and `git restore`. That’s fewer than 20 commands, and they’ll carry you through the entire book. You’ll add a few more as we go.

## Case study {: data-t="5074" }

### Case study: Git saves the day

{{picture 04-075-0 | Three steps. Friday, 4 pm: a change breaks the booking page. git log and git diff find exactly what changed. Fixed in minutes: undo that one change and deploy again.}}

One more short case study, about why version control matters so much. It’s Friday afternoon. A developer at a clinic’s software company releases a change, and suddenly patients can’t book appointments. Because every change is a commit, the team runs `git log`, sees what was released today, and uses `git diff` to see exactly which lines changed. They undo that one change, release again, and booking works within minutes. Then, calmly, they fix the real bug on Monday. Without version control, they might have spent the whole weekend guessing what had changed. That’s why every professional team uses Git, and why you’re learning it in Chapter 4, not Chapter 28.

### Case study: your first day on a real team

{{picture 04-076-0 | Five steps. 1: install the .NET SDK, VS Code and Git. 2: get access: your GitHub account is added to the team. 3: git clone the team’s repository. 4: dotnet build and dotnet run. 5: your first commit, a tiny fix, reviewed by a teammate.}}

Here’s why this chapter matters in the real world. Imagine your first day as a junior developer at a company that builds a hospital appointment system with .NET. Your first task is usually exactly what you did in this chapter: install the .NET SDK, an editor, and Git. A teammate adds your GitHub account to the company’s organisation, so you can see the code. You clone the team’s repository, which means downloading the project, with its full history, using `git clone`.

You run `dotnet build` and `dotnet run`, to check that everything works on your machine. And then, often on day one, you make a tiny change, maybe fixing a typo on a page, commit it, and a teammate reviews it. This process is called onboarding. Every skill in it, you practised today. Many new developers say their first day was easier than expected, because they’d already done exactly this.

## Common mistakes {: data-t="5201" }

### Common mistakes and misunderstandings

| Mistake | What to know |
| --- | --- |
| Installing only the runtime | Developers need the SDK. The runtime alone can’t build programs. |
| Mixing up Visual Studio and VS Code | This book uses Visual Studio Code, not Visual Studio. |
| Typing the prompt | Don’t type the `$` or `PS C:\>` part. Only the command. |
| Committing `bin` and `obj` | Use `.gitignore`. Generated files don’t belong in Git. |
| Using `rm` without thinking | `rm` deletes permanently. Check `pwd` and the name first. |

A quick review of common mistakes. Installing only the runtime. Developers need the SDK. The runtime alone can’t build programs. Installing Visual Studio instead of Visual Studio Code. This book uses VS Code. Typing the prompt. When instructions show a dollar sign, or `PS C:\>`, don’t type that part. Only the command after it. Committing the bin and obj folders. Use a `.gitignore` file. Generated files don’t belong in Git. And using `rm` without thinking. It deletes permanently. Check where you are, and the file name, first.

## New words {: data-t="5252" }

### New words from this chapter

| Word | Meaning |
| --- | --- |
| SDK | software development kit: the tools to build and run programs |
| Runtime | the part that runs already-built programs |
| Terminal, shell | where you type commands; the shell (PowerShell, zsh, bash) understands them |
| Path | a file or folder’s address (absolute, or relative to where you are) |
| Template | a ready-made starting point for a project (console, webapp and others) |
| Repository | a project whose history Git tracks |
| Commit | a saved snapshot, with a message |
| Extension | a plug-in that adds features to VS Code |

Here are this chapter’s new words in one place. You may want to copy them into your notes. SDK: the software development kit, the tools to build and run programs. Runtime: the part that runs programs that are already built. Terminal and shell: the terminal is where you type, and the shell, such as PowerShell, zsh, or bash, is the program that understands your commands. Path: a file or folder’s address, either absolute, or relative to where you are. Template: a ready-made starting point for a project. Repository: a project whose history Git is tracking. Commit: a saved snapshot of the project, with a message. And extension: a plug-in that adds features to VS Code.
