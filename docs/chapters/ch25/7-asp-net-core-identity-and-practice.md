---
chapter: 25
lesson: 7
---

# ASP.NET Core Identity, and practice

## ASP.NET Core Identity {: data-t="6259" }

### ASP.NET Core Identity: the full system

> **`dotnet new mvc --auth Individual`**
>
> Accounts, password rules, lockout, email confirmation, password reset, two-factor sign-in, external logins.

Everything in this chapter was written by hand, so you understand each piece. Microsoft also provides a complete system, called ASP.NET Core Identity. The quickest way to see it: create a project from the template with accounts built in. `dotnet new mvc --auth Individual`. That made the project `IdentityDemo`. It includes registration, sign-in, password rules, lockout, email confirmation, password reset, two-factor sign-in, and sign-in with external accounts like Google, all ready-made. Let’s look at it running.

### Identity’s register page

{{picture 25-175-0 | Screenshot. IdentityDemo, the page Register: Email, Password, Confirm Password, and the button Register.}}

Its register page, at `/Identity/Account/Register`. These pages come from a library, as Razor Pages, so they aren’t in the project’s files at all, unless you choose to generate copies to customise them.

### Help people use good passwords

- **Password managers** generate and remember a long random password for every site.
- **Your part:** autocomplete attributes; allow long passwords and pasting; no silly rules.

The best thing a site can do for password safety is to cooperate with password managers: apps, often built into the browser, that create a long random password for every site, and remember them all. Your part as a developer: the `autocomplete` attributes you saw, allowing long passwords (TaskFlow allows a hundred characters), allowing pasting into the password box, and avoiding rules that make generated passwords fail. Then people’s passwords are long, random, and never reused, and most of this chapter’s threats shrink.

### Default password rules

{{picture 25-177-0 | Screenshot. Registering with the password “password”. Three red messages: at least one non alphanumeric character, at least one digit, at least one uppercase letter.}}

I tried to register with the password “password”. Identity’s default rules: at least one non-alphanumeric character, one digit, one uppercase letter. Plus a minimum length of six. These are configurable. Current guidance from security organisations prefers length, and checking against lists of leaked passwords, over composition rules like these, so many teams change them.

### Identity’s default password and lockout settings

| Setting | Default | Meaning |
| --- | --- | --- |
| `Password.RequiredLength` | 6 | at least 6 characters |
| `Password.RequireDigit` / `Uppercase` / `Lowercase` | true | one of each |
| `Password.RequireNonAlphanumeric` | true | one symbol |
| `Lockout.MaxFailedAccessAttempts` | 5 | 5 wrong passwords… |
| `Lockout.DefaultLockoutTimeSpan` | 5 minutes | …locks for 5 minutes |

Identity’s defaults, for reference. They’re all options you can change in `Program.cs`. A minimum length of six. A digit, an uppercase and a lowercase letter. And a symbol: the messages you saw. Lockout: five wrong passwords, and five minutes, the same numbers TaskFlow uses. Many teams raise the length, and relax the composition rules, following the advice about length you heard earlier.

### Email confirmation

{{picture 25-179-0 | Screenshot. Register confirmation: “This app does not currently have a real email sender registered”, and a link “Click here to confirm your account”.}}

With a good password, the account was created, but not signed in. A page called “Register confirmation” shows a link to click. In a real site, that link would arrive by email. The template requires a confirmed email before signing in, and since no email sender is set up, it shows the link on the page for development. Email confirmation proves the address belongs to the person, and it’s how Identity avoids revealing which emails are registered: the page looks the same either way, and only the owner of the address gets the email. Setting up a real email sender is part of deploying such an app.

### Identity’s tables

```text
$ sqlite3 app.db .tables
AspNetRoleClaims       AspNetUserLogins       AspNetUsers
AspNetRoles            AspNetUserRoles        __EFMigrationsHistory
AspNetUserClaims       AspNetUserTokens
```

And its database: seven tables whose names start with `AspNet`. Users, roles, which users have which roles, extra claims, logins from other providers, and tokens for things like password resets.

