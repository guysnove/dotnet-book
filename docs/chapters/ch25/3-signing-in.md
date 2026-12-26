---
chapter: 25
lesson: 3
---

# Signing in

### Program.cs: cookie authentication

{{picture 25-063-0 | Program.cs: cookie authentication. TaskFlow/Program.cs; // Chapter 25: accounts. Who is signed in is remembered in an encrypted cookie. builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme); .AddCookie(options =>; options.Cookie.Name = "TaskFlow.SignIn"; options.LoginPath = "/account/signin"; // where [Authorize] sends visitors; options.AccessDeniedPath = "/account/denied"; // signed in, but not allowed; options.SlidingExpiration = true; // using the site renews the 14 days}}

Now signing in. In `Program.cs`: `AddAuthentication`, with the cookie scheme as the default, then `AddCookie`, with its options. The cookie’s name: `TaskFlow.SignIn`. `LoginPath`: where to send a visitor who isn’t signed in, but needs to be. `AccessDeniedPath`: where to send someone who is signed in, but isn’t allowed. Expire `TimeSpan`: 14 days. With Sliding Expiration, using the site renews it, so active people stay signed in, and an abandoned cookie stops working after two weeks.

### Everything Program.cs gained in this chapter

{{picture 25-064-0 | Everything Program.cs gained in this chapter. Line(s); AddAuthentication(...).AddCookie(...); AddAuthorization(FallbackPolicy; AddHttpContextAccessor; ICurrentUser; IPasswordHasher<User>; AccountService; UseAuthentication(); MapStaticAssets().AllowAnonymous(); health .AllowAnonymous(); Purpose; remember sign-ins in a cookie private by default; services can ask who is signed in hashing, registration, lockout; read the cookie, set HttpContext.User; the public exceptions}}

Before the details, here’s everything `Program.cs` gains in this chapter, as a map. We’ll look at each piece. Cookie authentication. The fallback policy. A way for services to ask who’s signed in. The password hasher and the account service. The authentication middleware. And two exceptions to the fallback policy, which you’ll see are essential.

### Secure by default: the fallback policy

{{code 25/TaskFlow/Program.cs 36-42}}

Next, a decision with big consequences. You could put an Authorize attribute on every controller that needs a signed-in user. But one day, someone adds a new controller, and forgets. Instead, TaskFlow sets a fallback policy: require an authenticated user, for every endpoint that doesn’t say otherwise. So everything is private by default, and the public pages must say so, with `AllowAnonymous`. A forgotten attribute now means a page is too private, which someone notices at once, rather than too public, which nobody notices until it’s too late. This is called secure by default.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-066-0 | Question: With the fallback policy, a new controller is added and its author forgets any attribute. Who can use it? A) Everyone. B) Only signed-in users. C) Only admins. D) Nobody. Note: Forgetting now errs on the private side.}}

Checkpoint. With the fallback policy in place, someone adds a new controller, and forgets to put any attribute on it. Who can use it?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Only signed-in users. Forgetting an attribute now makes a page too private, which is noticed immediately, instead of too public.

</details>

### The pipeline: UseAuthentication, then UseAuthorization

{{picture 25-067-0 | The pipeline: UseAuthentication, then UseAuthorization. Text in a terminal window. The text of the lesson describes it.}}

And the middleware, in this order. `UseRouting` chooses the endpoint. `UseAuthentication` reads the cookie, and sets `HttpContext.User`. `UseAuthorization` checks whether that user may use the chosen endpoint. Chapter 21 promised this order would matter: authorization needs both the endpoint, from routing, and the user, from authentication.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-068-0 | Question: What would happen if UseAuthorization came before UseAuthentication? A) Nothing changes. B) Every visitor looks signed out to authorization: private pages always redirect. C) Everyone is an admin. D) The app won't start.}}

Checkpoint. What would happen if `UseAuthorization` came before `UseAuthentication`?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 25-068-1 | Question: What would happen if UseAuthorization came before UseAuthentication? A) Nothing changes. B) Every visitor looks signed out to authorization: private pages always redirect. C) Everyone is an admin. D) The app won't start. Note: Authorization would run before the cookie is read, so User is always empty when it checks.}}

