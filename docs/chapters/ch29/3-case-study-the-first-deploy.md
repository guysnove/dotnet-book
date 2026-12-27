---
chapter: 29
lesson: 3
---

# Case study: the first deploy

### Case study: TaskFlow from Chapter 28, deployed

> **Published, in Production, with `ASPNETCORE_HTTPS_PORT=443`, behind the proxy**
>
> Thirty tests green. Let’s see what a real deployment shows.

Now the case study. I took TaskFlow exactly as it was at the end of Chapter 28, all 30 tests green, published it, and ran it as a server would: Production, listening on 127.0.0.1 port 5000, with HTTPS port 443 behind the proxy. Remember: none of the earlier chapters ran TaskFlow this way. Development, `dotnet run`, and a browser talking directly to Kestrel. Let’s see what happens.

### Problem 1: everything redirects

```text
$ curl -s -D - -o /dev/null http://127.0.0.1:8080/          # through the proxy
HTTP/1.1 307 Temporary Redirect
Location: https://127.0.0.1/
$ curl -s -D - -o /dev/null http://127.0.0.1:8080/health
HTTP/1.1 307 Temporary Redirect
Location: https://127.0.0.1/health
```

Problem one. The home page, through the proxy: 307, Temporary Redirect, to `https://127.0.0.1`. `UseHttpsRedirection` saw a plain HTTP request, the one from the proxy, and redirected it to HTTPS. But the client did use HTTPS, to reach the proxy. In a real setup, the browser would follow the redirect, back to the proxy, over HTTPS, the proxy would pass it on over HTTP again, and TaskFlow would redirect again. Round and round: browsers call it too many redirects.

And look at the health check: 307 as well. A hosting platform checking health would decide the app is broken, and might keep restarting it.

### The redirect loop, step by step

1. **Browser → proxy:** https://taskflow.example/
2. **Proxy → TaskFlow:** http://127.0.0.1:5000/
3. **TaskFlow: “this is HTTP”.** 307 → https://…
4. **The browser follows:** https://taskflow.example/ again.
5. **…and again:** the same answer, every time.
6. **“Too many redirects”:** the browser gives up.

Let’s follow the loop, as a real browser would experience it. The browser asks the proxy, over HTTPS. The proxy passes it on to TaskFlow, over plain HTTP. TaskFlow sees HTTP, and answers: go to the HTTPS address. 307. The browser follows, to the same HTTPS address it already used. And gets the same answer, again and again. Until it gives up, with an error page: too many redirects. A classic first-deployment problem, with a one-line cause.

### Problem 2: the first user gets sample data

```text
# register owner@example.com, then GET /tasks
register: 302 → /tasks
/tasks: 200
task titles on the page: Write report, Call supplier, Renew licence, Plan team lunch
# the log
First user 1 adopted 4 tasks and 2 projects
```

Problem two. To look further, I ran it without the HTTPS port, so it stopped redirecting. Then I registered the first real account: `owner@example.com`. Registered, redirected to the task list. And the list contains “Write report”, “Call supplier”, “Renew licence”, and “Plan team lunch”. The sample tasks. The log explains it: user 1, the first user, adopted four tasks and two projects. `SampleData.PrepareAsync` adds samples to any empty database, in any environment. And Chapter 25’s adoption rule, meant for tasks created before accounts existed, gave them to the first user.

```text
$ sqlite3 taskflow.db "SELECT Id, Title, UserId FROM Tasks;"
+----+-----------------+--------+
| Id |      Title      | UserId |
+----+-----------------+--------+
| 1  | Renew licence   | 1      |
| 2  | Plan team lunch | 1      |
| 3  | Write report    | 1      |
| 4  | Call supplier   | 1      |
+----+-----------------+--------+
```

The database confirms it: four sample tasks, all owned by user one, the company’s new administrator. Embarrassing, and in a real product, confusing. Sample data belongs in Development only.

### Quick check

{{ask ch29-q31}}

{{ask ch29-adopted}}

### Problem 3: one person’s sign-in attempts block everyone

```text
$ for i in 1 2 3 4 5; do curl --interface 127.0.0.3 -X POST …/account/signin; done
$ curl --interface 127.0.0.4 -X POST …/account/signin
127.0.0.3: 400
127.0.0.3: 400
127.0.0.3: 400
127.0.0.3: 400
127.0.0.3: 429
127.0.0.4: 429
```

