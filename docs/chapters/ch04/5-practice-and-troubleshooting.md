---
chapter: 4
lesson: 5
---

# Practice and troubleshooting

## Guided exercises {: data-t="4019" }

### Exercise 1: check your toolkit

Guided exercise one: check your whole toolkit. Open a new terminal and run three commands: dotnet `--version`, git `--version`, and code `--version`.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 04-061-2 | Exercise 1: check your toolkit. dotnet --version Should print 10.0.something; git--version Should print git version 2.something; Should print VS Code's version (if "Add to PATH" was code --version ticked)}}

Dotnet `--version` should print 10.0, point something. Git `--version` should print git version two, point something. And code `--version` should print VS Code’s version number. If it says command not found, VS Code is probably installed, but wasn’t added to the PATH. On a Mac, open VS Code, press command, shift, and P, type shell command, and choose install code command in PATH. On Windows, re-run the installer and tick add to PATH.

</details>

### Exercise 2: where am I, and what happens?

{{picture 04-062-0 | Exercise 2: where am I, and what happens? Starting in /home/ana/projects, you type... You end up in...}}

Exercise two: paths. Suppose you’re in the folder `/home/ana/projects`. Where do you end up after each command? Cd HelloDotnet. cd ... cd .. dot dot. And cd tilde. Treat each one as starting from projects.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 04-062-2 | Exercise 2: where am I, and what happens? Starting in /home/ana/projects, you type... cd HelloDotnet; cd.. cd; cd; You end up in... /home/ana/projects/HelloDotnet; /home/ana; /home; /home/ana (your home folder)}}

Cd HelloDotnet goes down into `/home/ana/projects/HelloDotnet`. cd .. goes up one level, to `/home/ana`. cd .. dot dot goes up two levels, to `/home`. And cd tilde always goes to your home folder, `/home/ana`, wherever you start from.

</details>

### Challenge: build this folder tree with commands

{{picture 04-063-0 | Challenge: build this folder tree with commands. Real result of the model answer (find my-course sort); my-course; my-course/code; my-course/exercises; my-course/exercises/ch04; my-course/exercises/ch04/paths.txt; my-course/notes; my-course/notes/ch04.txt}}

A terminal challenge. Using only commands, create this folder tree in your home folder: a my course folder, containing code, exercises, and notes folders. Inside exercises, a ch 4 folder with an empty file called `paths.txt`. And inside notes, an empty file called `ch04.txt`.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 04-063-2 | Challenge: build this folder tree with commands. Real result of the model answer (find my-course sort); my-course; my-course/code; my-course/exercises; my-course/exercises/ch04; my-course/notes}}

Use PWD and LS to check your work as you go. Here’s one way. Make my course, and cd into it. Make the three folders with one command: mkdir code exercises notes. On PowerShell, separate the names with commas instead. Then make the ch 4 folder inside exercises, with mkdir `exercises/ch04`. And create the two empty files with touch on Mac or Linux, or `New-Item` in PowerShell, giving each file’s relative path. What you see here is the real result of running the model answer, listed with a command called find.

If your tree matches, well done. If not, compare carefully, find the difference, and fix it. That’s debugging, and you’re already doing it.

</details>

### Exercise 6: what is each item in the project folder?

{{picture 04-064-0 | Exercise 6: what is each item in the project folder? Text in a terminal window. The text of the lesson describes it.}}

Exercise six. Here’s every item in a typical project folder. For each one, say what it is, and whether it should be committed to Git.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 04-064-2 | Exercise 6: what is each item in the project folder? Item What it is Commit it to Git? Program.cs Your C# source code Yes HelloDotnet.csproj The project file: describes the project Yes .gitignore Tells Git what to ignore Yes bin/ The built program (generated) No obj/ Temporary build files (generated) No; .git/ Git's own history storage (it IS the history)}}

`Program.cs` is your source code. Yes, commit it. The dot CS proj file describes the project. Yes, commit it. `.gitignore` tells Git what to ignore. Yes, commit it, so everyone on the team ignores the same things. Bin holds the built program. It’s generated, so no. Obj holds temporary build files. Also generated, so no. And `.git` is a trick question. It’s Git’s own storage, where the history lives. You never commit it. It is the history. A simple rule: commit what you wrote, not what the tools generate.

</details>

### Exercise 3: a second app, from scratch

Exercise three, putting it all together. Create a second app from scratch, called AboutMe, that prints three lines about you. Then save it with Git.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 04-065-2 | Exercise 3: a second app, from scratch. cd into your projects folder (check with pwd); dotnet new console -o AboutMe; cd AboutMe, then open it in VS Code: code. Edit Program.cs to print 3 lines about yourself; dotnet run, then git init, add and commit}}