B. Authorization would check before the cookie had been read, so every request would look signed out, and every private page would send you to the sign-in page, forever. Order matters in the pipeline.

{{picture 25-069-1 | A surprise: the sign-in page had no styles. Real output curl, before the fix (TaskFlow, Development); $ # with the fallback policy, before the fix; GET /account/signin -> 200; GET /css/site.css -> 302; http://Localhost :5135/account/signin?ReturnUrl=%2Fcss%2Fsite.css; GET /lib/bootstrap/dist/css/bootstrap.min.css -> 302 http://localhost:5135/accou; nt/signin?ReturnUrl=%2FLib%2Fbootstrap%2Fdist%2Fcss%2Fbootstrap.min.css}}

When I first ran this, there was a surprise. The sign-in page loaded, with 200 OK. But its style sheets didn’t. `site.css`: 302 a redirect to the sign-in page. Bootstrap: the same. Why? Since .NET 9, files in wwwroot are served by `MapStaticAssets`, which makes them endpoints. And the fallback policy covers every endpoint that doesn’t say otherwise, including the CSS. A visitor who isn’t signed in can’t even download the styles for the page that would let them sign in.

</details>

### What a visitor saw

{{picture 25-070-0 | What a visitor saw. Screenshot. Chromium - /account/signin, before the fix; TaskFlow (dev) —; Home About; ign in egister; Sign in; Email Password; Keep me signed in on this device; Create an account; 2026 - TaskFlow - Privacy - Chapter 25}}

Here’s what it looked like: plain HTML, no layout, no colours. Secure by default worked a little too well.

### The fix: static files are public

{{picture 25-071-0 | The fix: static files are public. TaskFlow/Program.cs; // CSS, JavaScript and images: everyone may download them, or the sign-in page has no styles. app.MapStaticAssets().AllowAnonymous()}}

The fix is one call: `MapStaticAssets`, `.AllowAnonymous`. CSS, JavaScript, and images may be downloaded by anyone. They must never contain secrets anyway. And the health check, `MapHealthChecks`, got the same treatment, because hosting platforms don’t sign in. With the fix, `site.css` answered 200, and every page had its styles back. The lesson: when you change who may access what, test as an anonymous visitor too, not only as yourself.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-072-0 | Question: After adding the fallback policy, the sign-in page looked unstyled. What was the real cause? A) The CSS file was deleted. B) Static files are endpoints, and the policy required sign-in for them too. C) Bootstrap needs a cookie. D) The browser blocked CSS.}}

Checkpoint, to make the surprise stick. What really caused the unstyled sign-in page?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 25-072-1 | Question: After adding the fallback policy, the sign-in page looked unstyled. What was the real cause? A) The CSS file was deleted. B) Static files are endpoints, and the policy required sign-in for them too. C) Bootstrap needs a cookie. D) The browser blocked CSS. Note: Real: /css/site.css > 302 to sign-in, until MapStaticAssets().AllowAnonymous().}}

B. `MapStaticAssets` turns files into endpoints, and the fallback policy applies to every endpoint without an attribute, including style sheets. The browser was redirected to the sign-in page when it asked for the CSS.

{{code 25/TaskFlow/Controllers/HomeController.cs 8-11}}

The public pages say so. `HomeController`: `AllowAnonymous`, on the whole class: the home page, About, Privacy, and the status pages, like 404, which must work for everyone. The Account Controller has it too, of course: you must be able to reach the sign-in page without being signed in. Everything else needs an account, without a single Authorize attribute.

</details>

### For comparison: the Identity template’s Program.cs

{{code 25/IdentityDemo/Program.cs 9-15}}

For comparison, the same kind of setup in Microsoft’s Identity template. `AddDbContext` with SQLite, then `AddDefaultIdentity`, of `IdentityUser`, with `RequireConfirmedAccount`. One call sets up cookies, password hashing, lockout, and more, and `AddEntityFrameworkStores` keeps the users in its context. The template doesn’t call Use Authentication: since .NET 7, the web application adds it automatically, in the right place, when authentication services are registered. TaskFlow calls it explicitly, so the order is visible when you read `Program.cs`.

