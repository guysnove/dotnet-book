---
chapter: 4
lesson: 4
---

# Git and GitHub

### Git: save points for your code

> **Git records snapshots of your project, called commits.**
>
> Like save points in a video game: you can always go back to an earlier one.

The last tool for today is Git. It’s a version control system, which sounds complicated, but the idea is simple. Git records snapshots of your whole project at moments you choose. Each snapshot is called a commit. Every commit has a short message describing what changed, and Git remembers who made it, and when. It’s like save points in a video game. If something goes wrong, you can go back to an earlier save. No more files called “final”, “final 2”, and “final really final”. Every professional software team in the world uses version control, and almost all of them use Git.

### Installing Git

| On | How |
| --- | --- |
| Windows | git-scm.com, Download for Windows, run the installer (the defaults are fine), or `winget install --id Git.Git -e` |
| macOS | in Terminal, type `git --version`; if Git is missing, macOS offers to install the developer tools, so accept |
| Linux (Ubuntu) | `sudo apt-get install -y git` |
| Check | `git --version` prints something like `git version 2.43.0` |

First, install Git. On Windows, go to `git-scm.com`, download Git for Windows, and run the installer. The installer asks many questions, but the default answers are fine for this book. Or use winget, as shown. On a Mac, open Terminal and type `git --version`. If Git isn’t installed, macOS offers to install its command line developer tools, which include Git. Accept, and wait a few minutes. On Ubuntu Linux, type `sudo apt-get install -y git`.

Then check it worked, in a new terminal: `git --version`. On the computer used for this book, it printed `git version 2.43.0`. Any version 2 is fine.

### Git for Windows: the installer questions that matter

| Installer page | Choose | Why |
| --- | --- | --- |
| Default editor used by Git | Visual Studio Code | easier than the default (Vim) if Git ever opens an editor |
| Name of the initial branch | Override: main | the modern standard, and GitHub’s default |
| Adjusting your PATH | Git from the command line and also from 3rd-party software | so PowerShell and VS Code can find git |
| Line ending conversions | Checkout Windows-style, commit Unix-style | keeps files consistent across systems |

For every other page, the default answer is fine.

If you’re on Windows, the Git installer asks a lot of questions. Most defaults are fine, but four pages are worth understanding. Default editor used by Git. Occasionally Git opens a text editor, for example if you forget the `-m` on a commit. The default is an editor called Vim, which is famously confusing for beginners. Choose Visual Studio Code instead. Name of the initial branch. Choose override, and type `main`. That matches the setting you’ll make with `git config`, and GitHub’s default. Adjusting your PATH. Choose the recommended option: Git from the command line, and also from third-party software.

That lets PowerShell and VS Code find git, using the PATH we just learned about. Line ending conversions. Choose checkout Windows-style, commit Unix-style line endings. Windows and other systems mark the end of a line in text files slightly differently, and this option quietly keeps everything consistent. For every other page, just click next. You can’t really go wrong.

### Tell Git who you are (once)

```text
$ git config --global user.name "Ana Learner"
$ git config --global user.email "ana@example.com"
$ git config --global init.defaultBranch main
```

Use your own name, and the email you’ll use for GitHub. Nothing is printed: silence means success.

Before your first commit, tell Git who you are. You only do this once per computer. Type `git config --global user.name`, and your name in quotes. Then the same with `user.email`, and your email address. Use the same email you’ll use for GitHub, so your commits are linked to your account. And one more setting: name the main line of your work main. This is the modern standard, and it matches what GitHub expects. None of these commands print anything. Remember: in the terminal, silence usually means success.

### Git’s three areas

{{picture 04-050-0 | Three areas. The working folder has the files you edit. git add puts them in the staging area: what goes in the next snapshot. git commit puts that in the history: the commits, kept in .git. It’s like packing a box: put items in, check what’s in it, then seal and label it.}}

Before your first commit, here’s a simple picture of how Git thinks. It helps make sense of the commands. Your working folder holds the files you actually see and edit, in VS Code or the file manager. The staging area is a preparation area: the changes you’ve chosen to include in your next snapshot. `git add` moves changes from your working folder into the staging area. And the history is the series of commits, stored in the hidden `.git` folder. `git commit` takes everything in the staging area, and seals it into a new commit. Think of packing a box to post.

You put items in: that’s `git add`. You can check what’s in the box: that’s `git status`. Then you seal it and write a label: that’s `git commit` with a message. The staging step lets you choose exactly what goes into each snapshot, which becomes very useful as projects grow.

### Your first commit

