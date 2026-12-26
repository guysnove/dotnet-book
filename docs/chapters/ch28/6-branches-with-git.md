---
chapter: 28
lesson: 6
---

# Branches with Git

## Version control with Git {: data-t="3718" }

### Without version control, and with it

{{picture 28-095-0 | Without version control, and with it. Copies of folders; TaskFlow-final-v2-really-final; which copy works? what changed, and why? two people editing: overwrite each other; undo means: hope you kept a copy; Git; a history of every change; every commit: who, when, why see exactly what changed branches: work side by side, then merge; go back to any earlier version; Git records snapshots of your project, called commits. GitHub is a website that hosts Git repositories.}}

Now version control. If you’ve ever had folders called TaskFlow final, TaskFlow final two, and TaskFlow really final, you know the problem. Which copy works? What changed between them, and why? If two people edit at once, one overwrites the other. And undo means: hope you kept a copy. Git solves all of it. It records snapshots of your project, called commits, each with who made it, when, and a message saying why. You can see exactly what changed, work on separate branches and merge them, and go back to any earlier version.

One distinction people often mix up: Git is the tool, on your computer. GitHub is a website that hosts Git repositories, so teams can share them. Everything in this section works without GitHub.

### Git’s vocabulary

{{picture 28-096-0 | Git’s vocabulary. Word Meaning; Repository the project plus its whole history (the hidden .git folder) Commit a saved snapshot, with an id, author, date and message Staging (git add) choosing what goes into the next commit; Branch a line of commits; main is the usual default; Merge bring one branch's commits into another; Remote a copy elsewhere, like GitHub; push sends commits, pull fetches them}}

Six words, and you can follow any conversation about Git. Repository: your project, plus its whole history, stored in a hidden folder called `.git`. Commit: a saved snapshot, with an id, author, date and message. Staging, with git add: choosing what goes into the next commit. You can commit some changes and not others. Branch: a line of commits. Main is the usual name for the default branch. Merge: bringing one branch’s commits into another.

And a remote: a copy of the repository somewhere else, like GitHub. Git push sends your commits there; git pull fetches others’ commits.

### git init, and a lot of untracked files

{{picture 28-097-0 | git init, and a lot of untracked files. Real output git version 2.43.0 a copy of ch28/code, after dotnet build; $ git init -b main; Initialized empty Git repository in gitdemo/.git/; $ git status --short; .github/; ?? TaskFlow.Tests/; ?? TaskFlow/; $ git status --short we # every untracked file; git status --short -c -E '/(binobj)/' # ..Of which in bin/ or obj/; 844; 691}}

Let’s put TaskFlow under version control. I used a copy of the chapter’s code, after building it, as you would have it on your computer. Git init, `-b` main, creates an empty repository, a hidden folder called `.git`, with main as the name of the first branch. Git status, `--short`, shows files Git doesn’t track yet, with two question marks. Here, it groups them by folder: the workflows folder, the two projects, and the solution.

How many files is that, really? Listing every one: 844 files. And 691 of them are in bin or obj folders: compiled output, which dotnet build recreates whenever needed. They don’t belong in the history. They’d make it enormous, and every build would show hundreds of changes.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-098-0 | Question: Why shouldn't bin/ and obj/ be committed? A) They're secret. B) They're rebuilt by dotnet build; storing them bloats history and adds noise. C) Git can't store them. D) They're too small.}}

A checkpoint. Why shouldn’t bin and obj be committed?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 28-098-2 | Question: Why shouldn't bin/ and obj/ be committed? A) They're secret. B) They're rebuilt by dotnet build; storing them bloats history and adds noise. C) Git can't store them. D) They're too small. Note: Commit what you write; generate the rest.}}

B. dotnet build recreates them whenever needed. Storing them would bloat the history, and every build would show hundreds of changed files, hiding the real changes. Commit what you write; generate the rest.

</details>

### .gitignore: what Git should never store

{{picture 28-099-0 | .gitignore: what Git should never store. Text in a terminal window. The text of the lesson describes it.}}

