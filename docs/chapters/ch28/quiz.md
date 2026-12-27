---
chapter: 28
---

# Quiz and summary for chapter 28

## Quiz

{{quiz}}

## What to remember

### Key terms from this chapter

| Term | In one sentence |
| --- | --- |
| Unit test | checks one small piece on its own |
| Integration test | checks pieces working together, e.g. over HTTP |
| Regression | an old bug coming back |
| Fake | a simple stand-in for a real dependency, used in tests |
| Red / green / refactor | fail first, pass, then improve |
| Commit | a saved snapshot with a message |
| git bisect | finds the first bad commit by halving |
| CI | a server that builds and tests every change |

The key terms, one sentence each. Unit test: checks one small piece on its own. Integration test: checks pieces working together. Regression: an old bug coming back. Fake: a simple stand-in for a real dependency, in tests. Red, green, refactor: fail first, then pass, then improve. Commit: a saved snapshot, with a message. `git bisect`: finds the first bad commit, by halving. And CI: a server that builds and tests every change.

### A daily workflow with tests and Git

1. **`git pull`; `git switch -c …`** Start from the latest main.
2. **Write a test:** see it fail (red).
3. **Write the code:** green; then refactor.
4. **`dotnet test`:** everything, not just yours.
5. **`git commit`; `git push`:** small, clear commits.
6. **Pull request + CI:** review, green, merge.

Here’s how it all fits together, in a normal working day. Pull the latest `main`, and create a branch for your task. Write a test for what you’re about to build, and see it fail. Write the code until it’s green, then tidy up. Run all the tests, not just yours: your change might break something elsewhere. Commit in small steps, with clear messages, and push. And open a pull request, where CI and a colleague check it, before it’s merged. That’s the professional workflow, in six steps.

### This chapter’s code

| File or folder | What’s inside |
| --- | --- |
| code/28/TaskFlow, code/28/TaskFlow.Tests, TaskFlow.slnx | the app, 30 tests, the solution |
| .gitignore | not in the folder: you make it in lesson 6 (the .NET template + *.db lines) |
| code/28/.github/workflows/ci.yml | the CI workflow |
| code/28/Solutions | solutions A and B |

You find all this in the `code/28` folder of the [book’s code](https://github.com/guysnove/dotnet-book/tree/main/code/28). The app, the 30 tests, and the solution file. The `.gitignore` isn’t there, because you make it yourself in [lesson 6](6-branches-with-git.md). The CI workflow, ready for GitHub. And the solutions. The exercises are on the [practice page](practice.md), with the debugger walk-through. The free Pro Git book is the best way to go further with Git.

### What you learned in this chapter

- Unit tests: one small piece, fast; integration tests: the whole app, in memory.
- xUnit: `[Fact]`, `[Theory]` + `[InlineData]`; Arrange-Act-Assert.
- Testable code: TimeProvider, in-memory SQLite, a test database per run.
- Test first: red (it fails), green (it passes), refactor (still green).
- Debugging: read the failure; reproduce, narrow, hypothesise, check, fix, keep the test.
- Git: init, .gitignore (check it!), add, commit, diff, branch, merge, revert.
- `git bisect run` + a test finds the breaking commit; CI runs the tests on every push.

Let’s summarise. Unit tests check one small piece, quickly. Integration tests check the whole app, in memory. xUnit: facts, theories with `InlineData`, and arrange, act, assert. Testable code: `TimeProvider` for the clock, SQLite in memory, and a separate test database. Test first: red, green, refactor. And it caught an off-by-one mistake at the edges. Debugging: read the failure carefully, then reproduce, narrow, hypothesise, check, fix, and keep the test. Git: `init`, a `.gitignore` you’ve checked, `add`, `commit`, `diff`, branches, `merge` and `revert`.

And `git bisect run`, with a test, finds the commit that broke something, by itself. CI runs the tests on every push, so you rarely need it.
