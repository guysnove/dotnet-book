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

Line 13: `/` returns some text. Line 15: `/menu` returns the list itself. ASP.NET Core sees that it’s an object, not text, and turns it into JSON automatically. Line 17 has a route parameter: curly braces, id, colon int. Whatever is in that part of the path becomes the lambda’s parameter, id. Colon int is a constraint: this endpoint only matches if that part is a whole number. Lines 19 and 20: find the item, with First Or Default.

If there isn’t one, return `Results.NotFound`, a 404. Otherwise `Results.Ok`, with the item. Results is a helper class for building responses with the right status code.

### How a request finds its endpoint

{{picture 16-032-0 | How a request finds its endpoint. GET /menu/2 Routing compares with every MapGet, MapPost... method + path}}

Lines 23 and 25: two more menu endpoints, which you’ll try in a moment. Line 27: another route parameter, name, which is text. Lines 29 to 37: `/search`, with a parameter q, which isn’t in the route, so ASP.NET Core looks for it in the query string, after a question mark. If it’s missing, return `BadRequest`, 400.

{{picture 16-033-0 | How a request finds its endpoint. GET /menu/2 Routing /menu/(id:int) compares with every MapGet, MapPost... matches: id = 2 method + path No match 404 (or 405 for the wrong method)}}

And lines 39 to 41 return HTML, built as a string, with `Results.Content` and the content type `text/html`. That’s the old-fashioned way to make a page in C#. You’ll learn a much better way, with Razor views, in the next chapter.

How does ASP.NET Core choose which endpoint runs? This is called routing. It compares the request’s method and path with every endpoint you mapped. `/menu/2` matches the pattern `/menu` slash `id:int`, so id becomes two, and that lambda runs. Literal paths, like `/menu/vegetarian`, are preferred over patterns with parameters, so vegetarian never gets confused with an id. If nothing matches, the answer is 404 or 405 if the path matches but the method doesn’t. Routing has many more features, and Chapter 18 is all about them.

### The menu, as JSON

