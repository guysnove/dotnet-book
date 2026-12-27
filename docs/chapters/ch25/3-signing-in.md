---
chapter: 25
lesson: 3
---

# Signing in

### Program.cs: cookie authentication

{{code 25/TaskFlow/Program.cs 25-34}}

Now signing in. In `Program.cs`: `AddAuthentication`, with the cookie scheme as the default, then `AddCookie`, with its options. The cookie’s name: `TaskFlow.SignIn`. `LoginPath`: where to send a visitor who isn’t signed in, but needs to be. `AccessDeniedPath`: where to send someone who is signed in, but isn’t allowed. `ExpireTimeSpan`: 14 days. With `SlidingExpiration`, using the site renews it, so active people stay signed in, and an abandoned cookie stops working after two weeks.

### Everything Program.cs gained in this chapter

| Line(s) | Purpose |
| --- | --- |
| `AddAuthentication(…).AddCookie(…)` | remember sign-ins in a cookie |
| `AddAuthorization(FallbackPolicy …)` | private by default |
| `AddHttpContextAccessor`; `ICurrentUser` | services can ask who is signed in |
| `IPasswordHasher<User>`; `AccountService` | hashing, registration, lockout |
| `UseAuthentication()` | read the cookie, set `HttpContext.User` |
| `MapStaticAssets().AllowAnonymous()`; health `.AllowAnonymous()` | the public exceptions |

Before the details, here’s everything `Program.cs` gains in this chapter, as a map. We’ll look at each piece. Cookie authentication. The fallback policy. A way for services to ask who’s signed in. The password hasher and the account service. The authentication middleware. And two exceptions to the fallback policy, which you’ll see are essential.

### Secure by default: the fallback policy

{{code 25/TaskFlow/Program.cs 36-42}}

Next, a decision with big consequences. You could put an `[Authorize]` attribute on every controller that needs a signed-in user. But one day, someone adds a new controller, and forgets. Instead, TaskFlow sets a fallback policy: require an authenticated user, for every endpoint that doesn’t say otherwise. So everything is private by default, and the public pages must say so, with `AllowAnonymous`. A forgotten attribute now means a page is too private, which someone notices at once, rather than too public, which nobody notices until it’s too late. This is called secure by default.

### Quick check

{{ask ch25-q31}}

### The pipeline: UseAuthentication, then UseAuthorization

{{code 25/TaskFlow/Program.cs 86-88}}

And the middleware, in this order. `UseRouting` chooses the endpoint. `UseAuthentication` reads the cookie, and sets `HttpContext.User`. `UseAuthorization` checks whether that user may use the chosen endpoint. Chapter 21 promised this order would matter: authorization needs both the endpoint, from routing, and the user, from authentication.