```text
$ git init
Initialized empty Git repository in /home/student/projects/HelloDotnet/.git/
$ git status --short
?? HelloDotnet.csproj
?? Program.cs
$ printf "bin/\nobj/\n" > .gitignore
$ git add .
$ git commit -m "My first .NET app"
[main (root-commit) f565741] My first .NET app
 3 files changed, 14 insertions(+)
 create mode 100644 .gitignore
 create mode 100644 HelloDotnet.csproj
 create mode 100644 Program.cs
$ git log --oneline
f565741 My first .NET app
```

Now let’s save your project with Git. All of this is real output. Inside the HelloDotnet folder, `git init` turns the folder into a Git repository: a project whose history Git will track. It creates a hidden folder called `.git`, where the history lives. `git status` shows what’s changed. The two question marks mean: these files are new, and Git isn’t tracking them yet. The next command creates a file called `.gitignore`, listing the `bin` and `obj` folders.

It tells Git: ignore these, never save them. Remember, they’re generated files that can always be recreated. On Windows, you can create this file in VS Code instead, with those two lines in it. `git add .` says: include everything in this folder in the next snapshot, except what’s ignored. This step is called staging. And `git commit -m`, with a message, takes the snapshot. Git reports that it created the first commit on the main branch, with an id starting `f565741`, and three files.

Your id will be different. Every commit gets its own unique id. `git log --oneline` lists your history. One commit so far. From now on, whenever you reach a point you’re happy with, add and commit. Small, frequent commits with clear messages are a habit every employer looks for.

### The everyday Git loop: change, check, commit

```text
$ git status --short
 M Program.cs
$ git diff
--- a/Program.cs
+++ b/Program.cs
@@ -1,2 +1,3 @@
-// See https://aka.ms/new-console-template for more information
+// My first .NET program
 Console.WriteLine("Hello, World!");
+Console.WriteLine("My name is Ana and I'm learning C#.");
$ git add .
$ git commit -m "Say who I am"
[main 3aa110f] Say who I am
 1 file changed, 2 insertions(+), 1 deletion(-)
```

Now let’s see the loop you’ll repeat every day. Remember, we edited `Program.cs` earlier. These outputs are real, with a couple of technical header lines removed from the diff to save space. Start with `git status --short`. The `M` means modified: Git noticed that `Program.cs` has changed since the last commit. `git diff` shows exactly what changed. Lines starting with a minus were removed. Lines starting with a plus were added. Here, the old comment was replaced, and a new WriteLine line was added. Checking the diff before committing is a great habit: it catches accidental changes.

Then add, and commit with a message that describes the change: say who I am. One file changed, two lines added, one removed. That’s the loop. Change, check, commit. Repeat.

### Undo: going back to the last commit

```text
$ echo 'Console.WriteLine("Oops, a mistake!");' >> Program.cs
$ git status --short
 M Program.cs
$ git restore Program.cs
$ git status --short
(nothing: the file is back to the last commit)
$ git log --oneline
3aa110f Say who I am
f565741 My first .NET app
```

Here’s the reason Git makes developers feel brave. Suppose you make a change that turns out to be a mistake. The first command adds an unwanted line to the end of `Program.cs`. Two greater-than signs mean: add to the end of the file, rather than replacing it. `git status` shows the file is modified. `git restore Program.cs` throws away the uncommitted changes, putting the file back exactly as it was in the last commit. `git status` now prints nothing at all, meaning everything matches the last commit. I’ve written that in brackets, because a silent terminal is hard to show here.

And the log shows our two commits, newest first. Be aware that restore really does discard your uncommitted work. But it can never touch anything you’ve committed. That’s why committing often is so valuable: every commit is a safe place to return to.

### A better way to create .gitignore

```text
dotnet new gitignore
```

> Creates a complete `.gitignore` for .NET projects, on Windows, macOS and Linux alike.

Remember the gitignore template we spotted in the template list? Here’s where it comes in handy. Instead of writing a `.gitignore` file by hand, you can type `dotnet new gitignore` inside your project folder. It creates a complete, professional `.gitignore` for .NET projects, which ignores bin and obj, plus many other generated files you’ll meet later. And because it’s a dotnet command, it works the same way on Windows, macOS, and Linux. We’ll use it for TaskFlow.

### Git vs. GitHub

| Git | GitHub |
| --- | --- |
| A program on your computer | A website that hosts Git projects |
| Records your project’s history | Stores a copy online (a backup) |
| Works offline | Lets you share and work together |
| Free and open source | Shows your work to employers |
| Like a camera | Like a photo album in the cloud |

Git and GitHub sound alike, but they’re different things. Git is a program on your computer. It records your project’s history, it works offline, and it’s free and open source. Think of it as a camera. GitHub is a website, owned by Microsoft, that hosts Git projects online. It keeps a backup of your history, so a broken laptop doesn’t mean lost work. It lets you share code and collaborate with others. And your GitHub profile becomes a portfolio that employers can look at. Think of it as a photo album in the cloud, where you can choose which albums are public and which are private.

