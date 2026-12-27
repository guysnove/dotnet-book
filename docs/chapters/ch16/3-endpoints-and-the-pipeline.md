---
chapter: 16
lesson: 3
---

# Endpoints and the pipeline

## Endpoints {: data-t="1667" }

### CafeApi: endpoints for Sunny Café

{{code 16/CafeApi/Program.cs 1-15}}

Now a more useful app, with several endpoints, for Sunny Café. It’s in the code folder, as CafeApi. It starts with the same two lines.

{{code 16/CafeApi/Program.cs 10-25}}

Lines 5 to 11: a list of menu items, using a record defined at the bottom, on line 45. Records, from Chapter 10, are perfect for simple data like this.

{{code 16/CafeApi/Program.cs 30-45}}

Line 13: `/` returns some text. Line 15: `/menu` returns the list itself. ASP.NET Core sees that it’s an object, not text, and turns it into JSON automatically. Line 17 has a route parameter: `{id:int}`. Whatever is in that part of the path becomes the lambda’s parameter, `id`. The `:int` part is a constraint: this endpoint only matches if that part is a whole number. Lines 19 and 20: find the item, with `FirstOrDefault`.

If there isn’t one, return `Results.NotFound`, a 404. Otherwise `Results.Ok`, with the item. `Results` is a helper class for building responses with the right status code.

### How a request finds its endpoint

Lines 23 and 25: two more menu endpoints, which you’ll try in a moment. Line 27: another route parameter, `name`, which is text. Lines 29 to 37: `/search`, with a parameter `q`, which isn’t in the route, so ASP.NET Core looks for it in the query string, after a question mark. If it’s missing, return `BadRequest`, 400.

{{picture 16-033-0 | GET /menu/2, a method and a path, goes to routing. Routing compares it with every MapGet and MapPost. The pattern /menu/{id:int} matches, with id = 2. If nothing matches, the answer is 404, or 405 for the wrong method.}}

And lines 39 to 41 return HTML, built as a string, with `Results.Content` and the content type `text/html`. That’s the old-fashioned way to make a page in C#. You’ll learn a much better way, with Razor views, in the next chapter.

How does ASP.NET Core choose which endpoint runs? This is called routing. It compares the request’s method and path with every endpoint you mapped. `/menu/2` matches the pattern `/menu/{id:int}`, so `id` becomes 2, and that lambda runs. Literal paths, like `/menu/vegetarian`, are preferred over patterns with parameters, so vegetarian never gets confused with an id. If nothing matches, the answer is 404, or 405 if the path matches but the method doesn’t. Routing has many more features, and Chapter 18 is all about them.

### The menu, as JSON

```text
$ curl -i http://localhost:5251/menu
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: (the date and time)
Server: Kestrel
Transfer-Encoding: chunked

[{"id":1,"name":"Coffee","price":2.20,"vegetarian":true},{"id":2,"name":"Tea","price":1.80,
  "vegetarian":true},{"id":3,"name":"Bacon roll","price":4.50,"vegetarian":false},
  {"id":4,"name":"Lemon tart","price":3.50,"vegetarian":true}]
$ curl http://localhost:5251/menu/2
{"id":2,"name":"Tea","price":1.80,"vegetarian":true}
```

Here are the real responses. `/menu`: 200 OK, with content type `application/json`, and the body: an array of four objects. Look at the property names: id, name, price, vegetarian, starting with lower case letters, even though the C# record uses capitals. ASP.NET Core converts them to the usual JavaScript style automatically, so the fetch code from the last chapter can read them directly. And the decimal prices kept their two decimals: 2.20. `/menu/2` returns just the tea, as one JSON object. Without `-i`, curl shows only the body.

### Two more endpoints, using LINQ

```text
$ curl http://localhost:5251/menu/vegetarian
[{"id":1,"name":"Coffee","price":2.20,"vegetarian":true},{"id":2,"name":"Tea","price":1.80,
  "vegetarian":true},{"id":4,"name":"Lemon tart","price":3.50,"vegetarian":true}]
$ curl http://localhost:5251/menu/under/3
["Coffee","Tea"]
```

