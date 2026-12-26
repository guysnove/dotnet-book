---
chapter: 3
lesson: 2
---

# The backend

## Frontend architecture {: data-t="888" }

### Two ways to build a frontend

| Server-rendered pages | Client-rendered app |
| --- | --- |
| The server builds each page | JavaScript builds the page in the browser |
| The server sends finished HTML | The server sends data (JSON) |
| Simple and fast to load | Feels smooth, like an app |
| Each click often loads a new page | More JavaScript to write |
| Example: ASP.NET Core MVC | Examples: React, Angular, Blazor |

This course starts with server-rendered pages, then adds JavaScript and an API.

That brings us to frontend architecture. Architecture just means the overall design: how the pieces are arranged and how they work together. There are two main ways to build a frontend. The first is server-rendered pages. The server builds each complete HTML page and sends it to the browser, ready to display. This is simple, and pages load quickly. The downside is that many clicks load a whole new page. In this course, you’ll use ASP.NET Core MVC, which works this way, starting in Chapter 17.

The second is a client-rendered application. The server mostly sends data, and JavaScript in the browser builds and updates the page, just like Sunny Shop’s product list. This feels smooth, like an app on your phone, but it needs more JavaScript. Popular tools for this include React and Angular, and in the .NET world, Blazor. Many real applications mix both approaches, and so will TaskFlow. You’ll start with server-rendered pages, because they’re the easiest way to learn. Then you’ll add JavaScript and an API that sends data, in Chapters 15 and 26.

### Static and dynamic content

| Static: the same file for everyone | Dynamic: created fresh for each request |
| --- | --- |
| Logo, CSS and JavaScript files | Your cart, your orders, your tasks |
| Sent exactly as stored | Built by backend code |
| Easy to cache and very fast | Depends on who asks, and when |
| Sunny Shop’s `wwwroot` folder | Sunny Shop’s `/api/products` |

Most web apps serve both: static files for the frame, dynamic data for the content.

While we’re talking about the frontend, there’s a useful distinction you’ll hear often: static and dynamic content. Static content is the same for everyone. It’s stored as a file, and sent exactly as it is. Sunny Shop’s HTML, CSS, and JavaScript files are static. They live in a folder called wwwroot, and the server simply sends them. Static files are easy to cache, so they’re very fast. Dynamic content is created fresh for each request, by backend code.

Your shopping cart, your orders, and your list of tasks are dynamic, because they depend on who’s asking, and when. Sunny Shop’s `/api/products` is dynamic: if the shop added a product, the very next request would include it. Almost every web application serves both kinds. Static files provide the frame of the application, and dynamic data fills it with content. In TaskFlow, the page layouts and styles will be static, and your projects and tasks will be dynamic.

### One frontend, every screen size

| Screen | How the page fits |
| --- | --- |
| Phone | narrow: products stacked in one column, big buttons for fingers |
| Tablet | medium: two columns, more room for pictures |
| Laptop | wide: products side by side, more on the screen at once |

The same HTML for all three. CSS rearranges it to fit. This is called responsive design, and you’ll learn it in Chapter 14.

There’s one more big responsibility of the frontend that’s easy to forget. The same page must work on every kind of screen, because more than half of all web visits now come from phones. On a phone, the screen is narrow, so Sunny Shop’s products should stack in a single column, with buttons big enough for fingers. On a tablet, there’s room for two columns. And on a laptop, the products can sit side by side, with more on screen at once.

The clever part is that the HTML is identical in all three cases. Only the CSS rearranges things to fit the screen. This approach is called responsive design, and you’ll master it in Chapter 14. TaskFlow will work just as well on a phone as on a laptop.

## The backend {: data-t="1119" }

> **The backend runs on the server. It decides, protects and remembers.**
>
> Users never see it. They only see its answers.

Now, the backend. This is where you’ll spend most of your time in this course, writing C#. The backend is the part of the application that runs on the server. If the frontend presents, the backend decides, protects, and remembers, by working with the database. Users never see the backend directly. They only see its answers. In the restaurant, customers never see the kitchen. They only see the meals that come out of it.

### What the backend does

1. **Receives requests:** reads the method, path, headers and body.
2. **Checks the user:** who are you? Are you allowed to do this?
3. **Validates input:** is the data sensible? A quantity can’t be -5.
4. **Applies business rules:** prices, discounts, stock, deadlines.
5. **Talks to the database:** reads and saves information.
6. **Sends a response:** an HTML page or JSON data, plus a status code.

