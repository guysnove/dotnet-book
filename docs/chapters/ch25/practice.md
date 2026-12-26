---
chapter: 25
---

# Practice for chapter 25

Write your program in the box and select “Check my answer”. The page runs it with several tests and shows what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The course’s own answers are at the end of the page, and each one opens only when you select it.

These are web apps, and a web page can’t run a real server. So each box has one more file: a tiny copy of ASP.NET Core. Your code is the same as in a real project. `Server.Get(…)` sends a request to your app, like curl does. `Server.SignIn(2, "Ben")` signs somebody in for the next requests. Pictures, `.cshtml` views and real addresses still need your own computer.

## Before you start
- .NET 10 SDK, `dotnet-ef`, sqlite3. Code in `ch25/code`: TaskFlow (port 5135), PasswordLab, CaseIdor (port 5431), IdentityDemo (port 5168), Solutions/TaskFlowPractice (port 5441).
- Every output in the answers is real: .NET SDK 10.0.114, EF Core 10.0.14, captured on Sunday 8 November 2026. Timings (PasswordLab `speed`) depend on your computer.
- Two people on one computer: a normal window + a private window, two browsers, or two browser profiles.

## Guided exercise 1 — the password experiments
`cd PasswordLab; dotnet build`, then `dotnet run -- <name>` for: plain, sha256, lookup, hash-twice, verify, inside, speed. Check: identical SHA-256 hashes for identical passwords; different PasswordHasher results every time (all starting `AQAAAAIAAYag`); 100,000 iterations; 16-byte salt.

{{exercise password-book}}

## Guided exercise 2 — users in your TaskFlow
User entity (Email, DisplayName, PasswordHash, IsAdmin, CreatedOn, FailedSignIns, LockedUntil); `UserId`/`User` on TaskItem and Project; context: relationships (Restrict), Email NOCASE + unique, Projects unique on (UserId, Name). Back up, `dotnet ef migrations add AddUsers`, read it, apply it, check `.schema Users`.

{{exercise five-tries}}

## Guided exercise 3 — sign in, and look at the cookie
AddAuthentication + AddCookie, the fallback policy, UseAuthentication before UseAuthorization, `MapStaticAssets().AllowAnonymous()`, `MapHealthChecks(...).AllowAnonymous()`, [AllowAnonymous] on Home and Account. Then: open /tasks signed out (→ sign-in with ReturnUrl); register; in the developer tools check TaskFlow.SignIn (HttpOnly, SameSite Lax); `document.cookie` doesn't list it; wrong password and unknown email give the same message; `?returnUrl=https://example.com` lands on /tasks.

{{exercise private-by-default}}

{{exercise back-to-the-page}}

## Guided exercise 4 — the two-account test
ICurrentUser, MyTasks(), MyProjects(), UserId set in AddAsync. Two accounts; as B, try A's ids in /tasks/{id}, /edit, /delete, /projects/{id}… → 404 every time; A's project id in B's form → "Please choose a project from the list."

{{exercise my-tasks}}

## Guided exercise 5 — an admin page
IsAdmin (first user), Role claim at sign-in, AdminController with `[Authorize(Roles = "Admin")]`, `show-when="admin"` in the menu. As B: /admin/users → /account/denied. Then set B's IsAdmin = 1 in sqlite3 and reload: predict, then check; sign out and in again.

## Guided exercise 6 — the Identity template
`dotnet new mvc --auth Individual -o MyIdentityApp`, run it, register with 'password' (rule messages), then a strong password (confirmation page), click the link, log in, check `EmailConfirmed` in app.db.

## Test checklist for accounts
Bad registrations · the same email in other capitals · wrong password vs unknown email (same message) · five wrong passwords → lockout · private page → sign-in → back · outside returnUrl → /tasks · search the log for emails and passwords · two accounts can't reach each other's ids.

## Independent practice (solution: Solutions/TaskFlowPractice)
- **A — Change your name:** GET/POST /me. The menu must show the new name immediately (sign in again with new claims, keeping "remember me").
- **B — Change your password:** GET/POST /me/password: current password + new one twice; a wrong current password is refused.

{{exercise my-account}}

## Challenges (no solution provided)
1. Show `TempData["Message"]` on the home page, so "You've signed out." appears (a real bug found while making this chapter).
2. Sign out everywhere: a SecurityStamp per user, stored in a claim, checked with `CookieAuthenticationEvents.OnValidatePrincipal`, changed when the password changes.