{{picture 16-035-0 | The menu, as JSON. Real output - .NET SDK 10.0.114 - answered by CafeApi $ curl -i http://localhost:5251/menu HTTP/1.1 200 OK Content-Type: application/json; charset=utf-8 Date: (the date and time) Server: Kestrel Transfer-Encoding: chunked [('id':1,'name':'Coffee','price':2.20,'vegetarian':true),('id':2,'name':'Tea','price':1.80,' vegetarian': true), ('id':3,'name': 'Bacon roll' ,'price':4.50,'vegetarian':false),('i…}}

Here are the real responses. `/menu`: 200 OK, with content type `application/json`, and the body: an array of four objects. Look at the property names: id, name, price, vegetarian, starting with lower case letters, even though the C# record uses capitals. ASP.NET Core converts them to the usual JavaScript style automatically, so the fetch code from the last chapter can read them directly. And the decimal prices kept their two decimals: 2.20. `/menu/2` returns just the tea, as one JSON object. Without `-i`, curl shows only the body.

### Two more endpoints, using LINQ

{{picture 16-036-0 | Two more endpoints, using LINQ. Real output - .NET SDK 10.0.114 - answered by CafeApi $ curl http://Localhost:5251/menu/vegetarian [('id':1,'name':'Coffee','price':2.20,'vegetarian':true),('id':2,'name':'Tea','price':1.80,' vegetarian':true),('id':4,'name':'Lemon tart', 'price':3.50,'vegetarian':true)] $ curl http://Localhost:5251/menu/under/3 ['Coffee','Tea']}}

Lines 23 and 25 added two more endpoints, with LINQ from Chapter 9. `/menu/vegetarian` uses Where, to keep only vegetarian items. The real answer: coffee, tea, and lemon tart. No bacon roll. And `/menu/under/3` uses a decimal route parameter, Where for the price, and Select for just the names. Under three euros: coffee and tea. An endpoint can return any LINQ result, and it becomes a JSON array. Try adding your own: the most expensive item, or items sorted by price.

### Route parameters, constraints and the query string

{{picture 16-037-0 | Route parameters, constraints and the query string. Real output - .NET SDK 10.0.114 - answered by CafeApi $ curl -i http://Localhost:5251/menu/9 HTTP/1.1 404 Not Found $ curl -i http://Localhost:5251/menu/abc HTTP/1.1 404 Not Found $ curl http://Localhost:5251/hello/Ana Hello, Ana! Your table is ready. $ curl 'http://localhost:5251/search?q=TEA' [('id':2,'name':'Tea', 'price':1.80,'vegetarian':true)] $ curl -i http:/…}}

More real responses. `/menu/9`: 404 from our own `Results.NotFound`, because there’s no item nine. `/menu/abc`: also 404 but for a different reason. Abc isn’t a whole number, so the int constraint didn’t match, and no endpoint was found at all. Our code never ran. `/hello/Ana`: hello, Ana, your table is ready. The route parameter became the name. Search, question mark, q equals TEA, in capitals: one result, the tea, because the search ignores case. And search with no q: 400 `BadRequest`, with our message.

Notice the message is in double quotes: `Results.BadRequest` turned the text into JSON. That’s fine for an API, but for plain text, `Results.Text` would leave out the quotes.

### Results: choosing the response

{{picture 16-038-0 | Results: choosing the response. You return... Status Body a string 200 the text, as text/plain an object, list or array 200 JSON Results.Ok(x) 200 x as JSON Results.Created(url, x) 201 x as JSON, plus a Location header Results.BadRequest(msg) 400 msg as JSON Results.NotFound() 404 nothing Results.Text(s) / Results.Content(s, type) 200 s, as plain text / any type Results.Redirect(url) 302 send the browser to another a…}}

Here’s a summary of what an endpoint can return, and what the browser receives. Return a string, and you get 200 with plain text. Return an object, a list, or an array, and you get 200 with JSON. The Results class lets you choose the status code. Ok is 200. Created is 201 with a location header saying where the new thing lives. `BadRequest` is 400 and not found is 404. Text and Content send text of any type, like the HTML page.

And redirect sends the browser somewhere else, which you’ll use after a form is submitted, from Chapter 19. When an endpoint can return more than one kind of result, every path must use Results, so that they all have the same type.

### QUICK CHECK

{{picture 16-039-0 | QUICK CHECK. With app.MapGet('/menu/(id:int)', ...), what does GET /menu/abc return? A) 200 with an empty body rB 400 Bad Request @ 500: the code crashes The :int constraint doesn't match, so the endpoint is never chosen. That's what the real test showed.}}

A quick check. With a route of `/menu` slash `id:int`, what does `/menu/abc` return?

<details class="answer" markdown="1"><summary>Show the answer</summary>

C. 404. The constraint doesn’t match, so the endpoint is never chosen, and your code never runs. That’s exactly what the real test showed.

</details>

### The same endpoints, in a browser

{{picture 16-040-0 | The same endpoints, in a browser. e e localhost:5251/menu Pretty-print () [('id':1,'name':'Coffee','price':2.20,'vegetarian':true), ('id':2,'name':'Tea','price':1.80,'vegetarian':true),('id':3,'name': 'Bacon roll', 'price':4.50,'vegetarian':false),('id':4, 'name': “Lemon tart', 'price':3.50,'vegetarian':true)]}}

You don’t need curl to try endpoints that use GET: a browser works too, because a browser sends GET requests. Here’s `/menu` in Chromium: the raw JSON, with a pretty print checkbox at the top, which Chromium adds for JSON. Curl is still useful, because it shows the status code and headers, and it can send POST requests and other methods. The browser’s developer tools show the same information, in the Network panel.

### HTML, made by C#

{{picture 16-041-0 | HTML, made by C#. e e localhost:5251/page Sunny Café This HTML was made by C#.}}

And `/page`, in the browser: a heading, and a paragraph saying this HTML was made by C#. It looks plain, because there’s no stylesheet. Writing HTML inside C# strings like this quickly becomes unreadable. That’s exactly the problem that Razor solves, from the next chapter: HTML files with small pieces of C# inside.

## The pipeline {: data-t="2182" }

### The request pipeline

{{picture 16-042-0 | The request pipeline. Kestrel Middleware Static files Endpoint receives the request logging, errors, HTTPS... a file in wwwroot? your MapGet code}}

Now, one of the most important ideas in ASP.NET Core: the pipeline. When a request arrives, Kestrel receives it. Then the request passes through a series of components called middleware, one after another, in the order you added them. Each one can look at the request, do something, and pass it on, or answer it straight away and stop. For example, the static files middleware checks whether the request is for a file, like a stylesheet.

If it is, it sends the file, and the request goes no further. If nothing has answered yet, the request reaches the endpoints: your map get code. Then the response travels back, through the same middleware, in reverse order. Let’s see this for real.

### Pipeline: two middleware, static files and an endpoint

{{code 16/Pipeline/Program.cs 2-17}}

This app adds two middleware of its own, with `app.Use`. Lines 6 to 13: the first one. It receives the context, which holds the request and the response, and next, which means the rest of the pipeline. It notes the time, prints one and an arrow pointing right, with the method and path. Then await next: let the rest of the pipeline run. When that’s finished, it prints one and a left arrow, with the status code and the time it took.

{{code 16/Pipeline/Program.cs 19-34}}

Lines 16 to 22: the second one adds a header, `X-Cafe`, to every response, and also prints arrows. Line 25: use static files, which serves files from a folder called wwwroot. This project has one file there: `hello.txt`.

### What really happened, request by request

{{picture 16-045-0 | What really happened, request by request. Real output - .NET SDK 10.0.114 - the app's console, after three requests $ #GET / then’ GET /hello.txt then GET /missing 1 > GET / 2 > adding a header endpoint: / 2¢€ 1 ¢€ 200 after 11 ms 1 > GET /hello.txt 2 > adding a header 2¢€ 1 € 200 after 24 ms 1 > GET /missing 2 > adding a header 2¢€ 1 ¢ 404 after 0 ms}}

And lines 28 to 32: an endpoint for slash, which prints a line too.

I sent three requests. Here’s the app’s real console. For `/`: one in, two in, the endpoint, then two out, and one out, with 200. The request went in through both middleware, reached the endpoint, and came back out in reverse order, like nested boxes. For `hello.txt`: one in, two in, two out, one out. No endpoint line! The static files middleware found the file in wwwroot, sent it, and didn’t call the next step.

The request never reached the endpoints. And for `/missing`: no file, no endpoint, so the answer is 404. But both middleware still ran. Every response, even the 404 had the `X-Cafe` header added. That’s why middleware is used for things that apply to every request: logging, error handling, security headers, and checking who’s logged in. The order you add them in matters, and you’ll study the pipeline in depth in Chapter 21.

### QUICK CHECK

{{picture 16-047-0 | QUICK CHECK. A request for /hello.txt was answered by UseStaticFiles. Did the endpoint for / run? Yes, every endpoint runs for every No: static files answered, so the pipeline o request Cs ) stopped there rc) Only if the file was missing D Yes, but after the response was sent Middleware that answers a request doesn't call next, so later steps never run. The console showed no endpoint line.}}

A quick check. A request for `hello.txt` was answered by use static files. Did the endpoint run?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. No. Static files answered, and didn’t call next, so the pipeline stopped there. The real console showed no endpoint line for that request. Only one endpoint, at most, runs for a request: the one that routing chose.

</details>

{{sim pipeline}}

## Static files {: data-t="2412" }

### A static file, and its headers

{{picture 16-048-0 | A static file, and its headers. Real output - .NET SDK 10.0.114 - answered by Pipeline $ curl -i http://LocaLhost:5212/hello. txt HTTP/1.1 200 OK Content-Length: 37 Content-Type: text/plain Date: (the date and time) Server: Kestrel Accept-Ranges: bytes ETag: '1dd6écf2c7259fa5' Last-Modified: Thu, 05 Nov 2026 06:56:27 GMT X-Cafe: Sunny Hello from a static file in wwwroot.}}

Here’s the real response for the static file. Content length, 37: the file’s size in bytes. Content type, `text/plain`, chosen from the file’s extension. And a few headers that help browsers avoid downloading the same file twice: accept ranges, E tag, and last modified. Plus our `X-Cafe` header. The rule to remember: only files inside wwwroot are served. Your C# code, your settings files, and everything else in the project stay private, even though they’re in the same folder. wwwroot stands for world wide web root: the part of the project that the world can see.
