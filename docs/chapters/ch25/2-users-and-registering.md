---
chapter: 25
lesson: 2
---

# Users and registering

## Users in TaskFlow {: data-t="1539" }

### Models/User.cs

{{code 25/TaskFlow/Models/User.cs 4-19}}

Now TaskFlow. A new entity, User. An Id. An Email, which will be unique. A `DisplayName`, the name shown at the top of each page. And `PasswordHash`: never the password, only what Password Hasher produces. `IsAdmin`: the very first account will be an administrator. `CreatedOn`. And two properties that will slow down password guessing: the number of failed sign-ins, and a time until which the account is locked. And two navigation properties: a user’s tasks, and their projects. Every task and every project will belong to someone.

### Now TaskFlow: accounts

{{picture 25-035-0 | Now TaskFlow: accounts. A Users table, owners for tasks and projects, and registration; Built with what you know: an entity, a migration, a service, a controller, and forms.}}

Now TaskFlow. Everything in this part uses tools you already know from the last three chapters: an entity, a migration, a service, a controller, and forms. What’s new is the purpose: knowing who each person is. In order: the User entity, owners for tasks and projects, the migration, and the registration logic. Then, in the next part, signing in.

### TaskItem and Project: an owner

{{picture 25-036-0 | TaskItem and Project: an owner. // Chapter 25: who owns this task. Null only for tasks from before users existed. public User? User { get; set; } }}

`TaskItem` gets a User Id, and a User navigation property: exactly the pattern you used for Project Id in the last chapter. Project gets the same two lines. Why nullable? The tasks already in the database were created before anyone had an account, so they have no owner yet. A required column would force us to invent one during the migration. Instead, we’ll let the first person who registers adopt them, as you’ll see.

### The context: users, and who owns what

{{code 25/TaskFlow/Data/TaskFlowDbContext.cs 37-52}}

The context. Each task has one user, a user has many tasks, the foreign key is `UserId`, and restrict on delete: a user with tasks can’t simply vanish. Projects change their unique rule. Until now, no two projects could share a name. But now two different people may both want a project called Office move. So the unique index covers two columns: `UserId` and Name together. Unique per user.

{{code 25/TaskFlow/Data/TaskFlowDbContext.cs 49-64}}

And the user’s rules. Email is required, at most 254 characters, the longest an email address can be, and NOCASE, so capitals don’t matter, as you learned in the last chapter. A unique index on it: one account per email address. And the password hash is required.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-039-0 | Question: Why did the unique index on project names become (UserId, Name)? A) To make it faster. B) So different users may each have a project with the same name. C) Because SQLite requires two columns. D) To allow duplicates for one user.}}

Checkpoint. Why did the project name’s unique index change to cover two columns?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 25-039-2 | Question: Why did the unique index on project names become (UserId, Name)? A) To make it faster. B) So different users may each have a project with the same name. C) Because SQLite requires two columns. D) To allow duplicates for one user. Note: Ana and Ben may both have 'Office move'; one user still can't have two.}}

B. So that different users may each have their own Office move, while one user still can’t have two projects with the same name.

</details>

### The migration AddUsers (first part)

