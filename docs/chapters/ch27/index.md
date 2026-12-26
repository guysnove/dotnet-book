---
chapter: 27
lesson: 0
---

# 27. Security Best Practices for Web Applications

You’ve already met security many times in this course: hashed passwords, sign-in cookies, anti-forgery tokens, checking who owns each task, and refusing extra fields in JSON. In this chapter, we look at the rest of the picture, and bring it together. You’ll see injection attacks on a real database, cross-site scripting in a real page, security headers that tell the browser to be stricter, HTTPS and HSTS, limits on how fast someone can try passwords, and how to keep secrets out of your code.
{ .lead }

And the case study shows one dangerous line in a view, what it lets an attacker do, and how two separate layers stop it. As always, every attack and every defence you’ll see was really run. Some results surprised me, and those surprises are among the most useful parts of the chapter.

Here’s what you’ll need. TaskFlow, as you left it at the end of the last chapter. `SecurityLab`, a small console app, for experiments with SQL injection and encoding. It uses its own throwaway database. `CaseStoredXss`, a copy of TaskFlow with one dangerous line, for the case study. And curl and a browser, as before. These examples were run on Sunday 8 November 2026, with .NET SDK 10.0.114.

One important note: every attack in this chapter is run against our own apps, on our own computer. Trying them against someone else’s site without permission is against the law in many countries.

## What you will be able to do

- Think in layers: no single defence is enough
- Prevent SQL injection with parameters, and recognise the risky APIs
- Prevent cross-site scripting: encoding, and the danger of Html.Raw
- Add security headers, including a Content Security Policy
- Explain HTTPS, HSTS, and how they behave in development
- Limit request rates, for sign-in and for APIs
- Keep secrets out of source code, with user secrets and environment variables
- Check your packages for known vulnerabilities

{{lessons}}
