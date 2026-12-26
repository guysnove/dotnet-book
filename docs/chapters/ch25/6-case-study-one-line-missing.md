---
chapter: 25
lesson: 6
---

# Case study: one line missing

### Case study: Ben reads Ana’s task

{{picture 25-150-0 | Case study: Ben reads Ana’s task. Every page checks sign-in. One query forgot to check the owner. It's called an IDOR: an insecure direct object reference. One of the most common security bugs on the web.}}

This chapter’s case study is about one of the most common security bugs on real websites. Imagine TaskFlow went live with one small mistake: in Find Async, someone wrote `_db.Tasks`, instead of My Tasks. Every page still requires a sign-in. The list only shows your own tasks. Everything looks right. The bug has a name: IDOR, an insecure direct object reference. The address contains a direct reference to an object, the task’s id, and the app trusts it without checking who’s asking. Big companies have leaked customers’ invoices, medical records, and messages this way. Let’s reproduce it, with Case IDOR, a copy of TaskFlow with exactly that one line changed.

### The difference: one line

{{code 25/CaseIdor/Services/EfTaskRepository.cs 42-47}}

Here it is. In the case study’s copy, `FindAsync` starts from `_db.Tasks`: all tasks, everyone’s. One line, which compiles, which works, and which passes every test done while signed in as a single user.

### Reproduce: Ben opens /tasks/1

{{picture 25-152-0 | Reproduce: Ben opens /tasks/1. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - CaseIdor's console, when Ben opens /tasks/1 $ # FindAsync(1), for Ben SQL> SELECT 't'.'Id', 't'.'CreatedOn', 't'.'Done', 't'.'Due', 't'.'Notes', 't'.'Priority', 't'.'Projectid', 't' 'Title', 't'.'UserId', 't'. 'Version', 'po' .'Td', 'bo'. 'Description', 'po'. 'Name', 'p'.'UserId' FROM 'Tasks' AS 't' LEFT JOIN 'Projects' AS 'p' ON 't'.'…}}

I registered Ana, who adopted the sample tasks, and Ben. Ben’s list: zero tasks, correct. Then Ben opened `/tasks/1`. The SQL: where `t.Id` equals at id. Nothing about the user.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-153-0 | CHECKPOINT - PAUSE AND THINK. In CaseIdor, Ben's own task list is empty and correct. Does that prove he can't see Ana's tasks? No: the list uses GetAllAsync; details A) Yes Cs ) pages use FindAsync rc) Only if he's not an admin D Only on SQLite Each query must be checked; a correct list says nothing about the details page.}}

Checkpoint, before the reveal. Ben’s list is empty, which is correct. Does that prove he can’t see Ana’s tasks?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. No. The list uses one query; the details page uses another. A correct list proves only that the list’s query is correct. Let’s see the details page.

</details>

### Ben sees Ana’s task

