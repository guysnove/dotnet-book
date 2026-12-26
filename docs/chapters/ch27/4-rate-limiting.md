---
chapter: 27
lesson: 4
---

# Rate limiting

### Rate limiting: slowing attackers down

{{picture 27-076-0 | Rate limiting: slowing attackers down. Lockout protects one account. Rate limiting protects the whole sign-in page. Too many requests from one source in a short time > 429 Too Many Requests.}}

In Chapter 25, TaskFlow got lockout: five wrong passwords lock one account for five minutes. That protects one account. But an attacker can try one common password against thousands of different accounts, and never trigger a single lockout. Or they can create accounts in bulk, or hammer the API. `RateLimiting` is the next layer: it counts requests from one source, and once there are too many in a short time, answers 429 Too Many Requests, without doing the work. ASP.NET Core has a rate limiter built in.

### Program.cs: two rate-limit policies

{{code 27/TaskFlow/Program.cs 57-72}}

In `Program.cs`, `AddRateLimiter`. First, the status code for rejected requests: 429. Without this line, the default is 503, Service Unavailable, which would hide what really happened. A policy named sign in. `RateLimitPartition.GetFixedWindowLimiter`. A partition is a separate counter: here, one per IP address, the address the request came from. The factory says: five permits, per window of one minute. A fixed window means the count starts again at the start of each new minute.

{{code 27/TaskFlow/Program.cs 64-79}}

And a policy named api: 20 requests per ten seconds, with one counter per signed-in user, using their name. If nobody is signed in, the IP address.

!!! warning "This line has a bug"
    The name used here is the display name, and two people can have the same one. They would share one counter. The book found this out much later, with a test. [Chapter 30](../ch30/6-case-study-what-the-tests-found.md) shows the bug and the repair: use the user’s id.

### CHECKPOINT - PAUSE AND THINK

{{picture 27-079-0 | Question: Why is the API's partition key the user's name, not only the IP address? A) Names are shorter. B) So one busy office (one IP) doesn't share a single API allowance. C) IP addresses can't be read. D) It's required by [ApiController].}}

A checkpoint. Why does the API policy count per user name, rather than only per IP address?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 27-079-2 | Question: Why is the API's partition key the user's name, not only the IP address? A) Names are shorter. B) So one busy office (one IP) doesn't share a single API allowance. C) IP addresses can't be read. D) It's required by [ApiController]. Note: Per-user counters are fairer for signed-in users behind a shared address.}}

B. Many people can share one IP address: an office, a school, a family. If the API counted per address, one busy user could use up everyone’s allowance. For signed-in users, a counter per user is fairer. For sign-in itself, nobody is signed in yet, so the address is all we have.

</details>

### Applying the policies

{{picture 27-080-0 | Applying the policies. TaskFlow/Controllers/AccountController.cs; [HttpPost("register")]; [EnableRateLimiting("signin")] // Chapter 27: 5 per minute per IP address; [HttpPost("signin")]; [EnableRateLimiting("signin")] // Chapter 27: slows down password guessing}}

The policies apply only where you ask, with `EnableRateLimiting` and the policy’s name. On the POST actions for registering and signing in: the sign in policy. Notice: both actions use the same policy, so they share the same counter. Remember that; it matters in a moment. The API controller gets `EnableRateLimiting`, api, on the class. And in the pipeline, `UseRateLimiter`, placed after `UseRouting`, `UseAuthentication` and `UseAuthorization`, so it knows which endpoint was chosen, and who’s asking. You’ll see that line in the materials.

### CHECKPOINT - PAUSE AND THINK

{{picture 27-081-0 | Question: You add [EnableRateLimiting("signin")] but forget app.UseRateLimiter(). What happens? A) Requests get 429 immediately. B) The attribute has no effect: nothing enforces it. C) The app fails to start. D) Only the API is limited. Note: Attributes only mark endpoints; the middleware does the counting.}}

A checkpoint. You add the `EnableRateLimiting` attribute, but forget `app.UseRateLimiter`. What happens?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. The attribute has no effect: it only marks the endpoint, and nothing enforces it. Like authorization, a feature needs both its service, its middleware, and its markers. Always test the limit, with curl, after adding it, exactly as we did.

