---
chapter: 27
lesson: 2
---

# Cross-site scripting

### Cross-site scripting: injection into a page

> **If text a user typed is written into a page as HTML, the user can add code to the page.**
>
> XSS: the attacker’s script runs in someone else’s browser, as that person.

Cross-site scripting, usually written XSS, is injection again, but into a web page instead of a database. If text a user typed is written into a page as HTML, rather than as text, the user can add their own tags to the page, including code. Why is that serious? Because the code runs in the browser of whoever views the page, on your site, signed in as them. It can read what they see, and do what they can do: change settings, send requests, delete data.

The cookie you made Http Only in Chapter 25 can’t be read by the script, which helps, but the script doesn’t need to read it: the browser sends it anyway, with every request the script makes.

### What an injected script can do

| It can… | Because |
| --- | --- |
| read everything on the page | it runs inside the page |
| send requests as the victim | the browser adds the cookies |
| read anti-forgery tokens | they’re in the victim’s own pages |
| show a fake sign-in form | it looks like your real site |
| record what the victim types on the page | it can listen to keyboard events |

Why is cross-site scripting taken so seriously? Here’s what an injected script can do, in general. Read everything on the page: tasks, names, emails. Send requests, as the victim: the browser adds the cookies automatically. Read anti-forgery tokens, because they’re in the victim’s own pages. So the token, which stops other sites, doesn’t stop a script running inside yours. Show a fake sign-in form, on your real address, asking for the password again. And record what the victim types on that page. In short: whatever the victim can do on your site, the script can do.

### Three kinds of XSS

| Kind | Where the code comes from | Example |
| --- | --- | --- |
| Stored | saved in the database, shown to others later | a name, a comment, a task title |
| Reflected | in the request, echoed straight back | a search page: `No results for <script>…` |
| DOM-based | JavaScript puts text into the page | `element.innerHTML = location.hash` |

There are three kinds, depending on where the attacker’s code comes from. Stored: the code is saved, in the database, and shown to other people later. A user name, a comment, a task title. The case study is this kind, and it’s the most dangerous, because every visitor to the page is attacked. Reflected: the code is in the request, often in the address, and the page echoes it straight back. The attacker sends someone a link containing the code. DOM-based: the server isn’t involved.

The page’s own JavaScript takes some text and puts it into the page as HTML, for example with `innerHTML`. That’s why the Quick list in the last chapter used text content.

### Quick check

{{ask ch27-q21}}

### The defence: encoding

```text
$ dotnet run -- encode
Raw:     <img src=x onerror="alert('hi')">
Encoded: &lt;img src=x onerror=&quot;alert(&#x27;hi&#x27;)&quot;&gt;
```

The main defence is encoding: before text goes into HTML, every character that means something in HTML is replaced by a safe code. `SecurityLab` shows it with `HtmlEncoder.Default`, from .NET. The less-than sign becomes ampersand lt semicolon. The quote becomes ampersand quot. The apostrophe becomes a numeric code. The browser displays these codes as the original characters, but never treats them as tags or code. The text looks the same on screen, and can’t do anything.

### Where Razor’s encoding doesn’t protect you

| Situation | Why | Instead |
| --- | --- | --- |
| `@Html.Raw(userText)` | encoding is switched off | `@userText` |
| `<a href="@userUrl">` | a `javascript:` address is valid text | allow only http/https links |
| `<script> var x = '@userText'; </script>` | HTML encoding isn’t JavaScript encoding | `data-*` attributes, or JSON from an API |
| `element.innerHTML = text` (JS) | the browser parses it as HTML | `textContent` |

Razor’s encoding is excellent, but it’s HTML encoding. There are four situations where it isn’t enough. `Html.Raw`: no encoding at all. You’ll see it in the case study. A link whose address comes from a user. Encoding keeps it inside the quotes, but an address starting with javascript, colon, is valid text, and runs code when clicked. If users can enter links, only allow addresses that start with HTTP, or HTTPS. A value placed inside a script block. HTML encoding protects HTML, not JavaScript code. Put values in data attributes instead, and read them from a script file, or fetch them as JSON, as the Quick list does.

And, in JavaScript, `innerHTML`, which turns text into HTML. Use `textContent`. With a strict Content Security Policy, which you’ll add next, the first and last of these are also blocked by the browser. That’s the point of layers.

