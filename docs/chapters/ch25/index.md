---
chapter: 25
lesson: 0
---

# 25. User Authentication and Authorization

Until now, anyone who opened TaskFlow saw the same tasks. In this chapter, TaskFlow gets accounts. People register, sign in, and sign out, and each person sees only their own tasks and projects. Two long words in the title, with two different meanings. Authentication answers: who are you? Authorization answers: what are you allowed to do? You’ll build both, and you’ll learn how passwords are stored safely, how a sign-in cookie works, and why one forgotten line can let one person read another person’s data. As always, everything is real: every screen, every cookie, every SQL statement, and several surprises I met while building this chapter, which turned into some of its best lessons.
{ .lead }

Here’s what you’ll need. TaskFlow, as you left it. `PasswordLab`, a small console app for experiments with passwords. `CaseIdor`, a copy of this chapter’s TaskFlow with one line missing, for the case study. You’ll learn what IDOR means. And `IdentityDemo`, a project created from Microsoft’s template with accounts built in, to compare with what we build by hand. These examples were run on Sunday 8 November 2026.

## What you will be able to do

- Tell authentication from authorization
- Store passwords safely: salted, slow hashes, never the password
- Register users and sign them in with a cookie
- Read who is signed in: claims and HttpContext.User
- Protect every page by default, and open only what must be public
- Give each user their own data, and test that they can’t see others’
- Use roles for admin-only pages
- Know the limits of cookies, and what ASP.NET Core Identity adds

{{lessons}}