## Answers

Every output below is real: .NET SDK 10.0.114, EF Core 10.0.14, captured on Sunday 08 November 2026. EF Core hides parameter values ('?') by default.

<details class="answer" markdown="1"><summary>Guided exercise 1 — PasswordLab</summary>

`dotnet run -- plain`
```
Email            | Password
ana@example.com  | sunflower2026
ben@example.com  | password123
cleo@example.com | password123
```

`dotnet run -- sha256`
```
password123  -> EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F
password123  -> EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F
password124  -> 33631376724E5D5480FA397DFCF03B66AD47B934AB495174D7058C38F2BB0087
```

`dotnet run -- lookup`
```
EF92B778BAFE771E… -> password123
F49EEBBDC2D2DA9F… -> (not in the table)
1C8BFE8F801D7974… -> letmein
```

`dotnet run -- hash-twice`
```
AQAAAAIAAYagAAAAEMlEs/O11nwCxLYLaLSNPrLtqPjt5LbinvBD/YjU33GN6yVZqk0R21pFTHb0fiDUBA==
AQAAAAIAAYagAAAAEGn9dOl5QbufnSDhjzNVH1GEuZk4azx6u2fE/lqjkYCFblf2pr279egLzDj8rKYtzw==
```

`dotnet run -- verify`
```
right password: Success
wrong password: Failed
```

`dotnet run -- inside`
```
total bytes:     61
format marker:   1   (1 = version 3 format)
PRF:             2   (0 = SHA1, 1 = SHA256, 2 = SHA512)
iterations:      100,000
salt length:     16 bytes
salt:            FFEF79C04AB673B7FE01A655C772CCF7
derived key:     32 bytes
```

`dotnet run -- speed`
```
SHA-256:        1,000,000 guesses in 1,410 ms
PasswordHasher: 20 guesses in 1,830 ms (about 91.5 ms each)
```

</details>

<details class="answer" markdown="1"><summary>Guided exercise 2 — AddUsers</summary>

`dotnet ef migrations script AddTaskVersion AddUsers`:
```
BEGIN TRANSACTION;
DROP INDEX "IX_Projects_Name";

ALTER TABLE "Tasks" ADD "UserId" INTEGER NULL;

ALTER TABLE "Projects" ADD "UserId" INTEGER NULL;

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

PRAGMA foreign_keys = 0;

BEGIN TRANSACTION;
DROP TABLE "Projects";

ALTER TABLE "ef_temp_Projects" RENAME TO "Projects";

DROP TABLE "Tasks";

ALTER TABLE "ef_temp_Tasks" RENAME TO "Tasks";

COMMIT;

PRAGMA foreign_keys = 1;

BEGIN TRANSACTION;
CREATE UNIQUE INDEX "IX_Projects_UserId_Name" ON "Projects" ("UserId", "Name");

CREATE INDEX "IX_Tasks_Due" ON "Tasks" ("Due");

CREATE INDEX "IX_Tasks_ProjectId" ON "Tasks" ("ProjectId");

CREATE INDEX "IX_Tasks_UserId" ON "Tasks" ("UserId");

COMMIT;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261108061435_AddUsers', '10.0.14');
```
`.schema Users`:
```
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

</details>

<details class="answer" markdown="1"><summary>Guided exercise 3 — signing in</summary>

Before `MapStaticAssets().AllowAnonymous()` (captured by hand):
```
GET /account/signin -> 200
GET /css/site.css -> 302 http://localhost:5135/account/signin?ReturnUrl=%2Fcss%2Fsite.css
GET /lib/bootstrap/dist/css/bootstrap.min.css -> 302 http://localhost:5135/account/signin?ReturnUrl=%2Flib%2Fbootstrap%2Fdist%2Fcss%2Fbootstrap.min.css
```

Anonymous requests after the fix:
```
GET / -> HTTP/1.1 200 OK
GET /tasks -> HTTP/1.1 302 Found
GET /css/site.css -> HTTP/1.1 200 OK
GET /health -> HTTP/1.1 200 OK
```

Register with a short password and a mismatch:
```
Create an account
Email
Your name
Password
Use at least 10 characters.
Password again
The two passwords don't match.
Create account I already have an account
```
The same email in other capitals:
```
Create an account
There is already an account with this email address.
Email
There is already an account with this email address.
Your name
Password
Password again
Create account I already have an account
```

Wrong password:
```
Sign in
Email or password is incorrect.
Email
Password
Keep me signed in on this device
Sign in Create an account
```
Unknown email:
```
Sign in
Email or password is incorrect.
Email
Password
Keep me signed in on this device
Sign in Create an account
```

Return URLs:
```
{
 "redirect_tasks": "http://localhost:5135/account/signin?ReturnUrl=%2Ftasks",
 "redirect_projects": "http://localhost:5135/account/signin?ReturnUrl=%2Fprojects",
 "after_return": "http://localhost:5135/projects",
 "after_evil": "http://localhost:5135/tasks"
}
```

The cookie (session, then 'remember me'):
```
{
 "name": "TaskFlow.SignIn",
 "httpOnly": true,
 "sameSite": "Lax",
 "secure": false,
 "expires": -1,
 "value_start": "CfDJ8O48chkRIRBAuM-Fx2nC",
 "value_length": 646
}
{
 "name": "TaskFlow.SignIn",
 "httpOnly": true,
 "sameSite": "Lax",
 "secure": false,
 "expires": 1795328384.60476,
 "value_start": "CfDJ8O48chkRIRBAuM-Fx2nC",
 "value_length": 646
}
```

curl with Ana's cookie / without / with one character changed:
```
HTTP/1.1 200 OK
HTTP/1.1 302 Found
Location: http://localhost:5135/account/signin?ReturnUrl=%2Ftasks
HTTP/1.1 302 Found
Location: http://localhost:5135/account/signin?ReturnUrl=%2Ftasks
```

The log (registration) and the adoption SQL:
```
First user 1 adopted 5 tasks and 2 projects
User 1 registered
User 2 registered
SQL> UPDATE "Tasks" AS "t"
     SET "UserId" = @p
     WHERE "t"."UserId" IS NULL
     parameters: @p='?' (DbType = Int32)
