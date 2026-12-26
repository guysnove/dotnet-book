---
chapter: 25
lesson: 4
---

# Cookies

### The cookie itself

{{picture 25-099-0 | The cookie itself. Screenshot. Real output - the cookie as Chromium stored it; $ # after registering (Remember me: off); TaskFlow. Signin; "name": "TaskFlow.SignIn", HttpOnly: True; SameSite: Lax; Secure: False; expires: when the browser closes (session cookie); value: CfDJ8048chKRIRBAUM-Fx2nC.. (646 characters)}}

Let’s look at the cookie itself, as the browser stored it. `HttpOnly`: true. JavaScript on the page can’t read it, so a script injected into the page, which you’ll meet in Chapter 27, can’t steal it. `SameSite`: Lax. The browser doesn’t send it with forms submitted from other sites, which adds protection against cross-site requests, alongside the anti-forgery token. Secure: false, only because we ran on plain HTTP on our own computer. On a real server with HTTPS, it should be true, as Chapter 29 will show. Expires: when the browser closes.

A session cookie. And the value: 646 characters of encrypted data. You can’t read Ana’s id or name in it, and you can’t change them.

{{picture 25-100-0 | The cookie itself. A screenshot of the page in the browser. The text of the lesson describes it.}}

With `RememberMe` ticked, the same cookie, but with an expiry date, 14 days later. It survives closing the browser. That’s the whole difference.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-101-0 | Question: The cookie is HttpOnly. What does that prevent? A) Sending it over HTTP. B) JavaScript on the page reading it. C) The server reading it. D) Other sites linking to TaskFlow.}}

Checkpoint. The cookie is `HttpOnly`. What does that prevent?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 25-101-2 | Question: The cookie is HttpOnly. What does that prevent? A) Sending it over HTTP. B) JavaScript on the page reading it. C) The server reading it. D) Other sites linking to TaskFlow. Note: document.cookie doesn't include it. (Secure is the flag for HTTPS-only.)}}

B. JavaScript on the page reading it, so a malicious script can’t steal it. Despite the name, it isn’t about HTTP versus HTTPS: that’s the Secure flag.

</details>

### And HTTPS?

{{picture 25-102-0 | And HTTPS? On your computer On a real server; always HTTPS: otherwise passwords and cookies cross the network readable. Cookies marked Secure; http://localhost: nothing travels over a network. Secure: false is fine}}

We ran everything on plain HTTP, on our own computer, where nothing travels over a real network. On a real server, HTTPS isn’t optional. Without it, the password in the sign-in form, and the cookie on every request, cross the network in a form anyone along the way could read. With HTTPS, the cookie should also be marked Secure, so the browser never sends it without encryption. You’ll set this up in Chapter 29.

### The value starts with CfDJ8

{{picture 25-103-0 | The value starts with CfDJ8. CfDJ8... The rest; the start of everything Data Protection which key was used, then the encrypted makes: a marker and version, in Base64 claims and a signature}}

You may have noticed the cookie’s value began with CfDJ eight. That’s not a coincidence: everything Data Protection produces starts that way. The first bytes are a fixed marker and version number, which look like CfDJ eight when written in Base64. Anti-forgery tokens start the same way. After that comes an identifier of the key that was used, so old keys can still be recognised, then the encrypted claims, and a signature that detects any change. You never need to decode it yourself, but recognising it helps when you look at cookies in the developer tools.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-104-1 | Question: Remember me was left unticked. What kind of cookie did TaskFlow create? A) A persistent cookie, 14 days. B) A session cookie (no expiry date). C) No cookie. D) Two cookies. Note: Real: expires = -1in Chromium's list, i.e. when the browser closes.}}

Checkpoint. Ana registered, without `RememberMe`. What kind of cookie did she get?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 25-104-0 | Question: Remember me was left unticked. What kind of cookie did TaskFlow create? A) A persistent cookie, 14 days. B) A session cookie (no expiry date). C) No cookie. D) Two cookies.}}

{{picture 25-104-2 | Question: Remember me was left unticked. What kind of cookie did TaskFlow create? A) A persistent cookie, 14 days. B) A session cookie (no expiry date). C) No cookie. D) Two cookies. Note: Real: expires = -1in Chromium's list, i.e. when the browser closes.}}

B. A session cookie, with no expiry date, which the browser deletes when it closes. The real capture showed expires: when the browser closes.

</details>

### The cookie is the sign-in