```text
$ sqlite3 app.db "SELECT UserName, EmailConfirmed, substr(PasswordHash,1,24)… FROM AspNetUsers"
+-----------------+----------------+---------------------------+----------------+-------------------+
|    UserName     | EmailConfirmed |       PasswordHash        | LockoutEnabled | AccessFailedCount |
+-----------------+----------------+---------------------------+----------------+-------------------+
| ana@example.com | 0              | AQAAAAIAAYagAAAAEEqS51Cj… | 1              | 0                 |
+-----------------+----------------+---------------------------+----------------+-------------------+
```

Ana’s row: `EmailConfirmed` is 0, because she hasn’t clicked the link. Lockout enabled, and a count of failed attempts, like ours. And the password hash, which starts with `AQAAAAIAAYag`. Exactly the same format as TaskFlow’s, because it’s the same `PasswordHasher`.

### What Identity’s tables hold

| Table | Holds |
| --- | --- |
| AspNetUsers | accounts: email, hash, lockout, security stamp… |
| AspNetRoles, AspNetUserRoles | roles, and who has which |
| AspNetUserClaims, AspNetRoleClaims | extra claims for users or roles |
| AspNetUserLogins | sign-ins via Google, Microsoft… |
| AspNetUserTokens | tokens, e.g. for two-factor sign-in |

What do Identity’s tables hold? A quick tour, matched to what you built. `AspNetUsers`: the accounts, like our `Users` table, plus columns we didn’t need, like the security stamp. Roles, and a table linking users to roles: our `IsAdmin` flag, generalised to any number of roles. Extra claims, for users or for roles. Logins from outside providers. And tokens, for features like two-factor sign-in. Seven tables, because it handles many more situations than ours.

### Guided exercise 6: try the Identity template

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | `dotnet new mvc --auth Individual -o MyIdentityApp` | a project with Areas, Data/Migrations, app.db |
| 2 | `cd MyIdentityApp`; `dotnet run` | the usual MVC home page, with Register and Login |
| 3 | Register with the password “password” | three rule messages |
| 4 | Register with a strong password | Register confirmation, with a link |
| 5 | Click the confirmation link, then log in | “Hello (your email)!” at the top |
| 6 | `sqlite3 app.db "SELECT UserName, EmailConfirmed FROM AspNetUsers"` | EmailConfirmed: 1 |

Guided exercise six: create and try the Identity template yourself, to compare with TaskFlow. Create the project from the template. Run it. Try a weak password, and read the rules. Register properly. Click the confirmation link, then log in. And look at the database: `EmailConfirmed` should now be 1. This lesson shows the steps up to the confirmation page; the last two are yours to discover.

### Hand-made or Identity?

| What to compare | TaskFlow (by hand) | ASP.NET Core Identity |
| --- | --- | --- |
| Password hashing | PasswordHasher | the same PasswordHasher |
| Lockout | 5 tries, 5 minutes | built in, configurable |
| Email confirmation, reset | no | yes (needs an email sender) |
| Sign out everywhere | no (cookies live 14 days) | yes: security stamp |
| Two-factor, Google sign-in | no | yes |
| Understanding it | every line is yours | a large library to learn |

So which should you use? Here’s an honest comparison. Password hashing: the same code. Lockout: both, Identity’s configurable. Email confirmation and password reset: only Identity. Making old cookies stop working: only Identity, with its security stamp. Two-factor sign-in and external accounts: only Identity. And understanding: our version is small, and every line is yours. For learning, that’s why we built it. For a real product with real users, use Identity, or a hosted sign-in service, rather than growing your own. The concepts you learned in this chapter, hashes, cookies, claims, policies, ownership checks, are exactly the ones Identity is built from.

### Choosing, for a real project

- **Learning, or a tiny tool:** hand-made, like TaskFlow. You understand every line.
- **A real product:** ASP.NET Core Identity: reset, confirmation, 2FA.
- **Many apps, one sign-in:** a hosted identity service (sign in with Microsoft, Google…).

