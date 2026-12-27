---
chapter: 25
lesson: 2
---

# Users and registering

## Users in TaskFlow {: data-t="1539" }

### Models/User.cs

{{code 25/TaskFlow/Models/User.cs 4-19}}

Now TaskFlow. A new entity, `User`. An `Id`. An `Email`, which will be unique. A `DisplayName`, the name shown at the top of each page. And `PasswordHash`: never the password, only what `PasswordHasher` produces. `IsAdmin`: the very first account will be an administrator. `CreatedOn`. And two properties that will slow down password guessing: the number of failed sign-ins, and a time until which the account is locked. And two navigation properties: a user’s tasks, and their projects. Every task and every project will belong to someone.

### Now TaskFlow: accounts

> **A Users table, owners for tasks and projects, and registration**
>
> Built with what you know: an entity, a migration, a service, a controller, and forms.

Now TaskFlow. Everything in this part uses tools you already know from the last three chapters: an entity, a migration, a service, a controller, and forms. What’s new is the purpose: knowing who each person is. In order: the `User` entity, owners for tasks and projects, the migration, and the registration logic. Then, in the next part, signing in.

### TaskItem and Project: an owner

{{code 25/TaskFlow/Models/TaskItem.cs 18-20}}

`TaskItem` gets a `UserId`, and a `User` navigation property: exactly the pattern you used for `ProjectId` in the last chapter. `Project` gets the same two lines. Why nullable? The tasks already in the database were created before anyone had an account, so they have no owner yet. A required column would force us to invent one during the migration. Instead, we’ll let the first person who registers adopt them, as you’ll see.

### The context: users, and who owns what

{{code 25/TaskFlow/Data/TaskFlowDbContext.cs 37-52}}

The context. Each task has one user, a user has many tasks, the foreign key is `UserId`, and deletes use `Restrict`: a user with tasks can’t simply vanish. Projects change their unique rule. Until now, no two projects could share a name. But now two different people may both want a project called “Office move”. So the unique index covers two columns: `UserId` and `Name` together. Unique per user.

{{code 25/TaskFlow/Data/TaskFlowDbContext.cs 49-64}}

And the user’s rules. `Email` is required, at most 254 characters, the longest an email address can be, and `NOCASE`, so capitals don’t matter, as you learned in the last chapter. A unique index on it: one account per email address. And the password hash is required.

### Quick check

{{ask ch25-q21}}

### The migration AddUsers (first part)

```text
$ dotnet ef migrations add AddUsers
$ dotnet ef migrations script AddTaskVersion AddUsers
BEGIN TRANSACTION;
DROP INDEX "IX_Projects_Name";

ALTER TABLE "Tasks" ADD "UserId" INTEGER NULL;

ALTER TABLE "Projects" ADD "UserId" INTEGER NULL;
```

Then the migration, `AddUsers`, and its SQL, which you know how to read. Drop the old unique index on project names. Add `UserId` to `Tasks` and to `Projects`.

```text
# …continued
CREATE TABLE "Users" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Users" PRIMARY KEY AUTOINCREMENT,
    "Email" TEXT COLLATE NOCASE NOT NULL,
    "DisplayName" TEXT NOT NULL,
    "PasswordHash" TEXT NOT NULL,
    "IsAdmin" INTEGER NOT NULL,
    "CreatedOn" TEXT NOT NULL,
    "FailedSignIns" INTEGER NOT NULL,
    "LockedUntil" TEXT NULL
);

CREATE INDEX "IX_Tasks_UserId" ON "Tasks" ("UserId");

CREATE UNIQUE INDEX "IX_Projects_UserId_Name" ON "Projects" ("UserId", "Name");

CREATE UNIQUE INDEX "IX_Users_Email" ON "Users" ("Email");
```

Create the `Users` table: notice `COLLATE NOCASE` on `Email`. Then the indexes, including the new two-column one on `Projects`, and the unique one on `Email`. After this part, the SQL rebuilds both the `Projects` and `Tasks` tables, to add the foreign keys, the way you saw in the last chapter. Our data has no duplicates to break the new rules, so I let the app apply it with `MigrateAsync` when it started. On data you care about, take a backup first. The log said that it was applying the migration `AddUsers`.

