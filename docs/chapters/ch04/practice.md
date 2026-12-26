---
chapter: 4
---

# Practice for chapter 4

Try each exercise in your own editor first. The answers are at the end of the page, and every one opens only when you select it.
{ .lead }

Do these on your own computer. Each one builds a habit you'll use for the rest of the course.

## Guided exercises (talked through in the lessons)

### Exercise 1 — Check your toolkit
In a **new** terminal, run:
```
dotnet --version
git --version
code --version
```
Each should print a version number.

### Exercise 2 — Where am I?
Starting in `/home/ana/projects` each time, where do you end up after: `cd HelloDotnet` · `cd ..` · `cd ../..` · `cd ~` ?

### Challenge — Build a folder tree with commands only
```
my-course
├── code
├── exercises
│   └── ch04
│       └── paths.txt
└── notes
    └── ch04.txt
```

### Exercise 3 — A second app from scratch
Create a console app called `AboutMe` that prints three lines about you, then commit it with Git.

### Exercise 4 — Fix the broken commands
1. `dotnet new consle -o Demo` 2. `dotnetrun` 3. `cd My Projects` 4. `git commit "first"` 5. `$ dotnet --version`

### Exercise 5 — Three commits
In `AboutMe`: add a line and commit; add another and commit; add a silly line and undo it with `git restore Program.cs`; check `git log --oneline`.

### Exercise 6 — What's in a project folder?
For each item, say what it is and whether to commit it: `Program.cs`, `AboutMe.csproj`, `.gitignore`, `bin/`, `obj/`, `.git/`.

## Independent practice

### Practice A — Terminal tour
Using only the terminal: go to your Documents folder, list it, create a folder called `terminal-test`, go into it, create a file `hello.txt` containing one sentence, and show the file. Then open your file manager and confirm everything is there. Finally, delete the test folder (macOS/Linux: `rm -r terminal-test`; PowerShell: `rm -r terminal-test`) — from its **parent** folder.

### Practice B — Write a README
In `AboutMe`, create `README.md` containing a `#` heading, one sentence about the project, a `## How to run it` section with a numbered list, and your name in **bold**. Commit it.

### Practice C — Push to GitHub
1. On github.com, click **New repository**, name it `AboutMe`, choose **Private**, and **don't** add a README (your project already has one).
2. In your `AboutMe` folder:
   ```
   git remote add origin https://github.com/YOUR-USERNAME/AboutMe.git
   git push -u origin main
   ```
3. Sign in when asked (usually through your browser). Refresh the GitHub page: your files and README should appear.

**If push fails:** "src refspec main does not match any" → you haven't made a commit yet, or your branch isn't called `main` (check with `git branch`). "Repository not found" → check the URL and your username. "Authentication failed" → sign in again; GitHub no longer accepts your account password in the terminal.

## Real-world case study
Imagine you join a team on Monday. Write the list of steps you'd follow to get their .NET project running on your laptop, from installing tools to your first commit.

## No laptop?
If you can't install software (tablet, locked school/work PC, most Chromebooks), a cloud development environment such as **GitHub Codespaces** runs VS Code and a terminal in your browser. Check its current free usage limits before relying on it.

## Are you ready for chapter 5?
You are ready when you can say yes to all of these:

- `dotnet --version` prints a version number that starts with 10.
- You have created and run a second app, without looking at the steps.
- You have changed that app in VS Code, and seen the new result.
- That app has at least one Git commit, and `git log --oneline` shows it.


## Answers



<details class="answer" markdown="1"><summary>Exercise 1</summary>

`dotnet --version` → `10.0.x` · `git --version` → `git version 2.x` · `code --version` → VS Code's version.
If `code` isn't found: macOS — in VS Code press Cmd + Shift + P → "Shell Command: Install 'code' command in PATH"; Windows — re-run the VS Code installer with "Add to PATH" ticked, then open a new terminal.



</details>

<details class="answer" markdown="1"><summary>Exercise 2</summary>

`/home/ana/projects/HelloDotnet` · `/home/ana` · `/home` · `/home/ana`



</details>

<details class="answer" markdown="1"><summary>Challenge — model answer (macOS/Linux; this exact answer was run, and its result is shown in the lessons)</summary>

```
cd ~
mkdir my-course
cd my-course
mkdir code exercises notes
mkdir exercises/ch04
touch exercises/ch04/paths.txt notes/ch04.txt
```
PowerShell: use `mkdir code, exercises, notes` and `New-Item exercises/ch04/paths.txt, notes/ch04.txt`.



</details>

<details class="answer" markdown="1"><summary>Exercise 3 — AboutMe</summary>

```
cd ~/projects        # or wherever your projects folder is
dotnet new console -o AboutMe
cd AboutMe
code .
```
`Program.cs`:
```csharp
Console.WriteLine("Hi, I'm Ana.");
Console.WriteLine("I live in Lisbon and I love cooking.");
Console.WriteLine("I'm learning C# to build web apps.");
```
Then:
```
dotnet run
dotnet new gitignore
git init
git add .
git commit -m "First version of AboutMe"
```



</details>

<details class="answer" markdown="1"><summary>Exercise 4</summary>

1. `dotnet new console -o Demo` (template misspelled) 2. `dotnet run` (missing space) 3. `cd "My Projects"` (quotes for spaces) 4. `git commit -m "first"` (missing `-m`) 5. `dotnet --version` (don't type the prompt)



</details>

<details class="answer" markdown="1"><summary>Exercise 5</summary>

`git log --oneline` should list your new commits newest first, e.g.:
```
b21c9e0 Add place I'd like to visit
7a03f11 Add favourite food
5d2e8aa First version of AboutMe
```
(Your ids will differ.) After `git restore Program.cs`, `git status` prints nothing.



</details>

<details class="answer" markdown="1"><summary>Exercise 6</summary>

Program.cs — your code: commit · AboutMe.csproj — project file: commit · .gitignore — ignore rules: commit · bin/ — built program: don't · obj/ — temporary build files: don't · .git/ — Git's own history: never committed; it *is* the history.



</details>

<details class="answer" markdown="1"><summary>Practice B — example README.md</summary>

```markdown
## AboutMe

A tiny console app that introduces me.



</details>

<details class="answer" markdown="1"><summary>How to run it</summary>

1. Install the .NET 10 SDK
2. In this folder, run: `dotnet run`

**Author:** Ana Learner
```



</details>

<details class="answer" markdown="1"><summary>Case study — model answer</summary>

Install the .NET SDK, VS Code (+ C# Dev Kit) and Git → set `git config` name and email → get added to the team's GitHub organisation → `git clone <repository URL>` → `cd` into it → `dotnet build` → `dotnet run` → make a small change on a new branch → commit → push → open a pull request for review (Chapter 28).



</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/04).
