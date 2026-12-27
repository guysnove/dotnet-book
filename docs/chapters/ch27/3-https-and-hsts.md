---
chapter: 27
lesson: 3
---

# HTTPS and HSTS

### HTTP and HTTPS

| What to compare | http:// | https:// |
| --- | --- | --- |
| On the way | plain text: anyone on the network can read it | encrypted with TLS |
| Passwords and cookies | readable too | protected; required for Secure cookies |
| Changes | anyone in between can make them | are detected |
| Who answered? | no proof | a certificate proves the site’s name |

On a public café Wi-Fi, HTTP is like sending postcards. HTTPS is a sealed, signed envelope.

Next, the transport layer: how requests travel. You met HTTPS briefly in Chapter 16. Here’s why it matters for security. Plain HTTP is plain text. Anyone on the same network, say a café’s Wi-Fi, can read it, including the password Ana types, and the sign-in cookie that follows. Anyone in between can also change it. And there’s no proof that the answer came from the real site. HTTPS adds TLS encryption. Everything is encrypted on the way, changes are detected, and a certificate proves the site’s name. It’s also required for cookies marked `Secure`.

A postcard, against a sealed, signed envelope. Today, every site that has sign-in should use HTTPS, everywhere, and most hosting platforms make it free and automatic, as you’ll see in Chapter 29.

### TaskFlow’s cookies, as the browser receives them

| Cookie | Flags (real headers) | Meaning |
| --- | --- | --- |
| .AspNetCore.Antiforgery.… | path=/; samesite=strict; httponly | never sent from other sites; hidden from JS |
| .AspNetCore.Mvc.CookieTempDataProvider | path=/; samesite=lax; httponly | TempData messages |
| TaskFlow.SignIn (Ch 25) | httponly; samesite=lax | the sign-in, hidden from JS |

While we’re talking about transport, let’s look at the cookies again, because HTTPS is where one more flag comes in. These flags come from the real `Set-Cookie` headers. The anti-forgery cookie: `SameSite=Strict`, so the browser never sends it with requests started by other sites, and `HttpOnly`, so scripts can’t read it. The `TempData` cookie, which carries one-time messages: `SameSite=Lax`, and `HttpOnly`. And the sign-in cookie, from Chapter 25: `HttpOnly`, and `SameSite=Lax`.

The flag none of them shows here is `Secure`, which means: only send this cookie over HTTPS. For the sign-in cookie, ASP.NET Core sets it by default when the request itself arrived over HTTPS, and you can require it always with the cookie’s `SecurePolicy` option. In production, everything should be HTTPS anyway, which is the simplest way to get it.

### Why TaskFlow needs HTTPS: one sign-in on café Wi-Fi

1. **Ana signs in:** POST /account/signin.
2. **Over plain HTTP,** her email and password travel as text.
3. **Someone on the same Wi-Fi** reads the traffic.
4. **They have her password,** and her sign-in cookie.
5. **Over HTTPS instead,** they see only encrypted bytes.
6. **Hashing still matters:** HTTPS protects the trip, not the database.

Let’s make it concrete, with TaskFlow. Ana signs in from a café. If the connection were plain HTTP, the form’s body, with her email and password, would travel as readable text. Someone else on the same Wi-Fi, with free tools, can read that traffic. They’d have her password, and the sign-in cookie in every later request. All the careful hashing from Chapter 25 wouldn’t help: the password was stolen before it reached the server. Over HTTPS, they see only encrypted bytes.

And the reverse is true too: HTTPS protects the trip, not the database. If the database leaked, the hashing would be what protects the passwords. Different layers, different threats.

### Program.cs: UseHsts and UseHttpsRedirection

{{code 27/TaskFlow/Program.cs 105-118}}

TaskFlow has had two HTTPS lines since the project was created, in Chapter 17. Let’s finally look at them properly. `UseHttpsRedirection`: a request that arrives over HTTP is redirected to the same address over HTTPS. And `UseHsts`, but only when the environment is not Development. HSTS stands for HTTP Strict Transport Security. It’s a header that tells the browser: for this site, use HTTPS only, for the next so many seconds, even if someone types `http://`, or clicks an old HTTP link. After the first visit, the browser never even tries plain HTTP, so nobody in between gets a chance to interfere.

### Development, with the https profile

```text
$ dotnet run --launch-profile https
warn: …KestrelServer[8]
      The ASP.NET Core developer certificate is not trusted. For information about trusting
      the ASP.NET Core developer certificate, see https://aka.ms/aspnet/https-trust-dev-cert
      Hosting environment: Development
$ curl -s -D - -o /dev/null http://localhost:5135/
HTTP/1.1 307 Temporary Redirect
Content-Length: 0
Server: Kestrel
…
```