### The Users table, as created

```text
$ sqlite3 taskflow.db ".schema Users"
CREATE TABLE IF NOT EXISTS "Users" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Users" PRIMARY KEY AUTOINCREMENT,
    "Email" TEXT COLLATE NOCASE NOT NULL,
    "DisplayName" TEXT NOT NULL,
    "PasswordHash" TEXT NOT NULL,
    "IsAdmin" INTEGER NOT NULL,
    "CreatedOn" TEXT NOT NULL,
    "FailedSignIns" INTEGER NOT NULL,
    "LockedUntil" TEXT NULL
);
CREATE UNIQUE INDEX "IX_Users_Email" ON "Users" ("Email");
```

And the `Users` table in the database, as the migration created it. `Email`: text, `COLLATE NOCASE`, `NOT NULL`. `PasswordHash`: text, `NOT NULL`. `IsAdmin`: an integer, zero or one. `LockedUntil`: text, null allowed, because SQLite stores dates and times as text. And the unique index on `Email`.

### The migration’s second part: rebuilding two tables

```text
# …continued: the new Projects table
CREATE TABLE "ef_temp_Projects" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Projects" PRIMARY KEY AUTOINCREMENT,
    "Description" TEXT NULL,
    "Name" TEXT COLLATE NOCASE NOT NULL,
    "UserId" INTEGER NULL,
    CONSTRAINT "FK_Projects_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE RESTRICT
);

INSERT INTO "ef_temp_Projects" ("Id", "Description", "Name", "UserId")
SELECT "Id", "Description", "Name", "UserId"
FROM "Projects";
```

And the migration’s second part, which you can now read fluently. It creates `ef_temp_Projects`, with the foreign key to `Users`. Copy the rows.

```text
# …and the new Tasks table
CREATE TABLE "ef_temp_Tasks" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Tasks" PRIMARY KEY AUTOINCREMENT,
    "CreatedOn" TEXT NULL,
    "Done" INTEGER NOT NULL,
    "Due" TEXT NULL,
    "Notes" TEXT NULL,
    "Priority" TEXT NOT NULL DEFAULT 'Medium',
    "ProjectId" INTEGER NULL,
    "Title" TEXT NOT NULL,
    "UserId" INTEGER NULL,
    "Version" INTEGER NOT NULL,
    CONSTRAINT "CK_Tasks_Priority" CHECK (Priority IN ('High', 'Medium', 'Low')),
    CONSTRAINT "FK_Tasks_Projects_ProjectId" FOREIGN KEY ("ProjectId") REFERENCES "Projects" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_Tasks_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE RESTRICT
);

INSERT INTO "ef_temp_Tasks" ("Id", "CreatedOn", "Done", "Due", "Notes", "Priority", "ProjectId", "Title", "UserId", "Version")
SELECT "Id", "CreatedOn", "Done", "Due", "Notes", "Priority", "ProjectId", "Title", "UserId", "Version"
FROM "Tasks";

COMMIT;
```

Then it creates `ef_temp_Tasks`, with three constraints now: the priority check, the foreign key to `Projects`, and the new one to `Users`. Copy the rows. Commit. Then, in the next transaction, the old tables are dropped and the new ones renamed, and then the indexes. The same table rebuild as last chapter, for two tables at once.

### Guided exercise 2: add users to your TaskFlow

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | Add Models/User.cs; UserId + User to TaskItem and Project | `dotnet build`: succeeded |
| 2 | Context: `DbSet<User>`, the relationships, Email NOCASE + unique, (UserId, Name) unique | `dotnet build`: succeeded |
| 3 | `sqlite3 taskflow.db ".backup before-users.db"` | a backup file |
| 4 | `dotnet ef migrations add AddUsers`; read it | CreateTable Users; DropIndex IX_Projects_Name |
| 5 | `dotnet ef database update` | Done. |
| 6 | sqlite3: `.schema Users` | Email TEXT COLLATE NOCASE NOT NULL |

