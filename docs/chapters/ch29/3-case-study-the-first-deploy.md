---
chapter: 29
lesson: 3
---

# Case study: the first deploy

### Case study: TaskFlow from Chapter 28, deployed

{{picture 29-051-0 | Case study: TaskFlow from Chapter 28, deployed. Published - Production - ASPNETCORE_HTTPS_PORT=443 - behind the proxy Thirty tests green. Let's see what a real deployment shows.}}

Now the case study. I took TaskFlow exactly as it was at the end of Chapter 28, all 30 tests green, published it, and ran it as a server would: Production, listening on 127.0.0.1 port 5000, with HTTPS port 443 behind the proxy. Remember: none of the earlier chapters ran TaskFlow this way. Development, dotnet run, and a browser talking directly to Kestrel. Let’s see what happens.

### Problem 1: everything redirects

{{picture 29-052-0 | Problem 1: everything redirects. Real output - NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow (Chapter 28), Production, ASPNETCORE_HTTPS_PORT=443 $ curl -s -D - -o /dev/null http://127.0.0.1:8080/ # through the proxy HTTP/1.1 307 Temporary Redirect Location: https://127.0.0.1/ $ curl -s -D - -o /dev/null http://127.0.0.1:8080/health HTTP/1.1 307 Temporary Redirect Location: https://127.0.0.1/health}}

Problem one. The home page, through the proxy: three 07, Temporary Redirect, to https:// 127.0.0.1. Use Https Redirection saw a plain HTTP request, the one from the proxy, and redirected it to HTTPS. But the client did use HTTPS, to reach the proxy. In a real setup, the browser would follow the redirect, back to the proxy, over HTTPS, the proxy would pass it on over HTTP again, and TaskFlow would redirect again. Round and round: browsers call it too many redirects.

And look at the health check: three 07 as well. A hosting platform checking health would decide the app is broken, and might keep restarting it.

### The redirect loop, step by step

{{picture 29-053-0 | The redirect loop, step by step. TaskFlow: 'this is HTTP' 307 > https://... 'Too many redirects' the browser gives up}}

Let’s follow the loop, as a real browser would experience it. The browser asks the proxy, over HTTPS. The proxy passes it on to TaskFlow, over plain HTTP. TaskFlow sees HTTP, and answers: go to the HTTPS address. Three 07. The browser follows, to the same HTTPS address it already used. And gets the same answer, again and again. Until it gives up, with an error page: too many redirects. A classic first-deployment problem, with a one-line cause.

### Problem 2: the first user gets sample data

{{picture 29-054-0 | Problem 2: the first user gets sample data. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow (Chapter 28), Production - registering the first account $ # register owner@example.com, then GET /tasks register: 302 > /tasks /tasks: 200 task titles on the page: Write report, Call supplier, Renew Licence, Plan team Lunch $ # the log First user 1 adopted 4 tasks and 2 projects}}

Problem two. To look further, I ran it without the HTTPS port, so it stopped redirecting. Then I registered the first real account: `owner@example.com`. Registered, redirected to the task list. And the list contains: write report, call supplier, renew licence, plan team lunch. The sample tasks. The log explains: first user one adopted four tasks and two projects. `SampleData.PrepareAsync` adds samples to any empty database, in any environment. And Chapter 25’s adoption rule, meant for tasks created before accounts existed, gave them to the first user.

{{picture 29-055-0 | Problem 2: the first user gets sample data. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow (Chapter 28), Production - registering the first account $ sqlite3 taskflow.db 'SELECT Id, Title, UserId FROM Tasks;' $----$------ 2-2-2 $25 H+ | Id | Title | UserId | $-- 2-4-7 7-5 2-2 $55 -4+ | 1 | Renew Licence | 1 | | 2 | Plan team lunch | 1 | | 3 | Write report | 1 | | 4 | Call supplier | 1 | $----4$-------- …}}

{{picture 29-055-1 | CHECKPOINT - PAUSE AND THINK. The thirty tests passed. Why didn't they catch the sample-data problem? They run in Development, where samples A) The tests were wrong cs ] are expected rc) Sample data can't be tested D xUnit skips data}}

The database confirms it: four sample tasks, all owned by user one, the company’s new administrator. Embarrassing, and in a real product, confusing. Sample data belongs in Development only.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-056-0 | CHECKPOINT - PAUSE AND THINK. The thirty tests passed. Why didn't they catch the sample-data problem? They run in Development, where samples A) The tests were wrong bs ) are expected rc) Sample data can't be tested D xUnit skips data Tests verify what they're told to; none checked Production behaviour.}}

A checkpoint. All 30 tests passed. Why didn’t they catch the sample-data problem?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 29-056-1 | CHECKPOINT - PAUSE AND THINK. Which line made the samples land in the first user's account? Chapter 25's adoption rule: the first user A) The migration bs ] adopts tasks that belong to nobody rc) The rate limiter D The proxy}}

B. The integration tests run in Development, where samples are expected. Nothing tested Production’s behaviour. A test that starts the factory with the Production environment, registers a user, and expects an empty list, would have caught it. That’s a good exercise.

{{picture 29-057-1 | CHECKPOINT - PAUSE AND THINK. Which line made the samples land in the first user's account? A) The migration Cs ) Chapter 25's adoption rule: the first user adopts tasks that belong to nobody rc) The rate limiter D The proxy Two reasonable features combined into a bad surprise.}}

A checkpoint. Which piece of TaskFlow put the samples into the first user’s account? B. Chapter 25’s adoption rule: the first user adopts tasks that belong to nobody. Sample data plus adoption, two reasonable features, combined into a bad surprise. Many real bugs are like that.

</details>

### Problem 3: one person’s sign-in attempts block everyone

{{picture 29-058-0 | Problem 3: one person’s sign-in attempts block everyone. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow (Chapter 28) - two clients: 127.0.0.3 and 127.0.0.4 $ for i in 1 2 3 4 5; do curl --interface 127.0.0.3 -X POST ../account/signin; done curl --interface 127.0.0.4 -X POST ../account/signin 127.0.0.3: 400 127.0.0.3: 400 127.0.0.3: 400 127.0.0.3: 400 127.0.0.3: 429 127.0.0.4: 429}}

Problem three. Two different clients, with different addresses: 127.0.0.3, and dot four. On Linux, curl `--interface` can send from any of those local addresses. Client three sends five sign-in attempts. Then client four sends one. Client three: 400 four times, refused for having no token, and then 429 too many. The registration a moment earlier used one permit. And client four, who has done nothing wrong: 429. Why? The rate limiter from Chapter 27 counts per IP address, and every request reached TaskFlow from the same address: the proxy’s.

One counter for the whole world. On a real site, one attacker, or one confused user, would lock everybody out of the sign-in page. You saw that warning in Chapter 27; here it is, for real.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-059-0 | CHECKPOINT - PAUSE AND THINK. Without forwarded headers, how many sign-in rate-limit counters did TaskFlow have? A) One per user rB One per client address rc) One: the proxy's address D None}}