Lines 23 and 25 added two more endpoints, with LINQ from Chapter 9. `/menu/vegetarian` uses `Where`, to keep only vegetarian items. The real answer: coffee, tea, and lemon tart. No bacon roll. And `/menu/under/3` uses a decimal route parameter, `Where` for the price, and `Select` for just the names. Under three euros: coffee and tea. An endpoint can return any LINQ result, and it becomes a JSON array. Try adding your own: the most expensive item, or items sorted by price.

### Route parameters, constraints and the query string

```text
$ curl -i http://localhost:5251/menu/9
HTTP/1.1 404 Not Found
$ curl -i http://localhost:5251/menu/abc
HTTP/1.1 404 Not Found
$ curl http://localhost:5251/hello/Ana
Hello, Ana! Your table is ready.
$ curl "http://localhost:5251/search?q=TEA"
[{"id":2,"name":"Tea","price":1.80,"vegetarian":true}]
$ curl -i http://localhost:5251/search
HTTP/1.1 400 Bad Request
…
"Please give a search word, like /search?q=tea"
```

More real responses. `/menu/9`: 404 from our own `Results.NotFound`, because there’s no item nine. `/menu/abc`: also 404, but for a different reason. The text abc isn’t a whole number, so the `int` constraint didn’t match, and no endpoint was found at all. Our code never ran. `/hello/Ana`: hello, Ana, your table is ready. The route parameter became the name. `/search?q=TEA`, in capitals: one result, the tea, because the search ignores case. And `/search` with no `q`: 400 bad request, with our message.

Notice the message is in double quotes: `Results.BadRequest` turned the text into JSON. That’s fine for an API, but for plain text, `Results.Text` would leave out the quotes.

### Results: choosing the response

| You return… | Status | Body |
| --- | --- | --- |
| a string | 200 | the text, as text/plain |
| an object, list or array | 200 | JSON |
| `Results.Ok(x)` | 200 | x as JSON |
| `Results.Created(url, x)` | 201 | x as JSON, plus a Location header |
| `Results.BadRequest(msg)` | 400 | msg as JSON |
| `Results.NotFound()` | 404 | nothing |
| `Results.Text(s)`, `Results.Content(s, type)` | 200 | s, as plain text or any type |
| `Results.Redirect(url)` | 302 | sends the browser to another address |

Here’s a summary of what an endpoint can return, and what the browser receives. Return a string, and you get 200 with plain text. Return an object, a list, or an array, and you get 200 with JSON. The `Results` class lets you choose the status code. `Ok` is 200. `Created` is 201, with a `Location` header saying where the new thing lives. `BadRequest` is 400, and `NotFound` is 404. `Text` and `Content` send text of any type, like the HTML page.

And `Redirect` sends the browser somewhere else, which you’ll use after a form is submitted, from Chapter 17. When an endpoint can return more than one kind of result, every path must use `Results`, so that they all have the same type.

### Quick check

{{ask ch16-abc}}

### The same endpoints, in a browser

{{picture 16-040-0 | Screenshot: localhost:5251/menu in Chromium. The browser shows the raw JSON of the four menu items.}}

You don’t need curl to try endpoints that use GET: a browser works too, because a browser sends GET requests. Here’s `/menu` in Chromium: the raw JSON, with a “pretty print” checkbox at the top, which Chromium adds for JSON. Curl is still useful, because it shows the status code and headers, and it can send POST requests and other methods. The browser’s developer tools show the same information, in the Network panel.

### HTML, made by C#