A simple way to choose. For learning, or a tiny internal tool, a hand-made version like ours is fine, because you understand every line. For a real product with real users, use ASP.NET Core Identity: password reset, email confirmation and two-factor sign-in are hard to get right, and it already has them. And when several apps should share one sign-in, or you’d rather not store passwords at all, use a hosted identity service, where people sign in with an existing account. Your app then receives claims, just like the ones you built in this chapter.

### Identity: what to remember

- A template: `dotnet new mvc --auth Individual`.
- Its pages live in a library (Razor Pages).
- Email confirmation, reset, lockout, two-factor.
- The same PasswordHasher, the same cookies and claims.
- For real products, prefer it to hand-made.

Identity, in five lines. Identity comes ready-made with the `Individual` authentication option of the template. Its pages come from a library, under `/Identity`. It adds email confirmation, password reset, lockout and two-factor sign-in. Underneath, it uses the same hasher, cookies and claims you built. For a real product, prefer it to a hand-made system.

### Why TaskFlow has no ‘forgot password’ (yet)

- **It needs email:** a reset link must reach the owner of the address, and only them.
- **It’s easy to get wrong:** single-use, expiring, unguessable tokens; no account enumeration.

You might wonder why TaskFlow has no “forgot password” link. Two reasons. It needs email: the reset link must reach the owner of the address, and only them, so the app must be able to send email. And it’s easy to get wrong. The link must contain a token that’s unguessable, works once, and expires soon, and the page mustn’t reveal which emails have accounts. Identity has all of that built in, which is one of the strongest reasons to use it for a real product.

## Independent practice {: data-t="6781" }

### Independent practice: My account

- **A: Change your name.** GET/POST /me: change the display name. The menu must show the new name immediately.
- **B: Change your password.** GET/POST /me/password: current password, new one twice. A wrong current password is refused.

Your independent practice: a “My account” area, in a new `MeController`. The solution is `Solutions/TaskFlowPractice`. A: a page at `/me` to change your display name. The challenge: the menu must show the new name straight away, not after the next sign-in. Remember the first cookie experiment. B: a page to change your password. It asks for the current password, and the new one twice. A wrong current password must be refused. Why ask for the current one? So that someone who finds your computer signed in can’t lock you out of your own account.

### Hints, before you look at the solution

| Exercise | Hint |
| --- | --- |
| Both | A new MeController; no attribute needed (the fallback policy requires sign-in) |
| Both | `ICurrentUser.Id` says whose account: never take the id from the form |
| A | After saving, call `SignInAsync` again with the new claims |
| A | Keep “remember me”: read `IsPersistent` from `HttpContext.AuthenticateAsync()` |
| B | `VerifyHashedPassword` for the current one; `HashPassword` for the new one |
| B | Test: wrong current password; then sign in with the new one in a fresh window |

Some hints before you look at the solution. Create a `MeController`. No attribute is needed: the fallback policy already requires a signed-in user. Use the current user’s id, from `ICurrentUser`. Never put the user’s id in the form, or someone could change another person’s name. For A: after saving, sign in again with the new claims. And keep their “Remember me” choice: `AuthenticateAsync` tells you whether the current cookie is persistent. For B: verify the current password, then hash the new one. And test both the failure and the success, signing in with the new password in a fresh window.