</details>

### Six sign-in attempts

{{picture 27-082-0 | Six sign-in attempts. Real output .NET SDK 10.0.114 - EF Core 10.0.14 - curl, one after another, after Ana and Ben registered; $ for 6; do; curl -s -o /dev/null -w "%{http_code} " -X POST Localhost:5135/account/signin --data "Email=..&Password=guess$i"; done; 400 400 400 429 429 429}}

Testing. These POSTs come from curl, without an anti-forgery token, so each one that’s allowed through gets 400 as you’d expect. I sent six, quickly. 400 400 400 then 429 429 429. Only three got through, not five. Why? Earlier in the same minute, Ana and Ben had registered, from the same address. Registering uses the same policy, so it used two of the five permits. And notice: the rate limiter counts requests before anything else checks them. Bad requests count, which is exactly what you want against an attacker.

### What a limit means, in numbers

{{picture 27-083-0 | What a limit means, in numbers. Limit Per hour Per day; no limit (say 10 tries per second) 36,000 864,000; 5 per minute per IP (TaskFlow) 300 7,200; plus lockout: 5 wrong per account, then; at most 60 per account at most 1,440 per account 5 minutes}}

Why bother with five per minute? Let’s do the arithmetic, for one attacker using one IP address. Without a limit, a simple script might try ten passwords a second: 36,000 an hour, 864,000 a day. With five per minute: 300 an hour, 7,200 a day. More than a hundred times slower. And with the lockout from Chapter 25: five wrong guesses lock an account for five minutes, so one account can be guessed at most 60 times an hour, from any number of addresses. Each layer on its own is weak against a determined attacker. Together, and with good passwords, guessing becomes hopeless.

### ASP.NET Core’s rate-limit algorithms

{{picture 27-084-0 | ASP.NET Core’s rate-limit algorithms. Algorithm How it counts Feels like; Fixed window N per window; the count resets bursts at window (TaskFlow) new window edges; the window is split into segments that; smoother move along; Sliding window tokens refill at a steady rate; each; Token bucket request uses one; allows short bursts; Concurrency at most N requests at the same time protects slow operations}}

TaskFlow uses the simplest algorithm. ASP.NET Core offers four. Fixed window: so many requests per window, and the count resets when a new window starts. Simple, but someone can send a burst at the end of one window and another at the start of the next. Sliding window: the window is divided into segments, which move along, so the count changes more smoothly. Token bucket: a bucket of tokens refills at a steady rate, and each request takes one. Short bursts are fine, as long as the average stays low.

And concurrency: at most so many requests being handled at the same moment, useful for slow operations like reports. Choose by how your real users behave, and measure.

### CHECKPOINT - PAUSE AND THINK

{{picture 27-085-0 | Question: Why did only 3 of the 6 curl sign-in attempts get through, when the limit is 5? A) curl is slower. B) The two registrations used the same "signin" policy and IP address. C) The lockout started. D) The window was 30 seconds.}}

A checkpoint, to check you followed. Why did only three of the six curl attempts get through, when the limit is five?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 27-085-2 | Question: Why did only 3 of the 6 curl sign-in attempts get through, when the limit is 5? A) curlis slower. B) The two registrations used the same "signin" policy and IP address. C) The lockout started. D) The window was 30 seconds. Note: Same policy name + same partition key = one shared counter.}}

B. The two registrations, a moment earlier, used the same sign in policy, from the same IP address. Same policy, same partition key: one shared counter. If registering should have its own allowance, give it its own policy.

</details>

### Where the IP address comes from

{{picture 27-086-0 | Where the IP address comes from. Behind a proxy or load balancer, every request may seem to come from the proxy. Forwarded Headers fix that — carefully.}}

One practical warning about counting by IP address. `RemoteIpAddress` is the address of whatever connected to your app. On your computer, that’s the client. But many hosting platforms put a proxy, or a load balancer, in front of your app. Then every request seems to come from the proxy’s address, and one counter is shared by the whole world. ASP.NET Core’s Forwarded Headers middleware can read the real client address from a header the proxy adds. Configure it to trust only your own proxy, because anyone can send that header. You’ll meet proxies in Chapter 29.