{{ask ch4-git}}

### Git without typing: the Source Control view

1. **Open it:** click the Source Control icon in VS Code’s activity bar (Ctrl + Shift + G).
2. **See changes:** changed files are listed. Click one to see the old and new version side by side.
3. **Stage:** click + next to a file (the same as `git add`).
4. **Commit:** type a message in the box and click Commit (the same as `git commit`).

Same Git, same results. Learn the commands first, then use whichever you prefer.

You don’t always have to type Git commands. VS Code has Git built in, with buttons. Click the source control icon in the activity bar. It looks like a branching line. Or press Ctrl + Shift + G. It lists every file you’ve changed. Click one, and VS Code shows the old and new versions side by side, with changes highlighted. That’s the same information as `git diff`, but often easier to read. Click the plus sign next to a file to stage it. That’s the same as `git add`. Type a commit message in the box at the top, and click commit. That’s the same as `git commit`. It’s exactly the same Git underneath, with exactly the same results.

I recommend learning the commands first, because they work everywhere, including on servers with no screen, and they make error messages easier to understand. After that, use whichever you prefer. Many professionals mix both.

### Create your GitHub account

1. **Sign up:** go to github.com and click Sign up.
2. **Details:** use the same email as in `git config`. Choose a professional username.
3. **Verify:** complete the puzzle, then enter the code GitHub emails you.
4. **Secure it:** turn on two-factor authentication (Settings, then Password and authentication).

Your username appears on everything you share. “ana-learner” beats “xXcoderXx” in a job application.

Let’s create your GitHub account. This is something you do yourself, in your browser. Go to `github.com`, and click sign up. Enter your email, the same one you gave Git, a strong password, and a username. Choose your username carefully. It appears on everything you share. Complete the verification puzzle, then enter the code GitHub sends to your email. And then, secure your account with two-factor authentication, from Settings, then Password and authentication. Two-factor means that logging in needs your password plus a code from your phone, so a stolen password alone isn’t enough. GitHub requires it for anyone who contributes code, so it’s best to set it up now.

A tip on usernames: something like `ana-learner` looks much better on a job application than xXcoderXx. Many employers will look at your GitHub profile.

### Sending your project to GitHub (preview)

```text
# 1. On github.com, create a new empty repository called HelloDotnet
# 2. Then, in your project folder:
git remote add origin https://github.com/ana-learner/HelloDotnet.git
git push -u origin main
```

How does your project get from your laptop to GitHub? Here’s a quick preview. You’ll do this properly, step by step, in Chapter 28. Unlike most commands in this chapter, these are an example, not real output, because they need a real GitHub account. First, on the GitHub website, you create a new, empty repository, with the same name as your project. Then, in your project folder, `git remote add origin`, followed by the repository’s address, tells your local Git where the online copy lives. `origin` is the conventional nickname for it.

And `git push` sends your commits up to GitHub. The first time, Git will ask you to sign in to GitHub, usually through your browser. After that, every time you commit, you can push, and your work is backed up online.

### A quick tour of a GitHub repository page

- **Code:** your files and folders, exactly as in your last pushed commit.
- **README:** a Markdown file shown on the front page: what the project is and how to run it.
- **Commits:** the full history: every message, author and change.
- **Public or private:** you choose who can see it. Private repositories are free too.

Once a project is on GitHub, its page has a few parts you’ll use constantly. The code view shows your files and folders, exactly as they were in your last pushed commit. You can click into any file to read it. If your project has a file called `README.md`, GitHub shows it on the front page. A README explains what the project is, and how to run it. TaskFlow will have a good one, and a clear README makes a great impression on employers.

The commits view shows the full history: every message, who made it, and exactly what changed. And every repository is either public, visible to anyone, or private, visible only to people you invite. Private repositories are free. While learning, it’s fine to keep things private, and make your best work public later as a portfolio.

### Writing a README in Markdown

```markdown
# HelloDotnet

My first .NET console app, from Chapter 4 of the course.

## How to run it

1. Install the .NET 10 SDK
2. In this folder, run: `dotnet run`

**Author:** Ana Learner
```

README files are written in Markdown, a very simple way to format text, using ordinary characters. It’s worth learning the basics now, because you’ll write READMEs for every project, and GitHub displays Markdown beautifully. A line starting with one hash sign is a big heading. Two hash signs make a smaller heading. A plain line of text is a paragraph. Lines starting with numbers and dots make a numbered list. Text inside backticks is shown as code.

And text between two asterisks on each side is shown in bold. That’s most of what you need. Create this file in VS Code, commit it, and when you push to GitHub, it appears on your project’s front page.
