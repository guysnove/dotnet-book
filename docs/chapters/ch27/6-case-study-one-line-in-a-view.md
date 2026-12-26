---
chapter: 27
lesson: 6
---

# Case study: one line in a view

### Case study: “names with bold text”

{{picture 27-110-0 | Case study: “names with bold text”. @Html.Raw/(user.DisplayName) A friendly feature request, one changed line, and a stored XSS hole on the administrator's page.}}

Now the case study, and the story from the start of the chapter. Imagine a friendly feature request: some users would like their name in bold, on the accounts page. A developer thinks: easy, let names contain a little HTML, and changes one line in the view, to `Html.Raw`. Case Stored XSS is a copy of this chapter’s TaskFlow with exactly that change, plus a switch that turns the security headers off, so we can see the attack with and without them. Let’s see what that one line allows.

### The change: one line

{{code 27/CaseStoredXss/Views/Admin/Users.cshtml 13-23}}

Here it is: in the accounts table, the name cell writes `Html.Raw` of `user.DisplayName`, with a comment explaining the good intention. Every other cell still uses at-sign, and is still encoded.

### A switch for the experiment

{{code 27/CaseStoredXss/Program.cs 113-117}}

And in `Program.cs`, only for the experiment: the `SecurityHeadersMiddleware` runs unless the setting `Security:Headers` is false. You’d never want such a switch in a real app. Here it lets us test the same view twice: once without the browser layer, once with it.

### Ben registers

{{picture 27-113-0 | Ben registers. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - sqlite3 taskflow.db (CaseStoredXss), after registering $ # Ben's name, typed into the register form (60 characters; the Limit is 60) <img src=x onerror='document.body.innerHTML='Ben was here''> $ SELECT Id, DisplayName, Email FROM Users; +----t--------------------------------------------- - 5 5-5 5 ete eo et | Id | DisplayName | Email | +----+--------…}}

Ben registers, through the normal register page. In the name box, he types this: an image tag, with a source of x, which doesn’t exist, and an on error attribute. When the image fails to load, the browser runs the code in on error: replace the whole page with: Ben was here. 60 characters, exactly the maximum the form allows. Short limits make attacks harder, but not impossible. The registration succeeds: it’s a valid name, as far as the rules know.

And here it is, in the database, stored as plain text. Nothing is wrong with storing it. The danger depends entirely on how it’s written into a page later. That’s why encoding happens on output, not on input.

### Shouldn’t validation have stopped it?

{{picture 27-114-0 | Shouldn’t validation have stopped it?. Block < and > in names Encode on output input validation Razor's @ e stops this payload e works for any text at all e but: names, titles, notes all need rules e@ honest text displays correctly e breaks honest text ('a < b', 'Tom & Jerry') @ onerule, applied everywhere e attackers find other characters @ this is the real defence Validation is still useful (length limits slowed th…}}

You might ask: shouldn’t validation have stopped this? Why does TaskFlow accept angle brackets in a name at all? Blocking angle brackets would stop this payload. But then every field needs rules: names, titles, notes, project descriptions. Honest text breaks: a task called check that a is less than b, or a project called Tom and Jerry. And attackers are good at finding characters you forgot. Encoding on output works for any text at all, displays honest text correctly, and is one rule, applied everywhere, by Razor. That’s the real defence. Validation is still useful: the sixty-character limit forced the attacker to write a very short payload. But it’s a layer, not the fix.

### Without the headers: Ana opens the accounts page

{{picture 27-115-0 | Without the headers: Ana opens the accounts page. Header: isers Real screenshot - Chromium : CaseStoredXss, Securi ‘alse - Ana opens /admi Ben was here}}

First, with the security headers switched off. Ana, the administrator, signs in, and opens the accounts page. This is the real screenshot. Her page is gone. All that’s left is: Ben was here. Ben’s code ran in Ana’s browser, on TaskFlow’s own address, while she was signed in as the administrator. Here it only replaced the page. But the same kind of code could have used Ana’s session: fetched her pages, read the anti-forgery token from one of them, and sent requests as Ana, to change or delete her data. The Http Only cookie doesn’t stop that, because the script never needs to read the cookie. The browser sends it automatically.

### CHECKPOINT - PAUSE AND THINK

{{picture 27-116-0 | CHECKPOINT - PAUSE AND THINK. Ben's code ran in Ana's browser, but TaskFlow's sign-in cookie is HttpOnly. Is Ana safe? No: the script can send requests, and the A) Yes: the script can't read the cookie Cs ) browser adds the cookie automatically rc) Yes, because of the anti-forgery token D Yes, because of HTTPS HttpOnly stops theft of the cookie, not use of it. The script can even read tokens from Ana's pages.}}

A checkpoint. Ben’s code ran in Ana’s browser, but TaskFlow’s sign-in cookie is `HttpOnly`. Is Ana safe?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. No. `HttpOnly` stops the script from reading the cookie, not from using it: every request the script sends goes to TaskFlow, so the browser adds the cookie. And because the script runs on TaskFlow’s own pages, it can read anti-forgery tokens too. Once script runs in your origin, most defences are behind it.

</details>

### What happened inside Ana’s browser

{{picture 27-117-0 | What happened inside Ana’s browser. The server sends the page The browser sees <img src=x> 404: the image fails Html.Raw: Ben's name as real HTML the log shows GET /admin/x > 404 and requests /admin/x 'Ben was here' As Ana, on TaskFlow onerror fires document.body replaced same origin, same cookies the attribute's code runs}}

Let’s slow down, and follow what happened inside Ana’s browser, step by step. The server sent the accounts page. Because of `Html.Raw`, Ben’s name arrived as real HTML: an image tag. The browser saw an image with source x, and requested it. A relative address, so: `/admin/x`. 404: there’s no such image. The case study app’s request log really shows: GET `/admin/x`, 404. The image failed, so the browser ran the code in its on error attribute.

That code ran as part of TaskFlow’s page, with TaskFlow’s origin, and Ana’s cookies. And it replaced the whole body of the page. No pop-up, no warning, nothing for Ana to click. Just opening the page was enough.

### With the headers: the same page, the same name

{{picture 27-118-0 | With the headers: the same page, the same name. 1 due in the next 2 TaskFlow (dev) Home My Projects Accounts About 1 overdue Ana Sign tasks task days out Accounts Id Name Email Joined Tasks Admin 1 Ana 8 Nov 2026 4 ana@example.com yes 2 B ben@example.com 8 Nov 2026 0 © 2026 - TaskFlow - Privacy - Chapter 27}}

{{picture 27-118-1 | CHECKPOINT - PAUSE AND THINK. With the headers on, the image tag was still in the page. Why didn't the attack work? A) The image loaded correctly rB CSP blocked the inline onerror handler @ Razor encoded the name D Ana wasn't an admin}}

Now the same view, with the same `Html.Raw`, and the same stored name, but with the security headers switched on. Ana’s page is intact. In Ben’s row, the name cell shows a small broken image: the image tag is still there, because `Html.Raw` put it there, but its code didn’t run.

### CHECKPOINT - PAUSE AND THINK

{{picture 27-119-0 | CHECKPOINT - PAUSE AND THINK. With the headers on, the image tag was still in the page. Why didn't the attack work? A) The image loaded correctly rc) Razor encoded the name D Ana wasn't an admin Html.Raw still wrote the tag; the browser refused to run the handler.}}

A checkpoint. With the headers on, the image tag was still in the page. Why didn’t the attack work?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. The Content Security Policy blocked the inline on error handler. Razor didn’t encode anything, because `Html.Raw` switched that off; you could see the broken image. The browser simply refused to run the code. That’s a layer catching what another layer missed.

</details>

### What the browser said

{{picture 27-120-0 | What the browser said. Real output - Chromium's console on Ana's page, with the headers on $ # console messages Failed to load resource: the server responded with a status of 404 (Not Found) Executing inline event handler violates the following Content Security Policy directive 'script-src 'self''. .. The action has been blocked.}}

The browser’s console explains. First: failed to load resource, 404: the image x doesn’t exist, which is what the attack relied on. Then: executing inline event handler violates the following Content Security Policy directive: script source self. The action has been blocked. That’s the browser layer working. The policy says scripts may only come from TaskFlow’s own files, so code inside an HTML attribute isn’t allowed to run, whoever put it there. The view still has a bug, but the bug can’t do its damage.

## The fix: two layers {: data-t="5557" }

### The real fix, and the safety net

{{picture 27-121-0 | The real fix, and the safety net. Fix the view Keep the CSP the real fix the safety net @ @user.DisplayName (encoded) e blocks inline scripts and handlers if formatting is really needed: a safe subset, e.g @ catches the next mistake too Markdown + a sanitizer library @ never Html.Raw on user input e costs nothing at run time @ needs testing on every page TaskFlow, as it is in this chapter, has bot e view encodes, and…}}

So what’s the fix? Two layers, and you need both. The real fix is in the view: go back to at-sign `user.DisplayName`, encoded. If names truly need formatting, never trust raw HTML. Use a small, safe format, such as Markdown, turned into HTML by a library, and then cleaned by an HTML sanitizer library, which keeps only harmless tags. And never `Html.Raw` on anything a user typed. And keep the Content Security Policy, as the safety net.

It blocked this attack even though the view was wrong, and it will catch the next mistake too, perhaps in a view written next year by someone else. It costs nothing when the app runs, but it needs testing on every page, as you saw. TaskFlow, in this chapter’s code, has both: the view encodes, and you saw Ben’s name shown safely as text, and the policy is on. Two independent layers, each sufficient for this attack on its own.

### Finding every Html.Raw

{{picture 27-122-0 | Finding every Html.Raw. Real output - grep in ch27/code (recorded by hand) $ grep -rn 'Html.Raw' --include=*.cshtml TaskFlow CaseStoredXss CaseStoredXss/Views/Admin/Users.cshtmL:17: <td>@Html.Raw(user.DisplayName)</td> (@* CASE STUDY: 'so names can use <b>bold</b>' *@}}

A practical audit you can run on any project: search every view for `Html.Raw`. Here’s the real result for this chapter’s code, searching both TaskFlow and the case study: exactly one line, the case study’s. TaskFlow itself has none. In Visual Studio or VS Code, use Find in Files with the same text. On a larger project, you’ll often find a few, and each one deserves the question: could any part of this value ever come from a user?

### CHECKPOINT - PAUSE AND THINK

{{picture 27-123-0 | CHECKPOINT - PAUSE AND THINK. You find @Html.Raw(Model.HelpText), where HelpText comes from a .resx file your team writes. Is it a problem? Probably not: users can't change it — but A) Always: Html.Raw is forbidden bs check that's really true © Yes, CSP will block it D Only on mobile}}

A checkpoint. You find `Html.Raw` of `Model.HelpText`, where the help text comes from a resource file your own team writes. Is it a problem?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 27-123-2 | CHECKPOINT - PAUSE AND THINK. You find @Html.Raw(Model.HelpText), where HelpText comes from a .resx file your team writes. Is it a problem? Probably not: users can't change it — but A) Always: Html.Raw is forbidden Cs ) check that's really true © Yes, CSP will block it D Only on mobile Html.Raw is for trusted HTML. The question is always: can any part of this value come from a user?}}

B. Probably not, because users can’t change it. `Html.Raw` exists for exactly this: HTML you wrote yourself. But check that it’s really true, and stays true: if, next year, help texts become editable in an admin page, this line becomes the case study.

</details>

### TaskFlow’s layers, in the order a request meets them

{{picture 27-124-0 | TaskFlow’s layers, in the order a request meets them. Sign-in + authorization who? allowed? Anti-forgery + validation real form? sensible input?}}

Let’s put the whole picture together: TaskFlow’s layers, in the order a request meets them. HTTPS, with HSTS in production: nobody on the way can read or change the request. Sign-in and authorization: who is this, and may they use this endpoint? The rate limiter: not too many, too fast. Anti-forgery and validation: did this come from TaskFlow’s own page, and is the input sensible? Owner filters and parameters: only your own data, and SQL that can’t be injected.

And on the way out, encoding and the Content Security Policy: what reaches the browser can’t run as code. Every one of these, you’ve now seen working, with a real request.

## Guided exercises {: data-t="5771" }

### Guided exercise 1: read your own headers

{{picture 27-125-0 | Guided exercise 1: read your own headers. Step Do this You should see Run TaskFlow. curl -s -D - -o /dev/null localhost:5135/ Content-Security-Policy, nosniff, Open TaskFlow in the browser, F12 > Network, the same four headers reload, click the first request > Headers one CSP message (the validation Open the register page, then F12 > Console summary) In SecurityHeadersMiddleware, change Content-Security-Policy the sa…}}

Guided exercise one: read the headers your own app sends. Run TaskFlow, and use curl with `-D` dash, as in the chapter. You should see the four security headers. Then the browser: F 12 the Network tab, reload, click the first request, and look at Response Headers. The same four. Open the register page, and the Console tab. You should see the inline style message, from the validation summary. Then try the report-only version: change the header name to Content Security Policy Report Only, run again, and look at the console.

The browser should still report the problem, but say that it’s only reporting, not blocking. I haven’t shown that run in the lesson, so this one is yours to discover. Change it back afterwards.

### Guided exercise 2: injection, by hand

{{picture 27-126-0 | Guided exercise 2: injection, by hand. Step Do this You should see In SecurityLab: dotnet run -- search 1, 2, then 4 rows (Ben's too) dotnet run -- params 1 row, then 0 rows In Search(), change 'report' to a term of your own; only Ben's tasks try 'OR Owner = 'ben' -- Replace the + concatenation in Search() with a your attack now finds nothing parameter, like SearchSafely}}

Guided exercise two: injection, by hand, in `SecurityLab`. Run the search experiment, and read the three SQL statements it prints: one row, two rows, then four, including Ben’s. Run the params experiment: one row, then zero. Then write your own attack. Try: quote, OR Owner equals quote ben quote, dash dash. Work out, before running it, what the SQL will become, and what it will return. And fix Search yourself, with a parameter, the way `SearchSafely` does it. Your attack should now find nothing.

### Guided exercise 3: the case study, yourself

{{picture 27-127-0 | Guided exercise 3: the case study, yourself. Step Do this You should see cd CaseStoredXss; Security_Headers=false dotnet the app starts on port 5481 run (PowerShell: $env:Security_Headers='false') Register Ana (first user: admin), then, in a private two accounts window, Ben with the 60-character name As Ana, open /admin/users 'Ben was here' Stop, run again without the variable, open intact page, CSP message /admin/us…}}

Guided exercise three: run the case study yourself. In `CaseStoredXss`, start the app with the environment variable Security `__Headers` set to false. In PowerShell on Windows, set it with `$env:`, as shown. Register Ana first, so she’s the administrator, then Ben, in a private window, with the sixty-character name. You’ll find it in the exercises file. As Ana, open the accounts page. Ben was here. Then stop the app, start it without the variable, so the headers are on, and open the page again, with the console open. The page stays intact, and the console shows the blocked handler.

## Independent practice {: data-t="5932" }

{{picture 27-128-0 | Independent practice. A. A friendly 429 page: when the rate limiter refuses a page request, show 'Too many attempts' and what to do, instead of 'Something went wrong'. B. Tell clients when to come back: add a Retry-After header (in seconds) to every 429. Hint: options.OnRejected and MetadataName.RetryAfter. Test both with curl and the browser. Solutions: ch27/code/Solutions/TaskFlowPractice}}

Two exercises on your own. A: a friendly 429 page. When the rate limiter refuses a page request, show Too many attempts, and tell the person what to do, instead of Something went wrong. B: tell clients when to come back. Add a `RetryAfter` header, with a number of seconds, to every 429. Hint: the rate limiter’s `OnRejected` option, and `MetadataName.RetryAfter`. Test both, with curl and with the browser. The solutions are in `Solutions/TaskFlowPractice`.


### Hints, before you look

{{picture 27-129-0 | Hints, before you look. | A: the status page already gets the code: ViewData['Code'] | A: test it with curl, then in the browser (it lasts one minute) | B: options.OnRejected runs for every refused request B: context.Lease.TryGetMetadata(MetadataName.RetryAfter, out | TimeSpan ...)}}

Some hints, if you’re stuck. For A: the status page view already receives the status code, in `ViewData`, code. You only need a new branch. Test A with curl first, by sending six quick posts. Then sign in from the browser while the limit is active. Remember the limit lasts until the minute is over. For B: `OnRejected` is a function on the rate limiter’s options, which runs for every refused request. And the lease’s `TryGetMetadata`, with `MetadataName.RetryAfter`, gives you a `TimeSpan`, if the limiter knows one.

### Bonus: review an app of your own

{{picture 27-130-0 | Bonus: review an app of your own. String-built SQL search for FromSqlRaw, ExecuteSqlRaw, 'SELECT' + Html.Raw, innerHTML search views and js files Missing headers curl -D - on a few pages Secrets in files search for Password=, ApiKey, key: in appsettings*json Unlimited sign-in send 10 quick wrong sign-ins with curl}}

A bonus exercise, if you have an app of your own, or a friend’s, with their permission. Search for SQL built from strings: `FromSqlRaw`, `ExecuteSqlRaw`, and the word select followed by a plus sign. Search the views and script files for `Html.Raw` and `innerHTML`. Check the headers on a few pages, with curl. Search the settings files for passwords and keys. And try ten quick wrong sign-ins with curl. If all ten get the normal error page, there’s no limit. Write down what you find, and fix one thing at a time, testing each fix the way this chapter did.

## Independent practice: solutions {: data-t="6075" }

### Solution A: Status.cshtml

{{code 27/Solutions/TaskFlowPractice/Views/Home/Status.cshtml 1-16}}

Solution A needs no C# at all. The status page view already receives the code. A new first branch: if the code is 429 the heading Too many attempts, and a sentence saying what happened, and what to do: wait a minute, then try again. And the page title, using a switch expression from Chapter 10: 404 page not found; 429 too many attempts; anything else, something went wrong.

### Solution B: OnRejected and Retry-After

{{code 27/Solutions/TaskFlowPractice/Program.cs 62-70}}

Solution B, in `Program.cs`. `OnRejected` runs for every refused request. Its context holds the lease: the limiter’s answer, which may carry extra information, called metadata. `TryGetMetadata`, with `MetadataName.RetryAfter`: if the limiter knows when a permit will be free again, we get a `TimeSpan`. Round it up to whole seconds, and set the `retryAfter` header. The method returns a completed `ValueTask`, because there’s nothing to wait for.

### Both solutions, tested

{{picture 27-133-0 | Both solutions, tested. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlowPractice $ #5 sign-in POSTs from curl, after Ana registered 400 400 400 400 429 $ curl -i -X POST Localhost:5491/account/signin --data 'Email=x' HTTP/1.1 429 Too Many Requests Content-Type: text/html; charset=utf-8 Retry-After: 60 $ # the API: quick GETs until the first 429 request 20: 429, Retry-After: 10}}

Tested. After Ana registered, which used one permit, four sign-in POSTs were let through, and the fifth got 429. The next one, in full: 429, and `RetryAfter`: 60 seconds. And the API: the first 429 came on request number 20, with `RetryAfter`: 10 the length of the API’s window. Interesting: both values are exactly the window length. In my test, the fixed window limiter reported the full window, rather than the seconds remaining in it. So treat `RetryAfter` as a reasonable wait, not a precise countdown.

### Solution A, in the browser

{{picture 27-134-0 | Solution A, in the browser. Real screenshot - Chro im - TaskFlowPractice - signing le limited Home About TaskFlow (dev) Sign in Register Too many attempts You've tried this too often in a short time. Please wait a minute, then try again. Go to my tasks or the home page. © 2026 - TaskFlow - Privacy - Chapter 27}}

And Solution A in the browser: Ana signing in while the limit is active. Too many attempts. You’ve tried this too often in a short time. Please wait a minute, then try again. Much better than something went wrong.

## Common mistakes {: data-t="6214" }

### Common mistakes, and how to spot them

{{picture 27-135-0 | Common mistakes, and how to spot them. Mistake How it shows Fix SQL built with + or $'...' in FromSqlRaw warning EF1003; odd results for quotes LINQ, or FromSql with (values) Html.Raw on user input tags appear as real HTML @value; sanitizer if HTML is needed innerHTML with user text in JavaScript same as above, in the browser textContent console errors, broken features test every page; Report-Only first CSP added, pa…}}

Common mistakes, all of which appeared in this chapter. SQL built by gluing strings, including in `FromSqlRaw`. Watch for warning EF 1,003. Use LINQ, or From Sql. `Html.Raw` on user input. Use at-sign value; and a sanitizer if you truly need HTML. `innerHTML` with user text, in JavaScript. Use `textContent`. A Content Security Policy added without testing every page. Use Report Only first, and check the console. Expecting HSTS on localhost. It’s skipped there, on purpose. Test with another host name. Secrets in `appsettings.json`, or in Git. Use user secrets, and environment variables.

And rate limits that are too strict, or only by IP address, so real users get 429. Measure, and combine with per-account limits.