### What a 429 looks like

{{picture 27-087-0 | What a 429 looks like. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 the 7th attempt; $ curl -i -X POST Localhost:5135/account/signin --data ".."; HTTP/1.1 429 Too Many Requests; Content-Type: text/html; charset=utf-8; <h1>Something went wrong</h1>; <p>The server answered with status code @code.</p>}}

{{picture 27-087-1 | Question: Why does TaskFlow set RejectionStatusCode to 429? A) 429 is faster. B) The default is 503, which wrongly suggests the server is down. C) Browsers require it. D) To trigger the lockout.}}

Here’s a 429 in full. Content type, `text/html`. And the body: TaskFlow’s page, Something went wrong, the server answered with status code 429. The rate limiter sends no body, so the status code pages middleware, from [Chapter 18](../ch18/5-friendly-error-pages.md), filled one in. It works, but it isn’t very helpful: someone who simply mistyped their password a few times deserves a clearer message. That’s independent exercise A.

### CHECKPOINT - PAUSE AND THINK

{{picture 27-088-0 | Question: Why does TaskFlow set RejectionStatusCode to 429? A) 429 is faster. B) The default is 503, which wrongly suggests the server is down. C) Browsers require it. D) To trigger the lockout. Note: 429 Too Many Requests says exactly what happened, so clients can wait and retry.}}

A checkpoint. Why does TaskFlow set the `RejectionStatusCode` to 429?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. The default is 503, Service Unavailable, which suggests the server is broken or overloaded. 429 Too Many Requests, says exactly what happened, so a client knows to wait and retry, and your monitoring doesn’t report a false outage.

</details>

### A 429 for a person, a 429 for a program

| Page: `POST /account/signin` | API: `GET /api/tasks` |
| --- | --- |
| Status code pages | `[SkipStatusCodePages]` |
| `Content-Type: text/html` | `Content-Length: 0` |
| “Something went wrong… 429” | Just the status code |
| Readable, but vague (exercise A) | A client checks for 429, waits and tries again (exercise B) |

The same limiter gives two kinds of answer, chosen by the pipeline you built in chapters 21 and 26.

Notice that the same rate limiter produces two kinds of answer. For a page, the status code pages middleware turns the bare 429 into an HTML page. Readable, but vague. For the API, `SkipStatusCodePages` leaves it bare: just the status code, which is what a program needs. The same limiter, two answers, both chosen by the pipeline you built in Chapters 21 and 26. The two independent exercises improve each one.

### Ana, with the right password, during the limit

{{picture 27-090-0 | Ana, with the right password, during the limit. Screenshot. Chromium - Ana signs in with her real password, in the same minute; TaskFlow (dev) Home About Sign in Register; Something went wrong; The server answered with status code 429. Go to my tasks or the home page. 2026 - TaskFlow - Privacy - Chapter 27}}

And an important side effect. In the same minute, Ana tried to sign in, with her correct password, from the same address. She got the same page: 429. A rate limit by IP address affects everyone behind that address: a family at home, an office, a school, a café. That’s a real trade-off. Limits that are too strict lock out real people; limits that are too loose don’t slow attackers. Five per minute is strict, and good for a demonstration. Real sites often allow more, and combine IP limits with per-account limits, like our lockout.

### CHECKPOINT - PAUSE AND THINK