Guided exercise two: add users to your own TaskFlow. The `User` class, and the owner properties on tasks and projects. The context: the `DbSet`, the relationships, and the indexes. Back up the database. Create the migration, and read it before applying it. Apply it. And check the schema with sqlite3.

## Registering {: data-t="1891" }

### Models/AccountInputs.cs: the two forms

{{code 25/TaskFlow/Models/AccountInputs.cs 9-24}}

Two input classes, for the two forms. `RegisterInput`: an email, checked with the `EmailAddress` attribute, which catches obvious mistakes but can’t prove the address exists. A display name. A password, at least ten characters. `DataType.Password` makes `asp-for` write `type="password"`, so the browser hides what’s typed. And `ConfirmPassword`, with the `Compare` attribute: it must equal `Password`. Typing a new password twice catches typing mistakes, which matter more when you can’t see what you typed.

{{code 25/TaskFlow/Models/AccountInputs.cs 26-41}}

And `SignInInput`: email, password, and `RememberMe`, a tick box which decides whether the cookie survives closing the browser.

### Views/Account/Register.cshtml: help the browser help people

{{code 25/TaskFlow/Views/Account/Register.cshtml 11-26}}

The register view, from the same pattern as every form so far, with one new detail worth knowing: the autocomplete attributes. `autocomplete="email"`, on the email box. `name`, on the name box. And on both password boxes: `autocomplete="new-password"`. That tells the browser, and password managers, that this is a new password: so they offer to generate a strong one, and to save it. On the sign-in page, the boxes say `username` and `current-password`, so the saved password is filled in. Helping password managers is one of the easiest ways to help people use strong, unique passwords.

### AccountService.RegisterAsync

{{code 25/TaskFlow/Services/AccountService.cs 35-50}}

The rules live in a service, `AccountService`. `RegisterAsync`. First, is the email taken? Then: is this the very first account? If so, it will be the administrator. The key line: `PasswordHash` becomes the result of `_hasher.HashPassword`, called with the user and the typed password. The typed password is used once, here, and never stored.

{{code 25/TaskFlow/Services/AccountService.cs 54-71}}

Save, with the unique index as the final guarantee, as in the last chapter. Then, for the first user only: every task and project that belongs to nobody is given to them, with two `ExecuteUpdateAsync` calls. That’s how the tasks from before accounts existed find an owner. A decision like this deserves a log line, and it logs the user’s id, not their email address: personal data stays out of logs, as promised in Chapter 23.

### A risk to know: ’the first user is the admin’

- **Fine on your computer:** you register first, so you’re the admin.
- **Dangerous on a public server:** if a stranger registers first after deployment, they’re the admin, and own the old tasks.

A risk worth naming, about a shortcut TaskFlow takes. The first registered user becomes the administrator. On your own computer, that’s you, and it’s convenient. But imagine deploying a fresh copy to a public server, and a stranger finds it before you register. They’d become the administrator, and adopt the old tasks. Real apps create the first admin another way: a setup command run on the server, or a setting with the admin’s email. We’ll come back to this when deploying, in Chapter 29. Shortcuts are fine, as long as you know where they stop being safe.

### We don’t check that the email is real

- **What `[EmailAddress]` checks:** the shape: something@something.
- **What it can’t check:** that the address exists, or belongs to the person. Only an email with a link can.

Another honest limit. The `EmailAddress` attribute checks the shape of the address: something, at, something. It can’t check that the address exists, or that it belongs to the person typing it. Anyone could register with someone else’s address. Only sending an email with a link, and waiting for the click, proves it, which is what Identity’s confirmation does. For TaskFlow, the email is just a username; for an app that sends emails, confirmation matters.

### AccountService.CheckAsync: checking a password

{{code 25/TaskFlow/Services/AccountService.cs 76-90}}

`CheckAsync`, for signing in. Find the user by email. If there’s none: return `Failed`. But first, notice the line before it: it hashes the password anyway, and throws the result away. Why? Hashing takes about a fifth of a second. Without this line, an unknown email would answer instantly, and a known one slowly, and an attacker could time the answers to find out which emails have accounts. Is the account locked? Then `LockedOut`, without even checking the password.

