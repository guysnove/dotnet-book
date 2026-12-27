---
chapter: 25
lesson: 5
---

# Whose data? Roles and permissions

## Whose data? {: data-t="4410" }

### Authorization: whose task is this?

> **Signed in isn’t enough. Ana’s tasks are Ana’s.**
>
> Every query must ask: and does it belong to the person asking?

TaskFlow now knows who you are. That’s authentication. Now authorization: what may you see? The fallback policy only says: you must be signed in. That’s not enough. Ana’s tasks are Ana’s, and Ben, signed in with his own account, must never see them. So every query for tasks or projects must add one more condition: and it belongs to the person asking. Not most queries. Every one. Let’s see how TaskFlow makes that hard to forget.

### Every check, and where it lives

1. **Middleware:** `UseAuthentication`: who is it?
2. **Policies, attributes:** signed in? admin? (fallback, `[Authorize]`)
3. **Repositories:** `MyTasks()`: whose data? (404)
4. **The database:** unique email, foreign keys.

Here’s every check a request now passes through, from the outside in. The middleware works out who it is, from the cookie. Policies and attributes decide whether this kind of user may use this endpoint at all. The repositories decide whose data the user may see: a rule no attribute can express. And the database enforces the rules that must never break, whatever the code above does. Each layer catches what the others can’t.

### Services/CurrentUser.cs: who is asking?

{{code 25/TaskFlow/Services/CurrentUser.cs 6-19}}

First, a small service that answers: who is signed in, for this request? `ICurrentUser` has two members: `IsSignedIn`, and `Id`. The implementation uses `IHttpContextAccessor`, which gives any service access to the current request’s `HttpContext`, and so to `User`: the `ClaimsPrincipal` built from the cookie. That’s why `Program.cs` called `AddHttpContextAccessor`.

{{code 25/TaskFlow/Services/CurrentUser.cs 14-29}}

`Id` reads the `NameIdentifier` claim, the one we stored at sign-in, and turns it into an `int`. If nobody is signed in, it throws. That’s deliberate. Asking for the user’s id when nobody is signed in is a bug, and a loud exception is much better than quietly using zero, or `null`, and showing the wrong data.

### Quick check

{{ask ch25-q51}}

### EfTaskRepository: every query starts from MyTasks()

{{code 25/TaskFlow/Services/EfTaskRepository.cs 22-37}}

The task repository gets `ICurrentUser` through its constructor. And one private method, `MyTasks`: the tasks where `UserId` is the signed-in user’s id. Every query in the repository starts from `MyTasks`, instead of from `_db.Tasks`.

{{code 25/TaskFlow/Services/EfTaskRepository.cs 31-46}}

`GetAllAsync`: `MyTasks`, then the same ordering as before. `FindAsync`: `MyTasks`, then the id. If the task exists, but belongs to someone else, it simply isn’t found.

### Updates and deletes: no more FindAsync

{{code 25/TaskFlow/Services/EfTaskRepository.cs 66-75}}

A subtle change in `UpdateAsync`. Until now, it used `_db.Tasks.FindAsync(id)`. `FindAsync` can only search by the primary key: there’s no way to add “and it’s mine”. So it’s replaced by `FirstOrDefaultAsync` on `MyTasks`, by id. Still tracked, so the update works as before. `DeleteAsync` and `MarkDoneAsync` changed the same way, and `AddAsync` sets `UserId` to the current user. The controllers didn’t change at all. They still ask the repository for task 3, and get it, or `null`.

The rule about ownership lives in one place, in the data layer, where it can’t be skipped by a controller that forgets.

