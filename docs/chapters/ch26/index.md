---
chapter: 26
lesson: 0
---

# 26. Building Web APIs with ASP.NET Core

Until now, every answer TaskFlow sent was an HTML page, made for a person reading it in a browser. In this chapter, TaskFlow learns to answer programs too: a phone app, a script, or JavaScript running inside a page. Programs don’t want HTML. They want data, in a format called JSON. You’ll build an API for TaskFlow’s tasks, call it with curl and with JavaScript, describe it automatically with OpenAPI, and try the lighter style called minimal APIs.
{ .lead }

And in the case study, you’ll see what happens when an API sends the database entities straight out, which is one of the most common mistakes in API code. As always, everything you’ll see is real: every request, every response, every status code, and a few surprises that changed how I wrote this chapter.

Here’s what you’ll need. TaskFlow, as you left it at the end of the last chapter, with accounts and sign-in. `CaseEntityApi`: a copy of TaskFlow with a shorter, worse API, for the case study. `MinimalApiLab`: a small café menu, written as a minimal API. And curl, the command-line tool you used in Chapter 16 for sending requests by hand. These examples were run on Sunday 8 November 2026, with .NET SDK 10.0.114.

## What you will be able to do

- Explain what a web API is, and how it differs from pages
- Map HTTP methods and status codes to actions and results
- Build an API controller with [ApiController]
- Send DTOs, not entities, and accept input models
- Return 201, 204, 400, 404 and 409 at the right moments
- Protect an API that uses the sign-in cookie: 401, and anti-forgery tokens
- Call your API from JavaScript with fetch()
- Describe it with OpenAPI, and write a minimal API

{{lessons}}