{{picture 27-091-0 | Question: A school with 500 students shares one IP address. With TaskFlow's sign-in limit, what happens at 9 a.m.? A) Nothing special. B) Most students get 429: they share 5 attempts per minute. C) Each student gets 5 attempts. D) The lockout protects them.}}

A checkpoint. A school with 500 students shares one IP address. With TaskFlow’s sign-in limit, what happens at nine in the morning?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 27-091-2 | Question: A school with 500 students shares one IP address. With TaskFlow's sign-in limit, what happens at 9 a.m.? A) Nothing special. B) Most students get 429: they share 5 attempts per minute. C) Each student gets 5 attempts. D) The lockout protects them. Note: A per-IP limit is shared by everyone behind the address. Real sites set higher limits and combine several keys.}}

B. Most students get 429, because they all share five attempts per minute. That’s the trade-off you saw with Ana. For such users, real sites raise the limit, or count per account plus per address, or show a challenge instead of refusing.

</details>

### The API: 20 per 10 seconds

{{picture 27-092-0 | The API: 20 per 10 seconds. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - 25 quick GET /api/tasks from Ana's signed-in browser; $ # 25 requests, as fast as possible; 200 200 200 200 200 200 200 200 200 200 200 200 200 200 200 200 200 200 429 429 429 429 429 429 429; $ # one 429, in detail; 429; (no body); $ # wait 10.5 seconds, then GET /api/tasks again; 200}}

The API policy. I sent 25 GETs to `/api/tasks`, as fast as possible, from Ana’s signed-in browser. 18 got 200 then 429 for the rest. Why 18, not 20? Earlier in the same ten-second window, the Quick list page had been opened twice, and each time its JavaScript called the API. 18 plus two: 20 exactly. A 429 from the API: content length zero, no body. That’s Skip Status Code Pages, from the last chapter, doing its job: no HTML for programs.

Then I waited ten and a half seconds, a new window, and asked again: 200. The limit only slows a client down; it doesn’t block it forever. A well-behaved client that gets 429 waits, and tries again later. Independent exercise B tells it how long to wait.

### Where to put limits

{{picture 27-093-0 | Where to put limits. Endpoint Why; Sign in password guessing Register bulk fake accounts Password reset, emails abuse of your email sending scripts and bugs that loop; Expensive pages (reports, slowing the server for everyone search); TaskFlow; 5/min per IP; shares the sign-in policy; (not built); 20/10 per user; (none yet)}}

Where should limits go? Wherever a request is valuable to an attacker, or expensive for you. Sign in: password guessing. Register: bulk creation of fake accounts. TaskFlow shares the sign-in policy here. Password reset, and anything that sends email: otherwise your app can be used to flood someone’s inbox. TaskFlow doesn’t send email yet. APIs: scripts, and buggy clients stuck in a loop, which happen more often than attackers. And expensive pages, like reports or searches, so one user can’t slow the site down for everyone.

### What to log, for security

{{picture 27-094-0 | What to log, for security. sign-in failures and lockouts, with the user id passwords, even wrong ones 429s: which policy, how often full cookies or tokens admin actions: who changed what personal data you don't need; unexpected errors (with trace id) secrets from configuration}}

Security also needs good logs, so you notice attacks, and can investigate afterwards. Here’s what to log, and what never to log. Sign-in failures and lockouts, with the user’s id. TaskFlow’s `AccountService` already logs lockouts, as you saw in Chapter 25. Never log the password, not even a wrong one: wrong passwords are often a real password with a typo. Rejected requests: which limit, how often. A sudden rise is an early warning. Never full cookies or tokens: anyone who reads the log could reuse them. Admin actions: who changed what, and when.

But not personal data you don’t need, as you learned in Chapter 23. And unexpected errors, with the trace id, so a user’s report can be matched to the log. Never secrets from configuration: be careful when logging whole settings objects.

### The API’s layers, together

{{picture 27-095-0 | The API’s layers, together. Request Answer Layer; no sign-in cookie 401 authorization (Ch 25, 26) too many, too fast 429 rate limiter (this chapter) POST without X-CSRF-TOKEN 400 anti-forgery (Ch 26) invalid JSON or fields 400 + errors [ApiController] validation someone else's task 404 owner filter (Ch 25); stale Version 409 concurrency (Ch 24)}}

Since the API now has one more layer, here are all of its answers together, with the layer that produces each. No sign-in: 401 from authorization. Too many, too fast: 429 from the rate limiter, new in this chapter. A change without the token: 400 from anti-forgery. Invalid input: 400 with errors. Someone else’s task: 404 from the owner filter. And a stale version: 409. Six layers, six distinct answers. When a client reports a problem, the status code alone tells you which layer said no.

{{sim limits}}