A checkpoint. Without forwarded headers, how many sign-in counters did TaskFlow really have?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 29-059-2 | CHECKPOINT - PAUSE AND THINK. Without forwarded headers, how many sign-in rate-limit counters did TaskFlow have? A) One per user rB One per client address Every request came from the proxy, so every client shared one partition.}}

C. One: the proxy’s address. Every client shared it. The limit that protected individual users in Chapter 27 became a switch that any single client could flip for everyone.

</details>

### The proxy’s own log

{{picture 29-060-0 | The proxy’s own log. Real output - proxy.py, while TaskFlow (Chapter 28) ran behind it $ # every request the proxy passed on: client address, request, status proxy: 127.0.0.1 'GET / HTTP/1.1' 307 - proxy: 127.0.0.1 'GET /health HTTP/1.1' 307 - proxy: 127.0.0.1 'GET /account/register HTTP/1.1' 200 - proxy: 127.0.0.1 'POST /account/register HTTP/1.1' 302 - proxy: 127.0.0.1 'GET /tasks HTTP/1.1' 200 - proxy: 127.0.0.3 '…}}

Here’s the proxy’s own log for the whole case study: the client’s address, the request, and TaskFlow’s answer. The two 307s. The registration and the task list. Then client three’s five attempts, and client four’s single one, already 429. Notice something: the proxy knows the real addresses, 127.0.0.3 and dot four. TaskFlow didn’t, because nobody told it how to read them. The information was in the X Forwarded For header all along. The fix is about trusting that header, carefully.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-061-0 | CHECKPOINT - PAUSE AND THINK. The proxy's log shows client addresses .3 and .4. Why did TaskFlow treat them as one client? TaskFlow only saw the proxy's connection A) They were the same person bs ] 127.0.0.1, and ignored X-Forwarded-For @ The log was wrong D curl hid them}}

A checkpoint. The proxy’s log shows two different client addresses. Why did TaskFlow treat them as one?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 29-061-2 | CHECKPOINT - PAUSE AND THINK. The proxy's log shows client addresses .3 and .4. Why did TaskFlow treat them as one client? TaskFlow only saw the proxy's connection, A) They were the same person Cs ) 127.0.0.1, and ignored X-Forwarded-For rc) The log was wrong D curl hid them Without the middleware, the header is just text nobody reads.}}

