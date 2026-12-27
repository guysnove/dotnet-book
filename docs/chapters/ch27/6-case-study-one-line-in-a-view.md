---
chapter: 27
lesson: 6
---

# Case study: one line in a view

### Case study: “names with bold text”

> **`@Html.Raw(user.DisplayName)`**
>
> A friendly feature request, one changed line, and a stored XSS hole on the administrator’s page.

Now the case study, and the story from the start of the chapter. Imagine a friendly feature request: some users would like their name in bold, on the accounts page. A developer thinks: easy, let names contain a little HTML, and changes one line in the view, to `Html.Raw`. `CaseStoredXss` is a copy of this chapter’s TaskFlow with exactly that change, plus a switch that turns the security headers off, so we can see the attack with and without them. Let’s see what that one line allows.

### The change: one line

{{code 27/CaseStoredXss/Views/Admin/Users.cshtml 13-23}}

Here it is: in the accounts table, the name cell writes `@Html.Raw(user.DisplayName)`, with a comment explaining the good intention. Every other cell still uses `@`, and is still encoded.

### A switch for the experiment

{{code 27/CaseStoredXss/Program.cs 113-117}}

And in `Program.cs`, only for the experiment: the `SecurityHeadersMiddleware` runs unless the setting `Security:Headers` is false. You’d never want such a switch in a real app. Here it lets us test the same view twice: once without the browser layer, once with it.

### Ben registers

```text
# Ben's name, typed into the register form (60 characters; the limit is 60)
<img src=x onerror="document.body.innerHTML='Ben was here'">
$ SELECT Id, DisplayName, Email FROM Users;
+----+--------------------------------------------------------------+-----------------+
| Id |                         DisplayName                          |      Email      |
+----+--------------------------------------------------------------+-----------------+
| 1  | Ana                                                          | ana@example.com |
| 2  | <img src=x onerror="document.body.innerHTML='Ben was here'"> | ben@example.com |
+----+--------------------------------------------------------------+-----------------+
```

Ben registers, through the normal register page. In the name box, he types this: an image tag, with a `src` of `x`, which doesn’t exist, and an `onerror` attribute. When the image fails to load, the browser runs the code in `onerror`, which replaces the whole page with the words “Ben was here”. It’s 60 characters, exactly the maximum the form allows. Short limits make attacks harder, but not impossible. The registration succeeds: it’s a valid name, as far as the rules know.

And here it is, in the database, stored as plain text. Nothing is wrong with storing it. The danger depends entirely on how it’s written into a page later. That’s why encoding happens on output, not on input.

### Shouldn’t validation have stopped it?

| What to compare | Block `<` and `>` in names | Encode on output |
| --- | --- | --- |
| What it is | input validation | Razor’s `@` |
| This attack | stopped | stopped |
| Other fields | names, titles, notes all need rules | one rule, applied everywhere |
| Honest text (`a < b`) | breaks | displays correctly |
| Other tricks | attackers find other characters | works for any text at all |

Validation is still useful (length limits slowed this attack down), but it’s a layer, not the fix. Encoding is the real defence.

You might ask: shouldn’t validation have stopped this? Why does TaskFlow accept angle brackets in a name at all? Blocking angle brackets would stop this payload. But then every field needs rules: names, titles, notes, project descriptions. Honest text breaks: a task called “Check that a < b”, or a project called “Tom & Jerry”. And attackers are good at finding characters you forgot. Encoding on output works for any text at all, displays honest text correctly, and is one rule, applied everywhere, by Razor. That’s the real defence. Validation is still useful: the sixty-character limit forced the attacker to write a very short payload. But it’s a layer, not the fix.

### Without the headers: Ana opens the accounts page

{{picture 27-115-0 | Screenshot. CaseStoredXss without the security headers. Ana opens /admin/users, and the whole page is gone. It says only “Ben was here”.}}

First, with the security headers switched off. Ana, the administrator, signs in, and opens the accounts page. This is the real screenshot. Her page is gone. All that’s left is “Ben was here”. Ben’s code ran in Ana’s browser, on TaskFlow’s own address, while she was signed in as the administrator. Here it only replaced the page. But the same kind of code could have used Ana’s session: fetched her pages, read the anti-forgery token from one of them, and sent requests as Ana, to change or delete her data. The `HttpOnly` cookie doesn’t stop that, because the script never needs to read the cookie. The browser sends it automatically.

### Quick check

{{ask ch27-q61}}

### What happened inside Ana’s browser

1. **The server sends the page.** `Html.Raw` writes Ben’s name as real HTML.
2. **The browser sees `<img src=x>`,** and requests /admin/x.
3. **404: the image fails.** The log shows GET /admin/x → 404.
4. **`onerror` fires:** the attribute’s code runs.
5. **As Ana, on TaskFlow:** same origin, same cookies.
6. **“Ben was here”:** `document.body` is replaced.