Problem three. Two different clients, with different addresses: `127.0.0.3` and `127.0.0.4`. On Linux, `curl --interface` can send from any of those local addresses. Client three sends five sign-in attempts. Then client four sends one. Client three: 400 four times, refused for having no token, and then 429, too many requests. The registration a moment earlier used one permit. And client four, who has done nothing wrong: 429. Why? The rate limiter from Chapter 27 counts per IP address, and every request reached TaskFlow from the same address: the proxy’s.

One counter for the whole world. On a real site, one attacker, or one confused user, would lock everybody out of the sign-in page. You saw that warning in Chapter 27; here it is, for real.

### Quick check

{{ask ch29-q32}}

### The proxy’s own log

```text
# every request the proxy passed on: client address, request, status
proxy: 127.0.0.1 "GET / HTTP/1.1" 307 -
proxy: 127.0.0.1 "GET /health HTTP/1.1" 307 -
proxy: 127.0.0.1 "GET /account/register HTTP/1.1" 200 -
proxy: 127.0.0.1 "POST /account/register HTTP/1.1" 302 -
proxy: 127.0.0.1 "GET /tasks HTTP/1.1" 200 -
proxy: 127.0.0.3 "POST /account/signin HTTP/1.1" 400 -
proxy: 127.0.0.3 "POST /account/signin HTTP/1.1" 400 -
proxy: 127.0.0.3 "POST /account/signin HTTP/1.1" 400 -
proxy: 127.0.0.3 "POST /account/signin HTTP/1.1" 400 -
proxy: 127.0.0.3 "POST /account/signin HTTP/1.1" 429 -
proxy: 127.0.0.4 "POST /account/signin HTTP/1.1" 429 -
proxy: 127.0.0.1 "GET /account/signin HTTP/1.1" 200 -
```

Here’s the proxy’s own log for the whole case study: the client’s address, the request, and TaskFlow’s answer. The two 307s. The registration and the task list. Then client three’s five attempts, and client four’s single one, already 429. Notice something: the proxy knows the real addresses, `127.0.0.3` and `127.0.0.4`. TaskFlow didn’t, because nobody told it how to read them. The information was in the `X-Forwarded-For` header all along. The fix is about trusting that header, carefully.

### Quick check

{{ask ch29-q33}}

## The fixes {: data-t="2794" }

### Fix 1: forwarded headers

{{code 29/TaskFlow/Program.cs 92-98}}

Problems one and three have the same cause: TaskFlow believes the proxy’s request is the real one. The fix: the forwarded headers middleware, which reads the `X-Forwarded-…` headers, and puts their values where the rest of the app looks: the client’s address, and the request’s scheme. Configure `ForwardedHeadersOptions`: read `XForwardedFor`, and `XForwardedProto`. And a crucial safety rule, in the comment: only trust these headers from known proxies. Anyone can send a header called `X-Forwarded-For`. If TaskFlow trusted it from anyone, an attacker could pretend to be a different address on every request, and walk straight past the rate limit. By default, ASP.NET Core trusts only proxies on the same machine. If your proxy is elsewhere, add its address to `KnownProxies`, or its network to the list of known networks.

### Trusting a proxy that isn’t on the same machine

| Setting | Example | When |
| --- | --- | --- |
| KnownProxies | `options.KnownProxies.Add(IPAddress.Parse("10.0.0.5"))` | one fixed proxy address |
| KnownIPNetworks | a whole private network, e.g. 10.0.0.0/8 | cloud load balancers with changing addresses |
| ForwardLimit | 1 by default | how many proxies to walk back through |
| Platform helpers | some hosts set this up for you | check the platform’s documentation |

On a real platform, the proxy is often on another machine. Then you tell the middleware which ones to trust. `KnownProxies`: a list of exact proxy addresses. `KnownIPNetworks`: whole address ranges, for load balancers whose addresses change. `ForwardLimit`: how many proxies to walk back through in the list. One, by default. And some platforms set this up for you, or document exactly what to configure. Always test it the way we did: check the client address and the scheme the app really sees.