{{picture 16-041-0 | Screenshot: localhost:5251/page. The heading Sunny Café, and the line “This HTML was made by C#.”}}

And `/page`, in the browser: a heading, and a paragraph saying this HTML was made by C#. It looks plain, because there’s no stylesheet. Writing HTML inside C# strings like this quickly becomes unreadable. That’s exactly the problem that Razor solves, from the next chapter: HTML files with small pieces of C# inside.

## The pipeline {: data-t="2182" }

### The request pipeline

{{picture 16-042-0 | Four steps in a row. Kestrel receives the request. Middleware handles logging, errors and HTTPS. Static files: is there a file in wwwroot? Endpoint: your MapGet code.}}

Now, one of the most important ideas in ASP.NET Core: the pipeline. When a request arrives, Kestrel receives it. Then the request passes through a series of components called middleware, one after another, in the order you added them. Each one can look at the request, do something, and pass it on, or answer it straight away and stop. For example, the static files middleware checks whether the request is for a file, like a stylesheet.

If it is, it sends the file, and the request goes no further. If nothing has answered yet, the request reaches the endpoints: your `MapGet` code. Then the response travels back, through the same middleware, in reverse order. Let’s see this for real.

### Pipeline: two middleware, static files and an endpoint

{{code 16/Pipeline/Program.cs 2-17}}

This app adds two middleware of its own, with `app.Use`. Lines 6 to 13: the first one. It receives `context`, which holds the request and the response, and `next`, which means the rest of the pipeline. It notes the time, prints a 1 and an arrow pointing right, with the method and path. Then `await next`: let the rest of the pipeline run. When that’s finished, it prints a 1 and a left arrow, with the status code and the time it took.

{{code 16/Pipeline/Program.cs 19-34}}

Lines 16 to 22: the second one adds a header, `X-Cafe`, to every response, and also prints arrows. Line 25: `UseStaticFiles`, which serves files from a folder called wwwroot. This project has one file there: `hello.txt`. And lines 28 to 32: an endpoint for `/`, which prints a line too.

### What really happened, request by request

```text
# GET /   then   GET /hello.txt   then   GET /missing
1 → GET /
2 → adding a header
   endpoint: /
2 ←
1 ← 200 after 11 ms
1 → GET /hello.txt
2 → adding a header
2 ←
1 ← 200 after 24 ms
1 → GET /missing
2 → adding a header
2 ←
1 ← 404 after 0 ms
```

I sent three requests. Here’s the app’s real console. For `/`: one in, two in, the endpoint, then two out, and one out, with 200. The request went in through both middleware, reached the endpoint, and came back out in reverse order, like nested boxes. For `hello.txt`: one in, two in, two out, one out. No endpoint line! The static files middleware found the file in wwwroot, sent it, and didn’t call the next step.

The request never reached the endpoints. And for `/missing`: no file, no endpoint, so the answer is 404. But both middleware still ran. Every response, even the 404, had the `X-Cafe` header added. That’s why middleware is used for things that apply to every request: logging, error handling, security headers, and checking who’s logged in. The order you add them in matters, and you’ll study the pipeline in depth in Chapter 21.

### Quick check

{{ask ch16-static}}

{{sim pipeline}}

## Static files {: data-t="2412" }

### A static file, and its headers

```text
$ curl -i http://localhost:5212/hello.txt
HTTP/1.1 200 OK
Content-Length: 37
Content-Type: text/plain
Date: (the date and time)
Server: Kestrel
Accept-Ranges: bytes
ETag: "1dd6cf2c7259fa5"
Last-Modified: Thu, 05 Nov 2026 06:56:27 GMT
X-Cafe: Sunny

Hello from a static file in wwwroot.
```

Here’s the real response for the static file. `Content-Length` is 37: the file’s size in bytes. `Content-Type` is `text/plain`, chosen from the file’s extension. And a few headers that help browsers avoid downloading the same file twice: `Accept-Ranges`, `ETag`, and `Last-Modified`. Plus our `X-Cafe` header. The rule to remember: only files inside wwwroot are served. Your C# code, your settings files, and everything else in the project stay private, even though they’re in the same folder. wwwroot stands for world wide web root: the part of the project that the world can see.