And the template doesn’t set a fallback policy: its pages are public unless marked Authorize. That’s a choice you make for each app.

### What must be public, and why

{{picture 25-075-0 | What must be public, and why. Endpoint Why it's public; about, /privacy the front door: what TaskFlow is; /account/register, /account/signin you can't sign in to reach the sign-in page; /status/404 and friends error pages must work for everyone; /css, /js, /lib (static assets) the public pages need their styles; /health hosting platforms check it without an account}}

With everything private by default, here’s the complete list of what TaskFlow makes public, and why. Keep such a list short, and know every item on it. The home, about and privacy pages: the front door. Register and sign in: obviously. The status pages, like page not found: errors must be explained to everyone. The static files. And the health check. Everything else, including any page anyone adds in future, requires an account.

### Testing as an anonymous visitor

{{picture 25-076-0 | Testing as an anonymous visitor. Real output .NET SDK 10.0.114 - EF Core 10.0.14 curl -i, no cookie; $ curl -i Localhost:5135/; HTTP/1.1 200 OK; $ curl -i Localhost:5135/tasks; HTTP/1.1 302 Found; Location: http://localhost:5135/account/signin?ReturnUrl=%2Ftasks; $ curl -i Localhost:5135/css/site.css; HTTP/1.1 200 OK; $ curl -i Localhost:5135/health; HTTP/1.1 200 OK}}

Testing, as someone who isn’t signed in. The home page: 200. The task list: 302 found, with a Location header: `/account/signin`, question mark, `ReturnUrl` equals `/tasks`. That’s the Login Path option, and the cookie handler added the page you wanted, so it can send you back after signing in. The CSS, after the fix: 200. And the health check: 200.

### A visitor asks for /tasks: the whole journey

{{picture 25-077-0 | A visitor asks for /tasks: the whole journey. GET /tasks Fallback policy: no! GET /account/signin no cookie 302 /account/signin?ReturnUrl=/tasks [AllowAnonymous]: the form; GET /tasks + cookie POST /account/signin 200: her tasks password checked; Set-Cookie}}

Let’s follow one visitor’s complete journey, request by request. She asks for `/tasks`, with no cookie. The fallback policy refuses, and the cookie handler answers with a redirect to the sign-in page, remembering `/tasks`. The sign-in page is anonymous, so it’s shown. She posts her email and password. They’re right, so the response sets the cookie. And redirects to the return address, which is local. The browser asks for `/tasks` again, this time with the cookie, and gets her tasks. Six requests, and she only typed one address and one password.

### Sent to sign in, with the page remembered

{{picture 25-078-0 | Sent to sign in, with the page remembered. Screenshot. Chromium - after opening /tasks, signed out; TaskFlow (dev) Home About Sign in Email; Password; Keep me signed in on this device; Sign in Create an account; 2026 - TaskFlow - Privacy - Chapter 25; Signin Register}}

And in the browser: opening `/tasks` while signed out lands here, on the sign-in page, with Return Url `equals % 2` F tasks in the address. Percent two F is how a /is written inside a query string value. Email, password, the Remember Me box, and a link to create an account.

### The home page, signed out

{{picture 25-079-0 | The home page, signed out. Screenshot. localhost:5135/ Chromium - not signed in; TaskFlow (dev) Home About Signin Register; Welcome to TaskFlow; Keep track of everything you need to do. See my tasks; 2026 - TaskFlow - Privacy - Chapter 25}}

In the browser, signed out. The menu shows Home and About, and on the right, Sign in, and Register. My tasks and Projects are hidden, because they’d only lead to the sign-in page. You’ll see how, in a moment.

## Registering {: data-t="3044" }

### AccountController: Register

{{code 25/TaskFlow/Controllers/AccountController.cs 33-48}}

The `AccountController`, with Allow Anonymous on the class. Register’s POST: validate, then `RegisterAsync`. If it returns null, the email is taken: a model error on the email field. Otherwise, sign the new user in straight away, with `SignInWithCookieAsync`, set a welcome message, and redirect to their tasks. Making people sign in again right after registering is an annoyance with no benefit.

### Views/Account/Signin.cshtml: carrying the return address

{{code 25/TaskFlow/Views/Account/SignIn.cshtml 3-18}}

The sign-in view has one detail worth showing. The controller puts the return address into `ViewData`. And the form tag helper has `asp-route` `returnUrl`, set to it. So the form posts to `/account/signin`, question mark, `returnUrl` equals the page you wanted. That’s how the address survives the round trip to the POST action.

### Register: the form’s checks

{{picture 25-082-0 | Register: the form’s checks. Screenshot. Chromium /account/register, a short password and a mismatch; TaskFlow (dev) Home About Sign in Register; Create an account; Email; ana@example; Your name; Ana; Password; Use at least 10 characters. Password again; The two passwords don't match. Create account have an account}}

The register form, filled in badly on purpose: a password that’s too short, and a confirmation that doesn’t match. Use at least ten characters. The two passwords don’t match. The password boxes show dots, thanks to Data Type Password.

### Registered: signed in, with the old tasks

{{picture 25-083-0 | Registered: signed in, with the old tasks. Screenshot. Chromium after registering Ana; TaskFlow (dev); My tasks; Welcome to TaskFlow, Ana! 4 of 5 tasks still to do. Show: all Sort by: due date - priority -; Task Project Priority; Call supplier Office move High; Renew licence Office move; Plan team lunch; Pack boxes Office move Medium; (High; Home My Projects Accounts About No overdue tasks; Due; Mon 9 Nov; Fri 13 Nov; Done; due in the next 2 days; Done Done Done; Done}}

Then Ana registered properly. She went straight to the task list: welcome to TaskFlow, Ana. And the five tasks from before accounts existed are hers, as the first user. At the top right: her name, and Sign out. And a new menu item, Accounts, because she’s the administrator.

### In the log, and in the database

{{picture 25-084-0 | In the log, and in the database. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow's console, and sqlite3 at the end of the run; # the console; First user 1 adopted 5 tasks and 2 projects; User 1 registered; $ # the ExecuteUpdate behind it; SQL> UPDATE "Tasks" AS "t"; SET "UserId" = @p; WHERE "t"."UserId" IS NULL; parameters: @p='?' (DbType = Int32)}}

The console: first user one adopted five tasks and two projects. User one registered. Ids, not emails. The SQL: update Tasks, set `UserId`, where `UserId` is null. One statement for all the orphans.

{{picture 25-085-0 | In the log, and in the database. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow's console, and sqlite3 at the end of the run; $ sqlite3 taskflow.db "SELECT Id, Email, DisplayName, IsAdmin, substr(PasswordHash, 1, 24) .. FROM Users"; +----+-----------------+-------------+---------+---------------------------+; Id Email DisplayName IsAdmin PasswordHash; +----+-----------------+-------------+---------+---------------------------+; 1 ana@example.com Ana Banks 1 AQAAAAIAAYagAAAAEGQxWRg5… … The picture shows more.}}

And the Users table, at the end of the run, with a second user you’ll meet soon. The `PasswordHash` column: AQAAAAIAAYag, and then different for each user. The same format you decoded in Password Lab. Nowhere in this database is anyone’s password.

### Checking the log for personal data

{{picture 25-086-0 | Checking the log for personal data. Real output - a search of TaskFlow's whole console log from the first run; $ # search the log for the test accounts' emails and passwords; found: False; found: False; found: False; 'blue-bicycle-77' found: False}}

A promise is only worth something if you check it. I searched TaskFlow’s entire console log from the first run, hundreds of lines, for the two test email addresses and the two passwords. Not found, all four. The log knows user one and user two, which is enough to investigate a problem, and nothing more. The only email-like text in it was the evil return address, because request paths are logged.

### Old tasks with no owner: the choices

{{picture 25-087-0 | Old tasks with no owner: the choices. Choice Good Bad; The first user adopts them assumes the first user is the; nothing lost, automatic; (TaskFlow) old owner Delete them in the migration simple data lost Keep them unowned: an deliberate invisible until someone acts; admin assigns them}}

The adoption of old tasks was a design decision, so let’s look at the alternatives honestly. TaskFlow’s choice: the first user adopts them. Nothing is lost, and it happens automatically. It assumes the first person to register is the one who used TaskFlow before, which is true for a personal app. Delete them in the migration: simple, and the data is gone. Or keep them unowned, and let an administrator assign them later: careful, but the tasks are invisible to everyone until someone acts. Every app adding accounts to existing data has to make this choice. Make it deliberately, and log it.

### The same email, in other capitals

{{picture 25-088-0 | The same email, in other capitals. Screenshot. Chromium registering ANA@Example.com; TaskFlow (dev) Home About Sign in Register; Create an account; There is already an account with this email address. Email; ANA@Example.com; There is already an account with this email address. Your name; Ana 2; Password; Password again}}

Then, in another window, someone tried to register `ANA@Example.com`, in capitals. Refused: there is already an account with this email address. The NOCASE collation, from the last chapter, doing its job for email addresses. There’s a trade-off worth knowing. This message tells a stranger that Ana has an account. On the sign-in page, we avoided that. On a registration page, it’s hard to avoid without email confirmation, which the Identity template uses, as you’ll see. For a task app, I accepted it. For a site where membership itself is private, you wouldn’t.

## Signing in {: data-t="3328" }

### Signing in with a cookie: claims

{{code 25/TaskFlow/Controllers/AccountController.cs 108-124}}

How does the cookie get made? `SignInWithCookieAsync`. First, a list of claims. A claim is one fact about the user, as a type and a value. `NameIdentifier`: the user’s id, as text. Name: the display name. Email. And, for administrators, a Role claim: Admin. The claims go into a `ClaimsIdentity`, which goes into a `ClaimsPrincipal`: the user. Then `HttpContext.SignInAsync`, with the cookie scheme. That’s the line that creates the encrypted cookie, and adds the Set Cookie header to the response. `IsPersistent` comes from Remember Me.

### claims > identity > principal > cookie

{{picture 25-090-0 | claims > identity > principal > cookie. A picture. The text of the lesson describes it.}}

The three classes in that method, as nested boxes. Claims: individual facts. A `ClaimsIdentity`: a set of claims, plus the way they were proven, here the cookie scheme. Like one identity card. A `ClaimsPrincipal`: the user, who could in theory hold several identity cards. This is what `HttpContext.User` is, on every later request. And `SignInAsync` turns the principal into an encrypted cookie. On each later request, the authentication middleware does the reverse: cookie to principal.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-091-0 | Question: Why is the user's id read from the cookie's NameIdentifier claim, never from a form field? A) Forms are slower. B) Form fields can be changed by the visitor, the cookie can't. C) claims are shorter. D) EF Core requires it.}}

Checkpoint. Why do we always take the user’s id from the cookie, and never from a hidden form field?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 25-091-2 | Question: Why is the user's id read from the cookie's NameIdentifier claim, never from a form field? A) Forms are slower. B) Form fields can be changed by the visitor; the cookie can't. C) claims are shorter. D) EF Core requires it. Note: The encrypted cookie is the only thing the browser sends that it can't alter.}}

B. The visitor can change any form field, but not the encrypted cookie. An id in a form would let anyone act as anyone.

</details>

### AccountController: Signin

{{code 25/TaskFlow/Controllers/AccountController.cs 66-80}}

Sign in’s POST. Validate, then `CheckAsync`. Locked out: a message saying to wait. Failed: one message for every failure. Email or password is incorrect. Never: no account with that email, or: wrong password.

{{code 25/TaskFlow/Controllers/AccountController.cs 76-91}}

Success: create the cookie, log the user’s id, and go back where they came from. But only if `Url.IsLocalUrl` says the return address belongs to this site. Otherwise, the task list.

### The account pages, and their answers

{{picture 25-094-0 | The account pages, and their answers. GET /account/register, /account/signin 200: the form; POST register, invalid 200: the form, with messages; POST register, fine 302 /tasks, signed in; POST signin, wrong or locked 200: the form, one message; POST signin, fine 302 the local return URL, or /tasks; POST /account/signout 302 cookie deleted}}

The account controller’s requests and answers, in one table. The forms: 200. A register form with problems: the form again, with messages. A good registration: a redirect, already signed in. A failed sign-in: the form, with one message. A good sign-in: a redirect to the return address, if it’s local. And signing out: a redirect home, with the cookie deleted.

### Wrong password, or unknown email: the same answer

{{picture 25-095-0 | Wrong password, or unknown email: the same answer. Screenshot. Chromium a wrong password for ana@example.com; TaskFlow (dev) Home About Sign in Email or password is incorrect. Email; ana@example.com; Password; Keep me signed in on this device; Create an account; 2026 - TaskFlow - Privacy - Chapter 25; Signin Register}}

After signing out, a wrong password for Ana: email or password is incorrect. And an email with no account at all, nobody at `example.com`: exactly the same message, word for word. I checked the page text: identical. Someone trying addresses learns nothing.

### What the browser can change, and what it can’t

{{picture 25-096-0 | What the browser can change, and what it can’t. Something the server receives; Form fields, hidden fields, drop-down values; Ids in the address; returnUrl; The sign-in cookie; Can the visitor change it? yes, freely; yes, by typing; yes; they can delete or copy it, not change it; validate and check on the server; check the owner (404); encrypted; trust its claims}}

A principle that ties this chapter together: never trust what the browser sends, unless it’s protected. Let’s sort what TaskFlow receives. Form fields, including hidden fields and drop-down values: the visitor can change any of them, as Ben did with the project drop-down. So the server checks everything. Ids in the address: anyone can type a different number. So every query checks the owner. The return address: anyone can put anything there. So `IsLocalUrl`. And the sign-in cookie: the visitor can delete it, or copy it, but not change it, because it’s encrypted and signed. That’s why the user’s id is taken from the cookie’s claims, and never from a form field or the address.

### Return URLs: back where you were, and only there

{{picture 25-097-0 | Return URLs: back where you were, and only there. A screenshot of the page in the browser. The text of the lesson describes it.}}

Return addresses, tested. Ana, signed out, opened `/projects`. She was sent to sign in, with `returnUrl=/projects`. She signed in, and landed on `/projects`: back where she wanted to be. Then a trick. A link to TaskFlow’s sign-in page, with a return address on another site: evil dot `example.com`. Someone could send that link by email. The page really is TaskFlow, so people trust it, sign in, and, without `IsLocalUrl`, they’d be redirected to a fake page that asks for their password again. It’s called an open redirect. Here, Ana landed on `/tasks`. The outside address was ignored.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-098-1 | Question: Which of these return addresses does Url.IsLocalUrl accept? A) https://evil.example.com/login. B) //evil.example.com/login. C) [projects. D) All of them. Note: Only paths on this site. //evil... is a 'protocol-relative' address to another site: rejected too.}}

Checkpoint. Which of these does `IsLocalUrl` accept?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 25-098-0 | Question: Which of these return addresses does Url.IsLocalUrl accept? A) https://evil.example.com/login. B) //evil.example.com/login. C) /projects. D) All of them.}}

{{picture 25-098-2 | Question: Which of these return addresses does Url.IsLocalUrl accept? A) https://evil.example.com/login. B) //evil.example.com/login. C) /projects. D) All of them. Note: Only paths on this site. //evil... is a 'protocol-relative' address to another site: rejected too.}}

C. Only `/projects`, a path on this site. The second one, starting with two slashes, is a trick: browsers treat it as another site, with the same protocol. `IsLocalUrl` rejects it too, which is why you should use it rather than checking for a starting `/yourself`.

</details>
