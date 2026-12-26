---
chapter: 25
lesson: 5
---

# Whose data? Roles and permissions

## Whose data? {: data-t="4410" }

### Authorization: whose task is this?

{{picture 25-118-0 | Authorization: whose task is this? Signed in isn't enough. Ana's tasks are Ana's. Every query must ask: and does it belong to the person asking?}}

TaskFlow now knows who you are. That’s authentication. Now authorization: what may you see? The fallback policy only says: you must be signed in. That’s not enough. Ana’s tasks are Ana’s, and Ben, signed in with his own account, must never see them. So every query for tasks or projects must add one more condition: and it belongs to the person asking. Not most queries. Every one. Let’s see how TaskFlow makes that hard to forget.

### Every check, and where it lives

{{picture 25-119-0 | Every check, and where it lives. Policies, Middleware attributes; Repositories The database; UseAuthentication: signed in? admin? MyTasks(): whose unique email, who is it? (fallback, [Authorize]) data? (404) foreign keys}}

Here’s every check a request now passes through, from the outside in. The middleware works out who it is, from the cookie. Policies and attributes decide whether this kind of user may use this endpoint at all. The repositories decide whose data the user may see: a rule no attribute can express. And the database enforces the rules that must never break, whatever the code above does. Each layer catches what the others can’t.

### Services/CurrentUser.cs: who is asking?

{{code 25/TaskFlow/Services/CurrentUser.cs 6-19}}

First, a small service that answers: who is signed in, for this request? `ICurrentUser` has two members: `IsSignedIn`, and Id. The implementation uses `IHttpContextAccessor`, which gives any service access to the current request’s Http Context, and so to User: the Claims Principal built from the cookie. That’s why `Program.cs` registered Add Http Context Accessor.

{{code 25/TaskFlow/Services/CurrentUser.cs 14-29}}

Id reads the `NameIdentifier` claim, the one we stored at sign-in, and turns it into an int. If nobody is signed in, it throws. That’s deliberate. Asking for the user’s id when nobody is signed in is a bug, and a loud exception is much better than quietly using zero, or null, and showing the wrong data.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-122-0 | Question: On the public home page, some code calls _user.ld. What happens? A) It returns O. B) It returns null. C) It throws: 'No user is signed in.'. D) It signs the visitor in. Note: Loud on purpose: the overdue component needed exactly this fix.}}

Checkpoint. On the public home page, nobody is signed in, and some code asks for the current user’s id. What happens?

<details class="answer" markdown="1"><summary>Show the answer</summary>

C. It throws an exception, on purpose. Returning zero would quietly query user zero’s tasks, and hide the bug. The overdue component was the first place this showed up, and it was fixed by checking `IsSignedIn` first.

</details>

### EfTaskRepository: every query starts from MyTasks()

{{code 25/TaskFlow/Services/EfTaskRepository.cs 22-37}}

The task repository gets I Current User through its constructor. And one private method, `MyTasks`: the tasks where `userId` is the signed-in user’s id. Every query in the repository starts from `MyTasks`, instead of from `_db.Tasks`.

{{code 25/TaskFlow/Services/EfTaskRepository.cs 31-46}}

`GetAllAsync`: `MyTasks`, then the same ordering as before. `FindAsync`: `MyTasks`, then the id. If the task exists, but belongs to someone else, it simply isn’t found.

### Updates and deletes: no more FindAsync

{{code 25/TaskFlow/Services/EfTaskRepository.cs 66-75}}

A subtle change in `UpdateAsync`. Until now, it used `_db.Tasks.FindAsync`, of the id. `FindAsync` can only search by the primary key: there’s no way to add, and it’s mine. So it’s replaced by `MyTasks`, `.FirstOrDefaultAsync`, by id. Still tracked, so the update works as before. Delete Async and Mark Done Async changed the same way, and Add Async sets User Id to the current user. The controllers didn’t change at all. They still ask the repository for task three, and get it, or null.

The rule about ownership lives in one place, in the data layer, where it can’t be skipped by a controller that forgets.

### EfProjectRepository: MyProjects()