The fix is a file called `.gitignore`, which lists patterns Git should ignore. Dotnet new gitignore creates one written for .NET projects. Now: 155 untracked files, and zero in bin or obj. But look at the last line. `taskflow.db` is still listed! I had created that file the way running TaskFlow does. The .NET gitignore template doesn’t ignore SQLite database files. Git check ignore dash v explains which rule ignores a path. Bin: line 33 of the file. Obj: line 34.

And `taskflow.db`: no rule at all. That database contains every user’s email address and password hash. Committing it, and pushing it to GitHub, would publish them. Exactly the kind of leak we discussed in the last chapter.

### Three more lines

{{picture 28-100-0 | Three more lines. Real output - git version 2.43.0; $ # added to the end of .gitignore; # TaskFlow (Chapter 28): SQLite databases contain users' data; db; *.db-shm; *.db-wal; $ git check-ignore -v TaskFlow/taskflow.db}}

So I added three lines, with a comment explaining why: star `.db`, and the two extra files SQLite creates while a database is open, ending in dash shm and dash wal. And check again: now `taskflow.db` is ignored, by the star `.db` rule, near the end of the file. Lesson: a template is a starting point. Look at what git status lists before your first commit, and ask, for every file: should the whole world see this?

### Reading a .gitignore

{{picture 28-101-0 | Reading a .gitignore. Line Means; any folder called bin or Bin, anywhere any file ending in .db; a comment ignored by Git; explains why an exception: do track this one; /secrets.json only at the top level}}

A gitignore file is a list of patterns, one per line. Five forms cover almost everything. A folder name with a slash: that folder, anywhere. The square brackets mean either letter, so both bin and capital Bin. Star `.db`: any file ending in `.db`. A hash starts a comment. Use them to explain unusual rules, as we did. An exclamation mark makes an exception: track this one after all. And a leading /means: only at the top of the repository. Patterns only affect files Git isn’t tracking yet; a file already committed stays tracked until you remove it from Git.

### Commit the tests with the code

{{picture 28-102-0 | Commit the tests with the code. Tests are code. They go in the same repository, in the same commits. A change and its test, committed together, tell the whole story — and bisect can test any commit.}}

A small point that matters: tests are code, and they belong in the same repository as the app, in the same commits as the changes they test. A commit that adds Is Due Soon, together with its tests, tells the whole story: here’s the rule, and here’s the proof. And it’s what makes git bisect possible: every commit in history contains the tests that were true at that moment, so any commit can be checked.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-103-0 | Question: You committed taskflow.db last week, then added *.db to .gitignore. Is the database still in the repository? A) No, .gitignore removed it. B) Yes: .gitignore only affects untracked files, and history keeps old versions. C) Only on GitHub. D) It's encrypted.}}

A checkpoint. You committed `taskflow.db` last week, and then added star `.db` to the gitignore. Is the database still in the repository?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 28-103-2 | Question: You committed taskflow.db last week, then added *.db to .gitignore. Is the database still in the repository? A) No, .gitignore removed it. B) Yes: .gitignore only affects untracked files, and history keeps old versions. C) Only on GitHub. D) It's encrypted. Note: git rm --cached removes it from tracking; the old commits still contain it.}}

B. Yes. The gitignore only affects files Git isn’t tracking yet. You’d need git rm `--cached` to stop tracking it, and even then, last week’s commits still contain it. If it held real users’ data, treat it as leaked. That’s why the gitignore comes before the first commit.

</details>

### The first commit

{{picture 28-104-0 | The first commit. Text in a terminal window. The text of the lesson describes it.}}

Git add, dot: stage everything that isn’t ignored. Staging means: include this in the next commit. Status now shows a capital A, for added, in front of each file. 154 files: the source code, the tests, the settings, the gitignore itself, and the CI workflow you’ll see later. No bin, no obj, no database.

{{picture 28-105-0 | The first commit. Real output - git version 2.43.0; $ git commit -m "TaskFlow with tests (Chapter 28)"; git log; d4f67bf TaskFlow with tests (Chapter 28)}}