B. TaskFlow only looked at its own connection, which came from the proxy, 127.0.0.1. The X Forwarded For header was there, but without the middleware, it was just text that nobody read.

</details>

## The fixes {: data-t="2794" }

### Fix 1: forwarded headers

{{code 29/TaskFlow/Program.cs 92-98}}

Problems one and three have the same cause: TaskFlow believes the proxy’s request is the real one. The fix: the `ForwardedHeaders` middleware, which reads the X Forwarded headers, and puts their values where the rest of the app looks: the client’s address, and the request’s scheme. Configure `ForwardedHeadersOptions`: read `XForwardedFor`, and `XForwardedProto`. And a crucial safety rule, in the comment: only trust these headers from known proxies. Anyone can send a header called `XForwardedFor`. If TaskFlow trusted it from anyone, an attacker could pretend to be a different address on every request, and walk straight past the rate limit. By default, ASP.NET Core trusts only proxies on the same machine. If your proxy is elsewhere, add its address to Known Proxies, or its network to Known Networks.

### Trusting a proxy that isn’t on the same machine

{{picture 29-063-0 | Trusting a proxy that isn’t on the same machine. Setting Example When KnownProxies options.KnownProxies.Add(IPAddress.Parse('10.0.0.5')) one fixed proxy address cloud load balancers with KnownNetworks a whole private network, e.g. 10.0.0.0/8 changing addresses how many proxies to walk ForwardLimit 1 by default back through check the platform's Platform helpers some hosts set this up for you documentation}}

On a real platform, the proxy is often on another machine. Then you tell the middleware which ones to trust. `KnownProxies`: a list of exact proxy addresses. `KnownNetworks`: whole address ranges, for load balancers whose addresses change. `ForwardLimit`: how many proxies to walk back through in the list. One, by default. And some platforms set this up for you, or document exactly what to configure. Always test it the way we did: check the client address and the scheme the app really sees.

### What changed in TaskFlow in this chapter

{{picture 29-064-0 | What changed in TaskFlow in this chapter. File Change Why Configure<ForwardedHeadersOptions>, Program.cs UseForwardedHeaders() behind a proxy AddDataProtection().SetApplicationName, Program.cs PersistKeysToFileSystem keys survive restarts no samples in Data/SampleData.cs addSamples parameter Production appsettings.Production.json (new) readable production JSON logs; EF at Warning logs Deploy/ (new) proxy.py, Dockerfi…}}

Here’s everything that changed in TaskFlow in this chapter. `Program.cs`: `ForwardedHeaders`, configured, and first in the pipeline. `Program.cs`: `dataProtection`, with an application name, and an optional keys folder. Sample data: only when asked, which means only in Development. A new Production settings file. And a new Deploy folder, with the experiment proxy and three example files. About 40 lines in total. The 30 tests still pass, as the capture confirmed.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-065-0 | CHECKPOINT - PAUSE AND THINK. An attacker on the internet sends X-Forwarded-For: 1.2.3.4 directly to your proxy. What does TaskFlow use as their address? The attacker's real address, appended by @ 1.2.3.4 Cs ) the proxy and read from the right © 1270.0. D Nothing Only entries added by trusted proxies are believed.}}

A checkpoint. An attacker sends `XForwardedFor` 1234, to your proxy. What address does TaskFlow use for them?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Their real address. A real proxy appends the address it actually saw, and the middleware reads from the right, believing only entries added by trusted proxies. The fake 1234, at the start of the list, is ignored.

</details>

### ...first in the pipeline, and samples only in Development

{{code 29/TaskFlow/Program.cs 117-126}}

{{picture 29-066-1 | CHECKPOINT - PAUSE AND THINK. What would happen if UseForwardedHeaders were placed AFTER UseHttpsRedirection? The redirection would still see HTTP and A) Nothing different redirect: the loop returns rc) The app wouldn't start © only HsTs would break}}

`UseForwardedHeaders` goes first in the pipeline, before anything that looks at the scheme or the address: the HTTPS redirection, the security headers, the rate limiter, and HSTS. And fix two, for the sample data: `PrepareAsync` gets a new parameter, add samples, which is true only when the environment is Development. Migrations still run in every environment; samples don’t.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-067-0 | CHECKPOINT - PAUSE AND THINK. What would happen if UseForwardedHeaders were placed AFTER UseHttpsRedirection? A) Nothing different rc) The app wouldn't start © only HsTs would break Middleware only sees what earlier middleware already changed.}}

A checkpoint. What would happen if `UseForwardedHeaders` came after `UseHttpsRedirection`?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. The redirection middleware would run first, still see plain HTTP, and redirect: the loop would be back. Middleware order, from Chapter 20, matters here more than anywhere.