[Write it here and check it](practice.md#my-account){ .btn }

### Testing as two people in one computer

| Way | How |
| --- | --- |
| A private window | its cookies are separate from your normal window’s |
| Two browsers | e.g. Chrome for A, Firefox or Edge for B |
| Browser profiles | each profile has its own cookies |
| curl | with or without a copied cookie, as in this chapter |

The practice, and the two-account test, need two people at once. Four ways to be two people on one computer. A private window: its cookies are separate from your normal window’s, until you close it. Two different browsers. Browser profiles, each with its own cookies. And curl, with or without a copied cookie, as you saw. Pick whichever you find easiest.

### How to work on the practice

1. Work in your own TaskFlow (or a copy of `code/25/TaskFlow`).
2. Delete taskflow.db if you want a fresh start: register again.
3. Build A first; test the name in the menu right after saving.
4. Then B; test a wrong current password, then the right one.
5. Compare with Solutions/TaskFlowPractice (port 5441).

How to work on it. Work in your own TaskFlow, or a copy of this chapter’s. If you want a clean start, delete the database file: the migrations rebuild it, and the first account you register adopts the sample tasks. Build A first, and test it the way the experiment did: the name in the menu must change at once. Then B, testing both the failure and the success. And then compare with the solution, which runs on port 5441.

### Solution A: save, then sign in again

{{code 25/Solutions/TaskFlowPractice/Controllers/MeController.cs 37-52}}

The key to A: after saving the new name, sign in again, which replaces the cookie with one containing the new `Name` claim. It keeps the “Remember me” choice, by reading `IsPersistent` from the current sign-in, with `AuthenticateAsync`. No `[AllowAnonymous]` here, and no `[Authorize]` attribute either: the fallback policy already requires a signed-in user for every action in this controller.

### Quick check

{{ask ch25-q71}}

### The new name, at once

{{picture 25-194-0 | Screenshot. The page My account after saving “Ana Banks”. A green box says “Your name was saved.”, and the menu at the top right already shows Ana Banks.}}

After saving the name “Ana Banks”, the page says that the name was saved, and the menu at the top right shows “Ana Banks” immediately. The cookie was replaced.

### What the solution adds

| File | Change |
| --- | --- |
| Controllers/MeController.cs | new: /me (name) and /me/password |
| Models/MeInputs.cs | ProfileInput, ChangePasswordInput |
| Services/AccountService.cs | FindAsync, RenameAsync, ChangePasswordAsync |
| Controllers/AccountController.cs | SignInWithCookieAsync shared (public static) |
| Views/Me/*.cshtml; _Layout | two forms; the name in the menu links to /me |

Here’s everything the solution adds, so you can compare with yours. A new controller, with two pages. Two input classes. Three methods in the account service. The cookie sign-in method, made public and static, so the `MeController` can use the same code instead of copying it. One place that builds claims means the claims can’t drift apart. And the views, with the name in the menu becoming a link to the account page.

### Solution B: ChangePasswordAsync

{{code 25/Solutions/TaskFlowPractice/Services/AccountService.cs 132-145}}

B, in the account service. Verify the current password against the stored hash. If it fails, return `false`, and the controller shows “That isn’t your current password.” Otherwise, hash the new password, with a new salt, save, and log the change by user id. Tested: a wrong current password was refused; the right one changed it; and signing in with the new password, in a fresh browser, landed on the task list. Remember experiment two, though: cookies made before the change still work. Making them stop is what Identity’s security stamp is for.

### A wrong current password

{{picture 25-197-0 | Screenshot. The page Change my password, after a wrong current password. A red box says “That isn’t your current password.”}}

The password page with a wrong current password: the message appears next to the field and in the summary. Nothing was changed.

### Challenges (no solution provided)

1. **The missing message.** Show `TempData["Message"]` on the home page, so “You’ve signed out.” appears.
2. **Sign out everywhere.** Add a SecurityStamp to User, put it in a claim, check it with `OnValidatePrincipal`; change it on password change.

Two challenges, with no solution provided. One: the missing message. Make the home page show `TempData`’s message, so that people see that they’ve signed out. Small, but it’s a real bug I found while making this chapter. Two, much harder: sign out everywhere. Give each user a security stamp, a random value stored in the database, and put it in a claim. Then use the cookie options’ `OnValidatePrincipal` event to compare it with the database, and reject cookies whose stamp is old. Change the stamp when the password changes, and copied cookies stop working. That’s the idea behind Identity’s own security stamp.

## Common mistakes {: data-t="7161" }

### Common mistakes, and how to spot them

| Mistake | Symptom | Fix |
| --- | --- | --- |
| Storing passwords, or a fast unsalted hash | a leak reveals passwords | `PasswordHasher` |
| Different messages for “no email” and “wrong password” | accounts can be discovered | one message |
| UseAuthorization before UseAuthentication | everyone treated as signed out | the right order |
| A query without the owner’s condition | other users’ data by changing an id | one filtered starting point |
| Redirecting to any returnUrl | an open redirect for phishing | `Url.IsLocalUrl` |
| Fallback policy without opening static files | unstyled sign-in page | `MapStaticAssets().AllowAnonymous()` |
| Expecting a DB change to update the cookie | old name or role until sign-in | sign in again |

This chapter’s common mistakes, with the symptom you’d notice. Storing passwords, or a fast hash without salt: a leak reveals them. Different messages for an unknown email and a wrong password: accounts can be discovered. Authorization before authentication in the pipeline: nobody is ever recognised as signed in. A query without the owner’s condition: the case study. Redirecting to any return address: an open redirect. A fallback policy that also blocks the CSS: what happened to me. And expecting a database change to update the cookie: the name or role stays old until the cookie is replaced.

### Error messages and symptoms you’ll meet

| What you see | Usually means |
| --- | --- |
| InvalidOperationException: No user is signed in. | code asked for the user on an anonymous page |
| Every page sends you to /account/signin | UseAuthentication missing, or after UseAuthorization |
| Pages without styles when signed out | static files caught by the fallback policy |
| /account/denied for the right person | their cookie has no role claim yet: sign in again |
| SQLite Error 19: UNIQUE … Users.Email | two registrations with one email (the index caught it) |
| The sign-in page loops back to itself | AccountController is missing `[AllowAnonymous]` |

And the symptoms you’re likely to meet, with what they usually mean. “No user is signed in”: some code asked for the user’s id on a page anyone can open, as the overdue component did. Every page sends you to sign in, even after signing in: the authentication middleware is missing, or in the wrong place. Pages without styles when signed out: the static files are caught by the fallback policy. “Access denied” for someone who should be allowed: their cookie was made before they got the role.

A unique constraint on the email: two registrations raced, and the index caught it. And the sign-in page sending you to the sign-in page: the account controller isn’t marked `AllowAnonymous`, so even the sign-in page requires a sign-in.

### This chapter’s words, in one place

| Word | Meaning |
| --- | --- |
| authentication / authorization | who are you? / what may you do? |
| hash, salt | a one-way fingerprint / a random value mixed in |
| claim, principal | one fact about the user / the user, as HttpContext.User |
| cookie authentication | a sealed cookie remembers the sign-in |
| fallback policy, `[AllowAnonymous]` | private by default / the public exceptions |
| role | a kind of user, e.g. Admin |
| IDOR | using an id without checking the owner |
| open redirect | sending people to any address from a link |

And this chapter’s vocabulary. Authentication: who are you. Authorization: what may you do. A hash: a one-way fingerprint. A salt: a random value mixed in. A claim: one fact about the user. A principal: the user, as `HttpContext.User`. Cookie authentication: a sealed cookie remembers the sign-in. The fallback policy makes pages private by default; `AllowAnonymous` marks the public ones. A role: a kind of user. IDOR: using an id without checking the owner. And an open redirect: sending people to any address that a link contains.

### Questions people ask

| Question | Answer |
| --- | --- |
| Can an admin see users’ passwords? | No. Nobody can: only hashes are stored |
| A user forgot their password? | TaskFlow can’t help yet; Identity’s reset can |
| Can two users have the same display name? | Yes: only emails are unique |
| Are emails case-sensitive? | Not here: NOCASE (Ana@… = ana@…) |
| Are passwords case-sensitive? | Yes: “Sunflower” ≠ “sunflower” |
| Does closing the browser sign me out? | Without Remember me, usually yes |

Some questions people often ask about accounts, with TaskFlow’s answers. Can an administrator see users’ passwords? No. Nobody can, not even with the database: only hashes are stored. If an app can ever show or email you your password, it’s storing it, and that’s a warning sign. What if someone forgets their password? TaskFlow can’t help yet; that needs email and a reset process. Can two people have the same display name? Yes: only emails are unique. Are emails case-sensitive? Not here. Are passwords? Yes, as the verify experiment showed. And does closing the browser sign you out? Without “Remember me”, usually, yes.