{{picture 25-154-0 | Ben sees Ana’s task. ° e Real screenanot-ctvomium -CaseIdor-Ben's browser, asks No overdue tasks TaskFlow (dev) Home My tasks Projects About Ben Sign out Renew licence Priority Due Friday 13 November 2026 Status To do Project = Notes = Added Sun 8 Nov 2026 Back to my tasks © 2026 - TaskFlow - Privacy, - Chapter 25 (case study copy)}}

And Ben sees Ana’s task: renew licence, medium priority, due Friday the thirteenth of November, with Edit and Delete buttons. In a real app, this could be someone’s private notes, an invoice, a medical record. And Ben only had to change a number in the address. Task two, three, four, and so on: he could read everyone’s tasks, one by one.

### How bad could it get?

{{picture 25-155-0 | How bad could it get?. Ids are counted 1, 2, 3... Every account at once a short script could ask for every task in turn all users' private data, read by one person}}

How bad could this get? Task ids are counted: one, two, three. Ben doesn’t need to guess: a short script, like the curl commands you’ve used, could ask for every id in turn, and save every page. So one missing condition in one query exposes every user’s private data, to anyone with an account. That’s why IDOR bugs regularly appear among the most serious web security problems, and why the next chapter’s API, and Chapter 27’s security review, will come back to it.

### The edit form opens too

{{picture 25-156-0 | The edit form opens too. ° e BE eat scrcenshot- Chromium Caselor- Ben opens/tass/e No overdue tasks TaskFlow (dev) Home My tasks Projects About Ben Sign out Edit task Title Renew licence Priority Medium Due date (optional) 11/13/2026 Project (optional) (no project) Notes (optional) 4}}

The edit page uses `FindAsync` too, so Ben gets the edit form, filled in with Ana’s task. Then he changed the title to hacked by Ben, and saved.

### Saving failed: only because Update had its own check

{{picture 25-157-0 | Saving failed: only because Update had its own check. Real output - Ben's browser, the POST $ # Save, in Ben's browser POST /tasks/1/edit -> 404}}

{{picture 25-157-1 | CHECKPOINT - PAUSE AND THINK. Ben can read Ana's task in CaseIdor but not save it. Why? UpdateAsync starts from MyTasks(); A) Saving needs an admin ce only FindAsync forgot rc) The anti-forgery token failed D ) SQLite refused}}

404. The save failed, because `UpdateAsync` starts from `MyTasks`, which only finds Ben’s tasks. So in this copy, Ben can read anyone’s tasks, but not change them. Partly protected, by luck: each method had its own check, and only one of them was missing. That’s the real danger of checking ownership method by method. Each one is a chance to forget.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-158-0 | CHECKPOINT - PAUSE AND THINK. Ben can read Ana's task in CaseIdor but not save it. Why? A) Saving needs an admin Cs ) UpdateAsync starts from MyTasks(); only FindAsync forgot rc) The anti-forgery token failed D SQLite refused Real: POST /tasks/1/edit > 404.}}

Checkpoint. In the case study, Ben could read Ana’s task, but not save it. Why?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. `UpdateAsync` starts from `MyTasks`, and only `FindAsync` had the bug. The protection was there in one method, and missing in another: exactly why checks shouldn’t depend on every method remembering.

</details>

### Why nobody noticed

{{picture 25-159-0 | Why nobody noticed. 7}}

Why would this survive until real users found it? Step by step. Sign-in is checked: the fallback policy passed. The list is correct, because `GetAllAsync` has the filter. A developer testing with one account only ever opens their own tasks, so every task they open is theirs. There’s no error and no warning: the query works perfectly. Only a second account, and a deliberately changed address, reveals it.

## The fix {: data-t="5730" }

### With MyTasks(): the owner is in the WHERE

{{picture 25-160-0 | With MyTasks(): the owner is in the WHERE. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow's console, the same steps $ # FindAsync(1), for Ben, in TaskFlow SQL> SELECT 't'.'Id', 't'.'CreatedOn', 't'.'Done', 't'.'Due', 't'.'Notes', 't'.'Priority', 't'.'ProjectId', 't'.'Title', 't'.'UserId', 't'.'Version', 'p'.'Id', 'p'.'Description', 'o'. 'Name', 'p'.'UserId' FROM 'Tasks' AS 't' LEFT JOIN 'Projects' AS 'p…}}

The same steps, against this chapter’s TaskFlow, where `FindAsync` starts from `MyTasks`. The SQL: where `t.UserId` equals at `userId`, and `t.Id` equals at id. Task one exists, but not for Ben.

### Ben, in TaskFlow: not found

{{picture 25-161-0 | Ben, in TaskFlow: not found. ° e No overdue tasks TaskFlow (dev) Home My tasks Projects About Ben Sign out Page not found Sorry, there's nothing at this address. It may have moved, or there may be a typo. Go to my tasks or the home page. © 2026 - TaskFlow - Privacy - Chapter 25}}

Page not found. And the edit page, `/tasks/1/edit`: page not found as well. Nothing about Ana’s task leaks.

### Before and after: what Ben could reach

{{picture 25-162-0 | Before and after: what Ben could reach. Ben asks for (Ana's task 1) CaseIdor TaskFlow /tasks (his list) empty (correct) empty /tasks/1 Ana's task, in full 404 /tasks/1/edit the form, Ana's values 404 POST /tasks/1/edit 404 (Update had the 404 check)}}

The two runs, side by side, from the real captures. His list: empty in both. That’s why the bug hid. Task one’s page: Ana’s task in the buggy copy; not found in TaskFlow. The edit form: Ana’s values, versus not found. And saving: `NotFound` in both, because Update had its own check. One line made the difference between the second and third columns.

### The lessons

{{picture 25-163-0 | The lessons. Filter at the source Test with two accounts One starting point (MyTasks) for every Sign in as B, and try A's ids in every query, not a check in each method address: details, edit, delete, projects 404 for other people's data Ids aren't secrets Don't confirm it exists Guessable numbers are fine, as long as every access checks the owner}}

Four lessons. One: filter at the source. Give every query one starting point that already contains the owner’s condition, like `MyTasks`, so that forgetting requires deliberately writing `_db.Tasks`. EF Core even has a feature for this, global query filters, which add a condition to every query on an entity automatically. You’ll find it in the resources. Two: test with two accounts. Sign in as B, and try A’s ids in every address: details, edit, delete, done, and projects.

It takes five minutes, and it’s the only test that finds this bug. Three: answer 404 for other people’s data, so you don’t confirm it exists. And four: ids don’t need to be secret. People sometimes try to fix this by using long random ids instead of one, two, three. That makes guessing harder, but the real fix is checking the owner on every access. With that check, guessing an id gets you nothing.

### Finding IDORs in your own app: a checklist

{{picture 25-164-0 | Finding IDORs in your own app: a checklist. Every action with an id parameter does its query include the owner? Every repository method does it start from the filtered set? Every _db.Something outside those methods is it deliberately about everyone (admin)? Forms with ids in hidden fields or is the chosen object checked too? drop-downs Two accounts can B reach any of A's ids?}}

How would you find this bug in your own code, before someone else does? A checklist. Every action that takes an id: does its query include the owner? Every repository method: does it start from the filtered set? Search the code for every direct use of the context’s sets. Each one should be either inside the filtered starting point, or deliberately about everyone, like the admin page. A text search for `_db.Tasks` would have found the case study’s bug in seconds.

Forms that send ids, in hidden fields or drop-downs: is the chosen object checked too? Ben’s project trick tested exactly that. And always, the two-account test.

### The case study: what to remember

{{picture 25-165-0 | The case study: what to remember. IDOR: trusting an id without checking the owner Sign-in checks aren't ownership checks One filtered starting point for every query Test with two accounts 404, and guessable ids are fine}}

The case study, in five lines. An IDOR is trusting an id from the request without checking who owns the object. Requiring sign-in doesn’t stop one user reading another’s data. Every query should start from one filtered starting point. Only a test with two accounts finds it. Answer 404, and remember that ids don’t need to be secret.

## The limits of a cookie {: data-t="5960" }

### What a cookie can’t do

{{picture 25-166-0 | What a cookie can’t do. A cookie is a sealed copy, made at sign-in. Two real experiments show what that means.}}

Before we finish, two experiments about the limits of what we built. Remember: the cookie is a sealed copy of a few facts, made at the moment you signed in. The server doesn’t store it anywhere. It trusts any valid cookie it receives. That makes it fast and simple. It also has two consequences, which I tested.

### Experiment 1: the name is a copy

{{picture 25-167-0 | Experiment 1: the name is a copy. Real output - sqlite3, then Ana's next page $ sqlite3 taskflow.db 'UPDATE Users SET DisplayName = 'Ana Banks' WHERE Id = 1;' (no output: 1 row changed) $ # Ana reloads /tasks: the name in the menu Ana}}

Experiment one. While Ana was signed in, I changed her display name in the database, to Ana Banks. Then Ana loaded the next page. The menu still said: Ana. The name comes from the Name claim in her cookie, copied when she signed in. The database changed; her cookie didn’t. It will only update when she signs in again. The same is true of the Admin role: removing someone’s admin flag in the database doesn’t take effect until their cookie is replaced. You’ll handle the name in the practice.

### Why not keep the cookie up to date automatically?

{{picture 25-168-0 | Why not keep the cookie up to date automatically?. Read the database every request Trust the cookie (TaskFlow) always current — but a query on every no query — but facts can be up to 14 days page, for every user old}}

{{picture 25-168-1 | CHECKPOINT - PAUSE AND THINK. Ana changes her name in the database. Where does the menu read her name from? A) The database, on every page BY The Name claim in her cookie rc) The browser's history D ) The Users table cache}}

Why not simply re-read the user from the database on every request? You could, and some apps do. It’s always current, but it costs a query on every page, for every user. Trusting the cookie costs nothing per request, but the facts in it can be old. Identity’s compromise is to re-check the security stamp every 30 minutes by default. For TaskFlow, the name and role are the only facts at risk, and the practice shows how to refresh the cookie whenever they change.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-169-0 | CHECKPOINT - PAUSE AND THINK. Ana changes her name in the database. Where does the menu read her name from? A) The database, on every page rc) The browser's history D The Users table cache Real: the menu still said 'Ana' after the database said 'Ana Banks’.}}

Checkpoint. Where does the menu read Ana’s name from?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. The Name claim in her cookie, made when she signed in. That’s why it didn’t change.

</details>

### Experiment 2: a copied cookie survives sign-out

{{picture 25-170-0 | Experiment 2: a copied cookie survives sign-out. Cx x) Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - a cookie saved before signing out, then curl $ #1. Ana signs in; a copy of her cookie is saved # 2. Ana clicks Sign out (the browser deletes its cookie) # 3. the saved copy is used again: $ curl -i Localhost:5135/tasks -H 'Cookie: TaskFlow.SignIn=<the saved copy>' HTTP/1.1 200 OK}}

Experiment two, which surprises many developers. Ana signed in, and I saved a copy of her cookie. Then she signed out, and the browser deleted its cookie. Then I sent the saved copy with curl. 200 OK: Ana’s task list. Signing out deleted the browser’s cookie, but the server keeps no list of valid cookies, so it can’t cancel one. A stolen cookie keeps working until it expires: up to 14 days, in TaskFlow. That’s why the cookie is Http Only, why HTTPS matters, and why expiry times shouldn’t be longer than needed. Real systems add a check: ASP.NET Core Identity stores a security stamp for each user inside the cookie, and checks it against the database regularly, so changing your password, or signing out everywhere, makes old cookies stop working. Our hand-made version doesn’t have that, and it’s important to know it.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-171-0 | CHECKPOINT - PAUSE AND THINK. An admin removes Ben's Admin role in the database. When does Ben lose access to admin pages? A) Immediately Cs ) When his cookie is replaced (next sign-in, or expiry) rc) Never D After a server restart The role is a claim copied into the cookie at sign-in.}}

Checkpoint. An administrator removes someone’s admin role in the database. When do they lose access to admin pages?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. When their cookie is replaced, because the role is a claim copied into it at sign-in. For permissions that must change instantly, real systems re-check the database, like Identity’s security stamp.

</details>

### Cookies: what to remember

{{picture 25-172-0 | Cookies: what to remember. | A cookie is a sealed copy made at sign-in Database changes don't reach it until it's replaced Signing out deletes the browser's copy only Protect it: HttpOnly, HTTPS, sensible expiry Identity's security stamp can invalidate old cookies}}

The limits of cookies, in five lines. A cookie is a sealed copy of a few facts, made at sign-in. Changes in the database don’t reach it until it’s replaced. Signing out deletes the browser’s copy, not other copies. So protect it, with `HttpOnly`, HTTPS, and a sensible expiry. And Identity’s security stamp can make old cookies stop working.

### Reducing the risk of a stolen cookie

{{picture 25-173-0 | Reducing the risk of a stolen cookie. HTTPS everywhere; Secure cookies the cookie can't be read on the network HttpOnly (default) scripts in the page can't read it Shorter ExpireTimeSpan a stolen copy works for less time A security stamp checked regularly old copies can be cancelled Sign out on shared computers nothing left behind for the next person}}

Since a copied cookie keeps working, here’s how real apps reduce the risk, from easiest to hardest. HTTPS everywhere, with Secure cookies, so the cookie can’t be read as it travels. `HttpOnly`, which TaskFlow already has, so page scripts can’t read it. A shorter lifetime, so a stolen copy expires sooner. A security stamp, checked regularly, so copies can be cancelled. And, for people: sign out on shared computers.
