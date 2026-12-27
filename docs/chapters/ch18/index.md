---
chapter: 18
lesson: 0
---

# 18. Routing and Processing Web Requests

In the last chapter, you built TaskFlow as an MVC application, and you relied on one rule, the default route, to turn addresses into controllers and actions. In this chapter, you’ll take full control of that process. You’ll design TaskFlow’s addresses yourself, make sure bad addresses never reach your code, keep old links working, and give visitors a friendly page when something isn’t found.
{ .lead }

And you’ll look closely at what happens to a request, from the moment it arrives to the moment the response leaves. As always, everything you’ll see was really run, on .NET 10, with curl and the Chromium browser. Including one surprise in Production, which I’ll investigate with you, step by step.

Before you start, get four things ready. Your TaskFlow project from Chapter 17. If yours isn’t finished, copy the one from Chapter 17’s code folder, and continue from that. Two terminal windows: one to run the app with `dotnet run`, and one to send requests, and later, to run a small tool you’ll write. Curl, with `-i`, so you can see status codes and headers. Many of this chapter’s lessons are about status codes, which a browser hides from you.

And your browser’s developer tools, open on the Network tab, which shows every request a page makes, including redirects. Press F12 in most browsers, or right-click a page and choose inspect.

## What you will be able to do

- Explain what routing does, and list an app’s endpoints
- Write conventional routes and attribute routes, and choose between them
- Use route constraints, optional and default values, and catch-all segments
- Read values from the route, the query string and headers, and use HttpContext
- Generate links and redirects that survive route changes, including 301s for old addresses
- Add request logging, friendly status code pages, and handle errors in Production

{{lessons}}
