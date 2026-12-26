---
chapter: 27
---

# Quiz and summary for chapter 27

## Quiz

{{quiz}}

## What to remember

### A security review of TaskFlow

| Check | Status | Evidence |
| --- | --- | --- |
| Passwords: salted, slow hashes; lockout | ✓ | Ch 25: PasswordLab, lockout test |
| Every page needs sign-in; owner filters | ✓ | Ch 25: Ben gets 404 |
| CSRF tokens on forms and API | ✓ | Ch 19, 26: 400 without token |
| SQL only through EF (parameters) | ✓ | this chapter: @Trim in the log |
| No Html.Raw; JS uses textContent | ✓ | this chapter: grep, Ben’s name as text |
| Security headers + CSP | ✓ | this chapter: headers, blocked handler |
| HTTPS redirect; HSTS in Production | ✓ | this chapter: 307, max-age |
| Rate limits on sign-in and API | ✓ | this chapter: 429 |
| Secrets outside the code | ready | user secrets set up; none needed yet |
| Automated tests for all of this | ✗ | next chapter |

Here’s a security review of TaskFlow, as it stands, with the evidence for each line, all from real tests in this course. Passwords: salted, slow hashes, and lockout. Tested in Chapter 25. Sign-in for every page, and owner filters. Ben got 404. Anti-forgery tokens on forms and the API: 400 without one. SQL only through EF Core, with parameters. You saw at Trim in the log. No `Html.Raw`, and text content in JavaScript. The search found none, and Ben’s name appeared as text. Security headers, and the Content Security Policy, which blocked the handler. HTTPS redirection, and HSTS in production. Rate limits, with real 420 nines. Secrets: ready. User secrets are set up, though TaskFlow doesn’t need any yet.

And the one cross: automated tests. Every check here was done by hand, or by a script. If someone breaks one next month, nobody will notice until it’s too late. That’s the next chapter.

### What ASP.NET Core does for you by default

| Protection | On by default? | In TaskFlow |
| --- | --- | --- |
| HTML encoding in Razor | yes | everywhere (no Html.Raw) |
| Anti-forgery tokens in forms | yes (tag helper + validation) | forms and the API |
| Parameters in EF Core LINQ | yes | every query |
| Encrypted, signed cookies | yes | sign-in, TempData, anti-forgery |
| HTTPS redirect, HSTS | in the template | since the project was created |
| CSP and other headers | no | added in this chapter |
| Rate limiting | no | added in this chapter |

It’s worth knowing which protections the framework gives you for free, and which you must add yourself. HTML encoding in Razor: on by default. Anti-forgery tokens in forms: added by the form tag helper, and checked when you ask, as TaskFlow does. Parameters in every LINQ query: on by default. Cookies: encrypted and signed by ASP.NET Core’s data protection system, so nobody can read or change them. You saw a changed cookie rejected in Chapter 25. HTTPS redirection and HSTS: included in the project template.

A Content Security Policy and the other headers: not on by default. You added them in this chapter. And rate limiting: also not on by default. The defaults are good, but not complete. The gaps are exactly what this chapter filled.

### Every real attack in this course, and what stopped it

| Attack (real test) | Stopped by |
| --- | --- |
| Ben opens /tasks/1 (Ch 25) | owner filter: 404 |
| Forged form posts (Ch 19, 26) | anti-forgery token: 400 |
| Extra JSON fields: userId, done (Ch 26) | input model: ignored |
| `' OR 1=1 --` in a search (this chapter) | parameters: 0 rows |
| HTML in a display name (this chapter) | encoding; and CSP if encoding fails |
| Rapid sign-in attempts (this chapter) | rate limiter: 429; lockout |

To close the loop, here’s every attack you’ve seen tried against TaskFlow in this course, and what stopped it. Ben opening Ana’s task: the owner filter, 404. Forged form posts: the anti-forgery token, 400. Extra JSON fields: the input model, which ignored them. SQL injection in a search: parameters, zero rows. HTML in a display name: encoding, and the policy when encoding was switched off. And rapid sign-in attempts: the rate limiter, and the lockout. Six attacks, six defences, every one tested for real. Next, we’ll make those tests automatic.

### What you learned in this chapter

- Defence in depth: several independent layers, each tested.
- Injection: never glue input into SQL; parameters, LINQ, `FromSql` (not `FromSqlRaw` + strings).
- XSS: Razor encodes; `Html.Raw` and `innerHTML` switch it off.
- Security headers: CSP (`script-src 'self'` blocks inline code), nosniff, Referrer-Policy, Permissions-Policy.
- HTTPS redirection; HSTS in Production, skipped for localhost.
- Rate limiting: 429, shared counters, real trade-offs.
- Secrets: user secrets in development, environment variables on servers; check packages.

