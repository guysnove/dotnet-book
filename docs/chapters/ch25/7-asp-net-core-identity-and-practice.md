---
chapter: 25
lesson: 7
---

# ASP.NET Core Identity, and practice

## ASP.NET Core Identity {: data-t="6259" }

### ASP.NET Core Identity: the full system

{{picture 25-174-0 | ASP.NET Core Identity: the full system. dotnet new mvc --auth Individual Accounts, password rules, lockout, email confirmation, password reset, two-factor sign-in, external logins.}}

Everything in this chapter was written by hand, so you understand each piece. Microsoft also provides a complete system, called ASP.NET Core Identity. The quickest way to see it: create a project from the template with accounts built in. Dotnet new mvc, `--auth`, Individual. That’s Identity Demo. It includes registration, sign-in, password rules, lockout, email confirmation, password reset, two-factor sign-in, and sign-in with external accounts like Google, all ready-made. Let’s look at it running.

### Identity’s register page

{{picture 25-175-0 | Identity’s register page. Real screenshot - Chromium IdentityDemo /Identity/Account/Re: iter IdentityDemo Home Privacy Register Login Register Create a new account. Email name@example.com Password password Confirm Password password Register Use another service to register. There are no external authentication services configured. See this article about setting up this ASP.NET application to support logging in via ext…}}

Its register page, at `/Identity` `/account/register`. These pages come from a library, as Razor Pages, so they aren’t in the project’s files at all, unless you choose to generate copies to customise them.

### Help people use good passwords

{{picture 25-176-0 | Help people use good passwords. Password managers Your part generate and remember a long random autocomplete attributes; allow long password for every site passwords and pasting; no silly rules}}

The best thing a site can do for password safety is to cooperate with password managers: apps, often built into the browser, that create a long random password for every site, and remember them all. Your part as a developer: the autocomplete attributes you saw, allowing long passwords, TaskFlow allows a hundred characters, allowing pasting into the password box, and avoiding rules that make generated passwords fail. Then people’s passwords are long, random, and never reused, and most of this chapter’s threats shrink.

### Default password rules