Let’s test. The https launch profile listens on two addresses: HTTPS on port 7176, and HTTP on 5135. The first line of the log is a warning: the ASP.NET Core developer certificate is not trusted. Development uses a certificate made on your own computer, and in my environment it isn’t marked as trusted. On your computer, `dotnet dev-certs https --trust` fixes that. A request to the HTTP address: 307, Temporary Redirect, with a `Location`: the same address over HTTPS. That’s `UseHttpsRedirection`.

```text
$ curl -s -k -D - -o /dev/null https://localhost:7176/
HTTP/2 200
content-type: text/html; charset=utf-8
server: Kestrel
…
(no Strict-Transport-Security header)
```

And over HTTPS: 200. `-k` tells curl to accept the untrusted development certificate. And no `Strict-Transport-Security` header, as expected: we’re in Development.

### Certificates: who says this is really TaskFlow?

> **A certificate links a site’s name to its encryption key, and is signed by an authority browsers trust.**
>
> Development: a certificate made on your computer. Production: one from a public authority, often free and automatic.

A word about certificates, since the log complained about one. HTTPS doesn’t only encrypt; it proves you’re talking to the real site. A certificate links a site’s name, like `taskflow.example`, to the key used for encryption, and it’s signed by a certificate authority, an organisation that browsers trust. In development, ASP.NET Core uses a certificate made on your own computer, which only your computer can be told to trust. In production, the certificate comes from a public authority. Today, authorities like Let’s Encrypt issue them for free, and most hosting platforms request and renew them automatically. You’ll rely on that in Chapter 29.

### Quick check

{{ask ch27-q31}}

### Surprise 1: I asked for Production, and got Development

```text
$ ASPNETCORE_ENVIRONMENT=Production dotnet run --launch-profile https
Hosting environment: Development
$ curl … https://taskflow.example:7176/
(no Strict-Transport-Security header)
```

To see HSTS, I need Production. So I set the environment variable, `ASPNETCORE_ENVIRONMENT`, to Production, and ran with the launch profile. The log said that the hosting environment was Development. Why? The launch profile, in `Properties/launchSettings.json`, contains its own value for that same variable: Development. `dotnet run` applies the profile’s variables after yours, so the profile won. No error, no warning. If you’ve ever wondered why your Production settings were ignored on your computer, this is a common reason. The fix: `dotnet run --no-launch-profile`, and give the addresses yourself with `--urls`.

### Surprise 2: no HSTS on localhost

```text
$ ASPNETCORE_ENVIRONMENT=Production dotnet run --no-launch-profile \
      --urls "https://localhost:7176;http://localhost:5135"
Hosting environment: Production
$ curl -s -k -D - -o /dev/null https://localhost:7176/
(no Strict-Transport-Security header)
$ curl -s -k -D - -o /dev/null --resolve taskflow.example:7176:127.0.0.1 \
      https://taskflow.example:7176/
strict-transport-security: max-age=2592000
```

Now it’s really in Production. A request to localhost, over HTTPS: still no `Strict-Transport-Security` header! `UseHsts` is running, so why? Because it deliberately skips localhost. Microsoft’s documentation explains: HSTS excludes localhost, and the local addresses 127.0.0.1, and its IPv6 equivalent, by default. Otherwise, a browser that visited one local app would refuse plain HTTP for every local app you ever ran, for months. To see the header, I sent the same request to a pretend name, `taskflow.example`. `--resolve` tells curl: that name means 127.0.0.1, this computer, without asking any real name server.

And there it is: `Strict-Transport-Security: max-age=2592000`, in seconds. That’s 30 days, the default. For a real site, once you’re sure HTTPS works everywhere, a year is common, set with `AddHsts` in the services.

### HSTS: be careful with the clock

- The browser remembers the rule for max-age seconds.
- So: make sure HTTPS works everywhere first.
- Start short, then increase (e.g. 1 day → 30 days → 1 year).
- Preload lists: built into browsers, very hard to undo.

HSTS is powerful because browsers remember it. That’s also its danger. The browser remembers the rule for `max-age` seconds: 30 days, by default. It can’t be cancelled from the server for those browsers until it expires. So switch it on only when HTTPS works on every page and every subdomain you include. Otherwise you can lock your own users out. A safe habit: start with a short `max-age`, check that nothing breaks, then increase it, step by step, to a year.

You may read about HSTS preload lists, built into browsers themselves. They protect even the very first visit, but leaving them takes months. Not for a course project.

### Quick check

{{ask ch27-q32}}