Let’s summarise. Defence in depth: several independent layers, each one tested, because each one can fail. Injection: never glue input into SQL. Use parameters, LINQ, or From Sql, not From Sql Raw with strings. Cross-site scripting: Razor encodes for you. `Html.Raw` and `innerHTML` switch that off. Security headers: a Content Security Policy, which blocked the case study’s attack, plus nosniff, referrer policy and permissions policy. HTTPS redirection everywhere, and HSTS in Production, which skips localhost on purpose. Rate limiting, with 429, shared counters, and real trade-offs. And secrets: user secrets while developing, environment variables on servers. And check your packages for known problems.

### Key terms from this chapter

| Term | In one sentence |
| --- | --- |
| Injection | data that becomes code, because it was glued into a command |
| Parameter | a value sent separately from the command, so it stays data |
| XSS | an attacker’s script running in someone else’s browser, on your site |
| Encoding | replacing special characters so text stays text |
| CSP | a header listing where scripts, styles and more may come from |
| HSTS | a header telling browsers: HTTPS only, for a while |
| Rate limiting | refusing requests that arrive too fast: 429 |
| User secrets | development secrets kept outside the project folder |

And the key terms, one sentence each. Injection: data that becomes code, because it was glued into a command. A parameter: a value sent separately from the command, so it stays data. XSS: an attacker’s script running in someone else’s browser, on your site. Encoding: replacing special characters, so text stays text. CSP: a header listing where scripts, styles and more may come from. HSTS: a header that tells browsers to use HTTPS only, for a while. Rate limiting: refusing requests that arrive too fast, with 429.

And user secrets: development secrets, kept outside the project folder. If you can explain each one to a friend, you’ve understood this chapter.

### A security mindset

- Every input is untrusted: forms, addresses, JSON, cookies, headers.
- Encode on output; parameterise queries.
- Deny by default; open only what must be public.
- Assume one layer will fail.
- Test the attack, not just the feature.

To finish, five habits that matter more than any single technique. Every input is untrusted: forms, addresses, JSON bodies, cookies and headers. All of them can be typed by an attacker with curl. Encode on output, and parameterise queries. Two habits that remove two whole families of attack. Deny by default, and open only what must be public, like the fallback policy from Chapter 25. Assume one layer will fail, and make sure another one is behind it.

And test the attack, not just the feature: a second account, a quote in a search, a name with HTML in it. That’s how every finding in this chapter was made.

### Four real surprises from this chapter

- My first injection attempt leaked nothing; a small change leaked everything.
- The validation summary’s inline style broke the CSP.
- A launch profile silently overrode ASPNETCORE_ENVIRONMENT.
- HSTS is skipped on localhost; registrations used sign-in permits.

And the real surprises from this chapter. None of them came with an error. Each was found by looking carefully at real output. My first injection attempt leaked nothing, and a two-character change leaked everything. Never conclude that an attack is impossible because one attempt failed. `asp-validation-summary` writes an inline style, which the policy blocked. Test every page when you add a policy. The launch profile silently overrode the environment variable, so Production wasn’t Production. HSTS is skipped on localhost, by design. And the registrations used up sign-in permits, because they shared a policy.

### Where to learn more

> **OWASP Cheat Sheet Series, OWASP ASVS, and Microsoft’s ASP.NET Core security docs**
>
> Security is a big field. These three are free, practical, and written for developers.

Security is a big field, and this chapter is an introduction. Three free resources, all linked in the materials, to go further. The OWASP Cheat Sheet Series: short, practical pages on one topic each, like cross-site scripting, or password storage. The OWASP Application Security Verification Standard, a long checklist that teams use to review an app. And Microsoft’s own ASP.NET Core security documentation, which explains each feature you used today in more depth.

### This chapter’s materials

| File or folder | What’s inside |
| --- | --- |
| code/TaskFlow | headers, CSP, rate limits, user secrets id |
| code/SecurityLab | injection and encoding experiments |
| code/CaseStoredXss | the case study, with the headers switch |
| code/Solutions/TaskFlowPractice | solutions A and B |
| exercises.md, quiz.md, solutions.md | everything from the video, as text |
| resources.md | documentation and OWASP links |

Everything is in the materials. TaskFlow, with the headers, the policy, and the rate limits. Security Lab, for the injection experiments. Case Stored XSS, to reproduce the case study. The solutions. The exercises, quiz and solutions, as text, including Ben’s sixty-character name. And resources: Microsoft’s documentation for each feature, and the OWASP Cheat Sheet Series, which has a short, practical page on almost every topic in this chapter. It’s one of the best free security references for developers.