{{code 25/TaskFlow/Services/AccountService.cs 99-114}}

Verify the password. If it fails, count it. At five failures, lock the account for five minutes, reset the count, and log a warning.

If it succeeded but needs a rehash, store a fresh hash with today’s settings. Then clear the failures, save, and return `Success`, with the user.

### Quick check

{{ask ch25-q22}}

### Lockout, attempt by attempt

| Attempt | Password | FailedSignIns | Answer |
| --- | --- | --- | --- |
| 1–4 | wrong | 1, 2, 3, 4 | Email or password is incorrect. |
| 5 | wrong | 5 → locked; reset to 0 | Email or password is incorrect. |
| 6 (within 5 minutes) | right | 0 | Too many wrong passwords. Please wait… |
| after 5 minutes | right | 0 | signed in |

The lockout rules, attempt by attempt, matching what the real test showed later. Attempts one to four, wrong: counted, with the usual message. The fifth wrong one: the account is locked until five minutes from now, and the counter starts again. The message is still the usual one. Then even the right password is refused, with the lockout message. After five minutes, the right password works, and the counter is cleared. The numbers are constants at the top of `AccountService`, so they’re easy to find and change.

[Write it here and check it](practice.md#five-tries){ .btn }

### The constants

{{code 25/TaskFlow/Services/AccountService.cs 13-14}}

Here they are: a constant, `MaxFailedSignIns`, five, and a `static readonly` value, `LockoutTime`, five minutes. A `TimeSpan` can’t be a constant in C#, so it’s `static readonly` instead, which behaves the same for us. And because `CheckAsync` takes the time from `TimeProvider`, from Chapter 21, the lockout can be tested in Chapter 28 without waiting five real minutes.

### Program.cs: the services

{{code 25/TaskFlow/Program.cs 44-47}}

And the registrations. `IPasswordHasher<User>`, provided by `PasswordHasher<User>`, from ASP.NET Core, and `AccountService`. Both scoped, because `AccountService` uses the scoped context. The first two lines are for the next part: knowing who’s signed in.

### Registering: what to remember

- The input class: email, name, password twice.
- Hash once, at registration; never keep the password.
- Unique email, ignoring capitals.
- Old data adopted by the first user.
- Log ids, not emails or passwords.

Registration, in five lines. The register form has an email, a name, and the password twice, with `Compare`. The password is hashed once, at registration, and never kept. Emails are unique, ignoring capitals, with the database as the guarantee. Data from before accounts existed is adopted by the first user, and that’s logged. Logs record user ids, never emails, and never passwords.

### Why IHttpContextAccessor?

- **Controllers and views** already have HttpContext and User: just use them.
- **Services (repositories)** are created by dependency injection; `IHttpContextAccessor` gives them the current request.

A quick word on `IHttpContextAccessor`. Controllers and views already have `HttpContext`, and `User`, as properties: in a controller, you can just write `User`. But the repository isn’t a controller: it’s an ordinary class, created by dependency injection. It has no `HttpContext` of its own. `IHttpContextAccessor` is a small service that gives it the current request’s. We wrap it in `ICurrentUser`, so repositories ask a simple question, who is it, and don’t need to know about cookies or claims. That also makes them easy to test, in Chapter 28, with a fake current user.

### A test checklist for accounts

| Try | Expect |
| --- | --- |
| Register with a short password, and a mismatch | both messages; nothing saved |
| Register the same email in other capitals | “There is already an account…” |
| Sign in: wrong password; unknown email | the same message, twice |
| Five wrong passwords, then the right one | the lockout message |
| A private page while signed out | sign-in, then back to that page |
| `?returnUrl=https://…` (another site) | you land on /tasks |
| Search the log for emails and passwords | nothing found |

Before we sign anyone in, here’s the test checklist for accounts. Every line is something you’ll see tested, for real, in the next minutes. Bad registrations. Duplicate emails, in other capitals. The two sign-in failures, which must look identical. Lockout. The return address. An outside return address. And the log. Use this list on any app with accounts.