{{picture 25-040-0 | The migration AddUsers (first part). Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - dotnet ef migrations script AddTaskVersion AddUsers; $ dotnet ef migrations add AddUsers; dotnet ef migrations script AddTaskVersion AddUsers`: BEGIN TRANSACTION; DROP INDEX "IX_Projects_Name"; ALTER TABLE "Tasks" ADD "UserId" INTEGER NULL; ALTER TABLE "Projects" ADD "UserId" INTEGER NULL}}

Then the migration, `AddUsers`, and its SQL, which you know how to read. Drop the old unique index on project names. Add `UserId` to Tasks and to Projects.

{{picture 25-041-0 | The migration AddUsers (first part). Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - dotnet ef migrations script AddTaskVersion AddUsers; $ #; CREATE TABLE "Users" (; "Id" INTEGER NOT NULL CONSTRAINT "PK_Users" PRIMARY KEY AUTOINCREMENT, "Email" TEXT COLLATE NOCASE NOT NULL, "DisplayName" TEXT NOT NULL, "PasswordHash" TEXT NOT NULL, "IsAdmin" INTEGER NOT NULL, "CreatedOn" TEXT NOT NULL, "FailedSignIns" INTEGER NOT NULL, "LockedUntil" TEXT NULL; CREATE INDEX "IX_Tasks_UserId" ON "Tasks" ("UserId") … The picture shows more.}}

Create the Users table: notice Email, collate NOCASE. Then the indexes, including the new two-column one on Projects, and the unique one on email. After this part, the SQL rebuilds both the Projects and Tasks tables, to add the foreign keys, the way you saw in the last chapter. Our data has no duplicates to break the new rules, so I let the app apply it with Migrate Async when it started. On data you care about, take a backup first. The log said: applying migration `AddUsers`.

### The Users table, as created

{{picture 25-042-0 | The Users table, as created. Real output - sqlite3 taskflow.db ".schema Users"; $ sqlite3 taskflow.db ".schema Users"; CREATE TABLE IF NOT EXISTS "Users" (; "Id" INTEGER NOT NULL CONSTRAINT "PK_Users" PRIMARY KEY AUTOINCREMENT, "Email" TEXT COLLATE NOCASE NOT NULL, "DisplayName" TEXT NOT NULL, "PasswordHash" TEXT NOT NULL, "IsAdmin" INTEGER NOT NULL, "CreatedOn" TEXT NOT NULL, "FailedSignIns" INTEGER NOT NULL, "LockedUntil" TEXT NULL; CREATE UNIQUE INDEX "IX_Users_Email" ON "Users" ("Email")}}

And the Users table in the database, as the migration created it. Email: text, collate NOCASE, not null. `PasswordHash`: text, not null. Is Admin: an integer, zero or one. `LockedUntil`: text, null allowed, because SQLite stores dates and times as text. And the unique index on Email.

### The migration’s second part: rebuilding two tables

{{picture 25-043-0 | The migration’s second part: rebuilding two tables. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - dotnet ef migrations script AddTaskVersion AddUsers (continued); $ the new Projects table; CREATE TABLE "ef_temp_Projects" (; "Id" INTEGER NOT NULL CONSTRAINT "PK_Projects" PRIMARY KEY AUTOINCREMENT, "Description" TEXT NULL, "Name" TEXT COLLATE NOCASE NOT NULL, "UserId" INTEGER NULL, CONSTRAINT "FK_Projects_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE RESTRICT; INSERT INTO "ef_temp_Projects" ("Id", "Description", "Name", "UserId") … The picture shows more.}}

And the migration’s second part, which you can now read fluently. Create EF temp Projects, with the foreign key to Users. Copy the rows.

{{picture 25-044-0 | The migration’s second part: rebuilding two tables. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - dotnet ef migrations script AddTaskVersion AddUsers (continued); $ the new Tasks table; CREATE TABLE "ef_temp_Tasks" (; "Id" INTEGER NOT NULL CONSTRAINT "PK_Tasks" PRIMARY KEY AUTOINCREMENT, "CreatedOn" TEXT NULL, "Done" INTEGER NOT NULL, "Due" TEXT NULL, "Notes" TEXT NULL, "Priority" TEXT NOT NULL DEFAULT 'Medium', "ProjectId" INTEGER NULL, "Title" TEXT NOT NULL, "UserId" INTEGER NULL, "Version" INTEGER NOT NULL, CONSTRAINT "CK_Tasks_Priority" CHECK (Priority IN … The picture shows more.}}

Create EF temp Tasks, with three constraints now: the priority check, the foreign key to Projects, and the new one to Users. Copy the rows. Commit. Then, in the next transaction, the old tables are dropped and the new ones renamed, and then the indexes. The same table rebuild as last chapter, for two tables at once.

### Guided exercise 2: add users to your TaskFlow

{{picture 25-045-0 | Guided exercise 2: add users to your TaskFlow. Step Do this You should see; 1 Add Models/User.cs; UserId + User to and; dotnet build: succeeded Project; Context: the relationships, Email NOCASE; 2 + unique, Name) unique dotnet build: succeeded; 3 sqlite3 taskflow.db ".backup before-users.db" a backup file; 4 dotnet ef migrations add AddUsers; read it IX_Projects_Name; 5 dotnet ef database update Done. 6 sqlite3: Users Email TEXT COLLATE NOCASE NOT; NULL}}

Guided exercise two: add users to your own TaskFlow. The User class, and the owner properties on tasks and projects. The context: the DbSet, the relationships, and the indexes. Back up the database. Create the migration, and read it before applying it. Apply it. And check the schema with sqlite3.

## Registering {: data-t="1891" }

### Models/AccountInputs.cs: the two forms

{{code 25/TaskFlow/Models/AccountInputs.cs 9-24}}

Two input classes, for the two forms. Register Input: an email, checked with the `EmailAddress` attribute, which catches obvious mistakes but can’t prove the address exists. A display name. A password, at least ten characters. `DataType` Password makes `asp-for` write `type="password"`, so the browser hides what’s typed. And Confirm Password, with the Compare attribute: it must equal Password. Typing a new password twice catches typing mistakes, which matter more when you can’t see what you typed.

{{code 25/TaskFlow/Models/AccountInputs.cs 26-41}}

And `SignInInput`: email, password, and `RememberMe`, a tick box which decides whether the cookie survives closing the browser.

### Views/Account/Register.cshtml: help the browser help people

{{code 25/TaskFlow/Views/Account/Register.cshtml 11-26}}

The register view, from the same pattern as every form so far, with one new detail worth knowing: the autocomplete attributes. `autocomplete="email"`, on the email box. Name, on the name. And on both password boxes: `autocomplete="new-password"`. That tells the browser, and password managers, that this is a new password: so they offer to generate a strong one, and to save it. On the sign-in page, the boxes say username and current password, so the saved password is filled in. Helping password managers is one of the easiest ways to help people use strong, unique passwords.

### AccountService.RegisterAsync

{{code 25/TaskFlow/Services/AccountService.cs 35-50}}

The rules live in a service, `AccountService`. `RegisterAsync`. First, is the email taken? Then: is this the very first account? If so, it will be the administrator. The key line: `PasswordHash` becomes `_hasher.HashPassword`, of the user, and the typed password. The typed password is used once, here, and never stored.

{{code 25/TaskFlow/Services/AccountService.cs 54-71}}

Save, with the unique index as the final guarantee, as in the last chapter. Then, for the first user only: every task and project that belongs to nobody is given to them, with two `ExecuteUpdateAsync` calls. That’s how the tasks from before accounts existed find an owner. A decision like this deserves a log line, and it logs the user’s id, not their email address: personal data stays out of logs, as promised in Chapter 23.

### A risk to know: ’the first user is the admin’

{{picture 25-051-0 | A risk to know: ’the first user is the admin’. Fine on your computer Dangerous on a public server; if a stranger registers first after you register first, so you're the admin deployment, they're the admin — and own the old tasks}}

A risk worth naming, about a shortcut TaskFlow takes. The first registered user becomes the administrator. On your own computer, that’s you, and it’s convenient. But imagine deploying a fresh copy to a public server, and a stranger finds it before you register. They’d become the administrator, and adopt the old tasks. Real apps create the first admin another way: a setup command run on the server, or a setting with the admin’s email. We’ll come back to this when deploying, in Chapter 29. Shortcuts are fine, as long as you know where they stop being safe.

### We don’t check that the email is real

{{picture 25-052-0 | We don’t check that the email is real. What [EmailAddress] checks What it can't check; that the address exists, or belongs to the; person — only an email with a link can}}

Another honest limit. The `EmailAddress` attribute checks the shape of the address: something, at, something. It can’t check that the address exists, or that it belongs to the person typing it. Anyone could register with someone else’s address. Only sending an email with a link, and waiting for the click, proves it, which is what Identity’s confirmation does. For TaskFlow, the email is just a username; for an app that sends emails, confirmation matters.

### AccountService.CheckAsync: checking a password

{{code 25/TaskFlow/Services/AccountService.cs 76-90}}

`CheckAsync`, for signing in. Find the user by email. If there’s none: return Failed. But first, notice the line before it: it hashes the password anyway, and throws the result away. Why? Hashing takes about a fifth of a second. Without this line, an unknown email would answer instantly, and a known one slowly, and an attacker could time the answers to find out which emails have accounts. Is the account locked? Then `LockedOut`, without even checking the password.

{{code 25/TaskFlow/Services/AccountService.cs 99-114}}

Verify the password. If it fails, count it. At five failures, lock the account for five minutes, reset the count, and log a warning.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-055-0 | Question: Why does CheckAsync hash the typed password even when no user has that email? A) By mistake. B) So both answers take about the same time. C) To create the account. D) To log it.}}

If it succeeded but needs a rehash, store a fresh hash with today’s settings. Then clear the failures, save, and return Success, with the user.

{{picture 25-056-0 | Question: Why does CheckAsync hash the typed password even when no user has that email? A) By mistake. B) So both answers take about the same time. C) To create the account. D) To log it. Note: A hash takes ~0.17 s here; answering instantly for unknown emails would reveal which emails exist.}}

Checkpoint. Why does `CheckAsync` hash the password even when there’s no user with that email?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. So that both answers take about the same time. Otherwise, an attacker could tell from the speed of the reply whether an email has an account, even though the message is identical.

</details>

### Lockout, attempt by attempt

{{picture 25-057-0 | Lockout, attempt by attempt. Attempt Password FailedSignins Answer; 1-4 wrong Email or password is incorrect. locked; reset to; 5 wrong 0 Email or password is incorrect. 6 (within 5 Too many wrong passwords. Please right 0; minutes) wait... right 0 signed in; minutes}}

The lockout rules, attempt by attempt, matching what the real test showed later. Attempts one to four, wrong: counted, with the usual message. The fifth wrong one: the account is locked until five minutes from now, and the counter starts again. The message is still the usual one. Then even the right password is refused, with the lockout message. After five minutes, the right password works, and the counter is cleared. The numbers are constants at the top of `AccountService`, so they’re easy to find and change.

### The constants

{{picture 25-058-0 | The constants. TaskFlow/Services/AccountService.cs; public const int MaxFailedSignIns = 5; public static readonly TimeSpan LockoutTime = TimeSpan.FromMinutes(5)}}

Here they are: a constant, `MaxFailedSignIns`, five, and a static read-only `LockoutTime`, five minutes. A `TimeSpan` can’t be a constant in C#, so it’s static read-only instead, which behaves the same for us. And because `CheckAsync` takes the time from `TimeProvider`, from Chapter 21, the lockout can be tested in Chapter 28 without waiting five real minutes.

### Program.cs: the services

{{picture 25-059-0 | Program.cs: the services. TaskFlow/Program.cs; builder.Services.AddHttpContextAccessor(); builder.Services.AddScoped<ICurrentUser, CurrentUser>(); builder.Services.AddScoped<AccountService>()}}

And the registrations. `IPasswordHasher` of User, provided by `PasswordHasher` of User, from ASP.NET Core, and `AccountService`. Both scoped, because `AccountService` uses the scoped context. The first two lines are for the next part: knowing who’s signed in.

### Registering: what to remember

{{picture 25-060-0 | Registering: what to remember. The input class: email, name, password twice; Hash once, at registration; never keep the password; Unique email, ignoring capitals; Old data adopted by the first user; Log ids, not emails or passwords}}

Registration, in five lines. The register form has an email, a name, and the password twice, with Compare. The password is hashed once, at registration, and never kept. Emails are unique, ignoring capitals, with the database as the guarantee. Data from before accounts existed is adopted by the first user, and that’s logged. Logs record user ids, never emails, and never passwords.

### Why IHttpContextAccessor?

{{picture 25-061-0 | Why IHttpContextAccessor? Controllers and views Services (repositories); are created by dependency injection; gives them the current request; already have HttpContext and User: just use them}}

A quick word on `IHttpContextAccessor`. Controllers and views already have `HttpContext`, and User, as properties: in a controller, you can just write User. But the repository isn’t a controller: it’s an ordinary class, created by dependency injection. It has no `HttpContext` of its own. `IHttpContextAccessor` is a small service that gives it the current request’s. We wrap it in I Current User, so repositories ask a simple question, who is it, and don’t need to know about cookies or claims. That also makes them easy to test, in Chapter 28, with a fake current user.

### A test checklist for accounts

{{picture 25-062-0 | A test checklist for accounts. Try Expect; Register with a short password, and a mismatch both messages; nothing saved Register the same email in other capitals 'There is already an Sign in: wrong password; unknown email the same message, twice; Five wrong passwords, then the right one the lockout message; A private page while signed out sign-in, then back to that page ?returnUrl=https://... (another site) you land on /tasks; Search the log for emails and passwords nothing found}}

Before we sign anyone in, here’s the test checklist for accounts. Every line is something you’ll see tested, for real, in the next minutes. Bad registrations. Duplicate emails, in other capitals. The two sign-in failures, which must look identical. Lockout. The return address. An outside return address. And the log. Use this list on any app with accounts.