{{picture 25-177-0 | Default password rules. IdentityDemo Home Privacy Register Login Register Create a new account. + Passwords must have at least one non alphanumeric character. + Passwords must have at least one digit (‘0'-'9') + Passwords must have at least one uppercase ('A'-'2'). Email ben@example.com Password password Confirm Password password Use another service to register. ‘There are no external authentication services configur…}}

Registering with the password, password. Identity’s default rules: at least one non-alphanumeric character, one digit, one uppercase letter. Plus a minimum length of six. These are configurable. Current guidance from security organisations prefers length, and checking against lists of leaked passwords, over composition rules like these, so many teams change them.

### Identity’s default password and lockout settings

{{picture 25-178-0 | Identity’s default password and lockout settings. Setting Default Meaning Password.RequiredLength at least 6 characters Password.RequireDigit / Uppercase / true one of each Lowercase Password.RequireNonAlphanumeric true one symbol Lockout.MaxFailedAccessAttempts 5 5 wrong passwords.. Lockout.DefaultLockoutTimeSpan 5 minutes ..locks for 5 minutes}}

Identity’s defaults, for reference. They’re all options you can change in `Program.cs`. A minimum length of six. A digit, an uppercase and a lowercase letter. And a symbol: the messages you saw. Lockout: five wrong passwords, and five minutes, the same numbers TaskFlow uses. Many teams raise the length, and relax the composition rules, following the advice about length you heard earlier.

### Email confirmation

{{picture 25-179-0 | Email confirmation. ( Real screenshot - Chromium - after registering ana@example.com Je anE ECF OL se ll exeon ue ane es %2F IdentityDemo Home Privacy Register Login Register confirmation This app does not currently have a real email sender registered, see these docs for how to configure a real email sender. Normally this would be emailed: click here to confirm your account © 2026 - IdentityDemo - Privacy}}

With a good password, the account was created, but not signed in. Register confirmation: normally this would be emailed, click here to confirm your account. The template requires a confirmed email before signing in, and since no email sender is set up, it shows the link on the page for development. Email confirmation proves the address belongs to the person, and it’s how Identity avoids revealing which emails are registered: the page looks the same either way, and only the owner of the address gets the email. Setting up a real email sender is part of deploying such an app.

### Identity’s tables

{{picture 25-180-0 | Identity’s tables. Real output - sqlite3 app.db (IdentityDemo) $ sqlite3 app.db .tables AspNetRoleClaims AspNetUserLogins AspNetUsers AspNetRoles AspNetUserRoles __EFMigrationsHistory AspNetUserCLaims AspNetUserTokens}}

And its database: seven Asp Net tables. Users, roles, which users have which roles, extra claims, logins from other providers, and tokens for things like password resets.

{{picture 25-181-0 | Identity’s tables. Real output - sqlite3 app.db (IdentityDemo) $ sqlite3 app.db 'SELECT UserName, EmailConfirmed, substr(PasswordHash,1,24).. FROM AspNetUsers' $-----------------4----------------4---------------------------4----------------4-------------------+ | UserName | EmailConfirmed | PasswordHash | LockoutEnabled | AccessFailedCount | $-----------------4----------------4---------------------------4------------…}}

Ana’s row: `EmailConfirmed`, zero, because she hasn’t clicked the link. Lockout enabled, and a count of failed attempts, like ours. And the password hash: AQAAAAIAAYag. Exactly the same format as TaskFlow’s, because it’s the same Password Hasher.

### What Identity’s tables hold

{{picture 25-182-0 | What Identity’s tables hold. AspNetUsers accounts: email, hash, lockout, security stamp... AspNetRoles, roles, and who has which AspNetUserRoles AspNetUserClaims, extra claims for users or roles AspNetRoleClaims AspNetUserLogins sign-ins via Google, Microsoft... AspNetUserTokens tokens, e.g. for two-factor sign-in}}

What do Identity’s tables hold? A quick tour, matched to what you built. `AspNetUsers`: the accounts, like our Users table, plus columns we didn’t need, like the security stamp. Roles, and a table linking users to roles: our Is Admin flag, generalised to any number of roles. Extra claims, for users or for roles. Logins from outside providers. And tokens, for features like two-factor sign-in. Seven tables, because it handles many more situations than ours.

### Guided exercise 6: try the Identity template

{{picture 25-183-0 | Guided exercise 6: try the Identity template. Step Do this You should see dotnet new mvc --auth Individual -o MyldentityApp a project with Areas, Data/Migrations, app.db the usual MVC home page, with cd MyldentityApp; dotnet run Register and Login Register with the password 'password' three rule messages Register with a strong password Register confirmation, with a link click the confirmation link, then log in 'Hello…}}

Guided exercise six: create and try the Identity template yourself, to compare with TaskFlow. Create the project from the template. Run it. Try a weak password, and read the rules. Register properly. Click the confirmation link, then log in. And look at the database: `EmailConfirmed` should now be one. I captured the steps up to the confirmation page; the last two are yours to discover.

### Hand-made or Identity?

{{picture 25-184-0 | Hand-made or Identity?. PasswordHasher the same PasswordHasher Password hashing Lockout 5 tries, 5 minutes built in, configurable no Email confirmation, reset yes (needs an email sender) Sign out everywhere no (cookies live 14 days) yes: security stamp no Two-factor, Google sign-in yes Understanding it every line is yours a large library to learn}}

So which should you use? Here’s an honest comparison. Password hashing: the same code. Lockout: both, Identity’s configurable. Email confirmation and password reset: only Identity. Making old cookies stop working: only Identity, with its security stamp. Two-factor sign-in and external accounts: only Identity. And understanding: our version is small, and every line is yours. For learning, that’s why we built it. For a real product with real users, use Identity, or a hosted sign-in service, rather than growing your own. The concepts you learned today, hashes, cookies, claims, policies, ownership checks, are exactly the ones Identity is built from.

### Choosing, for a real project

{{picture 25-185-0 | Choosing, for a real project. Learning, or a tiny tool A real product Many apps, one sign-in hand-made, like TaskFlow: ASP.NET Core Identity: a hosted identity service you understand every line reset, confirmation, 2FA (sign in with Microsoft, Google...)}}

A simple way to choose. For learning, or a tiny internal tool, a hand-made version like ours is fine, because you understand every line. For a real product with real users, use ASP.NET Core Identity: password reset, email confirmation and two-factor sign-in are hard to get right, and it already has them. And when several apps should share one sign-in, or you’d rather not store passwords at all, use a hosted identity service, where people sign in with an existing account. Your app then receives claims, just like the ones you built today.

### Identity: what to remember

{{picture 25-186-0 | Identity: what to remember. A template: dotnet new mvc --auth Individual Its pages live in a library (Razor Pages) Email confirmation, reset, lockout, two-factor The same PasswordHasher, the same cookies and claims For real products, prefer it to hand-made}}

Identity, in five lines. Identity comes ready-made with the Individual authentication template. Its pages come from a library, under `/Identity`. It adds email confirmation, password reset, lockout and two-factor sign-in. Underneath, it uses the same hasher, cookies and claims you built. For a real product, prefer it to a hand-made system.

### Why TaskFlow has no ‘forgot password’ (yet)

{{picture 25-187-0 | Why TaskFlow has no ‘forgot password’ (yet). It needs email It's easy to get wrong a reset link must reach the owner of the single-use, expiring, unguessable tokens; no account enumeration address, and only them}}

You might wonder why TaskFlow has no forgot password link. Two reasons. It needs email: the reset link must reach the owner of the address, and only them, so the app must be able to send email. And it’s easy to get wrong. The link must contain a token that’s unguessable, works once, and expires soon, and the page mustn’t reveal which emails have accounts. Identity has all of that built in, which is one of the strongest reasons to use it for a real product.

## Independent practice {: data-t="6781" }

### Independent practice: My account

{{picture 25-188-0 | Independent practice: My account. A — Change your name B — Change your password GET/POST /me: change the display name. GET/POST /me/password: current The menu must show the new name password, new one twice. A wrong current immediately. password is refused.}}

Your independent practice: a My account area, in a new Me Controller. The solution is `Solutions/TaskFlowPractice`. A: a page at `/me` to change your display name. The challenge: the menu must show the new name straight away, not after the next sign-in. Remember the first cookie experiment. B: a page to change your password. It asks for the current password, and the new one twice. A wrong current password must be refused. Why ask for the current one? So that someone who finds your computer signed in can’t lock you out of your own account.

### Hints, before you look at the solution

{{picture 25-189-0 | Hints, before you look at the solution. | Both A new MeController; no attribute needed (the fallback policy requires sign-in) Both ICurrentUser.ld says whose account: never take the id from the form After saving, call SigninAsync again with the new claims Keep 'remember me': read IsPersistent from HttpContext.AuthenticateAsync() VerifyHashedPassword for the current one; HashPassword for the new one Test: wrong curren…}}

Some hints before you look at the solution. Create a `MeController`. No attribute is needed: the fallback policy already requires a signed-in user. Use the current user’s id, from `ICurrentUser`. Never put the user’s id in the form, or someone could change another person’s name. For A: after saving, sign in again with the new claims. And keep their Remember Me choice: `AuthenticateAsync` tells you whether the current cookie is persistent. For B: verify the current password, then hash the new one. And test both the failure and the success, signing in with the new password in a fresh window.

### Testing as two people in one computer

{{picture 25-190-0 | Testing as two people in one computer. A private window its cookies are separate from your normal window's Two browsers e.g. Chrome for A, Firefox or Edge for B Browser profiles each profile has its own cookies curl with or without a copied cookie, as in this chapter}}

The practice, and the two-account test, need two people at once. Four ways to be two people on one computer. A private window: its cookies are separate from your normal window’s, until you close it. Two different browsers. Browser profiles, each with its own cookies. And curl, with or without a copied cookie, as you saw. Pick whichever you find easiest.

### How to work on the practice

{{picture 25-191-0 | How to work on the practice. 1 Work in your own TaskFlow (or a copy of ch25/code/TaskFlow) Delete taskflow.db if you want a fresh start: register again Build A first; test the name in the menu right after saving Then B; test a wrong current password, then the right one Compare with Solutions/TaskFlowPractice (port 5441)}}

How to work on it. Work in your own TaskFlow, or a copy of this chapter’s. If you want a clean start, delete the database file: the migrations rebuild it, and the first account you register adopts the sample tasks. Build A first, and test it the way the experiment did: the name in the menu must change at once. Then B, testing both the failure and the success. And then compare with the solution, which runs on port 5441.

### Solution A: save, then sign in again

{{code 25/Solutions/TaskFlowPractice/Controllers/MeController.cs 37-52}}

The key to A: after saving the new name, sign in again, which replaces the cookie with one containing the new Name claim. It keeps the Remember Me choice, by reading `IsPersistent` from the current sign-in, with `AuthenticateAsync`. No Allow Anonymous here, and no Authorize attribute either: the fallback policy already requires a signed-in user for every action in this controller.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-193-0 | CHECKPOINT - PAUSE AND THINK. In Solution A, why does the code call SignInWithCookieAsync again after saving the name? To replace the cookie, whose Name claim A) To log the change Oo is a copy rc) To check the password D To clear TempData}}

Checkpoint. Why does Solution A sign the user in again after saving?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 25-193-2 | CHECKPOINT - PAUSE AND THINK. In Solution A, why does the code call SignInWithCookieAsync again after saving the name? To replace the cookie, whose Name claim A) To log the change Cs ) is a copy rc) To check the password D To clear TempData Real: the menu showed 'Ana Banks' immediately in the solution.}}

B. To replace the cookie. The name in the menu comes from the cookie’s Name claim, which is a copy. A new sign-in writes a new copy, with the new name.

</details>

### The new name, at once

{{picture 25-194-0 | The new name, at once. ° 1 due in the next 2 TaskFlow (dev) Home My Projects Accounts About 1 overdue Ana Sign tasks task days Banks out My account Your name was saved. Your name Ana Banks Change my password © 2026 - TaskFlow - Privacy - Chapter 25 (practice solution)}}

After saving Ana Banks: your name was saved, and the menu at the top right says Ana Banks immediately. The cookie was replaced.

### What the solution adds

{{picture 25-195-0 | What the solution adds. Controllers/MeController.cs new: /me (name) and /me/password Models/MeInputs.cs ProfileInput, ChangePasswordinput Services/AccountService.cs FindAsync, RenameAsync, ChangePasswordAsync Controllers/AccountController.cs SignInWithCookieAsync shared (public static) Views/Me/*.cshtml; _Layout two forms; the name in the menu links to /me}}

Here’s everything the solution adds, so you can compare with yours. A new controller, with two pages. Two input classes. Three methods in the account service. The cookie sign-in method, made public and static, so the `MeController` can use the same code instead of copying it. One place that builds claims means the claims can’t drift apart. And the views, with the name in the menu becoming a link to the account page.

### Solution B: ChangePasswordAsync

{{code 25/Solutions/TaskFlowPractice/Services/AccountService.cs 132-145}}

B, in the account service. Verify the current password against the stored hash. If it fails, return false, and the controller shows: that isn’t your current password. Otherwise, hash the new password, with a new salt, save, and log the change by user id. Tested: a wrong current password was refused; the right one changed it; and signing in with the new password, in a fresh browser, landed on the task list. Remember experiment two, though: cookies made before the change still work. Making them stop is what Identity’s security stamp is for.

### A wrong current password

{{picture 25-197-0 | A wrong current password. ° e 1 due in the next 2 TaskFlow (dev) Home My Projects Accounts About 1 overdue Ana Sign tasks task days Banks out Change my password * That isn't your current password. Current password That isn't your current password, New password New password again}}

The password page with a wrong current password: that isn’t your current password, next to the field and in the summary. Nothing was changed.

### Challenges (no solution provided)

{{picture 25-198-0 | Challenges (no solution provided). 1— The missing message 2 — Sign out everywhere Add a SecurityStamp to User, put it ina Show TempData['Message'] on the home claim, check it with OnValidatePrincipal; page, so 'You've signed out.’ appears change it on password change}}

Two challenges, with no solution provided. One: the missing message. Make the home page show `TempData`’s message, so that you’ve signed out appears. Small, but it’s a real bug I found while making this chapter. Two, much harder: sign out everywhere. Give each user a security stamp, a random value stored in the database, and put it in a claim. Then use the cookie options’ `OnValidatePrincipal` event to compare it with the database, and reject cookies whose stamp is old. Change the stamp when the password changes, and copied cookies stop working. That’s the idea behind Identity’s own security stamp.

## Common mistakes {: data-t="7161" }

### Common mistakes, and how to spot them

{{picture 25-199-0 | Common mistakes, and how to spot them. Mistake Fix Symptom Storing passwords, or a fast unsalted hash a leak reveals passwords PasswordHasher Different messages for 'no email' and accounts can be discovered ‘wrong password' one message UseAuthorization before UseAuthentication everyone treated as signed out the right order A query without the owner's condition other users' data by changing an id one filtered starting…}}

This chapter’s common mistakes, with the symptom you’d notice. Storing passwords, or a fast hash without salt: a leak reveals them. Different messages for an unknown email and a wrong password: accounts can be discovered. Authorization before authentication in the pipeline: nobody is ever recognised as signed in. A query without the owner’s condition: the case study. Redirecting to any return address: an open redirect. A fallback policy that also blocks the CSS: what happened to me. And expecting a database change to update the cookie: the name or role stays old until the cookie is replaced.

### Error messages and symptoms you’ll meet

{{picture 25-200-0 | Error messages and symptoms you’ll meet. code asked for the user on an anonymous InvalidOperationException: No user is signed in. page UseAuthentication missing, or after Every page sends you to /account/signin UseAuthorization Pages without styles when signed out static files caught by the fallback policy /account/denied for the right person their cookie has no role claim yet: sign in again two registrations with on…}}

And the symptoms you’re likely to meet, with what they usually mean. No user is signed in: some code asked for the user’s id on a page anyone can open, like the overdue component did. Every page sends you to sign in, even after signing in: the authentication middleware is missing, or in the wrong place. Pages without styles when signed out: the static files are caught by the fallback policy. Access denied for someone who should be allowed: their cookie was made before they got the role.

A unique constraint on the email: two registrations raced, and the index caught it. And the sign-in page sending you to the sign-in page: the account controller isn’t marked `AllowAnonymous`, so even the sign-in page requires a sign-in.

### This chapter’s words, in one place

{{picture 25-201-0 | This chapter’s words, in one place. authentication / authorization who are you? / what may you do? hash, salt a one-way fingerprint / a random value mixed in claim, principal one fact about the user / the user, as HttpContext.User cookie authentication a sealed cookie remembers the sign-in fallback policy, [AllowAnonymous] private by default / the public exceptions role a kind of user, e.g. Admin IDOR using an id wit…}}

And this chapter’s vocabulary. Authentication: who are you. Authorization: what may you do. A hash: a one-way fingerprint. A salt: a random value mixed in. A claim: one fact about the user. A principal: the user, as `HttpContext.User`. Cookie authentication: a sealed cookie remembers the sign-in. The fallback policy makes pages private by default; `AllowAnonymous` marks the public ones. A role: a kind of user. IDOR: using an id without checking the owner. And an open redirect: sending people to any address that a link contains.

### Questions people ask

{{picture 25-202-0 | Questions people ask. Can an admin see users' passwords? No. Nobody can: only hashes are stored A user forgot their password? TaskFlow can't help yet; Identity's reset can Can two users have the same display name? Yes: only emails are unique Are emails case-sensitive? Not here: NOCASE (Ana@... = ana@...) Yes: 'Sunflower' # 'sunflower' Are passwords case-sensitive? Does closing the browser sign me out? Without Remembe…}}

Some questions people often ask about accounts, with TaskFlow’s answers. Can an administrator see users’ passwords? No. Nobody can, not even with the database: only hashes are stored. If an app can ever show or email you your password, it’s storing it, and that’s a warning sign. What if someone forgets their password? TaskFlow can’t help yet; that needs email and a reset process. Can two people have the same display name? Yes: only emails are unique. Are emails case-sensitive? Not here. Are passwords? Yes, as the verify experiment showed. And does closing the browser sign you out? Without Remember Me, usually, yes.
