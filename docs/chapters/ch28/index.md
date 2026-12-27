---
chapter: 28
lesson: 0
---

# 28. Testing, Debugging and Version Control

In the last few chapters, we tested TaskFlow carefully: Ben tried to read Ana’s task, we sent requests without tokens, we flooded the sign-in page. But all of that was done by hand, or by scripts written for the lesson. What happens next month, when someone changes a line? In this chapter, those checks become automatic tests, which run in seconds, every time.
{ .lead }

You’ll learn to read a failing test, and find a bug’s cause. And you’ll put TaskFlow under version control, with Git, so every change is recorded, and can be undone. And the case study ties it together: a harmless-looking change quietly brings back the security bug from Chapter 25. A test notices, and Git finds the exact commit that caused it, automatically. Everything you’ll see was really run.

Here’s what you’ll need. TaskFlow, as you left it at the end of the last chapter. A new project, `TaskFlow.Tests`, which you’ll build in this chapter: 30 tests by the end. A solution file, which groups the two projects, so one command builds and tests both. And Git. If you don’t have it, install it from `git-scm.com`. These examples were run on Sunday 8 November 2026, with .NET SDK 10.0.114, and git version 2.43.0.

## What you will be able to do

- Explain unit, integration and end-to-end tests
- Write xUnit tests: [Fact], [Theory], Arrange-Act-Assert
- Test code that uses a database or the clock
- Write a test first, watch it fail, then make it pass
- Test the whole app in memory with WebApplicationFactory
- Read a failing test and a stack trace; debug methodically
- Use Git: init, .gitignore, commit, diff, branch, merge, revert
- Find the commit that broke something with `git bisect`, and run tests in CI

{{lessons}}