{{picture 25-105-0 | The cookie is the sign-in. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 curl -i /tasks; $ curl -i Localhost:5135/tasks -H "Cookie: TaskFlow.SignIn=<Ana's cookie>"; HTTP/1.1 200 OK; $ curl -i Localhost:5135/tasks; HTTP/1.1 302 Found; Location: http://localhost:5135/account/signin?ReturnUrl=%2Ftasks; $ curl -i Localhost:5135/tasks -H "Cookie: TaskFlow.SignIn=<one character changed>"; HTTP/1.1 302 Found; Location: http://localhost:5135/account/signin?ReturnUrl=%2Ftasks}}

To make the point concrete, I copied Ana’s cookie out of the browser, and used it with curl. 200 OK: curl got Ana’s task list. To the server, whoever holds the cookie is Ana. That’s why it’s Http Only, and why HTTPS matters: a stolen cookie is a stolen account. Without the cookie: 302 to the sign-in page. And with the cookie changed by a single character: 302 as well. The cookie is encrypted, and protected against tampering by ASP.NET Core’s Data Protection system, so a changed cookie isn’t understood at all. Nobody can edit their own cookie to become user one, or an admin.

### Who encrypts the cookie? Data Protection

{{picture 25-106-0 | Who encrypts the cookie? Data Protection. What it does Where the keys live; encrypts and signs cookies (and created automatically; in Development, in anti-forgery tokens) with keys only this app your user profile. On a server, they must be has kept between restarts}}

Who encrypted that cookie? A part of ASP.NET Core called Data Protection. It encrypts, and signs, the cookie, and the anti-forgery tokens too, with secret keys that only this app has. That’s why the changed cookie was rejected. The keys are created automatically. On your computer, in Development, they’re kept in your user profile. On a server, they must be kept safe and kept between restarts and deployments; otherwise, every restart would sign everyone out. You’ll meet this again when deploying, in Chapter 29.

### Session cookie or persistent cookie?

{{picture 25-107-0 | Session cookie or persistent cookie? Remember me: off Remember me: on; a session cookie a persistent cookie; no expiry date an expiry date, 14 days ahead deleted when the browser closes survives closing the browser; good on shared computers good on your own device; Either way, the server accepts the cookie for at most ExpireTimeSpan (14 days, sliding).}}

The `RememberMe` box, compared. Off: a session cookie, without an expiry date. The browser deletes it when it closes. Right for a shared or public computer. On: a persistent cookie, with an expiry date 14 days ahead. It survives closing the browser. Right for your own phone or laptop. Either way, the encrypted content also contains its own expiry, so the server won’t accept it after 14 days, even if a browser keeps it. Modern browsers sometimes restore session cookies when they reopen tabs, by the way, so off isn’t a perfect guarantee: that’s another reason to sign out on shared computers.

### How long should a sign-in last?

{{picture 25-108-0 | How long should a sign-in last? Kind of app Typical choice Why; A task app, a forum days or weeks, sliding convenience; low harm; weeks, with checks on new; Webmail, social networks devices; convenience, with care; Online banking minutes of inactivity high harm if someone else uses it; short; sign in again for risky; Admin areas actions; power deserves friction}}

TaskFlow’s 14 days is a choice, not a rule. How long a sign-in should last depends on the harm a stolen or forgotten session could do. A task app or a forum: days or weeks, renewed while you use it. Convenient, and the harm is small. Email and social networks: weeks, but with extra checks when you sign in on a new device. Online banking: a few minutes of inactivity, because the harm is large.

And admin areas often ask for the password again before risky actions, even when you’re signed in. Choose deliberately, for each app.

### TagHelpers/ShowWhenTagHelper.cs

{{code 25/TaskFlow/TagHelpers/ShowWhenTagHelper.cs 4-19}}

Now the menu, which changes when you sign in. Chapter 20 mentioned Suppress Output. Here it is in use: a tag helper for any element with a show when attribute.

{{code 25/TaskFlow/TagHelpers/ShowWhenTagHelper.cs 19-34}}

It reads the user from the `ViewContext`’s `HttpContext`. Then a switch: `signedIn`, signed out, or admin, which uses `IsInRole`, reading the role claim from the cookie. An unknown value throws an exception, so a typo is noticed at once. If the element shouldn’t show, `output.SuppressOutput`: nothing at all is written, not the element, and not what’s inside it.

### _Layout.cshtml: the menu, signed in or out

{{code 25/TaskFlow/Views/Shared/_Layout.cshtml 46-60}}

In the layout: Sign in and Register, with show when signed out. The user’s name and a Sign out button, with show when signed in. At signed out, these items simply don’t exist in the page. The name comes from at `User.Identity.Name`: the Name claim, from the cookie. And signing out is a form, with a POST, and the anti-forgery token, not a link. Otherwise, any other site could sign you out, by putting the link in an image tag. Hiding a link isn’t security, by the way.

The menu hides My tasks from visitors to keep the page tidy. What actually protects the task list is the fallback policy. Always protect the endpoint; hiding links is just good manners.

### Signing out

{{code 25/TaskFlow/Controllers/AccountController.cs 95-101}}

The sign out action: a POST, with the anti-forgery token. `HttpContext.SignOutAsync`, with the cookie scheme, tells the browser to delete the cookie. Then a message, and the home page. Notice its name: `SignOutNow`. Why not just Sign Out? Because the Controller base class already has methods called Sign Out, for a different purpose: they create a sign-out result. Reusing the name would make the code confusing to read. So, a different name, and the route attribute keeps the address tidy: `/account/signout`.

### The overdue menu: only when signed in

{{code 25/TaskFlow/ViewComponents/OverdueSummaryViewComponent.cs 28-34}}

One more piece had to change. The overdue view component, from Chapter 20, runs on every page, including the public home page. It uses the task repository, which now asks for the user’s id, and that throws when nobody is signed in. So the component checks first: not signed in, return empty content. The throwing Id did its job here: it pointed straight at a piece of code that hadn’t thought about anonymous visitors.

### Guided exercise 3: sign in, and look at the cookie

{{picture 25-114-0 | Guided exercise 3: sign in, and look at the cookie. Step Do this You should see; 1 Add the authentication setup, the fallback policy, AccountController and its views dotnet build: succeeded; the sign-in page, 2 Open /tasks while signed out 3 Register; open the browser's developer tools > TaskFlow.Signin, HttpOnly v, Application > Cookies SameSite Lax is not listed 4 In the console, type document.cookie (HttpOnly) 5 Sign out, then sign in with a wrong password, then an the same message twice; unknown email … The picture shows more.}}

Guided exercise three: sign in, and inspect the cookie yourself, with your browser’s developer tools from Chapter 14. Add the setup, the controller and the views to your TaskFlow. Open the task list while signed out, and check the address you land on. Register, then look at the cookie in the developer tools: its name, `HttpOnly`, `SameSite`. In the console, type `document.cookie`. TaskFlow’s cookie isn’t there: `HttpOnly` hides it from JavaScript. Sign out, and test the two failure messages. And test an outside return address.

### Signed out

{{picture 25-115-0 | Signed out. Screenshot. localhost:513; Chromium after clicking Sign out; TaskFlow (dev) Home About Signin Register; Welcome to TaskFlow; Keep track of everything you need to do. See my tasks; 2026 - TaskFlow - Privacy - Chapter 25}}

Clicking Sign out: back to the home page, signed out. The cookie was deleted: Chromium had no TaskFlow cookie left afterwards. But look: the action also set a message, you’ve signed out, and it isn’t on the page. The home page’s view never shows Temp Data. A small bug that I found while capturing this chapter, and left as a challenge for you: one small change to Home’s Index view fixes it.

### Signing in: what to remember

{{picture 25-116-0 | Signing in: what to remember. AddAuthentication + AddCookie; UseAuthentication before UseAuthorization; Fallback policy; [AllowAnonymous] where public — including static files; SigninAsync with claims creates the cookie; One error message; lockout; local return URLs only; Sign out with a POST; hide links for tidiness, not security}}

Signing in, in five lines. Cookie authentication is two calls in Program, and the middleware order matters. Everything is private by default; public pages, and static files, say so. `SignInAsync`, with claims, creates the encrypted cookie. One error message, a lockout, and only local return addresses. Sign out with a POST; hiding links is tidiness, not protection.

### After signing out: no cookie left

{{picture 25-117-0 | After signing out: no cookie left. Screenshot. Real output - Chromium's cookies after clicking Sign out; # TaskFlow.SignIn in the browser's cookie list; None (the cookie was deleted)}}

And the browser’s cookie list after signing out: no TaskFlow cookie. Sign Out Async answered with a Set Cookie header that tells the browser to delete it. Keep this in mind for later: the browser’s copy is gone, but that’s all that happened.