Let’s slow down, and follow what happened inside Ana’s browser, step by step. The server sent the accounts page. Because of `Html.Raw`, Ben’s name arrived as real HTML: an image tag. The browser saw an image with the source `x`, and requested it. A relative address, so: `/admin/x`. 404: there’s no such image. The case study app’s request log really shows a GET for `/admin/x`, with a 404. The image failed, so the browser ran the code in its `onerror` attribute.

That code ran as part of TaskFlow’s page, with TaskFlow’s origin, and Ana’s cookies. And it replaced the whole body of the page. No pop-up, no warning, nothing for Ana to click. Just opening the page was enough.

### With the headers: the same page, the same name

{{picture 27-118-0 | Screenshot. CaseStoredXss with the headers on. Ana sees the normal accounts page. In Ben’s row, where his name should be, there is only a broken image.}}

Now the same view, with the same `Html.Raw`, and the same stored name, but with the security headers switched on. Ana’s page is intact. In Ben’s row, the name cell shows a small broken image: the image tag is still there, because `Html.Raw` put it there, but its code didn’t run.

### Quick check

{{ask ch27-q62}}

### What the browser said

```text
# console messages
Failed to load resource: the server responded with a status of 404 (Not Found)
Executing inline event handler violates the following Content Security Policy directive
  'script-src 'self''. … The action has been blocked.
```

The browser’s console explains. First, a 404: the image `x` doesn’t exist, which is what the attack relied on. Then a message that an inline event handler breaks the rule `script-src 'self'`, and that it was blocked. That’s the browser layer working. The policy says scripts may only come from TaskFlow’s own files, so code inside an HTML attribute isn’t allowed to run, whoever put it there. The view still has a bug, but the bug can’t do its damage.

## The fix: two layers {: data-t="5557" }

### The real fix, and the safety net

**Fix the view: the real fix.**

- `@user.DisplayName` (encoded)
- if formatting is really needed: a safe subset, e.g. Markdown + a sanitizer library
- never `Html.Raw` on user input

**Keep the CSP: the safety net.**

- blocks inline scripts and handlers
- catches the next mistake too
- costs nothing at run time
- needs testing on every page

TaskFlow, as it is in this chapter, has both: the view encodes, and the policy is on. You saw both results earlier.

So what’s the fix? Two layers, and you need both. The real fix is in the view: go back to `@user.DisplayName`, encoded. If names truly need formatting, never trust raw HTML. Use a small, safe format, such as Markdown, turned into HTML by a library, and then cleaned by an HTML sanitizer library, which keeps only harmless tags. And never `Html.Raw` on anything a user typed. And keep the Content Security Policy, as the safety net.

It blocked this attack even though the view was wrong, and it will catch the next mistake too, perhaps in a view written next year by someone else. It costs nothing when the app runs, but it needs testing on every page, as you saw. TaskFlow, in this chapter’s code, has both: the view encodes, and you saw Ben’s name shown safely as text, and the policy is on. Two independent layers, each sufficient for this attack on its own.

### Finding every Html.Raw

```text
$ grep -rn 'Html.Raw' --include=*.cshtml TaskFlow CaseStoredXss
CaseStoredXss/Views/Admin/Users.cshtml:17:
  <td>@Html.Raw(user.DisplayName)</td>   @* CASE STUDY: "so names can use <b>bold</b>" *@
```

A practical audit you can run on any project: search every view for `Html.Raw`. Here’s the real result for this chapter’s code, searching both TaskFlow and the case study: exactly one line, the case study’s. TaskFlow itself has none. In Visual Studio or VS Code, use Find in Files with the same text. On a larger project, you’ll often find a few, and each one deserves the question: could any part of this value ever come from a user?

### Quick check

{{ask ch27-q63}}

### TaskFlow’s layers, in the order a request meets them

1. **HTTPS (+ HSTS):** nobody reads or changes it.
2. **Sign-in + authorization:** who? allowed?
3. **Rate limiter:** not too fast.
4. **Anti-forgery + validation:** real form? sensible input?
5. **Owner filters + parameters:** your data, safe SQL.
6. **Encoding + CSP:** safe pages in the browser.

Let’s put the whole picture together: TaskFlow’s layers, in the order a request meets them. HTTPS, with HSTS in production: nobody on the way can read or change the request. Sign-in and authorization: who is this, and may they use this endpoint? The rate limiter: not too many, too fast. Anti-forgery and validation: did this come from TaskFlow’s own page, and is the input sensible? Owner filters and parameters: only your own data, and SQL that can’t be injected.

And on the way out, encoding and the Content Security Policy: what reaches the browser can’t run as code. Every one of these, you’ve now seen working, with a real request.