```

</details>

<details class="answer" markdown="1"><summary>Guided exercise 4 — the two-account test</summary>

Ben's list:
```
My tasks
Welcome to TaskFlow, Ben!

0 of 0 tasks still to do. Add a task

Show: all · still to do | Sort by: due date · priority · title

No tasks yet. Add your first one!
```
Ben opens /tasks/1 and /projects/1:
```
Page not found

Sorry, there's nothing at this address. It may have moved, or there may be a typo.

Go to my tasks or the home page.
```
Ben sends Ana's project id:
```
Add a task
Please choose a project from the list.
Title
Priority
High
Medium
Low
Due date (optional)
Project (optional)
(no project)
Please choose a project from the list.
Notes (optional)
Add task Cancel
```

The list's SQL:
```
SQL> SELECT "t"."Id", "t"."CreatedOn", "t"."Done", "t"."Due", "t"."Notes", "t"."Priority", "t"."ProjectId", "t"."Title", "t"."UserId", "t"."Version", "p"."Id", "p"."Description", "p"."Name", "p"."UserId"
     FROM "Tasks" AS "t"
     LEFT JOIN "Projects" AS "p" ON "t"."ProjectId" = "p"."Id"
     WHERE "t"."UserId" = @userId
     ORDER BY "t"."Done", "t"."Due" IS NULL, "t"."Due"
     parameters: @userId='?' (DbType = Int32)
```

</details>

<details class="answer" markdown="1"><summary>Guided exercise 5 — admin</summary>

Ben → http://localhost:5135/account/denied?ReturnUrl=%2Fadmin%2Fusers
```
Sorry, you can't open that page

You're signed in, but your account isn't allowed to use that page.