Git commit, `-m`, with a message: TaskFlow with tests. The snapshot is saved. Git log, `--oneline`, shows the history, one commit per line: a short id, the first seven characters of a long unique code, and the message. Before committing for the first time on your computer, tell Git your name and email, with git config. Every commit records them.

### Good commit messages

{{picture 28-106-0 | Good commit messages. Short first line: what and why characters); Imperative mood: "Add", "Fix", "Remove"; One logical change per commit; Bad: "stuff", "fixes", "wip"}}

Commit messages are notes to your future self, and to your team. A short first line, about 50 characters, saying what changed, and ideally why: due soon, three days instead of two. Written as a command: add, fix, remove. As if completing the sentence: this commit will… One logical change per commit, so it can be understood, reviewed, and reverted on its own, as the case study did. Bad messages: stuff, fixes, work in progress. In six months, they tell nobody anything. Including you.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-107-0 | Question: Which commit message Is best? A) fix. B) changes. C) Show due-soon count for 3 days instead of 2. D) asdf.}}

A checkpoint. Which commit message is best?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 28-107-2 | Question: Which commit message is best? A) fix. B) changes. C) Show due-soon count for 3 days instead of 2. D) asdf. Note: Says what and why; future readers (and bisect) benefit.}}

C. Show due soon count for three days instead of two. It says what changed, and hints why. In the case study, readable messages made the bisect result instantly understandable.

</details>

### A change: git diff, then commit

{{picture 28-108-0 | A change: git diff, then commit. Real output - git version 2.43.0; $ # change DueSoonDays from 2 to 3 in TaskFlow/appsettings.json; git diff; diff --git a/TaskFlow/appsettings.json b/TaskFlow/appsettings.json; index 631989a..fc2bc29 100644; ---; +++; @@ -11,6 +11,6; "AllowedHosts": "*", "TaskFlow": {; "SiteName": "TaskFlow", "DueSoonDays": 2; "DueSoonDays": 2}}

Now a change: due soon becomes three days instead of two, in `appsettings.json`. Git diff shows exactly what changed since the last commit. The file. Then a chunk of lines around the change: lines starting with minus were removed, plus were added. `DueSoonDays` two, became three. Everything else is context.

{{picture 28-109-0 | A change: git diff, then commit. Real output - git version 2.43.0; $ git commit -am "Due soon: 3 days instead of 2"; git log; 7672dc5 Due soon: 3 days instead of 2; d4f67bf TaskFlow with tests (Chapter 28)}}

Git commit, `-am`: dash a stages every changed file Git already tracks, `-m` gives the message. Two commits in the log now, newest first. A good message says why, not just what: three days instead of two.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-110-0 | Question: In git diff output, what do lines starting with - and + mean? A) Errors and warnings. B) Removed lines and added lines. C) Old and new commits. D) Comments.}}

A checkpoint. In git diff, what do lines starting with minus and plus mean?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 28-110-1 | Question: In git diff output, what do lines starting with - and + mean? A) Errors and warnings. B) Removed lines and added lines. C) Old and new commits. D) Comments. Note: A changed line appears as one removed (-) and one added (+).}}

B. Removed lines, and added lines. A changed line appears as one of each: the old version with minus, the new with plus.