{{code 25/TaskFlow/Services/EfProjectRepository.cs 20-24}}

{{picture 25-126-1 | Question: Why can't UpdateAsync keep using _db.Tasks.FindAsync(id)? A) FindAsync is slow. B) FindAsync only searches by key: it can't also check the owner. C) FindAsync doesn't track. D) It can.}}

The project repository got exactly the same treatment: `MyProjects`, the user’s projects, as the starting point of every query. Get Summaries, Get Choices, Find, Find With Tasks, Name Taken, Update and Delete all start from it. So Name Taken now checks names among your own projects only, matching the new two-column unique index.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-127-0 | Question: Why can't UpdateAsync keep using _db.Tasks.FindAsync(id)? A) FindAsync is slow. B) FindAsync only searches by key: it can't also check the owner. C) FindAsync doesn't track. D) It can. Note: MyTasks().FirstOrDefaultAsync(t > t.ld == id) is tracked and checks the owner.}}

Checkpoint. Why did `UpdateAsync` stop using `FindAsync`?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. `FindAsync` only searches by the primary key. There’s nowhere to add: and it belongs to this user. So it would find anyone’s task.

</details>

### The SQL: WHERE UserId = @UserId

{{picture 25-128-0 | The SQL: WHERE UserId = @UserId. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow's console, GET /tasks; $ # GetAllAsync, for Ana; SQL> SELECT "t"."Id", "t"."CreatedOn", "t"."Done", "t"."Due", "t"."Notes", "t"."Priority", "t"."Title", "t"."UserId", "t"."Version", "p"."Id", "p"."Description", "p"."UserId"; FROM "Tasks" AS "t"; LEFT JOIN "Projects" AS "p" ON "t"."ProjectId" = "p"."Id"; WHERE "t"."UserId" = @userId; ORDER BY "t"."Done", "t"."Due" IS NULL, "t"."Due"; parameters: @userId='?' (DbType = Int32)}}

And in the SQL: the same query as last chapter, with one more line. `WHERE t.UserId = @userId`. A parameter, filled with the signed-in user’s id, from the cookie. The database never returns anybody else’s rows.

### Ben registers: an empty list

{{picture 25-129-0 | Ben registers: an empty list. Screenshot. Chromium - Ben, just registered (a second browser); TaskFlow (dev) Home My tasks Projects About No overdue tasks Ben Sign out; My tasks; Welcome to TaskFlow, Ben! 0 of 0 tasks still to do. Show: all Sort by: due date - priority - title; No tasks yet. Add your first one! 2026 - TaskFlow - Privacy - Chapter 25}}

Then a second person, Ben, registered in a separate browser. Welcome to TaskFlow, Ben. Zero of zero tasks. He doesn’t see any of Ana’s five. He’s not the first user, so there’s no Accounts link either. He added one task of his own: fix bike.

### Meanwhile, Ana’s list

{{picture 25-130-0 | Meanwhile, Ana’s list. Screenshot. localhost:5135/tasks Chromium Ana's /tasks; Home M Projects Accounts About N in th i TaskFlow (dev) overdue due in the next 2 Ana tasks tasks days ut; My tasks 4 of 5 tasks still to do. Show: all Sort by: due date - priority - titl; Task Project Priority Due; Call supplier Office move High Mon 9 Nov Done; Fri 13 Nov Done Plan team lunch Lo Done; Pack boxes Office move Medium) — Done; Renew licence Office move; (High; 2026 - TaskFlow - Privacy - Chapter 25}}

For comparison, at the same moment, Ana’s list: her five tasks, with their projects, and her name at the top. Same address, `/tasks`, and completely different content, because the query depends on whose cookie arrived.

### Ben tries Ana’s task: not found

{{picture 25-131-0 | Ben tries Ana’s task: not found. Screenshot. Chromium Ben opens /tasks/1 (Ana's 'Write; TaskFlow (dev) Home My tasks Projects About No overdue tasks Ben Sign out; Page not found; Sorry, there's nothing at this address. It may have moved, or there may be a typo. Go to my tasks or the home page. 2026 - TaskFlow - Privacy - Chapter 25}}

{{picture 25-131-1 | Question: Ana's task 1 exists. For Ben, why is 404 better than 403 Forbidden? A) 404 is faster. B) 403 would confirm that task 1 exists. C) Browsers hide 403. D) There is no difference.}}

Now Ben gets curious, and types `/tasks/1` in the address bar. Task one is Ana’s write report. The answer: page not found. The console logged: task one was requested but doesn’t exist. From the controller’s point of view, for Ben, it doesn’t exist. Why not 403 forbidden? Because forbidden would confirm that task one exists, and belongs to someone else. 404 reveals nothing. For other people’s private data, not found is the usual, and safer, answer. Ben’s attempt at `/projects/1`, Ana’s Office move, got the same.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-132-0 | Question: Ana's task 1 exists. For Ben, why is 404 better than 403 Forbidden? A) 404 is faster. B) 403 would confirm that task 1 exists. C) Browsers hide 403. D) There is no difference. Note: Not found reveals nothing about other people's data.}}

Checkpoint, to fix the idea. Why answer Ben with 404 rather than 403?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Forbidden would confirm that task one exists, and belongs to someone. Not found reveals nothing.

</details>

### Ben tries to use Ana’s project

{{picture 25-133-0 | Ben tries to use Ana’s project. Screenshot. Chromium Ben's form, changed to send = 1; TaskFlow (dev) Home My tasks Projects About; Add a task; Please choose a project from the list. Title; Steal a project Priority Medium; Due date (optional); mm/dd/yyyy; Project (optional); No overdue tasks; (no project); Please choose a project from the list. as. Ben Sign out}}

Then Ben changed the add task form in his browser, adding Ana’s project id to the drop-down, to put a task into her project. Refused: please choose a project from the list. Last chapter’s Check Project Exists Async uses the project repository, which now only finds Ben’s own projects. Another rule that needs data, which became an ownership check for free.

### Guided exercise 4: the two-account test

{{picture 25-134-0 | Guided exercise 4: the two-account test. Step Do this You should see; 1 Add ICurrentUser, MyTasks(), MyProjects(); set UserId dotnet build: succeeded in AddAsync Register A in one browser, B in a private window B's list is empty; As A, note the ids of a task and a project (from the; 3 e.g. /tasks/1, /projects/1 As B, open A's /tasks/{id}, /tasks/{id}/edit, /tasks/{id}/delete 404 time 5 As B, open A's /projects/{id}, .../edit, .../delete 404 each time 6 As B, send A's project id in the add-task form Please the; list.'}}

Guided exercise four: the two-account test, which you’ll repeat on every app you build from now on. Add the `CurrentUser` service, and the filtered starting points. Register two accounts, in two separate browser windows. A private window works well for the second. As the first user, note the ids of a task and a project. As the second user, try every task address with the first user’s id. Then every project address. And finally, try to use the first user’s project in the second user’s form. Every attempt must fail, without revealing anything.

## Roles {: data-t="4938" }

### AdminController: [Authorize(Roles = “Admin”)]

{{code 25/TaskFlow/Controllers/AdminController.cs 5-20}}

Some pages aren’t about whose data, but about what kind of user you are. An administrator’s page, listing every account. The attribute: Authorize, `Roles = "Admin"`. Only a user whose cookie has a role claim with the value Admin may use this controller.

{{code 25/TaskFlow/Controllers/AdminController.cs 19-34}}

The action lists users with a projection: id, email, name, date, admin, and the number of tasks, counted by the database. Notice it uses the context directly, without My Tasks: an administrator’s page is deliberately about everyone. That’s exactly the kind of query that deserves an attribute in front of it.

### Roles: kinds of users

{{picture 25-137-0 | Roles: kinds of users. Not 'whose data', but 'what kind of user'; An administrator may see every account. Everyone else may not.}}

Ownership answers: whose data is this? Roles answer a different question: what kind of user are you? Some pages are for a kind of user, whatever the data. TaskFlow has one role, Admin, for one page, which lists every account. A school system might have teachers and pupils; a shop, staff and customers. The mechanism is the same: a role claim in the cookie, and an attribute on the controller.

### Beyond roles: named policies

{{picture 25-138-0 | Beyond roles: named policies. A role check, written in place A named policy; AddPolicy("CanManageAccounts", > [Authorize(Roles = "Admin")] on each then controller that needs it [Authorize(Policy =}}

A role written directly in the attribute is fine for one page. As apps grow, you’ll meet named policies. A policy gives a rule a name, like can manage accounts, defined once in `Program.cs`, for example as require role Admin. Controllers then say `[Authorize(Policy = "CanManageAccounts")]`. If the rule changes later, perhaps to admins or support staff, you change one place. The fallback policy you wrote earlier is a policy too, just without a name. TaskFlow doesn’t need named policies yet, but now you’ll recognise them.

### Ben opens /admin/users: not allowed

{{picture 25-139-0 | Ben opens /admin/users: not allowed. Screenshot. Chromium Ben opens /admin/users; TaskFlow (dev) Home My tasks Projects About No overdue tasks Ben Sign out; Sorry, you can't open that page; You're signed in, but your account isn't allowed to use that page. Back to my tasks; 2026 - TaskFlow - Privacy - Chapter 25}}

Ben opens `/admin/users`. He’s signed in, but he isn’t an admin. The cookie handler sent him to the Access Denied Path: `/account/denied`, with the return URL. Sorry, you can’t open that page. Signed in, but not allowed: authorization, not authentication.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-140-0 | Question: Ben isn't signed in at all and opens /admin/users. Where does he go? A) /account/denied. B) /account/signin?ReturnUrl=/admin/users. C) 404. D) The admin page.}}

Checkpoint. If Ben weren’t signed in at all, where would `/admin/users` send him?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 25-140-2 | Question: Ben isn't signed in at all and opens /admin/users. Where does he go? A) /account/denied. B) /account/signin?ReturnUrl=/admin/users. C) 404. D) The admin page. Note: Not signed in > sign in first (authentication). Signed in but not admin > denied (authorization).}}

B. To the sign-in page, with the return address. First, who are you; only after that, are you allowed. As Ben was signed in, he went to the denied page instead.

</details>

### Ana, the administrator

{{picture 25-141-0 | Ana, the administrator. Screenshot. localhost:5; TaskFlow (dev); tasks tasks Accounts Id Name Email Joined 1 Ana ana@example.com 8 Nov 2026 2 Ben ben@example.com 8 Nov 2026; 2026 - TaskFlow - Privacy - Chapter 25; Projects Accounts About No overdue; Chromium - Ana opens /admin/users; due in the next 2 Ana days; Tasks Admin; 5 yes}}

Ana, the first user, opens the same page: both accounts, Ana with five tasks, an admin, and Ben with one. Here the emails are shown, because running the site is this page’s job. It’s a good reminder that roles exist for the few places where someone legitimately needs to see across accounts.

### Views/Admin/Users.cshtml

{{code 25/TaskFlow/Views/Admin/Users.cshtml 1-16}}

The admin page’s view: a table of `UserSummary` records, with the date formatted, and yes for admins. Nothing special, which is the point: authorization happened before the action ran. The view never has to wonder who’s looking.

### Views/Account/Denied.cshtml

{{code 25/TaskFlow/Views/Account/Denied.cshtml 1-7}}

And the access denied page, the Access Denied Path’s view. Short and polite: you’re signed in, but your account isn’t allowed to use that page, and a way back. It doesn’t say which role was missing: that would be information for an attacker, and no use to a normal user.

### Ways to say who may use something

{{picture 25-144-0 | Ways to say who may use something. How Example Use for; Fallback policy RequireAuthenticatedUser() everything, by default [AllowAnonymous] HomeController, AccountController public pages [Authorize(Roles = AdminController kinds of users; A filter in the data layer MyTasks(), MyProjects() whose data}}

TaskFlow now uses four different ways to decide who may use what. Here they are together. The fallback policy: everything needs a signed-in user, by default. `AllowAnonymous`: the exceptions, the public pages. Authorize with Roles: pages for a kind of user, like administrators. And a filter in the data layer, for whose data it is. Attributes can’t do this last one: they don’t know which task an id refers to, or who owns it. That’s why the case study’s bug was in a query, not in a controller.

### Guided exercise 5: an admin page

{{picture 25-145-0 | Guided exercise 5: an admin page. Step Do this You should see; 1 Add IsAdmin to User; the first user becomes admin in; dotnet build: succeeded RegisterAsync; Add the Role claim in SignInWithCookieAsync, for; 2 admins; 3 Add AdminController with [Authorize(Roles = "Admin")] /admin/users works for the first user and its view; 4 Open /admin/users as the second user /account/denied; 5 Add show-when="admin" to the menu item only the admin sees 'Accounts'; 6 Make the second user admin in sqlite3; reload still denied, until they sign in again}}

Guided exercise five: roles, in your own TaskFlow. Add `IsAdmin`, and make the first user an administrator. Add the role claim at sign-in. Add the admin controller, with the Authorize attribute, and its view. Test it as the second user: you should land on the access denied page. Show the menu item only to admins. And then an experiment: make the second user an admin directly in the database, with an update in sqlite3, and reload the page. Predict first.

You should find they’re still denied, because their cookie has no role claim, until they sign out and in again. The cookie is a copy, as you’ll see again at the end of the chapter.

## Signing in {: data-t="5284" }

### Lockout: five wrong passwords

{{picture 25-146-0 | Lockout: five wrong passwords. Screenshot. Chromium five wrong passwords for Ben, then the right one; TaskFlow (dev) Home About Signin Register Sign in; Too many wrong passwords. Please wait a few minutes, then try again. Email; ben@example.com; Password; Keep me signed in on this device; Create an account; 2026 - TaskFlow - Privacy - Chapter 25}}

And the guessing limit, tested. Five wrong passwords for Ben’s account, each answered: email or password is incorrect. Then Ben’s real password. Too many wrong passwords. Please wait a few minutes, then try again. The console: user two locked out after 5 wrong passwords. Even the right password is refused during the lockout, otherwise an attacker could keep guessing, and the lock would mean nothing. The cost is that an attacker can lock someone out on purpose, for five minutes. That’s why the lock is short, rather than permanent: it slows guessing to about one try a minute, without trapping people for long.

## Whose data? {: data-t="5334" }

### Authorization: what to remember

{{picture 25-147-0 | Authorization: what to remember. ICurrentUser: the id from the cookie's claim; Every query starts from MyTasks() MyProjects(); Other people's data: 404; Roles for kinds of users; Lockout slows guessing; keep it short}}

Authorization, in five lines. The current user’s id comes from the Name Identifier claim. Every query starts from a starting point filtered by owner. Other people’s data is answered with 404. Roles, in Authorize attributes, protect pages for kinds of users. And a short lockout slows guessing without trapping people.

## Signing in {: data-t="5364" }

### CHECKPOINT - PAUSE AND THINK

{{picture 25-148-0 | Question: Why does TaskFlow refuse even the correct password during a lockout? A) It's abug. B) Otherwise the lockout wouldn't stop guessing. C) To annoy users. D) Because the hash changes.}}

Checkpoint. During a lockout, TaskFlow refuses even the correct password. Why?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 25-148-1 | Question: Why does TaskFlow refuse even the correct password during a lockout? A) It's a bug. B) Otherwise the lockout wouldn't stop guessing. C) To annoy users. D) Because the hash changes. Note: If the right password still worked, an attacker could keep guessing until it did.}}

B. Otherwise the lockout would mean nothing: an attacker would simply keep guessing, and the right guess would still get in.

{{picture 25-149-1 | Two-factor sign-in, in one picture. Step 1: the password Step 2: from an app on your phone — something you have. A leaked password alone isn't enough; something you know — might be guessed, reused, or leaked}}

Lockout slows guessing, but it can’t help when a password has leaked from another site, and someone types it correctly the first time. That’s what two-factor sign-in is for. After the password, the site asks for a short code from an app on your phone, which changes every 30 seconds. An attacker with the password, but not your phone, is stopped. Identity supports it; TaskFlow doesn’t. For anything important, turn it on in your own accounts.

</details>