## Guided exercises {: data-t="5771" }

### Guided exercise 1: read your own headers

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | Run TaskFlow. `curl -s -D - -o /dev/null localhost:5135/` | Content-Security-Policy, nosniff, … |
| 2 | Open TaskFlow in the browser, F12 → Network, reload, click the first request → Headers | the same four headers |
| 3 | Open the register page, then F12 → Console | one CSP message (the validation summary) |
| 4 | In SecurityHeadersMiddleware, change `Content-Security-Policy` to `Content-Security-Policy-Report-Only`; rerun | the same message, but “[Report Only]” |

Guided exercise one: read the headers your own app sends. Run TaskFlow, and use curl with `-D -`, as in the chapter. You should see the four security headers. Then the browser: F12, the Network tab, reload, click the first request, and look at Response Headers. The same four. Open the register page, and the Console tab. You should see the inline style message, from the validation summary. Then try the report-only version: change the header name to `Content-Security-Policy-Report-Only`, run again, and look at the console.

The browser should still report the problem, but say that it’s only reporting, not blocking. I haven’t shown that run in the lesson, so this one is yours to discover. Change it back afterwards.

### Guided exercise 2: injection, by hand

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | In SecurityLab: `dotnet run -- search` | 1, 2, then 4 rows (Ben’s too) |
| 2 | `dotnet run -- params` | 1 row, then 0 rows |
| 3 | In Search(), change “report” to a term of your own; try `' OR Owner = 'ben' --` | only Ben’s tasks |
| 4 | Replace the `+` concatenation in Search() with a parameter, like SearchSafely | your attack now finds nothing |

Guided exercise two: injection, by hand, in `SecurityLab`. Run the search experiment, and read the three SQL statements it prints: one row, two rows, then four, including Ben’s. Run the params experiment: one row, then zero. Then write your own attack. Try: `' OR Owner = 'ben' --`. Work out, before running it, what the SQL will become, and what it will return. And fix `Search` yourself, with a parameter, the way `SearchSafely` does it. Your attack should now find nothing.

### Guided exercise 3: the case study, yourself

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | `cd CaseStoredXss`; `Security__Headers=false dotnet run` (PowerShell: `$env:Security__Headers="false"`) | the app starts on port 5481 |
| 2 | Register Ana (first user: admin), then, in a private window, Ben with the 60-character name | two accounts |
| 3 | As Ana, open /admin/users | “Ben was here” |
| 4 | Stop, run again without the variable, open /admin/users as Ana; F12 → Console | intact page, CSP message |

Guided exercise three: run the case study yourself. In `CaseStoredXss`, start the app with the environment variable `Security__Headers` set to false. In PowerShell on Windows, set it with `$env:`, as shown. Register Ana first, so she’s the administrator, then Ben, in a private window, with the sixty-character name. You’ll find it on the [practice page](practice.md). As Ana, open the accounts page. You’ll see “Ben was here”. Then stop the app, start it without the variable, so the headers are on, and open the page again, with the console open. The page stays intact, and the console shows the blocked handler.

## Independent practice {: data-t="5932" }

- **A. A friendly 429 page:** when the rate limiter refuses a page request, show “Too many attempts” and what to do, instead of “Something went wrong”.
- **B. Tell clients when to come back:** add a Retry-After header (in seconds) to every 429. Hint: `options.OnRejected` and `MetadataName.RetryAfter`.
- Test both with curl and the browser. Solutions: `code/27/Solutions/TaskFlowPractice`.

Two exercises on your own. A: a friendly 429 page. When the rate limiter refuses a page request, show “Too many attempts”, and tell the person what to do, instead of “Something went wrong”. B: tell clients when to come back. Add a `Retry-After` header, with a number of seconds, to every 429. Hint: the rate limiter’s `OnRejected` option, and `MetadataName.RetryAfter`. Test both, with curl and with the browser. The solutions are in `Solutions/TaskFlowPractice`.

### Hints, before you look

- A: the status page already gets the code: `ViewData["Code"]`.
- A: test it with curl, then in the browser (it lasts one minute).
- B: `options.OnRejected` runs for every refused request.
- B: `context.Lease.TryGetMetadata(MetadataName.RetryAfter, out TimeSpan …)`.

Some hints, if you’re stuck. For A: the status page view already receives the status code, in `ViewData`. You only need a new branch. Test A with curl first, by sending six quick posts. Then sign in from the browser while the limit is active. Remember the limit lasts until the minute is over. For B: `OnRejected` is a function on the rate limiter’s options, which runs for every refused request. And the lease’s `TryGetMetadata`, with `MetadataName.RetryAfter`, gives you a `TimeSpan`, if the limiter knows one.

### Bonus: review an app of your own