[Write it here and check it](practice.md#private-by-default){ .btn }

### Quick check

{{ask ch25-q32}}

### A surprise: the sign-in page had no styles

```text
# with the fallback policy, before the fix
GET /account/signin -> 200
GET /css/site.css -> 302
  http://localhost:5135/account/signin?ReturnUrl=%2Fcss%2Fsite.css
GET /lib/bootstrap/dist/css/bootstrap.min.css -> 302
  http://localhost:5135/account/signin?ReturnUrl=%2Flib%2Fbootstrap%2Fdist%2Fcss%2Fbootstrap.min.css
```

When I first ran this, there was a surprise. The sign-in page loaded, with 200 OK. But its style sheets didn’t. `site.css`: 302, a redirect to the sign-in page. Bootstrap: the same. Why? Since .NET 9, files in wwwroot are served by `MapStaticAssets`, which makes them endpoints. And the fallback policy covers every endpoint that doesn’t say otherwise, including the CSS. A visitor who isn’t signed in can’t even download the styles for the page that would let them sign in.

### What a visitor saw

{{picture 25-070-0 | Screenshot. The sign-in page before the fix: plain HTML, with bullet points for the menu, simple boxes for email and password, and no colours or layout.}}

Here’s what it looked like: plain HTML, no layout, no colours. Secure by default worked a little too well.

### The fix: static files are public

{{code 25/TaskFlow/Program.cs 91-92}}

The fix is one call: `MapStaticAssets().AllowAnonymous()`. CSS, JavaScript, and images may be downloaded by anyone. They must never contain secrets anyway. And the health check, `MapHealthChecks`, got the same treatment, because hosting platforms don’t sign in. With the fix, `site.css` answered 200, and every page had its styles back. The lesson: when you change who may access what, test as an anonymous visitor too, not only as yourself.

### Quick check

{{ask ch25-q33}}

### The public pages: [AllowAnonymous]

{{code 25/TaskFlow/Controllers/HomeController.cs 8-11}}

The public pages say so. `HomeController`: `AllowAnonymous`, on the whole class: the home page, About, Privacy, and the status pages, like 404, which must work for everyone. The `AccountController` has it too, of course: you must be able to reach the sign-in page without being signed in. Everything else needs an account, without a single `[Authorize]` attribute.

### For comparison: the Identity template’s Program.cs

{{code 25/IdentityDemo/Program.cs 9-15}}

For comparison, the same kind of setup in Microsoft’s Identity template. `AddDbContext` with SQLite, then `AddDefaultIdentity<IdentityUser>`, with `RequireConfirmedAccount`. One call sets up cookies, password hashing, lockout, and more, and `AddEntityFrameworkStores` keeps the users in its context. The template doesn’t call `UseAuthentication`: since .NET 7, the web application adds it automatically, in the right place, when authentication services are registered. TaskFlow calls it explicitly, so the order is visible when you read `Program.cs`.

And the template doesn’t set a fallback policy: its pages are public unless marked `[Authorize]`. That’s a choice you make for each app.

### What must be public, and why

| Endpoint | Why it’s public |
| --- | --- |
| /, /about, /privacy | the front door: what TaskFlow is |
| /account/register, /account/signin | you can’t sign in to reach the sign-in page |
| /status/404 and friends | error pages must work for everyone |
| /css, /js, /lib (static assets) | the public pages need their styles |
| /health | hosting platforms check it without an account |

With everything private by default, here’s the complete list of what TaskFlow makes public, and why. Keep such a list short, and know every item on it. The home, about and privacy pages: the front door. Register and sign in: obviously. The status pages, like page not found: errors must be explained to everyone. The static files. And the health check. Everything else, including any page anyone adds in future, requires an account.

### Testing as an anonymous visitor

```text
$ curl -i localhost:5135/
HTTP/1.1 200 OK
$ curl -i localhost:5135/tasks
HTTP/1.1 302 Found
Location: http://localhost:5135/account/signin?ReturnUrl=%2Ftasks
$ curl -i localhost:5135/css/site.css
HTTP/1.1 200 OK
$ curl -i localhost:5135/health
HTTP/1.1 200 OK
```

Testing, as someone who isn’t signed in. The home page: 200. The task list: 302 found, with a `Location` header that points to `/account/signin`, with `/tasks` in its `ReturnUrl`. That’s the `LoginPath` option, and the cookie handler added the page you wanted, so it can send you back after signing in. The CSS, after the fix: 200. And the health check: 200.

### A visitor asks for /tasks: the whole journey

{{picture 25-077-0 | A diagram. GET /tasks without a cookie. The fallback policy says no: 302 to /account/signin?ReturnUrl=/tasks. GET /account/signin has AllowAnonymous: the form. POST /account/signin: the password is checked, and Set-Cookie is sent. IsLocalUrl says yes: 302 to /tasks. GET /tasks with the cookie: 200, her tasks.}}

Let’s follow one visitor’s complete journey, request by request. She asks for `/tasks`, with no cookie. The fallback policy refuses, and the cookie handler answers with a redirect to the sign-in page, remembering `/tasks`. The sign-in page is anonymous, so it’s shown. She posts her email and password. They’re right, so the response sets the cookie. And redirects to the return address, which is local. The browser asks for `/tasks` again, this time with the cookie, and gets her tasks. Six requests, and she only typed one address and one password.

### Sent to sign in, with the page remembered

{{picture 25-078-0 | Screenshot. The sign-in page, after opening /tasks while signed out: Email, Password, a box “Keep me signed in on this device”, the button Sign in, and the link Create an account.}}

And in the browser: opening `/tasks` while signed out lands here, on the sign-in page, with `ReturnUrl=%2Ftasks` in the address. `%2F` is how a slash is written inside a query string value. The page has an email, a password, the “Remember me” box, and a link to create an account.

### The home page, signed out

{{picture 25-079-0 | Screenshot. The home page, not signed in. The menu has Home and About, and on the right Sign in and Register. Below: “Welcome to TaskFlow”, and the button See my tasks.}}

In the browser, signed out. The menu shows Home and About, and on the right, Sign in, and Register. My tasks and Projects are hidden, because they’d only lead to the sign-in page. You’ll see how, in a moment.

## Registering {: data-t="3044" }

### AccountController: Register

{{code 25/TaskFlow/Controllers/AccountController.cs 33-48}}

The `AccountController`, with `[AllowAnonymous]` on the class. Register’s POST: validate, then `RegisterAsync`. If it returns `null`, the email is taken: a model error on the email field. Otherwise, sign the new user in straight away, with `SignInWithCookieAsync`, set a welcome message, and redirect to their tasks. Making people sign in again right after registering is an annoyance with no benefit.

### Views/Account/Signin.cshtml: carrying the return address

{{code 25/TaskFlow/Views/Account/SignIn.cshtml 3-18}}

The sign-in view has one detail worth showing. The controller puts the return address into `ViewData`. And the form tag helper has `asp-route-returnUrl`, set to it. So the form posts to `/account/signin?returnUrl=…`, with the page you wanted. That’s how the address survives the round trip to the POST action.

### Register: the form’s checks

{{picture 25-082-0 | Screenshot. The form Create an account, with two red messages: “Use at least 10 characters.” and “The two passwords don’t match.”}}

The register form, filled in badly on purpose: a password that’s too short, and a confirmation that doesn’t match. Each mistake gets its own message. The password boxes show dots, thanks to `DataType.Password`.

### Registered: signed in, with the old tasks

{{picture 25-083-0 | Screenshot. My tasks, after registering Ana. A green box says “Welcome to TaskFlow, Ana!” The list has the five old tasks, and her name and Sign out are at the top right.}}

Then Ana registered properly. She went straight to the task list, with a welcome message. And the five tasks from before accounts existed are hers, as the first user. At the top right: her name, and Sign out. And a new menu item, Accounts, because she’s the administrator.

### In the log, and in the database

```text
# the console
First user 1 adopted 5 tasks and 2 projects
User 1 registered
# the ExecuteUpdate behind it
SQL> UPDATE "Tasks" AS "t"
     SET "UserId" = @p
     WHERE "t"."UserId" IS NULL
     parameters: @p='?' (DbType = Int32)
```

The console says that user 1 registered, and adopted five tasks and two projects. Ids, not emails. The SQL: an `UPDATE` of `Tasks` that sets `UserId`, `WHERE UserId IS NULL`. One statement for all the orphans.

```text
$ sqlite3 taskflow.db "SELECT Id, Email, DisplayName, IsAdmin, substr(PasswordHash, 1, 24) … FROM Users"
+----+-----------------+-------------+---------+---------------------------+
| Id |      Email      | DisplayName | IsAdmin |       PasswordHash        |
+----+-----------------+-------------+---------+---------------------------+
| 1  | ana@example.com | Ana Banks   | 1       | AQAAAAIAAYagAAAAEGQxWRg5… |
| 2  | ben@example.com | Ben         | 0       | AQAAAAIAAYagAAAAEFsHz//q… |
+----+-----------------+-------------+---------+---------------------------+
```

And the `Users` table, at the end of the run, with a second user you’ll meet soon. The `PasswordHash` column: `AQAAAAIAAYag`, and then different for each user. The same format you decoded in `PasswordLab`. Nowhere in this database is anyone’s password.

### Checking the log for personal data

```text
# search the log for the test accounts' emails and passwords
'ana@example.com'      found: False
'ben@example.com'      found: False
'sunflower-2026'       found: False
'blue-bicycle-77'      found: False
```

A promise is only worth something if you check it. I searched TaskFlow’s entire console log from the first run, hundreds of lines, for the two test email addresses and the two passwords. Not found, all four. The log knows user one and user two, which is enough to investigate a problem, and nothing more. The only email-like text in it was the evil return address, because request paths are logged.

### Old tasks with no owner: the choices

| Choice | Good | Bad |
| --- | --- | --- |
| The first user adopts them (TaskFlow) | nothing lost, automatic | assumes the first user is the old owner |
| Delete them in the migration | simple | data lost |
| Keep them unowned; an admin assigns them | deliberate | invisible until someone acts |

The adoption of old tasks was a design decision, so let’s look at the alternatives honestly. TaskFlow’s choice: the first user adopts them. Nothing is lost, and it happens automatically. It assumes the first person to register is the one who used TaskFlow before, which is true for a personal app. Delete them in the migration: simple, and the data is gone. Or keep them unowned, and let an administrator assign them later: careful, but the tasks are invisible to everyone until someone acts. Every app adding accounts to existing data has to make this choice. Make it deliberately, and log it.

### The same email, in other capitals

{{picture 25-088-0 | Screenshot. Create an account, with the email ANA@Example.com. A red box says “There is already an account with this email address.”}}

Then, in another window, someone tried to register `ANA@Example.com`, in capitals. Refused, because there’s already an account with this address. The `NOCASE` collation, from the last chapter, doing its job for email addresses. There’s a trade-off worth knowing. This message tells a stranger that Ana has an account. On the sign-in page, we avoided that. On a registration page, it’s hard to avoid without email confirmation, which the Identity template uses, as you’ll see. For a task app, I accepted it. For a site where membership itself is private, you wouldn’t.

## Signing in {: data-t="3328" }

### Signing in with a cookie: claims

{{code 25/TaskFlow/Controllers/AccountController.cs 108-124}}

How does the cookie get made? `SignInWithCookieAsync`. First, a list of claims. A claim is one fact about the user, as a type and a value. `NameIdentifier`: the user’s id, as text. `Name`: the display name. `Email`. And, for administrators, a `Role` claim: Admin. The claims go into a `ClaimsIdentity`, which goes into a `ClaimsPrincipal`: the user. Then `HttpContext.SignInAsync`, with the cookie scheme. That’s the line that creates the encrypted cookie, and adds the `Set-Cookie` header to the response. `IsPersistent` comes from `RememberMe`.

### claims > identity > principal > cookie

1. **Claims:** id 1, name Ana, email, role Admin.
2. **ClaimsIdentity:** the claims, and how they were proven: cookie.
3. **ClaimsPrincipal:** the user: `HttpContext.User`.
4. **SignInAsync:** encrypts all this → Set-Cookie.

The three classes in that method, as nested boxes. Claims: individual facts. A `ClaimsIdentity`: a set of claims, plus the way they were proven, here the cookie scheme. Like one identity card. A `ClaimsPrincipal`: the user, who could in theory hold several identity cards. This is what `HttpContext.User` is, on every later request. And `SignInAsync` turns the principal into an encrypted cookie. On each later request, the authentication middleware does the reverse: cookie to principal.

### Quick check

{{ask ch25-q34}}

### AccountController: Signin

{{code 25/TaskFlow/Controllers/AccountController.cs 66-80}}

The POST action for signing in. Validate, then `CheckAsync`. If the account is locked: a message saying to wait. If it failed: one message for every failure, saying that the email or the password is incorrect. It never says which of the two was wrong.

{{code 25/TaskFlow/Controllers/AccountController.cs 76-91}}

Success: create the cookie, log the user’s id, and go back where they came from. But only if `Url.IsLocalUrl` says the return address belongs to this site. Otherwise, the task list.

### The account pages, and their answers

| Request | Answer |
| --- | --- |
| GET /account/register, /account/signin | 200: the form |
| POST register, invalid | 200: the form, with messages |
| POST register, fine | 302 → /tasks, signed in |
| POST signin, wrong or locked | 200: the form, one message |
| POST signin, fine | 302 → the local return URL, or /tasks |
| POST /account/signout | 302 → /, cookie deleted |

The account controller’s requests and answers, in one table. The forms: 200. A register form with problems: the form again, with messages. A good registration: a redirect, already signed in. A failed sign-in: the form, with one message. A good sign-in: a redirect to the return address, if it’s local. And signing out: a redirect home, with the cookie deleted.

### Wrong password, or unknown email: the same answer

{{picture 25-095-0 | Screenshot. The sign-in page after a wrong password for ana@example.com. A red box says “Email or password is incorrect.”}}

After signing out, I tried a wrong password for Ana, and got the usual message. Then an email with no account at all, `nobody@example.com`: exactly the same message, word for word. I checked the page text: identical. Someone trying addresses learns nothing.

### What the browser can change, and what it can’t

| Something the server receives | Can the visitor change it? | So… |
| --- | --- | --- |
| Form fields, hidden fields, drop-down values | yes, freely | validate and check on the server |
| Ids in the address | yes, by typing | check the owner (404) |
| returnUrl | yes | `Url.IsLocalUrl` |
| The sign-in cookie | they can delete or copy it, not change it | encrypted; trust its claims |

A principle that ties this chapter together: never trust what the browser sends, unless it’s protected. Let’s sort what TaskFlow receives. Form fields, including hidden fields and drop-down values: the visitor can change any of them, as Ben did with the project drop-down. So the server checks everything. Ids in the address: anyone can type a different number. So every query checks the owner. The return address: anyone can put anything there. So `IsLocalUrl`. And the sign-in cookie: the visitor can delete it, or copy it, but not change it, because it’s encrypted and signed. That’s why the user’s id is taken from the cookie’s claims, and never from a form field or the address.

### Return URLs: back where you were, and only there

```text
# 1. open /projects while signed out
localhost:5135/account/signin?ReturnUrl=%2Fprojects
# 2. sign in on that page
localhost:5135/projects
# 3. sign in at /account/signin?returnUrl=https://evil.example.com/login
localhost:5135/tasks
```

Return addresses, tested. Ana, signed out, opened `/projects`. She was sent to sign in, with `returnUrl=/projects`. She signed in, and landed on `/projects`: back where she wanted to be. Then a trick. A link to TaskFlow’s sign-in page, with a return address on another site: `evil.example.com`. Someone could send that link by email. The page really is TaskFlow, so people trust it, sign in, and, without `IsLocalUrl`, they’d be redirected to a fake page that asks for their password again. It’s called an open redirect. Here, Ana landed on `/tasks`. The outside address was ignored.

[Write it here and check it](practice.md#back-to-the-page){ .btn }

### Quick check

{{ask ch25-q35}}
