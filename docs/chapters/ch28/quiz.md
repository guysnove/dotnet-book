---
chapter: 28
---

# Quiz and summary for chapter 28

## Quiz

{{quiz}}

## What to remember

### Key terms from this chapter

{{picture 28-150-0 | Key terms from this chapter. Term In one sentence; Unit test checks one small piece on its own; Integration test checks pieces working together, e.g. over HTTP Regression an old bug coming back; Fake a simple stand-in for a real dependency, used in tests Red green refactor fail first, pass, then improve; Commit a saved snapshot with a message; git bisect finds the first bad commit by halving; CI a server that builds and tests every change}}

The key terms, one sentence each. Unit test: checks one small piece on its own. Integration test: checks pieces working together. Regression: an old bug coming back. Fake: a simple stand-in for a real dependency, in tests. Red, green, refactor: fail first, then pass, then improve. Commit: a saved snapshot, with a message. Git bisect: finds the first bad commit, by halving. And CI: a server that builds and tests every change.

### A daily workflow with tests and Git

{{picture 28-151-0 | A daily workflow with tests and Git. git pull; git switch Write the code start from the latest main green; then refactor; Pull request + CI dotnet test review, green, merge everything, not just yours}}

Here’s how it all fits together, in a normal working day. Pull the latest main, and create a branch for your task. Write a test for what you’re about to build, and see it fail. Write the code until it’s green, then tidy up. Run all the tests, not just yours: your change might break something elsewhere. Commit in small steps, with clear messages, and push. And open a pull request, where CI and a colleague check it, before it’s merged. That’s the professional workflow, in six steps.

### This chapter’s materials

{{picture 28-152-0 | This chapter’s materials. File or folder; code/TaskFlow, code/TaskFlow.Tests, TaskFlow.sinx; code/.gitignore; code/.github/workflows/ci.yml; code/Solutions; exercises.md; quiz.md, solutions.md, resources.md; What's inside; the app, 30 tests, the solution; the .NET template + *db lines; the CI workflow; solutions A and B; guided exercises + the debugger walk-through; quiz, worked solutions, links}}

The materials. The app, the 30 tests, and the solution file. The gitignore, with the database lines. The CI workflow, ready for GitHub. The solutions. The exercises, including the debugger walk-through I couldn’t record. And the quiz, the worked solutions, and links, including the free Pro Git book, the best way to go further with Git.

### What you learned in this chapter

{{picture 28-153-0 | What you learned in this chapter. Unit tests: one small piece, fast; integration tests: the whole app, in memory; xUnit: [Fact], [Theory] + [InlineData]; Arrange-Act-Assert; Testable code: TimeProvider, in-memory SQLite, a test database per run; Test first: red (it fails), green (it passes), refactor (still green); Debugging: read the failure; reproduce, narrow, hypothesise, check, fix, keep the test Git: init, .gitignore (check it!), add, commit, diff, branch, merge, revert; git bisect run + a test finds the breaking commit … The picture shows more.}}

Let’s summarise. Unit tests check one small piece, quickly. Integration tests check the whole app, in memory. xUnit: facts, theories with `InlineData`, and arrange, act, assert. Testable code: `TimeProvider` for the clock, SQLite in memory, and a separate test database. Test first: red, green, refactor. And it caught an off-by-one mistake at the edges. Debugging: read the failure carefully, then reproduce, narrow, hypothesise, check, fix, and keep the test. Git: init, a gitignore you’ve checked, add, commit, diff, branch, merge and revert.

And git bisect run, with a test, finds the commit that broke something, by itself. CI runs the tests on every push, so it never needs to.

