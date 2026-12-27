---
chapter: 18
---

# Quiz and summary for chapter 18

## Quiz

{{quiz}}

## What to remember

### What you learned in this chapter

- UseRouting matches a request to an endpoint; endpoints run at the end
- Conventional routes (Program.cs) and attribute routes (`[Route]`, `[HttpGet(…)]`)
- Constraints: int, min, range, alpha, length, datetime, regex; `?`, `=default`, `{*catchall}`
- Values from the route, query string, form and headers; HttpContext
- Tag helpers and RedirectToAction generate addresses; 301 for moved pages
- Request logging middleware, friendly status pages, Production error handling

Let’s sum up. `UseRouting` matches each request to an endpoint, and the endpoint runs at the end of the pipeline. If nothing matches, the answer is 404. Conventional routes are patterns in `Program.cs`. Attribute routes are written on controllers and actions, and replace the conventional ones for those actions. Constraints decide whether a route matches: `int`, `min`, `range`, `alpha`, `length`, `datetime`, and `regex`. Question marks make values optional, equals signs give defaults, and a star catches the rest of the path. Values come from the route, the query string, forms, and headers, and `HttpContext` holds everything about the request. Tag helpers and `RedirectToAction` write addresses for you, so routes can change safely.

Pages that move for good get a 301. And every real app needs a log of requests, friendly pages for error status codes, and safe error handling in Production, where visitors see a simple page and developers read the details in the logs.

### TaskFlow’s addresses, at the end of Chapter 18

| Request | Answered by | Answer |
| --- | --- | --- |
| `GET /` | HomeController.Index | the welcome page |
| `GET /tasks?show=…&sort=…` | TasksController.Index | the list, filtered and sorted |
| `GET /tasks/{id:int:min(1)}` | TasksController.Details | one task, or the friendly 404 |
| GET and POST `/tasks/new` | TasksController.Create | the form; add, then 302 |
| `POST /tasks/{id}/done` | TasksController.Done | mark done, then 302 |
| `GET /Tasks/Details/{id}`, `/Tasks/Create` | OldLinksController | 301 to the new address |
| `GET /status/{code}` | HomeController.Status | the friendly error page |

Here’s TaskFlow’s map at the end of this chapter. Compare it with the one from Chapter 17. The welcome page, and the list, with its filter and sort options in the query string. One task, with a constrained id, and a friendly page when it doesn’t exist. The form, at `/tasks/new`, and marking a task done, both following Post, Redirect, Get. The old addresses, sending visitors on with 301s. And the friendly error page.