[Write it here and check it](practice.md#safe-comment){ .btn }

### SecurityLab: the encode experiment

{{code 27/SecurityLab/Program.cs 56-61}}

Here’s the experiment’s code. A name containing an image tag with an on error attribute, the same trick the case study uses. Then two lines: print it raw, and print it after `HtmlEncoder.Default.Encode`. `HtmlEncoder` lives in `System.Text.Encodings.Web`, and it’s what Razor uses behind every at-sign.

### Ben’s name, in Ben’s own menu

{{picture 27-037-0 | Screenshot. TaskFlow, Ben after registering. The menu and the green welcome box show his name as plain text: the whole image tag, with its onerror attribute.}}

Razor does this encoding for you, automatically, every time you write `@` and a value. Here’s the real proof. In TaskFlow, I registered Ben with this name: 60 characters, an image tag whose on error attribute replaces the page’s content. The menu, and the welcome message, show his name exactly as he typed it, as text. Nothing ran.

### Quick check

{{ask ch27-q22}}

### And on Ana’s accounts page

{{picture 27-039-0 | Screenshot. Ana opens /admin/users. The table of accounts shows Ben’s name as plain text: the whole image tag. Nothing ran.}}

And on Ana’s accounts page: the same, the name shown as text, in the table. This is TaskFlow as it is in this chapter, using at `user.DisplayName` in the view. Ana is safe.

### Quick check

{{ask ch27-q23}}

### What the browser really received

```text
$ document.querySelectorAll('tbody tr')[1].children[1].innerHTML
&lt;img src=x onerror="document.body.innerHTML='Ben was here'"&gt;
```

Here’s the HTML inside that table cell, as the browser holds it. Ampersand l t, then img, and ampersand gt at the end. Interestingly, the browser shows the quotes inside as plain quotes: once the angle brackets are encoded, there’s no tag, so the quotes are just characters. The angle brackets are what matter.

### @value and @Html.Raw(value)

| What to compare | `@user.DisplayName` | `@Html.Raw(user.DisplayName)` |
| --- | --- | --- |
| In short | Razor’s default | “trust me, it’s HTML” |
| Encoding | encodes `<` `>` `"` `'` `&` | none at all |
| A tag in the text | is shown as text | becomes a real tag |
| Use it for | anything a user typed | only HTML you wrote yourself |

Search your views for `Html.Raw`. Every one is a place where encoding is switched off.

So how does XSS ever happen in ASP.NET Core? Mostly through one method. At-sign value: Razor’s default. It encodes, so text stays text. Safe for anything a user typed. `Html.Raw` of a value: it means, trust me, this is HTML. No encoding at all. Tags become real tags, and scripts can run. It exists for HTML that you produced yourself, and know is safe. People reach for it for innocent reasons: we want names to support bold text, the notes look nicer with line breaks. That’s exactly the case study’s mistake.

A practical habit: search your views for `Html.Raw`. Each one is a place where encoding is switched off, and each one deserves a careful look.

### Error pages leak too

> **Development: the full exception. Production: a friendly page, and the details in the log.**
>
> Stack traces show file paths, library names and versions: useful to you, and to an attacker.

One more kind of leak, from output: error pages. In Development, ASP.NET Core shows the full exception, with the stack trace, file paths, and library names. You saw that in the last chapter’s case study. That’s exactly what you want while building, and exactly what you don’t want strangers to see: it tells an attacker what software and versions you use. TaskFlow’s Production setup, with Use Exception Handler, shows a friendly page instead, and the details go to the log, with a trace id. That’s why the environment surprise in the HTTPS section matters: if Production silently runs as Development, the detailed error pages come with it.

{{sim xss}}

## Security headers {: data-t="2018" }

### Security headers: rules for the browser

> **A few response headers tell the browser to be stricter with your pages.**
>
> They cost nothing, and they turn many mistakes from disasters into console warnings.

The next layer lives in the browser. Browsers have many protections that are switched off by default, for compatibility with old sites. A site can switch them on, for its own pages, by sending a few extra response headers. They cost almost nothing, and they don’t fix bugs in your code. What they do is limit the damage when a bug exists. Let’s add four of them to TaskFlow, with a small middleware class, like the request timing middleware you wrote in [Chapter 21](../ch21/2-the-pipeline-in-depth.md).

### Quick check

{{ask ch27-q24}}

### Middleware/SecurityHeadersMiddleware.cs

{{code 27/TaskFlow/Middleware/SecurityHeadersMiddleware.cs 16-31}}

Here’s the middleware. Its `InvokeAsync` method adds four headers to every response, then calls the rest of the pipeline.

{{code 27/TaskFlow/Middleware/SecurityHeadersMiddleware.cs 7-17}}

The big one: Content Security Policy, often shortened to CSP. Its value is the policy, written at the top. Default source self: by default, load things only from TaskFlow’s own address. Script source self: scripts only from TaskFlow’s own files. That rule also forbids script written inside the page itself: script tags in the HTML, and attributes like on click, or on error. Style source self: the same for styles. Images from self, or data addresses. Object source none: no plug-ins. Base URI and form action self: the page can’t be tricked into sending forms elsewhere.

And frame ancestors none: no other site may show TaskFlow inside a frame. That stops clickjacking, where an attacker shows your site invisibly, under their own buttons.

### Program.cs: early in the pipeline

{{code 27/TaskFlow/Program.cs 112-113}}

Then three short ones. X Content Type Options, nosniff: don’t guess a file’s type; trust the Content Type header. Referrer Policy: when a user follows a link to another site, send only TaskFlow’s address, not the full path, which might contain ids. And Permissions Policy: TaskFlow never needs the camera, the microphone, or the location, so it says so, and no script on its pages can ask for them.

It’s registered early in the pipeline, right after the timing middleware. Early, so the headers are added to every response: pages, errors, files, and redirects alike.

[Write it here and check it](practice.md#safe-headers){ .btn }

### Quick check

{{ask ch27-q25}}

### What changed in TaskFlow in this chapter

| File | New or changed | Why |
| --- | --- | --- |
| Middleware/SecurityHeadersMiddleware.cs | new | CSP and three more headers |
| Program.cs | changed | headers middleware, rate limiter |
| Controllers/AccountController.cs | changed | `[EnableRateLimiting("signin")]` |
| Api/TasksApiController.cs | changed | `[EnableRateLimiting("api")]` |
| TaskFlow.csproj | changed | UserSecretsId (`dotnet user-secrets init`) |

Here’s everything that changes in TaskFlow in this chapter, so you can follow along in your own copy. A new middleware class, for the headers. `Program.cs`: registering it, plus the rate limiter, its policies, and Use Rate Limiter. The account controller: the sign in policy on two actions. The API controller: the api policy on the class. And the project file: a User Secrets Id, added by dotnet user secrets init. No new pages, no database changes. Security work is often like this: small changes, in the right places, each one tested.

### The headers, for real

```text
$ curl -s -D - -o /dev/null localhost:5135/
HTTP/1.1 200 OK
Content-Type: text/html; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked
Content-Security-Policy: default-src 'self'; script-src 'self'; style-src 'self'; img-src
  'self' data:; object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'
X-Content-Type-Options: nosniff
Referrer-Policy: strict-origin-when-cross-origin
Permissions-Policy: camera=(), microphone=(), geolocation=()
```

And here they are, on a real response. Dash capital D dash prints the headers, and `-o` dev null throws the page away. Content Security Policy, with the whole policy. X Content Type Options. Referrer Policy. Permissions Policy. The page looks exactly the same as before. The difference is what the browser will refuse to do.

### The Content Security Policy, directive by directive

| Directive | Means | Blocks, for example |
| --- | --- | --- |
| `default-src 'self'` | fallback for every type | fonts or media from other sites |
| `script-src 'self'` | script files from TaskFlow only | `<script>…</script>`, `onclick=`, other sites’ scripts |
| `style-src 'self'` | style files from TaskFlow only | `style="…"` attributes, `<style>` blocks |
| `img-src 'self' data:` | images from TaskFlow, or embedded | tracking pixels on other sites |
| `object-src 'none'` | no plug-ins | `<object>`, `<embed>` |
| `base-uri` / `form-action 'self'` | links and forms stay on TaskFlow | a planted `<base>`, or a form sending data elsewhere |
| `frame-ancestors 'none'` | no site may frame TaskFlow | clickjacking |

Let’s read the policy one directive at a time, with an example of what each one blocks. Default source self: the fallback for every kind of resource not listed separately. Script source self: script files from TaskFlow only. Inline scripts, event handler attributes, and scripts from other sites are blocked. Style source self: the same for styles, which is why the inline style in the validation summary was blocked. Image source self, and data: images from TaskFlow, or embedded directly in the page. Object source none: no plug-ins at all. Base URI and form action: a planted base tag or form can’t send users or data elsewhere. And frame ancestors none: no site may show TaskFlow inside a frame.

### clickjacking, and frame-ancestors

1. **An evil page: “Win a prize!”** It has a big button.
2. **An invisible frame on top:** TaskFlow, signed in.
3. **The click lands on TaskFlow,** for example on a Delete button.
4. **With `frame-ancestors 'none'`,** the browser refuses the frame.
5. **The frame stays empty:** nothing to click. The trick fails.

Here’s the attack that frame ancestors prevents, called clickjacking. An evil page shows something tempting, with a big button. On top of it, invisible, it loads TaskFlow in a frame. The visitor is signed in to TaskFlow, so the frame shows their real pages. The button they think they’re clicking is really a button on TaskFlow, positioned exactly underneath. Delete, for example. With frame ancestors none, the browser refuses to show TaskFlow inside any frame.

The frame stays empty, so there’s nothing to click. And the trick fails. One line of policy removes a whole category of attack.

### Quick check

{{ask ch27-q26}}

{{ask ch27-nosniff}}

## Testing the policy {: data-t="2555" }

### A surprise in the browser console

```text
# pages that logged a CSP error
/account/register
/projects/new
/tasks/1/edit
/tasks/new
# the message (the same on each)
Applying inline style violates the following Content Security Policy directive 'style-src 'self''.
```

A new Content Security Policy must be tested, because it can break things. In Chromium, I registered Ana, then opened 11 more of TaskFlow’s pages, and collected every message in the browser’s console. Four pages logged an error: the register page, new task, edit task, and new project. All of them have forms. The message: applying inline style violates the following Content Security Policy directive: style source self. Something on those pages has a style attribute inside the HTML, and the policy blocked it. What was it? None of my views has a style attribute.

### Trying a policy safely: Report-Only

> **`Content-Security-Policy-Report-Only: …`**
>
> Same policy, same console messages, but nothing is blocked. Use it first on an existing site.

Before switching a policy on for real, especially on a site that already has users, there’s a gentler step. The same header, with Report Only added to its name. The browser checks the policy, and reports every problem, but blocks nothing. You can run it for a while, collect the reports, fix your pages, and only then switch to the real header. Browsers can even send the reports to an address you choose, so you hear about problems from real users’ browsers, not only your own testing.

### Found it: the validation summary

```text
$ curl -s localhost:5135/account/signin | grep validation-summary
<div class="alert alert-danger validation-summary validation-summary-valid"
  data-valmsg-summary="true"><ul><li style="display:none"></li>
```

I searched the HTML of the sign-in page, and found it: the validation summary. The `asp-validation-summary` tag helper, which you’ve used since Chapter 19, writes an empty list item, with `style="display:none"`, as a placeholder for client-side messages. That inline style is what the policy blocked. Is anything broken? I checked: no. TaskFlow’s `site.css` already hides the whole summary while it has the validation summary valid class, so the empty item was invisible anyway.

The only effect is the message in the console. Two lessons. A policy can be stricter than code you didn’t write, so test every page. And when you add a policy to an older site, you may first want the Report Only version of the header, which reports problems without blocking anything, until you’ve fixed them.

### When you really need inline code: nonces and hashes

> **`script-src 'self' 'nonce-…'` or `'sha256-…'`**
>
> Allow one specific inline script, without allowing every inline script.

Sometimes a page really needs a small inline script, or a library writes inline styles you can’t change. Allowing all inline code, with a keyword called unsafe inline, would throw away most of the protection. There are two narrower options, and the browser’s message even mentioned them. A hash: the policy lists the SHA 256 hash of the exact inline code that’s allowed. The browser’s error message included the hash of the blocked style, ready to copy. Change one character of the code, and it’s blocked again. Or a nonce: a random value, new for every response, written both in the policy and in the script tag. An attacker’s injected script can’t guess it. For TaskFlow, neither is needed: no inline scripts, and one harmless blocked style. The resources link to the details.

### Quick check

{{ask ch27-q27}}

### A page with a form: one more header

```text
$ curl -s -D - -o /dev/null localhost:5135/account/signin
HTTP/1.1 200 OK
Content-Type: text/html; charset=utf-8
Server: Kestrel
Cache-Control: no-cache, no-store
Pragma: no-cache
Set-Cookie: .AspNetCore.Antiforgery.LVgzVhmrzXw=CfDJ8…; path=/; samesite=strict; httponly
Set-Cookie: .AspNetCore.Mvc.CookieTempDataProvider=; expires=Thu, 01 Jan 1970 00:00:00 GMT;
  path=/; samesite=lax; httponly
Transfer-Encoding: chunked
Content-Security-Policy: default-src 'self'; script-src 'self'; style-src 'self'; img-src
  'self' data:; object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'
X-Content-Type-Options: nosniff
Referrer-Policy: strict-origin-when-cross-origin
Permissions-Policy: camera=(), microphone=(), geolocation=()
X-Frame-Options: SAMEORIGIN
```

One more detail. Pages with forms carry extra headers. Cache Control no store: don’t keep a copy of this page. The anti-forgery cookie. And at the end, X Frame Options, SAME ORIGIN. We didn’t add that: ASP.NET Core’s anti-forgery system adds it automatically, to pages that contain a token, as protection against clickjacking. So this page now has two rules about frames: X Frame Options, same origin, the older header, and our frame ancestors none, the newer one. Modern browsers follow frame ancestors when both are present, so the stricter rule wins. Older browsers that don’t understand CSP still get same origin. Two layers, again.