Back to my tasks
```
Ana:
```
Accounts
Id	Name	Email	Joined	Tasks	Admin
1	Ana	ana@example.com	8 Nov 2026	5	yes
2	Ben	ben@example.com	8 Nov 2026	1
```

Lockout (5 wrong, then the right password):
```
Sign in
Too many wrong passwords. Please wait a few minutes, then try again.
Email
Password
Keep me signed in on this device
Sign in Create an account
```

Database at the end of the run:
```
+----+-----------------+-------------+---------+---------------------------+
| Id |      Email      | DisplayName | IsAdmin |       PasswordHash        |
+----+-----------------+-------------+---------+---------------------------+
| 1  | ana@example.com | Ana Banks   | 1       | AQAAAAIAAYagAAAAEGQxWRg5… |
| 2  | ben@example.com | Ben         | 0       | AQAAAAIAAYagAAAAEFsHz//q… |
+----+-----------------+-------------+---------+---------------------------+
+----+-----------------+--------+-----------+
| Id |      Title      | UserId | ProjectId |
+----+-----------------+--------+-----------+
| 1  | Write report    | 1      | 2         |
| 2  | Call supplier   | 1      | 1         |
| 3  | Renew licence   | 1      | 1         |
| 4  | Plan team lunch | 1      |           |
| 5  | Pack boxes      | 1      | 1         |
| 6  | Fix bike        | 2      |           |
+----+-----------------+--------+-----------+
+----+------------------+--------+
| Id |       Name       | UserId |
+----+------------------+--------+
| 1  | Office move      | 1      |
| 2  | Quarterly report | 1      |
+----+------------------+--------+
```

</details>

<details class="answer" markdown="1"><summary>Case study</summary>

CaseIdor, Ben opens /tasks/1:
```
Renew licence
Priority
Medium
Due
Friday 13 November 2026
Status
To do
Project
—
Notes
—
Added
Sun 8 Nov 2026

Edit Delete Back to my tasks
```
Ben saves the edit form: POST /tasks/1/edit -> 404

TaskFlow, the same: 
```
Page not found

Sorry, there's nothing at this address. It may have moved, or there may be a typo.

Go to my tasks or the home page.
```

</details>

<details class="answer" markdown="1"><summary>The limits of a cookie</summary>

After `UPDATE Users SET DisplayName = 'Ana Banks'`, the menu still showed:
```
TaskFlow (dev)
Home
My tasks
Projects
Accounts
About
No overdue tasks
· 1 due in the next 2 days
Ana
Sign out
```
A cookie saved before signing out, used afterwards: HTTP/1.1 200 OK

</details>

<details class="answer" markdown="1"><summary>Guided exercise 6 — Identity</summary>

```
Register
Create a new account.
Passwords must have at least one non alphanumeric character.
Passwords must have at least one digit ('0'-'9').
Passwords must have at least one uppercase ('A'-'Z').
Email
Password
Confirm Password
Register
Use another service to register.

There are no external authentication services configured. See this article about setting up this ASP.NET application to support logging in via external services.
```
```
Register confirmation

This app does not currently have a real email sender registered, see these docs for how to configure a real email sender. Normally this would be emailed: Click here to confirm your account
```
```
AspNetRoleClaims       AspNetUserLogins       AspNetUsers          
AspNetRoles            AspNetUserRoles        __EFMigrationsHistory
AspNetUserClaims       AspNetUserTokens
```
```
+-----------------+----------------+---------------------------+----------------+-------------------+
|    UserName     | EmailConfirmed |       PasswordHash        | LockoutEnabled | AccessFailedCount |
+-----------------+----------------+---------------------------+----------------+-------------------+
| ana@example.com | 0              | AQAAAAIAAYagAAAAEEqS51Cj… | 1              | 0                 |
+-----------------+----------------+---------------------------+----------------+-------------------+
```

</details>

<details class="answer" markdown="1"><summary>Independent practice — Solutions/TaskFlowPractice</summary>

Files: Controllers/MeController.cs, Models/MeInputs.cs, Services/AccountService.cs (FindAsync, RenameAsync, ChangePasswordAsync), Controllers/AccountController.cs (SignInWithCookieAsync shared), Views/Me/Profile.cshtml, Views/Me/Password.cshtml.

```csharp
    // POST /me  Practice A
    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileInput input)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }
        var user = await _accounts.RenameAsync(_user.Id, input.DisplayName!);
        if (user is null)
        {
            return NotFound();
        }
        // The name in the cookie is a copy made at sign-in. Sign in again, so the copy is updated.
        bool persistent = (await HttpContext.AuthenticateAsync()).Properties?.IsPersistent == true;
        await AccountController.SignInWithCookieAsync(HttpContext, user, persistent);
        TempData["Message"] = "Your name was saved.";
        return RedirectToAction(nameof(Profile));
    }
```

After saving 'Ana Banks' — the menu:
```
TaskFlow (dev)
Home
My tasks
Projects
Accounts
About
1 overdue task
· 1 due in the next 2 days
Ana Banks
Sign out
```
Wrong current password:
```
Change my password
That isn't your current password.
Current password
That isn't your current password.
New password
New password again
Change password Cancel
```
Right one:
```
My account
Your password was changed.
Your name
Save Change my password
```
Signing in with the new password, fresh browser → http://localhost:5441/tasks

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/25).
