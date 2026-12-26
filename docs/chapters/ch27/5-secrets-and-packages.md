---
chapter: 27
lesson: 5
---

# Secrets and packages

## Secrets {: data-t="4431" }

### Secrets don’t belong in source code

{{picture 27-096-0 | Secrets don’t belong in source code. Passwords, API keys, connection strings with passwords: never in appsettings.json, never in Git. Code is copied, shared, backed up and published. A secret in code is a secret shared with everyone who sees the code.}}

Next: secrets. A real app has them: the password for a database server, a key for an email service, a key for a payment provider. Where do they go? Not in your code, and not in `appsettings.json`. Code gets copied, shared with colleagues, backed up, and, very often by accident, published on GitHub. Automated programs scan public repositories for keys all day long. A secret in your code is a secret shared with everyone who will ever see that code, now and in the future.

### Where configuration comes from (later wins)

{{picture 27-097-0 | Where configuration comes from (later wins). Source Example Good for 'SiteName': 'TaskFlow' appsettings.json defaults, no secrets appsettings.Development.json 'SiteName': 'TaskFlow (dev)' development defaults User secrets (Development secrets on your own dotnet user-secrets set ... only) computer Environment variables ConnectionStrings_TaskFlow= secrets on a server Command line --TaskFlow:SiteName=... one-off overrid…}}

Configuration in ASP.NET Core comes from several sources, read in order, and when two sources set the same key, the later one wins. Here’s the list again, from the point of view of secrets. `appsettings.json`: defaults, and no secrets, because it’s in your code. `appsettings.Development.json`: development defaults. Also in your code. Also no secrets. User secrets: a file on your own computer, outside the project folder, read only in Development. For secrets while you develop. Environment variables: set on the server.

For secrets in production. Hosting platforms have a settings page for them, as you’ll see in Chapter 29. And the command line, for one-off overrides.

### CHECKPOINT - PAUSE AND THINK

{{picture 27-098-0 | CHECKPOINT - PAUSE AND THINK. appsettings.json says SiteName = TaskFlow; an environment variable TaskFlow__SiteName = Demo is set. What does the app use? A) TaskFlow rB Demo rc) Both, joined D An error}}

A checkpoint. `appsettings.json` says the site name is TaskFlow, and an environment variable, TaskFlow `__Site` Name, says Demo. What does the app use?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 27-098-2 | CHECKPOINT - PAUSE AND THINK. appsettings.json says SiteName = TaskFlow; an environment variable TaskFlow__SiteName = Demo is set. What does the app use? A) TaskFlow rc) Both, joined D An error Environment variables come later in the list, so they win.}}

B. Demo. Environment variables come later in the list, so they override the JSON file. That’s what makes them useful on servers: the same code, with different settings, without changing any file.

</details>

### dotnet user-secrets