First, go into your projects folder, and check where you are with PWD. Create the app: dotnet new console, `-o`, AboutMe. Move into it, and open it in VS Code by typing code, space, dot. Edit `Program.cs`, using three `Console.WriteLine` lines. Don’t forget the quotes, the brackets, and the semicolons. Run it with dotnet run. When it works, git init, create the `.gitignore` file, git add dot, and git commit with a message. If you got stuck anywhere, that’s exactly what the troubleshooting section is for, coming up next.

</details>

### Exercise 4: fix the broken commands

{{picture 04-066-0 | Exercise 4: fix the broken commands. What was typed What's wrong Fixed}}

Exercise four: be the debugger. Each of these commands has a mistake. Find it, and write the corrected command.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 04-066-2 | Exercise 4: fix the broken commands. What was typed What's wrong Fixed; dotnet new consle -o Demo Template name misspelled dotnet new console -o Demo dotnetrun Missing space dotnet run cd My Projects Space in the folder name cd "My Projects"; Missing -m before the; git commit "first" message; git commit -m "first"; $ dotnet --version Typed the prompt ($) dotnet --version}}

Dotnet new consle: the template name is misspelled. It should be console. The SDK would tell you no template was found, and might even suggest the right one. Dotnet run, typed without a space. Commands and their parts must be separated by spaces. Cd My Projects: the folder name has a space, so the terminal sees two separate words. Put it in quotes. Git commit, then a message in quotes: it’s missing `-m`, which tells Git that what follows is the message. Without it, Git gets confused, or opens a text editor and waits for you to type a message there.

And the last one includes the dollar sign from the prompt. Never type the prompt. Spotting small mistakes like these quickly is a real skill, and you just practised it.

</details>

### Exercise 5: three commits

Exercise five: build the Git habit. Using your AboutMe app, make three commits, and practise undoing.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 04-067-2 | Exercise 5: three commits. In AboutMe, add a line about your favourite food. Save. git status, git diff, git add git commit -m "Add favourite food"; Add a line about a place you'd like to visit. Commit again with a clear message. Add a silly line, then undo it with git restore Program.cs. Check git status is clean. Run git log --oneline. You should see 3 commits (plus your first).}}

First, add a line about your favourite food. Save, then git status, git diff, git add dot, and git commit with the message add favourite food. Reading the diff before every commit is the important part. Second, add a line about a place you’d like to visit, and commit again, with a clear message. Third, add a silly line, and then undo it with git restore. Check that git status shows no changes. Finally, run git log, `--one` line.

You should see your new commits listed, newest first. If you can do this comfortably, you already know the Git commands that professionals use most often every day.

</details>

## Independent practice {: data-t="4574" }

### Practise on your own

{{picture 04-068-0 | Practise on your own. Using only the terminal, find your Documents folder, list it, Terminal tour and create a folder inside it. Check in your file manager. Add a README.md to AboutMe with a heading, a README sentence and "How to run it". Commit it. To GitHub Create an empty private repository on GitHub and push AboutMe to it (follow the preview steps). Detailed instructions, hints and model answers are in this chapter's practice materials.}}

Here’s practice to do on your own, after this chapter. One, a terminal tour. Using only the terminal, navigate to your Documents folder, list what’s in it, and create a new folder there. Then open your file manager, and confirm that the folder really appeared. Two, a README. Add a `README.md` file to your AboutMe project, with a heading, a sentence about the project, and a how to run it section. Commit it. Three, to GitHub. Create an empty, private repository on GitHub called AboutMe, and push your project to it, following the preview steps from earlier.

Then refresh the page on GitHub, and see your files and your README appear. If it doesn’t work the first time, that’s normal, and the practice materials walk through the common problems. As always, detailed instructions, hints, and model answers are in this chapter’s practice materials.

## Troubleshooting {: data-t="4644" }

### Common problems and fixes

{{picture 04-069-0 | Common problems and fixes. Problem Likely cause; dotnet: command Terminal opened before not recognized installing; find a project to Wrong folder; My change didn't appear File not saved; Red squiggles everywhere in VS Code; Opened a file, not the folder; or extension missing; Permission denied Installing without admin rights; Fix; close it; open a new terminal; cd into the folder with the .csproj; Save (or turn on Auto Save), run again; File > Open Folder; install C# Dev Kit; Use an admin account ask IT}}

Here are the problems beginners hit most often in this chapter, and how to fix them. Dotnet command not found, or not recognized. Usually the terminal was opened before installing. Close it, and open a new one. If it still fails, restart your computer. Couldn’t find a project to run. You’re in the wrong folder. Use PWD and LS, and cd into the folder that contains the `.csproj` file. My change didn’t appear. The file wasn’t saved. Save it, or turn on auto save, and run again. Red squiggly lines everywhere in VS Code. Often you opened a single file instead of the project folder, or the C# Dev Kit isn’t installed. Open the folder, and check the extension.

And permission denied during installation means you don’t have administrator rights. Use an admin account, or ask your IT department. If you hit something not on this list, copy the exact error message into a search engine. That’s genuinely what professional developers do every day.

### Keeping your tools up to date

{{picture 04-070-0 | Keeping your tools up to date. Monthly security updates. Windows: winget upgrade; Microsoft.DotNet.SDK.10, or re-run the latest installer; VS Code Updates itself. Restart it when it asks. Extensions Update automatically by default; Occasional updates: re-run the installer, or use your package manager; Git; Updating within .NET 10 never breaks your projects. Moving to a new major version is a deliberate choice.}}

Software tools get updated regularly, mostly to fix security problems. Here’s how to keep yours current, without stress. The .NET SDK gets security updates every month. On Windows, winget upgrade, followed by the package’s name, updates it. Or download and run the latest installer from the same page as before. On Linux, your package manager’s normal updates include it. VS Code updates itself. When it says an update is ready, just restart it. Extensions, like the C# Dev Kit, update automatically by default.

And Git updates occasionally. Re-run its installer, or use your package manager. Updates within .NET 10 like going from 10.0.1 to 10.0 point two, never break your projects. Moving to a completely new major version, like .NET 11 or 12, is a deliberate decision you’d make later, and the course code is written for .NET 10.

### Your working routine for the rest of the course

{{picture 04-071-0 | Your working routine for the rest of the course. Open your project folder in VS Code (File > Open Folder, or code; Open the integrated terminal (Ctrl +; Write a little code, then dotnet run (or dotnet watch run); Read any error carefully: file, line, message; When something works: git status, git diff, git add git commit}}

Let’s finish the practical part with the routine you’ll follow for every coding session from now on. It’s the same routine professional developers follow. Open your project folder in VS Code. Open the integrated terminal. Write a little code, then run it. Small steps. Don’t write 50 lines and then run them for the first time. Write a few, run, check, and continue. When there’s an error, read it carefully: the file, the line, and the message. It’s almost always telling you exactly what’s wrong.

And when something works, commit it. Status, diff, add, commit. Write a little, run, fix, commit. If you make this rhythm a habit now, every chapter that follows will feel smoother.

### How to get help like a professional

{{picture 04-072-0 | How to get help like a professional. Read the whole error message, slowly. Most answers are in it. Copy the exact message (without your own folder names) into a search engine; Check the official docs: learn.microsoft.com/dotnet; Say what you tried, what you expected, what happened, and paste the exact error}}

Every developer gets stuck, every day. What separates experienced developers is how they get unstuck. Here’s the process. Step one: read the whole error message, slowly. As you’ve seen today, error messages usually say exactly what’s wrong, and where. Step two: search for it. Copy the exact message into a search engine, but remove your own folder names and personal details, which make the search less useful. Error codes, like CS1002, are especially good search terms. Step three: check the official documentation, at `learn.microsoft.com/dotnet`. It’s free, detailed, and kept up to date. Each chapter’s resources page lists the relevant sections.

And step four, if you still need help, ask well. Whether you’re asking a classmate, a forum, or an AI assistant, say what you were trying to do, what you expected, what actually happened, and paste the exact error message. A clear question usually gets a good answer quickly, and very often, writing the question clearly helps you spot the answer yourself.

### No laptop? Options for following the course

{{picture 04-073-0 | No laptop? Options for following the course. Can follow fully Can't install the tools; Install everything locally Need another route; Windows 11 or laptop Tablets and phones; Mac (Apple silicon or Intel, recent macOS) Most Chromebooks (some support Linux) Linux PC (e.g. Ubuntu 24.04) Locked school or work PCs; Option: a cloud development environment; cloud environments (such as GitHub Codespaces) run VS Code in your browser. Check their current free limits.}}

What if you don’t have a computer where you can install software? You can follow this course fully on a Windows 11 computer, a reasonably recent Mac, or a Linux PC. You can’t install these tools on tablets or phones, on most Chromebooks, although some can run Linux apps, or on school and work computers that are locked down. If that’s your situation, one option is a cloud development environment, such as GitHub Codespaces, which runs VS Code and a terminal inside your browser, on a computer in the cloud. Free usage limits change over time, so check the current details before relying on it. The practice materials for this chapter have more on this.

### Cheat sheet: today’s commands

{{picture 04-074-0 | Cheat sheet: today’s commands. Command What it does; pwd Where am list - go into - go up; mkdir: New folder - copy - move/rename delete (careful) dotnet --version Check the .NET SDK is installed; dotnet new console -o Name Create a new console app in folder Name; dotnet run - dotnet build - dotnet watch run Run - build only re-run on every save; git init - git status - git diff Start tracking - what changed? - show the changes git add. - git commit Stage everything - save a snapshot … The picture shows more.}}

Here’s a cheat sheet of every command from today, in one place. It’s also in the practice materials, so you can print it or keep it next to your keyboard. Moving around: PWD, LS, CD, and cd ... Working with files and folders: MKDIR, CP, MV, and RM, carefully. Checking .NET: dotnet `--version`. Creating an app: dotnet new console, `-o`, and a name. Running and building: dotnet run, dotnet build, and dotnet watch run. Starting with Git, and checking changes: git init, git status, and git diff. Saving snapshots: git add dot, and git commit `-m` with a message.

And looking back or undoing: git log `--one` line, and git restore. That’s fewer than 20 commands, and they’ll carry you through the entire course. You’ll add a few more as we go.

## Case study {: data-t="5074" }

### Case study: Git saves the day

{{picture 04-075-0 | Case study: Git saves the day. Friday 4pm git log + git diff Fixed in minutes; a change breaks the booking page; undo that one change, find exactly what changed redeploy}}

One more short case study, about why version control matters so much. It’s Friday afternoon. A developer at a clinic’s software company releases a change, and suddenly patients can’t book appointments. Because every change is a commit, the team runs git log, sees what was released today, and uses git diff to see exactly which lines changed. They undo that one change, release again, and booking works within minutes. Then, calmly, they fix the real bug on Monday. Without version control, they might have spent the whole weekend guessing what had changed. That’s why every professional team uses Git, and why you’re learning it in Chapter 4, not Chapter 28.

### Case study: your first day on a real team

{{picture 04-076-0 | Case study: your first day on a real team. 1. Install 2.Get access; GitHub account added to; .NET SDK, VS Code, Git the team; 5. First commit; a tiny fix, reviewed by a teammate; 3. clone; git clone the team's repository; 4. Build run; dotnet build, dotnet run}}

Here’s why this chapter matters in the real world. Imagine your first day as a junior developer at a company that builds a hospital appointment system with .NET. Your first task is usually exactly what you did today: install the .NET SDK, an editor, and Git. A teammate adds your GitHub account to the company’s organisation, so you can see the code. You clone the team’s repository, which means downloading the project, with its full history, using git clone.

You run dotnet build and dotnet run, to check that everything works on your machine. And then, often on day one, you make a tiny change, maybe fixing a typo on a page, commit it, and a teammate reviews it. This process is called onboarding. Every skill in it, you practised today. Many new developers say their first day was easier than expected, because they’d already done exactly this.

## Common mistakes {: data-t="5201" }

### Common mistakes and misunderstandings

{{picture 04-077-0 | Common mistakes and misunderstandings. Developers need the SDK. The runtime alone can't build programs. Runtime vs SDK; This course uses Visual Studio Code, not Visual Studio. Typing the prompt Don't type the $ or PS C:\> part. Only the command. Committing bin/obj Use .gitignore. Generated files don't belong in Git. rm without thinking rm deletes permanently. Check pwd and the name first.}}

A quick review of common mistakes. Installing only the runtime. Developers need the SDK. The runtime alone can’t build programs. Installing Visual Studio instead of Visual Studio Code. This course uses VS Code. Typing the prompt. When instructions show a dollar sign or PS, C colon, and so on, don’t type that part. Only the command after it. Committing the bin and obj folders. Use a `.gitignore` file. Generated files don’t belong in Git. And using RM without thinking. It deletes permanently. Check where you are, and the file name, first.

## New words {: data-t="5252" }

### New words from this chapter

{{picture 04-078-0 | New words from this chapter. Word Meaning; SDK Software development kit: the tools to build and run programs Runtime The part that runs already-built programs; Terminal shell Where you type commands; the shell (PowerShell, zsh, bash) understands them Path A file or folder's address (absolute, or relative to where you are) Template A ready-made starting point for a project (console, webapp...) Repository A project whose history Git tracks; Commit A saved snapshot, with a message; Extension A plug-in that adds features to VS Code}}

Here are this chapter’s new words in one place. You may want to copy them into your notes. SDK: the software development kit, the tools to build and run programs. Runtime: the part that runs programs that are already built. Terminal and shell: the terminal is where you type, and the shell, such as PowerShell, zsh, or bash, is the program that understands your commands. Path: a file or folder’s address, either absolute, or relative to where you are. Template: a ready-made starting point for a project. Repository: a project whose history Git is tracking. Commit: a saved snapshot of the project, with a message. And extension: a plug-in that adds features to VS Code.
