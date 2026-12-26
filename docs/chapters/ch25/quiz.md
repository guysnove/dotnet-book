---
chapter: 25
---

# Quiz and summary for chapter 25

## Quiz

{{quiz}}

## What to remember

### What you learned in this chapter

{{picture 25-208-0 | What you learned in this chapter. Authentication: who are you? Authorization: what may you do? Passwords: PasswordHasher (salted, 100,000 rounds), never the password A cookie, with claims, remembers the sign-in; HttpOnly, encrypted; Secure by default: a fallback policy, [AllowAnonymous] where public; Each user's data: one filtered starting point; 404 for others'; Roles for admin pages; lockout against guessing; local return URLs; Cookies are copies: they don't change or die with the database}}

Let’s sum up. Authentication asks who you are; authorization asks what you may do. Passwords are stored as salted, deliberately slow hashes, never as themselves. A cookie, holding claims, encrypted and `HttpOnly`, remembers who signed in. A fallback policy makes everything private by default, and `AllowAnonymous` opens what must be public. Each user’s data comes from one filtered starting point, and other people’s data is simply not found. Roles protect admin pages, lockout slows guessing, and return addresses must be local. And cookies are copies: they don’t change when the database does, and signing out doesn’t cancel a copied one.

### What changed in TaskFlow in this chapter

{{picture 25-209-0 | What changed in TaskFlow in this chapter. File Change; Models/User.cs, Accountinputs.cs new: users, and the two forms; Project + migration AddUsers UserId; unique (UserId, Name) Services/AccountService.cs, CurrentUser.cs new: hashing, lockout, who's signed in Services/Ef*Repository.cs MyTasks() MyProjects() everywhere Controllers/AccountController.cs, AdminController.cs new: register, sign in/out; admin page Program.cs cookie auth, fallback policy, middleware order; TagHelpers/ShowWhenTagHelper.cs, Layout the menu changes when signed in}}

Here’s everything that changed in TaskFlow, so you can check your copy. New: the User class, and the account forms. Owners on tasks and projects, and the migration. New services: accounts, and the current user. The repositories, filtered by owner. New controllers: accounts, and admin. `Program.cs`: authentication, the fallback policy, and the middleware. And the menu, which changes when you sign in.

### Before Chapter 26: check your TaskFlow

{{picture 25-210-0 | Before Chapter 26: check your TaskFlow. Check How; Signed out: only Home, About, Sign in, Register; — with styles open in a private window; /tasks while signed out > sign in > back to; /tasks; Two accounts can't see each other's tasks or; Guided exercise 4 projects; Five wrong passwords lock the account try it; No password, and no email, in the console log read the log after registering}}

Before the next chapter, check your TaskFlow against this list. Signed out, only the public pages, with their styles. The return address works. Two accounts can’t see each other’s data. Lockout works. And the log contains ids, but no passwords and no email addresses. If all five are true, you’re ready for APIs.

### Where this goes next

{{picture 25-211-0 | Where this goes next. Chapter 26: Chapter 27: Security Chapter 28: Tests; XSS, CSRF, uploads, injection: the rest of the threat list; the two-account test and lockout, automated; the same ownership rules, for JSON clients}}

Today’s work continues in the next three chapters. In Chapter 26, the API will apply the same ownership rules, to programs instead of browsers. In Chapter 27, security covers the rest of the threat list, such as scripts injected into pages, which Http Only was protecting against. And in Chapter 28, the two-account test and the lockout will become automated tests, using a fake current user and a fake clock.