[Write it here and check it](practice.md#client-address){ .btn }

### What changed in TaskFlow in this chapter

| File | Change | Why |
| --- | --- | --- |
| Program.cs | `Configure<ForwardedHeadersOptions>`, `UseForwardedHeaders()` | behind a proxy |
| Program.cs | `AddDataProtection().SetApplicationName`, `PersistKeysToFileSystem` | keys survive restarts |
| Data/SampleData.cs | addSamples parameter | no samples in Production |
| appsettings.Production.json (new) | JSON logs; EF at Warning | readable production logs |
| Deploy/ (new) | proxy.py, Dockerfile, service, nginx | deployment files |

Here’s everything that changed in TaskFlow in this chapter. `Program.cs`: forwarded headers, configured, and first in the pipeline. `Program.cs`: data protection, with an application name, and an optional keys folder. Sample data: only when asked, which means only in Development. A new Production settings file. And a new `Deploy` folder, with the experiment proxy and three example files. About 40 lines in total. The 30 tests still pass, as a test run confirmed.

### Quick check

{{ask ch29-q34}}

### ...first in the pipeline, and samples only in Development

{{code 29/TaskFlow/Program.cs 117-126}}

`UseForwardedHeaders` goes first in the pipeline, before anything that looks at the scheme or the address: the HTTPS redirection, the security headers, the rate limiter, and HSTS. And fix two, for the sample data: `PrepareAsync` gets a new parameter, add samples, which is true only when the environment is Development. Migrations still run in every environment; samples don’t.

### Quick check

{{ask ch29-q35}}

### After: the same experiments

```text
$ curl … http://127.0.0.1:8080/            # through the proxy
HTTP/1.1 200 OK
$ curl … http://127.0.0.1:8080/health
HTTP/1.1 200 OK
$ curl … -H "Host: taskflow.example" http://127.0.0.1:8080/
HTTP/1.1 200 OK
Strict-Transport-Security: max-age=2592000
$ curl … http://127.0.0.1:5000/            # directly, bypassing the proxy
HTTP/1.1 307 Temporary Redirect
Location: https://127.0.0.1/
```

This chapter’s TaskFlow, the same settings, the same experiments. Through the proxy: 200 OK. The middleware read `X-Forwarded-Proto: https`, so the request counts as HTTPS, and there’s nothing to redirect. The health check: 200. With a real-looking host name, `taskflow.example`: 200, and now `Strict-Transport-Security` appears too, because the app finally knows the client used HTTPS. Remember from Chapter 27: HSTS is only sent over HTTPS, and never for localhost. And directly to port 5000, bypassing the proxy: still 307. No forwarded headers, so plain HTTP is redirected, which is right. In production, only the proxy should be able to reach that port anyway.

### Quick check

{{ask ch29-q36}}

### After: separate limits, and an empty start

```text
# client 127.0.0.3 × 5, then 127.0.0.4
127.0.0.3: 400
127.0.0.3: 400
127.0.0.3: 400
127.0.0.3: 400
127.0.0.3: 400
127.0.0.4: 400
```

The rate limit: client three, five attempts, all 400, so within its own five permits. And client four: 400 too, not 429. Each client has its own counter again, because the limiter sees the real addresses, from `X-Forwarded-For`.

```text
$ sqlite3 taskflow.db "SELECT count(*) AS Tasks FROM Tasks; SELECT Id, Email, IsAdmin FROM Users;"
+-------+
| Tasks |
+-------+
| 0     |
+-------+
+----+-------------------+---------+
| Id |       Email       | IsAdmin |
+----+-------------------+---------+
| 1  | owner@example.com | 1       |
+----+-------------------+---------+
```

And the database after registering the first user: zero tasks, and one user, the administrator. A clean start. Three problems, about 15 lines of code. And notice what found them: not the tests, which all passed, but running the app the way production runs it. That’s why teams test in a staging environment that mirrors production before going live.

### What the case study teaches

- Run it the way production runs it, before going live.
- Behind a proxy, the app must be told the truth.
- Development conveniences must be switched off on purpose.
- Green tests aren’t the whole story.

Four lessons from the case study. Run the app the way production runs it, before real users do: published, in Production, behind the same kind of proxy. Behind a proxy, the app must be told the truth about the client, with forwarded headers, from trusted proxies only. Development conveniences, like sample data, must be switched off on purpose. And green tests aren’t the whole story. They tested Development. A staging environment, a copy of production, is where problems like these are meant to be found.

### The case study, before and after

| Check (behind the proxy) | Chapter 28’s TaskFlow | Chapter 29’s TaskFlow |
| --- | --- | --- |
| GET / | 307 → https://… | 200 |
| GET /health | 307 | 200 |
| HSTS for taskflow.example | never reached | max-age=2592000 |
| Client .4 after client .3’s 5 attempts | 429 | 400 (own counter) |
| First user’s tasks | 4 samples adopted | none |

The whole case study, side by side, every value from a real run. The home page: a redirect, then 200. The health check: a redirect, then 200. HSTS: never reached, then sent, for 30 days. A second client after the first one’s attempts: blocked, then independent. And the first user’s tasks: four samples, then none. Five rows, three small fixes.