</details>

### After: the same experiments

{{picture 29-068-0 | After: the same experiments. @ @@ Realoutput - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow (Chapter 29), Production, ASPNETCORE_HTTPS_PORT=443 $ curl .. http://127.0.0.1:8080/ # through the proxy HTTP/1.1 200 OK $ curl .. http://127.0.0.1:8080/health HTTP/1.1 200 OK $ curl .. -H 'Host: taskflow.example' http://127.0.0.1:8080/ HTTP/1.1 200 OK Strict-Transport-Security: max-age=2592000 $ curl .. http://127.0.0.1:500…}}

This chapter’s TaskFlow, the same settings, the same experiments. Through the proxy: 200 OK. The middleware read `XForwardedProto`: https, so the request counts as HTTPS, and there’s nothing to redirect. The health check: 200. With a real-looking host name, `taskflow.example`: 200 and now Strict Transport Security appears too, because the app finally knows the client used HTTPS. Remember from Chapter 27: HSTS is only sent over HTTPS, and never for localhost. And directly to port 5000, bypassing the proxy: still three 07. No forwarded headers, so plain HTTP is redirected, which is right. In production, only the proxy should be able to reach that port anyway.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-069-0 | CHECKPOINT - PAUSE AND THINK. Through the proxy the home page is 200, but directly on port 5000 it's still 307. Is that a bug? No: direct requests have no forwarded © Yes: both should be 200 bs headers, so they really are plain HTTP rc) Yes: the proxy is broken D No: port 5000 is special}}

A checkpoint. Through the proxy, the home page answers 200, but directly on port 5000 it’s still three 07. Is that a bug?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 29-069-2 | CHECKPOINT - PAUSE AND THINK. Through the proxy the home page is 200, but directly on port 5000 it's still 307. Is that a bug? No: direct requests have no forwarded © Yes: both should be 200 Cs ) headers, so they really are plain HTTP rc) Yes: the proxy is broken D No: port 5000 is special And in production only the proxy should reach port 5000 anyway.}}

B. No. A direct request has no forwarded headers, so it really is plain HTTP, and redirecting it is correct. In production, only the proxy can reach that port anyway, because the app listens on 127.0.0.1.

</details>

### After: separate limits, and an empty start

{{picture 29-070-0 | After: separate limits, and an empty start. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow (Chapter 29), Production $ # client 127.0.0.3 x 5, then 127.0.0.4 127.0.0.3: 400 127.0.0.3: 400 127.0.0.3: 400 127.0.0.3: 400 127.0.0.3: 400 127.0.0.4: 400}}

The rate limit: client three, five attempts, all 400 so within its own five permits. And client four: 400 too, not 429. Each client has its own counter again, because the limiter sees the real addresses, from `XForwardedFor`.

{{picture 29-071-0 | After: separate limits, and an empty start. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow (Chapter 29), Production $ sqlite3 taskflow.db 'SELECT count(*) AS Tasks FROM Tasks; SELECT Id, Email, IsAdmin FROM Users;' t-------4+ | Tasks I to------4+ a) I to------4+ nr eer | Id | Email | IsAdmin I nr eer | 1 I owner@example.com | 1 | Dn er ee}}

And the database after registering the first user: zero tasks, and one user, the administrator. A clean start. Three problems, about 15 lines of code. And notice what found them: not the tests, which all passed, but running the app the way production runs it. That’s why teams test in a staging environment that mirrors production before going live.

### What the case study teaches

{{picture 29-072-0 | What the case study teaches. Run it the way production runs it, before going live Behind a proxy, the app must be told the truth Development conveniences must be switched off on purpose Green tests aren't the whole story}}

Four lessons from the case study. Run the app the way production runs it, before real users do: published, in Production, behind the same kind of proxy. Behind a proxy, the app must be told the truth about the client, with `ForwardedHeaders`, from trusted proxies only. Development conveniences, like sample data, must be switched off on purpose. And green tests aren’t the whole story. They tested Development. A staging environment, a copy of production, is where problems like these are meant to be found.

### The case study, before and after

{{picture 29-073-0 | The case study, before and after. Check (behind the proxy) Chapter 28's TaskFlow Chapter 29's TaskFlow GET / 307 > https://... 200 GET /health 307 200 HSTS for taskflow.example never reached max-age=2592000 client .4 after client .3's 5 attempts 429 400 (own counter) First user's tasks 4 samples adopted none}}

The whole case study, side by side, every value from a real run. The home page: a redirect, then 200. The health check: a redirect, then 200. HSTS: never reached, then sent, for 30 days. A second client after the first one’s attempts: blocked, then independent. And the first user’s tasks: four samples, then none. Five rows, three small fixes.
