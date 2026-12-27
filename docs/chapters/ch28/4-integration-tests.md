---
chapter: 28
lesson: 4
---

# Integration tests

### Integration tests: the whole app, in memory

> **`WebApplicationFactory<Program>` starts TaskFlow inside the test, without a real network.**
>
> Real middleware, real controllers, real database, real security. Requests go straight from HttpClient to the app.

Unit tests can’t catch the motivating example: a missing filter in a query only shows when the routing, the sign-in, the controller, the repository and the database all work together. For that, we need integration tests. ASP.NET Core makes them surprisingly easy. `WebApplicationFactory`, from the `Mvc.Testing` package, starts the real TaskFlow inside the test process, using its real `Program.cs`. The test gets an `HttpClient` whose requests go straight into the app, without a real network. Everything else is real: middleware, sign-in cookies, anti-forgery, rate limits, the database.

### Quick check

{{ask ch28-q41}}

### Integration/TaskFlowFactory.cs: TaskFlow, for tests

{{code 28/TaskFlow.Tests/Integration/TaskFlowFactory.cs 8-23}}

First, a small factory class. It inherits from `WebApplicationFactory<Program>`: `Program` is TaskFlow’s `Program.cs`. In .NET 10, the top-level `Program` class is made public automatically, so the test project can name it. The important part: tests must never touch your real database. So each factory gets its own SQLite file, in the temporary folder, with a new GUID in its name. `ConfigureWebHost` overrides the connection string with `UseSetting`. TaskFlow’s startup code migrates and fills it with sample data, as usual. And `Dispose` deletes the file afterwards. `ClearAllPools` closes SQLite’s cached connections first, otherwise the file could still be in use.

### Quick check

{{ask ch28-factory}}

A helper class, `Browser`, does what a real browser does. `TokenFromAsync` downloads a page, and finds the hidden anti-forgery token in the HTML, with a regular expression. If it’s missing, the test fails with a clear message.

### Integration/Browser.cs: doing what a browser does

{{code 28/TaskFlow.Tests/Integration/Browser.cs 4-19}}

`RegisterAsync` fills in the real register form: email, name, password twice, and the token, and posts it. The client keeps cookies, like a browser, so afterwards it’s signed in. Integration tests go through the same doors as users.

{{code 28/TaskFlow.Tests/Integration/Browser.cs 15-30}}

A checkpoint. Why does `RegisterAsync` first get the register page, before posting?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. To read the anti-forgery token, which the post must include, exactly as a real browser would. Without it, TaskFlow would answer 400, which is precisely what another test checks.

</details>

### Quick check

{{ask ch28-q42}}

The tests. `IClassFixture<TaskFlowFactory>` means: create one factory, one running app, for all the tests in this class, and pass it to the constructor. Starting the app takes a moment, so sharing it keeps the tests fast. `NewBrowser` creates a client with its own cookies. `AllowAutoRedirect` is false, so we see a 302 itself, rather than the page it points to.

### SiteTests: four quick checks

{{code 28/TaskFlow.Tests/Integration/SiteTests.cs 9-24}}

Health returns Healthy. The tasks page, signed out, redirects to the sign-in page. The API, signed out, answers 401. And every page has the security headers from the last chapter: the policy contains `script-src 'self'`, and there’s a `nosniff` header. Each of the last three chapters’ rules, now checked automatically.

{{code 28/TaskFlow.Tests/Integration/SiteTests.cs 19-42}}

| Test | Protects | From |
| --- | --- | --- |
| `Health_ReturnsHealthy` | the health endpoint | Ch 21 |
| `TasksPage_WhenSignedOut_RedirectsToSignIn` | the fallback policy | Ch 25 |
| `Api_WhenSignedOut_Returns401` | 401 for APIs (.NET 10) | Ch 26 |
| `EveryPage_HasTheSecurityHeaders` | CSP, nosniff | Ch 27 |
| `Ben_CannotReadOrDelete_AnasTask` | owner filters (IDOR) | Ch 25, 26 |
| `ApiPost_WithoutToken_Returns400` | anti-forgery for the API | Ch 26 |

Here are all six integration tests, and the chapter whose rule each one protects. Health returns healthy: the health endpoint. The tasks page redirects when signed out: the fallback policy. The API answers 401: the .NET 10 behaviour you discovered. Every page has the security headers: the last chapter. Ben can’t read or delete Ana’s task: the owner filters. And an API post without the token gets 400: anti-forgery. Each of these was a careful manual experiment in its own chapter. Now they run in seconds, forever.

### What to test in a web app

| Area | Example tests |
| --- | --- |
| Rules (unit) | IsOverdue, IsDueSoon, validation messages |
| Security (integration) | 401, 404 for other users, 400 without token, headers |
| Happy paths | create a task, then find it in the list |
| Bugs you fixed | a test that failed before each fix |
| Not worth it | that a `<div>` exists; framework code itself |

What deserves a test? A practical guide. Rules: the logic you wrote. Unit tests. Security: who may do what. Integration tests, with two accounts. These protect your users. Happy paths: the main thing users do, from start to finish. Bugs you fixed: one test each, so they never return. And what isn’t worth testing: exact HTML details that change every week, or the framework’s own code. Microsoft tests ASP.NET Core; you test what you built with it.

### Flaky tests

> **A test that sometimes passes and sometimes fails, without any code change.**
>
> Causes: real time, shared data, test order, timing, the network. Fix them at once, or people stop trusting all tests.