[Write it here and check it](practice.md#my-tasks){ .btn }

### EfProjectRepository: MyProjects()

{{code 25/TaskFlow/Services/EfProjectRepository.cs 20-24}}

The project repository got exactly the same treatment: `MyProjects`, the user’s projects, as the starting point of every query. Every method starts from it: the summaries, the choices, finding, updating, and deleting. So `NameTakenAsync` now checks names among your own projects only, matching the new two-column unique index.

### Quick check

{{ask ch25-q52}}

### The SQL: WHERE UserId = @UserId

```text
# GetAllAsync, for Ana
SQL> SELECT "t"."Id", "t"."CreatedOn", "t"."Done", "t"."Due", "t"."Notes", "t"."Priority",
       "t"."ProjectId", "t"."Title", "t"."UserId", "t"."Version", "p"."Id", "p"."Description",
       "p"."Name", "p"."UserId"
     FROM "Tasks" AS "t"
     LEFT JOIN "Projects" AS "p" ON "t"."ProjectId" = "p"."Id"
     WHERE "t"."UserId" = @userId
     ORDER BY "t"."Done", "t"."Due" IS NULL, "t"."Due"
     parameters: @userId='?' (DbType = Int32)
```

And in the SQL: the same query as last chapter, with one more line. `WHERE t.UserId = @userId`. A parameter, filled with the signed-in user’s id, from the cookie. The database never returns anybody else’s rows.

### Ben registers: an empty list

{{picture 25-129-0 | Screenshot. Ben, just registered, in a second browser. “Welcome to TaskFlow, Ben!” 0 of 0 tasks still to do. “No tasks yet. Add your first one!”}}

Then a second person, Ben, registered in a separate browser. His list says zero of zero tasks. He doesn’t see any of Ana’s five. He’s not the first user, so there’s no Accounts link either. He added one task of his own: “Fix bike”.

### Meanwhile, Ana’s list

{{picture 25-130-0 | Screenshot. Ana’s /tasks at the same moment: 4 of 5 tasks still to do, with their projects, and her name at the top.}}

For comparison, at the same moment, Ana’s list: her five tasks, with their projects, and her name at the top. Same address, `/tasks`, and completely different content, because the query depends on whose cookie arrived.

### Ben tries Ana’s task: not found

{{picture 25-131-0 | Screenshot. Ben opens /tasks/1, which is Ana’s “Write report”. The answer: “Page not found. Sorry, there’s nothing at this address.”}}

Now Ben gets curious, and types `/tasks/1` in the address bar. Task 1 is Ana’s “Write report”. The answer: page not found. The console logged a warning that task 1 doesn’t exist. From the controller’s point of view, for Ben, it doesn’t exist. Why not 403, forbidden? Because 403 would confirm that task 1 exists, and belongs to someone else. 404 reveals nothing. For other people’s private data, not found is the usual, and safer, answer. Ben’s attempt at `/projects/1`, Ana’s “Office move”, got the same.

### Quick check

{{ask ch25-q53}}

### Ben tries to use Ana’s project

{{picture 25-133-0 | Screenshot. Ben’s form Add a task, changed to send ProjectId = 1. A red box says “Please choose a project from the list.”}}

Then Ben changed the add task form in his browser, adding Ana’s project id to the drop-down, to put a task into her project. Refused, with a message to choose a project from the list. Last chapter’s `CheckProjectExistsAsync` uses the project repository, which now only finds Ben’s own projects. Another rule that needs data, which became an ownership check for free.

### Guided exercise 4: the two-account test

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | Add ICurrentUser, MyTasks(), MyProjects(); set UserId in AddAsync | `dotnet build`: succeeded |
| 2 | Register A in one browser, B in a private window | B’s list is empty |
| 3 | As A, note the ids of a task and a project (from the addresses) | e.g. /tasks/1, /projects/1 |
| 4 | As B, open A’s /tasks/{id}, /tasks/{id}/edit, /tasks/{id}/delete | 404 each time |
| 5 | As B, open A’s /projects/{id}, …/edit, …/delete | 404 each time |
| 6 | As B, send A’s project id in the add-task form | “Please choose a project from the list.” |

Guided exercise four: the two-account test, which you’ll repeat on every app you build from now on. Add the `CurrentUser` service, and the filtered starting points. Register two accounts, in two separate browser windows. A private window works well for the second. As the first user, note the ids of a task and a project. As the second user, try every task address with the first user’s id. Then every project address. And finally, try to use the first user’s project in the second user’s form. Every attempt must fail, without revealing anything.

## Roles {: data-t="4938" }

### AdminController: [Authorize(Roles = “Admin”)]

{{code 25/TaskFlow/Controllers/AdminController.cs 5-20}}

Some pages aren’t about whose data, but about what kind of user you are. An administrator’s page, listing every account. The attribute: `[Authorize(Roles = "Admin")]`. Only a user whose cookie has a role claim with the value Admin may use this controller.

{{code 25/TaskFlow/Controllers/AdminController.cs 19-34}}

The action lists users with a projection: id, email, name, date, admin, and the number of tasks, counted by the database. Notice it uses the context directly, without `MyTasks`: an administrator’s page is deliberately about everyone. That’s exactly the kind of query that deserves an attribute in front of it.

### Roles: kinds of users

> **Not “whose data”, but “what kind of user”**
>
> An administrator may see every account. Everyone else may not.

Ownership answers: whose data is this? Roles answer a different question: what kind of user are you? Some pages are for a kind of user, whatever the data. TaskFlow has one role, Admin, for one page, which lists every account. A school system might have teachers and pupils; a shop, staff and customers. The mechanism is the same: a role claim in the cookie, and an attribute on the controller.

### Beyond roles: named policies

- **A role check, written in place:** `[Authorize(Roles = "Admin")]` on each controller that needs it.
- **A named policy:** `AddPolicy("CanManageAccounts", p => p.RequireRole("Admin"))`, then `[Authorize(Policy = "CanManageAccounts")]`.

A role written directly in the attribute is fine for one page. As apps grow, you’ll meet named policies. A policy gives a rule a name, like `CanManageAccounts`, defined once in `Program.cs`, for example as `RequireRole("Admin")`. Controllers then say `[Authorize(Policy = "CanManageAccounts")]`. If the rule changes later, perhaps to admins or support staff, you change one place. The fallback policy you wrote earlier is a policy too, just without a name. TaskFlow doesn’t need named policies yet, but now you’ll recognise them.

### Ben opens /admin/users: not allowed

{{picture 25-139-0 | Screenshot. Ben opens /admin/users. The page says “Sorry, you can’t open that page. You’re signed in, but your account isn’t allowed to use that page.”}}

Ben opens `/admin/users`. He’s signed in, but he isn’t an admin. The cookie handler sent him to the `AccessDeniedPath`: `/account/denied`, with the return URL. The page tells him politely that he can’t open it. Signed in, but not allowed: authorization, not authentication.

### Quick check

{{ask ch25-q54}}

### Ana, the administrator

{{picture 25-141-0 | Screenshot. Ana opens /admin/users: a table of accounts. Ana, ana@example.com, 5 tasks, admin: yes. Ben, ben@example.com, 1 task.}}

Ana, the first user, opens the same page: both accounts, Ana with five tasks, an admin, and Ben with one. Here the emails are shown, because running the site is this page’s job. It’s a good reminder that roles exist for the few places where someone legitimately needs to see across accounts.

### Views/Admin/Users.cshtml

{{code 25/TaskFlow/Views/Admin/Users.cshtml 1-16}}

The admin page’s view: a table of `UserSummary` records, with the date formatted, and “yes” for admins. Nothing special, which is the point: authorization happened before the action ran. The view never has to wonder who’s looking.

### Views/Account/Denied.cshtml

{{code 25/TaskFlow/Views/Account/Denied.cshtml 1-7}}

And here’s the view of the access denied page. Short and polite: you’re signed in, but your account isn’t allowed to use that page, and a way back. It doesn’t say which role was missing: that would be information for an attacker, and no use to a normal user.

### Ways to say who may use something

| How | Example | Use for |
| --- | --- | --- |
| Fallback policy | `RequireAuthenticatedUser()` | everything, by default |
| `[AllowAnonymous]` | HomeController, AccountController | public pages |
| `[Authorize(Roles = …)]` | AdminController | kinds of users |
| A filter in the data layer | `MyTasks()`, `MyProjects()` | whose data |

TaskFlow now uses four different ways to decide who may use what. Here they are together. The fallback policy: everything needs a signed-in user, by default. `AllowAnonymous`: the exceptions, the public pages. `[Authorize]` with `Roles`: pages for a kind of user, like administrators. And a filter in the data layer, for whose data it is. Attributes can’t do this last one: they don’t know which task an id refers to, or who owns it. That’s why the case study’s bug was in a query, not in a controller.

### Guided exercise 5: an admin page

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | Add IsAdmin to User; the first user becomes admin in RegisterAsync | `dotnet build`: succeeded |
| 2 | Add the Role claim in SignInWithCookieAsync, for admins |  |
| 3 | Add AdminController with `[Authorize(Roles = "Admin")]` and its view | /admin/users works for the first user |
| 4 | Open /admin/users as the second user | /account/denied |
| 5 | Add `show-when="admin"` to the menu item | only the admin sees “Accounts” |
| 6 | Make the second user admin in sqlite3; reload | still denied, until they sign in again |

Guided exercise five: roles, in your own TaskFlow. Add `IsAdmin`, and make the first user an administrator. Add the role claim at sign-in. Add the admin controller, with the `[Authorize]` attribute, and its view. Test it as the second user: you should land on the access denied page. Show the menu item only to admins. And then an experiment: make the second user an admin directly in the database, with an `UPDATE` in sqlite3, and reload the page. Predict first.

You should find they’re still denied, because their cookie has no role claim, until they sign out and in again. The cookie is a copy, as you’ll see again at the end of the chapter.

## Signing in {: data-t="5284" }

### Lockout: five wrong passwords

{{picture 25-146-0 | Screenshot. The sign-in page after five wrong passwords for Ben, and then the right one: “Too many wrong passwords. Please wait a few minutes, then try again.”}}

And the guessing limit, tested. Five wrong passwords for Ben’s account, each answered with the usual message. Then Ben’s real password. The answer: too many wrong passwords, with a request to wait a few minutes. The console says that user 2 was locked out after 5 wrong passwords. Even the right password is refused during the lockout, otherwise an attacker could keep guessing, and the lock would mean nothing. The cost is that an attacker can lock someone out on purpose, for five minutes. That’s why the lock is short, rather than permanent: it slows guessing to about one try a minute, without trapping people for long.

## Whose data? {: data-t="5334" }

### Authorization: what to remember

- `ICurrentUser`: the id from the cookie’s claim.
- Every query starts from `MyTasks()` / `MyProjects()`.
- Other people’s data: 404.
- Roles for kinds of users.
- Lockout slows guessing; keep it short.

Authorization, in five lines. The current user’s id comes from the `NameIdentifier` claim. Every query starts from a starting point filtered by owner. Other people’s data is answered with 404. Roles, in `[Authorize]` attributes, protect pages for kinds of users. And a short lockout slows guessing without trapping people.

## Signing in {: data-t="5364" }

### Quick check

{{ask ch25-q55}}

### Two-factor sign-in, in one picture

1. **Step 1, the password:** something you know. It might be guessed, reused, or leaked.
2. **Step 2, a code from an app on your phone:** something you have. A leaked password alone isn’t enough.

Lockout slows guessing, but it can’t help when a password has leaked from another site, and someone types it correctly the first time. That’s what two-factor sign-in is for. After the password, the site asks for a short code from an app on your phone, which changes every 30 seconds. An attacker with the password, but not your phone, is stopped. Identity supports it; TaskFlow doesn’t. For anything important, turn it on in your own accounts.