| Look for | How |
| --- | --- |
| String-built SQL | search for `FromSqlRaw`, `ExecuteSqlRaw`, `"SELECT" +` |
| `Html.Raw`, `innerHTML` | search views and .js files |
| Missing headers | `curl -D -` on a few pages |
| Secrets in files | search for `Password=`, `ApiKey`, `key:` in appsettings*.json |
| Unlimited sign-in | send 10 quick wrong sign-ins with curl |

A bonus exercise, if you have an app of your own, or a friend’s, with their permission. Search for SQL built from strings: `FromSqlRaw`, `ExecuteSqlRaw`, and the word `SELECT` followed by a plus sign. Search the views and script files for `Html.Raw` and `innerHTML`. Check the headers on a few pages, with curl. Search the settings files for passwords and keys. And try ten quick wrong sign-ins with curl. If all ten get the normal error page, there’s no limit. Write down what you find, and fix one thing at a time, testing each fix the way this chapter did.

## Independent practice: solutions {: data-t="6075" }

### Solution A: Status.cshtml

{{code 27/Solutions/TaskFlowPractice/Views/Home/Status.cshtml 1-16}}

Solution A needs no C# at all. The status page view already receives the code. A new first branch: if the code is 429, the heading “Too many attempts”, and a sentence saying what happened, and what to do: wait a minute, then try again. And the page title, using a `switch` expression from Chapter 7: 404 gives “Page not found”, 429 gives “Too many attempts”, and anything else gives “Something went wrong”.

### Solution B: OnRejected and Retry-After

{{code 27/Solutions/TaskFlowPractice/Program.cs 62-70}}

Solution B, in `Program.cs`. `OnRejected` runs for every refused request. Its context holds the lease: the limiter’s answer, which may carry extra information, called metadata. `TryGetMetadata`, with `MetadataName.RetryAfter`: if the limiter knows when a permit will be free again, we get a `TimeSpan`. Round it up to whole seconds, and set the `Retry-After` header. The method returns a completed `ValueTask`, because there’s nothing to wait for.

### Both solutions, tested

```text
# 5 sign-in POSTs from curl, after Ana registered
400 400 400 400 429
$ curl -i -X POST localhost:5491/account/signin --data "Email=x"
HTTP/1.1 429 Too Many Requests
Content-Type: text/html; charset=utf-8
Retry-After: 60
# the API: quick GETs until the first 429
request 20: 429, Retry-After: 10
```

Tested. After Ana registered, which used one permit, four sign-in POSTs were let through, and the fifth got 429. The next one, in full: 429, with a `Retry-After` of 60 seconds. And the API: the first 429 came on request number 20, with a `Retry-After` of 10, the length of the API’s window. Interesting: both values are exactly the window length. In my test, the fixed window limiter reported the full window, rather than the seconds remaining in it. So treat `Retry-After` as a reasonable wait, not a precise countdown.

### Solution A, in the browser

{{picture 27-134-0 | Screenshot. TaskFlowPractice, signing in while limited. The page says “Too many attempts. You’ve tried this too often in a short time. Please wait a minute, then try again.”}}

And Solution A in the browser: Ana signing in while the limit is active. The page now says that there were too many attempts, and asks her to wait a minute. Much better than “Something went wrong”.

## Common mistakes {: data-t="6214" }

### Common mistakes, and how to spot them

| Mistake | How it shows | Fix |
| --- | --- | --- |
| SQL built with `+` or `$"…"` in `FromSqlRaw` | warning EF1003; odd results for quotes | LINQ, or `FromSql` with {values} |
| `Html.Raw` on user input | tags appear as real HTML | `@value`; sanitizer if HTML is needed |
| `innerHTML` with user text in JavaScript | same as above, in the browser | `textContent` |
| CSP added, pages not tested | console errors, broken features | test every page; Report-Only first |
| Expecting HSTS on localhost | no header in your tests | test with another host name |
| Secrets in appsettings.json or Git | keys visible to anyone with the code | user secrets, environment variables |
| Rate limits too strict, or by IP only | real users get 429 | measure, and combine with per-account limits |

Common mistakes, all of which appeared in this chapter. SQL built by gluing strings, including in `FromSqlRaw`. Watch for warning EF1003. Use LINQ, or `FromSql`. `Html.Raw` on user input. Use `@value`, and a sanitizer if you truly need HTML. `innerHTML` with user text, in JavaScript. Use `textContent`. A Content Security Policy added without testing every page. Use the report-only header first, and check the console. Expecting HSTS on localhost. It’s skipped there, on purpose. Test with another host name. Secrets in `appsettings.json`, or in Git. Use user secrets, and environment variables.

And rate limits that are too strict, or only by IP address, so real users get 429. Measure, and combine with per-account limits.