{{picture 27-099-0 | dotnet user-secrets. Real output - .NET SDK 10.0.114 - in TaskFlow's folder $ dotnet user-secrets init Set UserSecretsId to '0043b07f-141f-4b53-8b57-eaéd11acd20a' for MSBuild project '/home/you/projects/TaskFlow/TaskFlow.csproj'. $ dotnet user-secrets set 'ConnectionStrings:TaskFlow' 'Data Source=taskflow-secret.db' Successfully saved ConnectionStrings:TaskFlow to the secret store. $ dotnet user-secrets list Connecti…}}

Let’s try user secrets on TaskFlow. TaskFlow has no real secret yet: a SQLite file needs no password. So I’ll use the connection string, because on a real database server, it would contain a password. First, dotnet user secrets init. It gives the project a `UserSecretsId`, a unique identifier, stored in the project file. Then set: the key, `ConnectionStrings:TaskFlow`, and the value: data `Source=taskflow-secret.db`, a different file, so we can see the setting being used. Successfully saved.

And list shows what’s stored. Notice the colon in the key: it separates the section, ConnectionStrings, from the name, TaskFlow, as in the JSON files.

### Which environment am I in?

{{picture 27-100-0 | Which environment am I in?. Environment Secrets come from Typical place Development your computer user secrets Staging (optional) a test server, like production environment variables / secret store Production the real server environment variables / secret store}}

User secrets are only read in Development, so it’s worth being clear about environments. Development: your computer. Settings from `appsettings.Development.json`, and user secrets. Staging, which is optional: a test server set up like production, where you try a release before real users see it. And Production: the real server. No user secrets: environment variables, or a dedicated secret store offered by the hosting platform, like Azure Key Vault. And remember the surprise from the HTTPS section: the environment is only what the app really reports, so check the log line.

### Where the secret really lives

{{picture 27-101-0 | Where the secret really lives. Real output - NET SDK 10.0.114 - outside the project folder $ cat ~/.microsoft/usersecrets/0043b07f-141f-4b53-8b57-ea6d11acd20a/secrets.json ( 'ConnectionStrings:TaskFlow': 'Data Source=taskflow-secret.db' ) $ dotnet run # then: ls *.db taskflow-secret.db taskflow.db}}

Where is it stored? Not in the project. On Linux and macOS, in a folder called dot microsoft, `/user` secrets, /the project’s id, in a file called `secrets.json`. On Windows, it’s under your user profile’s App Data folder. It’s a plain JSON file. It’s not encrypted: user secrets keep secrets out of your code, not away from someone who can use your computer. Then I ran TaskFlow, and listed the database files: `taskflow-secret.db` had appeared, next to the usual `taskflow.db`. The app read its connection string from user secrets, which override `appsettings.json`.

### CHECKPOINT - PAUSE AND THINK

{{picture 27-102-0 | CHECKPOINT - PAUSE AND THINK. Your teammate clones TaskFlow from Git and runs it. Do they get your user secrets? No: secrets.json lives in your user profile, A) Yes, they're in the project folder bs ) outside the project rc) Only on Windows D Only if they run dotnet user-secrets init}}

A checkpoint. Your teammate clones TaskFlow from Git, and runs it. Do they get your user secrets?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 27-102-2 | CHECKPOINT - PAUSE AND THINK. Your teammate clones TaskFlow from Git and runs it. Do they get your user secrets? A) Yes, they're in the project folder Cs ) No: secrets.json lives in your user profile, outside the project rc) Only on Windows D Only if they run dotnet user-secrets init That's the point: the secret never enters the project folder, so it can't be committed.}}

B. No. The secrets file lives in your user profile, outside the project folder, so it’s never committed, and never shared. Your teammate sets their own secrets, on their own computer. The project file only contains the id that links the two.

</details>

### Don’t commit what you don’t mean to share

{{picture 27-103-0 | Don’t commit what you don’t mean to share. taskflow.db, bin/, obj/, .env files, keys... A .gitignore file lists what Git should never store. You'll create one in the next chapter.}}

Secrets also leak through files nobody meant to share. TaskFlow’s database file, `taskflow.db`, contains users’ email addresses and password hashes. Build folders, bin and obj, contain compiled copies of everything, including any setting you once typed into a file. And some tools use files called `.env` for secrets. Git, the version control system you’ll meet in the next chapter, uses a file called `.gitignore`, listing what it should never store. Creating it before your first commit is a security step, not just tidiness. We’ll do it together in Chapter 28.

### On a server: an environment variable

{{picture 27-104-0 | On a server: an environment variable. Real output - .NET SDK 10.0.114 - the same setting, from an environment variable $ ConnectionStrings__TaskFlow='Data Source=from-env.db' dotnet run # then: ls *.db from-env.db taskflow-secret.db taskflow.db $ dotnet user-secrets clear && dotnet user-secrets list No secrets configured for this application.}}

On a server, you’d use an environment variable instead. Its name uses two underscores where the JSON key has a colon, because colons aren’t allowed in variable names everywhere. I set it just for one run, and listed the files again: `from-env.db` appeared. Environment variables come after user secrets, so they won. Finally, dotnet user secrets clear, to remove the experiment, and list: no secrets configured. The User Secrets Id stays in the project file, ready for real secrets later.

### If a secret leaks anyway

{{picture 27-105-0 | If a secret leaks anyway. Change it (rotate) immediately: the old value is burned Deleting it from the code is not enough: Git keeps history Check the logs of the service it protected Then find out how it leaked, and fix that}}

Mistakes happen. If a secret ends up in code, a chat message, or a screenshot, here’s what to do. First, change it immediately. Security people call it rotating the secret. Once a secret has been seen, the old value is burned, forever. Deleting it from the code is not enough. Git, which you’ll meet in the next chapter, keeps every old version, so the secret is still in the history. Check the logs of the service the secret protected: was it used by someone else?

And then find out how it leaked, and fix that, so it can’t happen again. GitHub, for example, scans pushed code for many kinds of keys, and can warn you, but by then it’s already out.

### CHECKPOINT - PAUSE AND THINK

{{picture 27-106-0 | CHECKPOINT - PAUSE AND THINK. Why does the environment variable use ConnectionStrings__TaskFlow, with two underscores? Colons aren't allowed in variable names A) It's atypo everywhere, so __ stands for : © To hide it D Two underscores mean secret ASP.NET Core reads __ in variable names as the section separator.}}

A checkpoint. Why does the environment variable’s name use two underscores, where the JSON key has a colon?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Colons aren’t allowed in environment variable names on every operating system, so ASP.NET Core reads a double underscore as the section separator. `ConnectionStrings`, double underscore, TaskFlow, means `ConnectionStrings:TaskFlow`.

</details>

## Your dependencies {: data-t="4949" }

### Checking the packages you depend on

{{picture 27-107-0 | Checking the packages you depend on. Real output - .NET SDK 10.0.114 - in TaskFlow's folder $ dotnet List package --vuLnerable --include-transitive The following sources were used: https://api.nuget.org/v3/index.json The given project ~TaskFlow has no vulnerable packages given the current sources. $ dotnet List package --outdated The following sources were used: https://api.nuget.org/v3/index.json The given project ~…}}

One more layer that’s easy to forget: other people’s code. TaskFlow depends on NuGet packages, and they depend on more packages, called transitive dependencies. When a security problem is found in a package version, it’s published in a public database. The dotnet tool can check your project against it. Dotnet list package, `--vulnerable`, `--include` transitive. The answer, today: the given project TaskFlow has no vulnerable packages, given the current sources. Good. And `--outdated`: no updates. Today. These answers change over time, as problems are found and fixes are released, which is why real teams run these checks regularly, often automatically, every time code is pushed. We’ll come back to that in Chapter 28.

### CHECKPOINT - PAUSE AND THINK

{{picture 27-108-0 | CHECKPOINT - PAUSE AND THINK. dotnet list package --vulnerable reports a problem in a package TaskFlow doesn't reference directly. What does that mean? It's a transitive dependency: one of your A) It's not your problem Cs ) packages uses it, so your app does too rc) The tool is wrong D Only the package's author is affected Transitive dependencies run inside your app like any other code. Update the package that brings…}}

A checkpoint. The vulnerable check reports a problem in a package TaskFlow doesn’t reference directly. What does that mean?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. It’s a transitive dependency: one of your packages uses it, so it runs inside your app, like any other code. Usually the fix is updating the package that brings it in, to a version that uses a fixed version.

</details>

### How much code you didn’t write

{{picture 27-109-0 | How much code you didn’t write. Real output - .NET SDK 10.0.114 - dotnet list package --include-transitive (recorded by hand) $ dotnet List package --include-transitive Top-level packages: 4 Transitive packages: 30 some of them: Humanizer.Core Microsoft.Build. Framework Microsoft.CodeAnalysis.Analyzers Microsoft.CodeAnalysis.Common Microsoft.CodeAnalysis.CSharp Microsoft.CodeAnalysis.CSharp.Workspaces Microsoft.CodeA…}}

To see why the transitive part matters, I listed every package TaskFlow uses. 4 packages that we added ourselves. And 30 more, that they brought in: the SQLite engine’s native library, code analysis tools used by EF Core’s design-time features, `Newtonsoft.Json`, and others. All of that is code you didn’t write, and most of it you’ve never heard of. That’s normal, and fine: reusing well-maintained packages is far safer than writing everything yourself. But it’s why an automatic check, run regularly, is part of security. You can’t watch 34 projects’ security announcements by hand.