{{picture 28-111-1 | A branch, and a merge. Real output - git version 2.43.0; git switch -c feature/footer; Switched to a new branch 'feature/footer'; $ # edit the footer in _Layout.cshtml; git commit -am "Footer: mention the tests"; git Log --oneline --all --graph; * d0373d1 Footer: mention the tests; * 7672dc5 Due soon: 3 days instead of 2; * d4f67bf TaskFlow with tests (Chapter 28); git switch main; grep -c "built with tests" TaskFlow/Views/Shared/_Layout.cshtml; Switched to branch ''main'}}

Branches let you work on something without disturbing the main line. Git switch, `-c`, creates a branch called `feature/footer`, and switches to it. A change to the footer, and a commit, on the branch. The log, with `--graph`, now has three commits. Switch back to main, and search for the new footer text: zero matches. On main, the change doesn’t exist yet. Git changed the files in the folder to match the branch.

{{picture 28-112-0 | A branch, and a merge. Real output - git version 2.43.0; $ git merge feature/footer; Updating 7672dc5..d0373d1; Fast-forward; TaskFlow/Views/Shared/_Layout.cshtml 2 +-; 1 file changed, 1 insertion(+), 1 deletion(-); * d0373d1 Footer: mention the tests; * 7672dc5 Due soon: 3 days instead of 2; TaskFlow with tests (Chapter 28)}}

Git merge `feature/footer` brings the branch’s commits into main. Git says fast forward: main had no new commits of its own, so it simply moved forward to the branch’s commit. If both had changed, Git would combine them, and ask for your help only if the same lines changed in both. Teams usually do this through pull requests on GitHub, where someone reviews the changes first.

</details>

### Everyday Git commands

{{picture 28-113-0 | Everyday Git commands. git status what changed, what's staged git add <file> stage changes; git commit -m save a snapshot; git log --oneline the history, briefly; git diff unstaged changes, line by line git switch -c <name> git switch <name> create change branch; git merge <branch> bring a branch in; git revert <id> undo a commit with a new commit}}

Here are the commands you used, on one slide. They cover most of everyday Git. Status: what changed, and what’s staged. Add: stage changes. Commit: save a snapshot. Log: the history. Diff: the exact changes. Switch: create and change branches. Merge: bring a branch in. And revert: undo a commit, safely, with a new commit. You’ll see that one in the case study.

### Undoing things in Git

{{picture 28-114-0 | Undoing things in Git. Situation Command Safe? Discard changes to a file (not loses those git restore <file>; committed) changes; Unstage a file git restore --staged <file> yes; Undo a commit that's already shared git revert <id> yes; Fix the last commit's message (not only if not; git commit --amend pushed yet) pushed git reset --hard <id> dangerous; commits away}}

Everyone needs to undo things. Here’s the safe way for each situation, from the least to the most drastic. Throw away uncommitted changes to a file: git restore. Careful: those changes are gone. Unstage a file you added by mistake: git restore, `--staged`. Nothing is lost. Undo a commit that others may already have: git revert, as in the case study. Fix the last commit’s message, before you’ve pushed it: git commit `--amend`. And git reset `--hard`, which moves a branch back and throws commits away. It has real uses, but it’s the one command that can lose work. Until you’re confident, prefer revert.

### How teams work: the GitHub flow

{{picture 28-115-0 | How teams work: the GitHub flow. Branch from main Commit, push Open a pull request feature/due-soon small steps "please review"; Merge into main A colleague reviews CI runs the tests then delete the branch comments, changes green or red}}

Here’s how most teams use Git and GitHub together. It’s called the GitHub flow. Create a branch from main, for one piece of work. Commit in small steps, and push the branch to GitHub. Open a pull request: a page on GitHub that shows the changes, and asks for them to be merged. CI runs the tests on the pull request, automatically, and shows green or red. A colleague reads the changes, and comments. A human reviewer might have asked: why remove My Tasks? And when the tests are green and the review is done: merge into main. Main always stays working.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-116-0 | Question: Git said "Fast-forward" when merging feature/footer. Why? A) The merge was quick. B) main had no new commits since the branch started, so it just moved forward. C) There was a conflict. D) The branch was deleted.}}

A checkpoint. Git said fast forward when merging. Why?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 28-116-2 | Question: Git said "Fast-forward" when merging feature/footer. Why? A) The merge was quick. B) main had no new commits since the branch started, so it just moved forward. C) There was a conflict. D) The branch was deleted. Note: No diverging history: nothing to combine.}}

B. Main had no new commits since the branch started, so there was nothing to combine: Git simply moved main forward to the branch’s latest commit.

</details>

### git show: one commit, in detail

{{picture 28-117-0 | git show: one commit, in detail. Text in a terminal window. The text of the lesson describes it.}}

Git show, `--stat`, describes one commit: here HEAD, the latest. Its full id, a forty-character code. The author and date, from git config. The message. And the statistics: one file changed, one line added, one removed. Without `--stat`, it shows the full diff instead.