A warning about a common problem: flaky tests. A flaky test sometimes passes and sometimes fails, with no change to the code. The usual causes: the real clock, data shared between tests, tests that depend on running in a certain order, timing, or the network. This chapter avoided each one on purpose: fixed dates, a fake clock, unique emails, a separate database, and a separate factory for the rate-limit test. Fix a flaky test immediately. Once people learn that red sometimes means nothing, they start ignoring red, and then the real failures slip through.

### What about the pages themselves?

> **The integration tests check status codes, headers and the API. The HTML pages have almost no tests yet.**
>
> Page tests can check that a page returns 200 and contains key text. Or use Playwright for real clicks.

An honest look at what’s missing. Our integration tests check status codes, headers, and the API. The HTML pages themselves, the task list, the forms, the projects, have almost no tests. The coverage numbers you’ll see confirm it. There are two ways to add them. Integration tests can request a page and check that it returns 200 and contains key text, like a task’s title. Or end-to-end tests, with Playwright, can click and type in a real browser, the way this book’s screenshots were made. Start with the first: they’re fast, and they’d catch most broken pages. It’s a good exercise to try after this chapter.

### The test that guards against IDOR

{{code 28/TaskFlow.Tests/Integration/SiteTests.cs 52-66}}

And the most important test in the file: Ben cannot read or delete Ana’s task. Two browsers, two registrations, each with a unique email, so the test can run any number of times. Ana creates a task through the API: the token from her Quick list page, a POST with JSON, and the `X-CSRF-TOKEN` header. Assert 201, and keep the `Location`: the new task’s address.

{{code 28/TaskFlow.Tests/Integration/SiteTests.cs 61-76}}

Then the checks. Ana can read it: 200. Ben gets 404. And Ben’s delete, with his own valid token, gets 404 too. Everything we tested by hand in Chapters 25 and 26, in about 20 lines, running in about a second.

### Quick check

{{ask ch28-q43}}

### And one for the API’s anti-forgery check

{{code 28/TaskFlow.Tests/Integration/SiteTests.cs 79-85}}

The last integration test: Ana is signed in, and posts JSON to the API without the `X-CSRF-TOKEN` header. The answer must be 400. Notice how short it is: the helpers do the work. A test like this protects a decision that’s easy to undo by accident. Someone tidying the API controller might remove `AutoValidateAntiforgeryToken`, thinking it’s only for forms. Everything would keep working, and this test would turn red.

### Inside a test run: TaskFlow’s own log

```text
# TaskFlow's request log, during the integration tests
GET /account/register -> 200 in 622 ms
POST /account/register -> 302 in 1781 ms
POST /api/tasks -> 400 in 41 ms
GET /account/register -> 200 in 66 ms
POST /account/register -> 302 in 339 ms
GET /account/register -> 200 in 45 ms
POST /account/register -> 302 in 320 ms
POST /api/tasks -> 201 in 271 ms
GET /api/tasks/5 -> 200 in 11 ms
```

With the normal logger verbosity, `dotnet test` shows the app’s own log as the tests run, because TaskFlow really is running. Here’s the request timing middleware from [Chapter 21](../ch21/2-the-pipeline-in-depth.md): the registrations, the POST that created Ana’s task, 201, and the requests that followed, including Ben’s 404s.

```text
# the integration tests' results
Passed TaskFlow.Tests.Integration.SiteTests.ApiPost_WithoutToken_Returns400 [15 s]
Passed TaskFlow.Tests.Integration.SiteTests.TasksPage_WhenSignedOut_RedirectsToSignIn [7 ms]
Passed TaskFlow.Tests.Integration.SiteTests.Health_ReturnsHealthy [952 ms]
Passed TaskFlow.Tests.Integration.SiteTests.Ben_CannotReadOrDelete_AnasTask [1 s]
Passed TaskFlow.Tests.Integration.SiteTests.EveryPage_HasTheSecurityHeaders [324 ms]
Passed TaskFlow.Tests.Integration.SiteTests.Api_WhenSignedOut_Returns401 [14 ms]

Total tests: 30
Passed: 30
Total time: 27.5617 Seconds
```

And the results: every integration test passed, with its duration. The IDOR test took about a second; the others, milliseconds. Total: 30 tests, all passed.

### Code coverage: which lines did the tests run?

| File | Lines run by the tests |
| --- | --- |
| Api/TaskDto.cs | 14 of 14 lines (100%) |
| Middleware/SecurityHeadersMiddleware.cs | 9 of 9 lines (100%) |
| Models/TaskItem.cs | 17 of 18 lines (94%) |
| Services/AccountService.cs | 67 of 76 lines (88%) |
| Services/EfTaskRepository.cs | 45 of 75 lines (60%) |
| Api/TasksApiController.cs | 22 of 49 lines (45%) |
| Controllers/TasksController.cs | 9 of 140 lines (6%) |
| Controllers/ProjectsController.cs | 0 of 78 lines (0%) |

How much of TaskFlow do these tests actually run? The coverlet package in the test project can measure it: `dotnet test --collect "XPlat Code Coverage"`. I ran it once, by hand, and counted the lines per file. Overall, 1287 of 2371 lines, about 54%, including generated migration code. `TaskDto`: every line. The security headers middleware: every line, because every request goes through it. `TaskItem`: almost all. `AccountService`: most, thanks to its unit tests and the registrations.

The repository: a little over half. The API controller: under half: the tests never call PUT, done, or a validation error. The tasks controller, for the pages: almost nothing. And the projects controller: nothing at all. Coverage doesn’t prove the tests are good, but it shows clearly where there are none. Here: the pages, and projects. A good list for your next tests.