Here are the backend’s main jobs, roughly in the order they happen for each request. It receives the request, and reads its method, path, headers, and body. It checks the user. Who are you? Are you logged in? Are you allowed to do this? That’s authentication and authorization, Chapter 25. It validates the input. Is the data sensible? A quantity of minus five, or an email address without an at sign, should be rejected. It applies the business rules. These are the rules of the business itself: how prices are calculated, when a discount applies, whether there’s enough stock, or whether a task’s due date is in the past.

It talks to the database, reading and saving information. And it sends back a response: an HTML page, or data in JSON, along with the right status code.

### Sunny Shop’s backend, in C# (part 1)

{{code 03/ShopServer/Program.cs 1-15}}

Here’s Sunny Shop’s real backend, written in C# with ASP.NET Core. It’s short, but it does real work. We’ll look at it in two parts. The first lines create the web application, just like the tiny server in Chapter 2. These two lines tell the server to send the HTML, CSS, and JavaScript files to the browser when they’re requested. So this one server provides the frontend files too. Here is the shop’s list of products: three products, each with an id number, a name, and a price.

In a real shop, these would come from a database. We’re keeping them in memory to keep this example small. You’ll connect TaskFlow to a real database in Chapter 23. And this line creates an endpoint. An endpoint is a specific path that the backend answers. This one says: when a get request arrives for `/api/products`, send back the list of products. That’s exactly the request the JavaScript made.

### Sunny Shop’s backend, in C# (part 2)

{{code 03/ShopServer/Program.cs 17-28}}

Now the second part, which handles placing an order. This endpoint answers post requests to `/api/orders`. Remember, post means: create something new. The order arrives in the body of the request, with a product id and a quantity. First, the backend looks for the product with that id. If there’s no such product, it returns 400, `BadRequest`. That’s validation: never trust that the request makes sense. Then it applies a business rule: the total is the product’s price, multiplied by the quantity.

Notice that the price comes from the backend’s own list, not from the browser. Users can’t change it. And finally it returns 201, created, along with the new order’s details. The last lines start the server on port 5080, and describe the shape of a product and an order request.

### JSON: how data travels between frontend and backend

```json
{ "name": "Sunglasses", "price": 24.00 }
```

> JSON (JavaScript Object Notation): names and values, in plain text that any language can read.

When the frontend and backend exchange data, rather than whole pages, they almost always use a format called JSON. It stands for JavaScript Object Notation, and it’s often pronounced jason. JSON is plain text. Curly brackets hold an object, a thing with named properties. Each property is a name in double quotes, a colon, and a value. So this says: here is something whose name is Sunglasses, and whose price is 24. Square brackets hold a list of values. Because JSON is just text with simple rules, every programming language can read and write it. C# on the server, and JavaScript in the browser, understand each other perfectly through JSON.

### Real requests to Sunny Shop’s backend

```text
$ curl -i http://localhost:5080/api/products
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

[{"id":1,"name":"Umbrella","price":18.50},{"id":2,"name":"Sunglasses",
  "price":24.00},{"id":3,"name":"Water bottle","price":9.99}]
$ curl -i -X POST http://localhost:5080/api/orders -d '{"productId":2,"quantity":3}'
HTTP/1.1 201 Created
Location: /api/orders/1001

{"orderId":1001,"name":"Sunglasses","quantity":3,"total":72.00}
$ curl -i -X POST http://localhost:5080/api/orders -d '{"productId":99,"quantity":1}'
HTTP/1.1 400 Bad Request

"No such product"
```

Let’s talk to this backend directly, without a browser, using curl. These are real requests and real responses. To keep the screen readable, I’ve hidden a few headers, and the content type header that was sent with each order request. First, get `/api/products`. The answer is 200 OK, with content type `application/json`, and a body that’s a JSON list of the three products. Square brackets for the list, curly brackets for each product. This is exactly what the frontend’s JavaScript received.

Second, a post to `/api/orders`, with a JSON body saying: product two, quantity three. The backend answers 201 created, and tells us the new order’s details. Three pairs of sunglasses at 24 dollars: a total of 72. The backend did the maths, using its own prices. And third, an order for product 99, which doesn’t exist. The backend’s validation caught it, and answered 400 `BadRequest`. The bad order was never accepted.

### An API: the backend’s menu of requests

| Method and path | What it does | Response |
| --- | --- | --- |
| `GET /api/products` | lists all products | 200 and a JSON list |
| `POST /api/orders` | places an order | 201 and JSON, or 400 |
| `GET /api/orders/1001` | shows one order’s details | 200, or 404 (not built yet) |

API means Application Programming Interface: an agreed list of requests a program will answer.

What we’ve just been using has a name: an API. That stands for application programming interface. Don’t let the long name worry you. An API is simply an agreed list of requests that a program will answer, and what it will answer with. It’s like a restaurant’s menu. The menu tells customers exactly what they can order. Sunny Shop’s API menu has, so far, get `/api/products`, which lists all the products, and answers 200 with a JSON list.

And post `/api/orders`, which places an order, and answers 201 with the order’s details, or 400 if the order doesn’t make sense. A real shop would also offer something like get `/api/orders/10` oh one, to see one order’s details. Our tiny shop hasn’t built that yet, so it would answer 404. The API is the contract between frontend and backend. As long as both sides keep to it, each can be changed independently. You’ll design and build TaskFlow’s API in Chapter 26, and even generate documentation for it automatically.

What does Sunny Shop’s backend answer? Predict the status code. Umbrella has the id 1.

{{ask ch3-predict}}

### One backend, many frontends

{{picture 03-027-0 | A website in a browser and a phone app both talk to the same backend API, with the same rules for everyone. The backend talks to one database, the one source of truth.}}

Here’s a big advantage of putting the rules in the backend and offering an API. Many different frontends can share one backend. A shop’s website, running in a browser,  and its phone apps, on iPhone and Android,  can all send requests to the same backend API. Every customer, on every device, gets the same prices and the same rules, because the rules live in one place. And all of them read and write the same database, so an order placed on your phone appears on the website instantly. Developers call this having one source of truth.

## Backend architecture {: data-t="1642" }

### Backend architecture: layers with one job each

{{picture 03-028-0 | Three layers, from top to bottom. Presentation layer: endpoints and pages that receive requests and send responses. Business logic layer: the rules, such as prices, stock, permissions and deadlines. Data access layer: reads and writes the database.}}

Sunny Shop’s backend is tiny, so everything sits in one file. Real backends are much bigger, so developers organise them into layers, each with one job. This is called separation of concerns. Here’s the most common arrangement. The presentation layer is the front door of the backend: the endpoints and pages that receive requests and send responses. It deals with HTTP, and nothing else. The business logic layer holds the rules of the business: how prices are calculated, who is allowed to do what, and what makes a task overdue.

It doesn’t know anything about HTTP or databases. It just applies the rules. And the data access layer is the only part that talks to the database, reading and saving information. Why bother? Because each layer can be understood, tested, and changed on its own. If the business changes its discount rules, you change one place. If you move to a different database, you change one place. In Chapter 21, you’ll reorganise TaskFlow into layers like these, using a technique called dependency injection.

### Backend languages: C# and its neighbours

| Language | Common frameworks | Used by many… |
| --- | --- | --- |
| C# | ASP.NET Core | banks, healthcare, governments, games, startups |
| Java | Spring | large companies and banks |
| Python | Django, FastAPI | startups, data and AI companies |
| JavaScript, TypeScript | Node.js, Express | web companies, startups |
| Go | standard library, Gin | cloud and infrastructure companies |

The ideas are the same in every language. What you learn here transfers.

Backends can be written in many languages. In this course, you’ll use C# with ASP.NET Core, which is fast, secure, and widely used in banking, healthcare, government, and many other industries. Here’s C#, with its framework, ASP.NET Core. Java, with a framework called Spring, is popular with large companies. Python, with Django or Fast API, is popular with startups and data companies. JavaScript, and its stricter cousin TypeScript, can also run on servers, using `Node.js`.

And Go is popular for cloud infrastructure. Here’s the reassuring part. The ideas are the same in every language: requests, responses, endpoints, validation, business rules, and databases. Once you understand them in C#, learning another backend language is mostly learning new spelling.

## The backend {: data-t="1801" }

### The tools you’ll use for each tier

| Tier | You’ll write it in… | You’ll test and inspect it with… |
| --- | --- | --- |
| Frontend | Visual Studio Code | the browser and its developer tools |
| Backend | Visual Studio Code and the .NET SDK | `dotnet run`, curl, the debugger, logs |
| Database | SQL, then Entity Framework Core | SQLite tools, queries, migrations |
| All of it | Git and GitHub | automated tests and GitHub Actions |

You’ll install the core tools in Chapter 4.

Here’s a preview of the tools you’ll use to build each tier. You don’t need to remember them now. Each will be introduced carefully when you need it. For the frontend, you’ll write code in an editor called Visual Studio Code, and test it in the browser, using the developer tools you met in Chapter 2. For the backend, you’ll also use Visual Studio Code, together with the .NET software development kit, or SDK, which builds and runs C# programs.

You’ll test it with dotnet run, with curl, with the debugger, and by reading logs. For the database, you’ll write SQL at first, and later use a library called Entity Framework Core, which lets your C# code work with the database more easily. And across everything, you’ll use Git and GitHub to save the history of your work, plus automated tests that check your code every time you change it. You’ll install the core tools, step by step, in the very next chapter.
