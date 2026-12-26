---
chapter: 26
lesson: 5
---

# OpenAPI and minimal APIs

## Describing the API: OpenAPI {: data-t="4301" }

### How does anyone know what your API accepts?

{{picture 26-088-0 | How does anyone know what your API accepts?. OpenAPI: a standard JSON description of an API. Addresses, methods, what to send, what comes back. Written for programs, and readable by people.}}

Imagine a colleague is writing the phone app. How do they know which addresses exist, what JSON to send, and which status codes can come back? You could write it all in a document, and then forget to update it. There’s a standard for this, called OpenAPI. An OpenAPI document is a JSON file that describes an API: every address, every method, what to send, and what comes back. ASP.NET Core can generate it from your code, so it’s always up to date.

And tools can read it: to show interactive documentation, to test the API, or even to generate client code for the phone app.

### Program.cs: AddOpenApi and MapOpenApi

{{picture 26-089-0 | Program.cs: AddOpenApi and MapOpenApi. TaskFlow/Program.cs ( app.MapOpenApi() .ALLowAnonymous();}}

Three steps. First, add the package: dotnet add package `Microsoft.ASP`.NET `Core.Open` API. Second, in the services, `AddOpenApi`, which you saw a moment ago. And third, here: `MapOpenApi`, which publishes the document at `/openapi/v1.json`. I put it inside the If Development block, next to the routes list from Chapter 20. Whether to publish your API’s description in production is a decision: for a public API, yes; for a private one, maybe not. And Allow Anonymous, because the fallback policy would otherwise require a sign-in for the description too.

### GET /openapi/v1.json

{{picture 26-090-0 | GET /openapi/v1.json. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - the start of the document, then every operation it lists $ curl localhost:5135/openapi/v1.json ( 'openapi': '3.1.1', 'info': ( 'title': 'TaskFlow I vi', 'version': '1.0.0' Io 'servers': [ ( 'url': 'http://Localhost :5135/' ) I, 'paths': (}}

Here’s the real document. It starts with the OpenAPI version, 3.1.1, a title, TaskFlow, v one, and the server’s address.

{{picture 26-091-0 | GET /openapi/v1.json. Cx x) Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - the start of the document, then every operation it lists $ # every path, method and status code in the document GET /debug/routes 200 GET /api/tasks 200 POST /api/tasks 201 400 GET /api/tasks/(id) 200 404 PUT /api/tasks/(id) 200 400 404 409 DELETE /api/tasks/(id) 204 404 POST /api/tasks/(id)/done 204 404}}

The full document is long, so I summarised it: every path, every method, and the status codes it lists. All six of our actions are there, with their codes: 201 and 400 for creating; 200 400 404 and 409 for updating. And notice the first line: `debug/routes`, the development-only endpoint from Chapter 20, is included too, because it’s a minimal API endpoint. More on those soon.

### Before and after [ProducesResponseType]: POST /api/tasks

{{picture 26-092-0 | Before and after [ProducesResponseType]: POST /api/tasks. Before After what the document said at first with the attributes @ 200 OK: text/plain, application/json, text/json @ 201 Created: application/json @ no 201, no 400 e 400 Bad Request: application/json}}

Now, those status codes. When I first generated the document, before adding the `ProducesResponseType` attributes, it said something wrong. For creating a task, it said: 200 OK, as plain text, or JSON, or `text/json`. But Create never answers 200. It answers 201, or 400. The generator only sees the return type, Action Result of Task DTO, and guesses. After adding `ProducesResponseType`, 201 Created, and 400 Bad Request, and Produces `application/json` at the top of the class: 201, and 400 both JSON.

Now the document tells the truth. That’s the lesson: OpenAPI describes what your code declares, not what it actually does at run time. If the description is wrong, the phone app’s developer will write the wrong code. So declare your status codes, and check the document.

### CHECKPOINT - PAUSE AND THINK

{{picture 26-093-0 | CHECKPOINT - PAUSE AND THINK. You delete [ProducesResponseType(201)] from Create What changes when a client POSTs a valid task? A) It now gets 200 bs Nothing: it still gets 201; only the OpenAPI document changes © Itgets 500 D The Location header disappears}}

A checkpoint. You delete the `ProducesResponseType` 201 attribute from Create. What changes when a client posts a valid task?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 26-093-2 | CHECKPOINT - PAUSE AND THINK. You delete [ProducesResponseType(201)] from Create. What changes when a client POSTs a valid task? Nothing: it still gets 201; only the A) It now gets 200 Cs ) OpenAPI document changes © Itgets 500 D The Location header disappears The attribute describes; CreatedAtAction decides what's actually sent.}}

B. Nothing, for the client. `CreatedAtAction` still sends 201 with a Location. Only the OpenAPI document changes, and goes back to describing it wrongly. The attribute describes; the code decides.

</details>

### Your validation rules, in the document

{{picture 26-094-0 | Your validation rules, in the document. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - components > schemas > Taskinput (part) $ # what a client must send: TaskInput ( “required”: [ 'title', “priority” 1, “properties”: ( 'title': ( 'maxLength': 80, “minLength': 3, “type: [ 'null', 'string' 1 , “priority”: ( 'type': 'string' , 'notes': ( 'maxLength': 500, 'minLength': 0, “type: [ 'null', 'string' i ) ) )}}

The document also describes the JSON bodies. Here’s part of `TaskInput`’s description. Title and priority are required. Title: a string, with a minimum length of three, and a maximum of 80. Notes: at most 500. Those numbers come straight from the String Length attributes on `TaskInput`. So the rules you wrote for the form are now published, in a standard form, for any client to read. But not all of them. Look at priority: just type string.

The Allowed Values attribute, High, Medium or Low, didn’t make it into the document. The API still enforces it, as you saw with Urgent. The description is simply less complete than the code. Generated documents are a great start, but read them, and add a sentence of documentation where they fall short. Tools like Swagger UI or Scalar can turn this document into a web page, where you can read about each endpoint and try it. They’re separate packages, and you’ll find links in the resources. The document itself is the important part: it’s what all those tools read.

### What people do with an OpenAPI document

{{picture 26-095-0 | What people do with an OpenAPI document. Interactive documentation a web page listing every endpoint, with a Try it button client code generators C#, TypeScript or Swift classes for calling your API Testing tools import the API, then send requests from a list Reviewing changes compare two versions: did we break anything?}}

Why does a machine-readable description matter so much? Because of what tools can do with it. Interactive documentation: a web page listing every endpoint, often with a Try it button. Client code generators, which read the document, and write the classes a phone app needs to call your API, in its own language. Testing tools, which import the API, so you can send requests by choosing from a list. And reviewing changes: save the document from each version, and compare them. If a field disappeared, a client may break. The document makes that visible.

## Minimal APIs {: data-t="4691" }

### Minimal APIs: endpoints without controllers

{{picture 26-096-0 | Minimal APIs: endpoints without controllers. app.MapGet('/menu', () > menu); One line: an address, and a lambda that answers it. You've already written one: /debug/routes.}}

ASP.NET Core offers a second way to write an API, called minimal APIs. No controller class, no attributes on methods: you call `MapGet`, Map Post and so on, with an address and a lambda, a small function written inline, which you learned in Chapter 11. You’ve already written one: the `debug/routes` endpoint, in Chapter 20, was a `MapGet` with a lambda. Minimal APIs suit small services, and they’re popular in new projects. Let’s build a small one from scratch: a café’s menu, in Minimal API Lab.

### MinimalApiLab: setup and the first endpoints

{{code 26/MinimalApiLab/Program.cs 9-23}}

The project came from dotnet new web, the emptiest template. Then the builder, with two services. `AddValidation`, new in .NET 10, checks validation attributes, like Required and Range, on minimal API parameters. Remember that line. And `AddProblemDetails`, for error answers in the `ProblemDetails` format. The data: a list in memory, with three items: espresso, cappuccino, croissant, with prices. It empties every time the app stops, which is fine for a lab. MenuItem is a record, declared at the bottom of the file.

The simplest endpoint: Map Get slash, returning an anonymous object, with the café’s name and the number of items. Return any object, and it’s sent as JSON, with 200.

{{code 26/MinimalApiLab/Program.cs 16-31}}

`MapGroup` `/menu` creates a route group: every endpoint mapped on group starts with `/menu`. It’s the minimal API version of a controller’s Route attribute. The first one: get `/menu`, with a parameter, max, a nullable decimal. Parameters that aren’t in the address are read from the query string. So `/menu`, question mark, `max=3`, gives only items up to three.

### CHECKPOINT - PAUSE AND THINK

{{picture 26-099-0 | CHECKPOINT - PAUSE AND THINK. var group = app.MapGroup('/menu'); group.MapDelete('/(id:int)', ...) — which address does it answer? © DELETE /tia) © DELETE /group/(id) D GET /menu/(id) A route group adds its prefix to every endpoint mapped on it.}}

A checkpoint. With var `group = app.MapGroup` `/menu`, which address does `group.MapDelete`, with id, answer?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Delete `/menu` `/id`. The group adds its prefix to every endpoint mapped on it, like Route on a controller class. Change the prefix in one place, and every endpoint follows.

{{code 26/MinimalApiLab/Program.cs 33-48}}

Get `/menu` `/id`. Look at what’s before the lambda: Results of Ok of MenuItem, and `NotFound`. That’s the lambda’s return type, and it lists every possible answer. Inside, `TypedResults.NotFound`, or `TypedResults.Ok` with the item. If you tried to return something not on the list, it wouldn’t compile. And the OpenAPI generator can read the list, so no Produces Response Type attributes are needed. `MapPost`: a parameter of type New MenuItem, read from the JSON body. Create the item with the next id, add it, and return `TypedResults.Created`, with its address: 201, with a Location.

{{code 26/MinimalApiLab/Program.cs 37-52}}

And `MapDelete`: `RemoveAll` returns how many items it removed. More than zero: `NoContent`. Otherwise: `NotFound`.

</details>

### The records: what goes out, what comes in

{{code 26/MinimalApiLab/Program.cs 54-61}}

At the bottom, two records. MenuItem: what the API sends. And New MenuItem: what a client may send to add one. Only a name and a price, no id: the server chooses the id. The same idea as Task Input: a separate class for input. With rules: the name is required, 2 to 40 characters. The price must be between 50 cents and 50. And notice the word public, and the comment above it. That word cost me some time, as you’ll see in a moment.

## Minimal APIs: running it {: data-t="4965" }

### Reading the menu

{{picture 26-103-0 | Reading the menu. Real output - .NET SDK 10.0.114 - MinimalApiLab, curl -i $ curl -i Localhost:5461/ HTTP/1.1 200 OK Content-Type: application/json; charset=utf-8 ('cafe':'Bean There', 'items' :3) $ curl -i 'Localhost:5461/menu?max=3' HTTP/1.1 200 OK Content-Type: application/json; charset=utf-8 [('id':1,'name':'Espresso', 'price':2.20),('id':3,'name':'Croissant','price':2.50)]}}

Running it. Slash: the anonymous object as JSON. Cafe, Bean There, items three. Notice the names became cafe and items, with small letters, just as with controllers. Menu, max three: espresso and croissant. Cappuccino costs 3.10, so it’s left out.

{{picture 26-104-0 | Reading the menu. Real output - .NET SDK 10.0.114 - MinimalApiLab, curl -i $ curl -i Localhost:5461/menu/2 HTTP/1.1 200 OK Content-Type: application/json; charset=utf-8 ('id':2,'name': 'Cappuccino', 'price':3.10) $ curl -i Localhost:5461/menu/9 HTTP/1.1 404 Not Found Content-Length: 0}}

Menu two: the cappuccino. And menu nine: 404 with content length zero. No `ProblemDetails` body, even though I added the `ProblemDetails` service. That service writes bodies for errors that go through it, like validation; a bare `NotFound` result has no body, unless you also add the status code pages middleware. A small difference from the controller, where `NotFound` came with a body.

### Adding: 201, and validation

{{picture 26-105-0 | Adding: 201, and validation. Real output - .NET SDK 10.0.114 - MinimalApiLab, three POSTs $ curl -i -X POST Localhost:5461/menu -H 'Content-Type: application/json' \ --data '('name':'Flat white', 'price':3.40)' HTTP/1.1 201 Created Content-Type: application/json; charset=utf-8 Location: /menu/4 ('id':4,'name':'Flat white','price':3.40)}}

Adding a flat white, at 340. 201, Created, Location `/menu/4`, and the new item.

{{picture 26-106-0 | Adding: 201, and validation. Real output - .NET SDK 10.0.114 - MinimalApiLab, three POSTs $ curl -i -X POST Localhost:5461/menu --data 'name=Tea' HTTP/1.1 415 Unsupported Media Type Content-Length: 0}}

Now a bad one: an empty name, and a price of 99. 400, with `ProblemDetails`, and both errors. Name: the Name field is required. An empty string counts as missing. And Price: must be between 0.5 and 50. Those are the attributes’ default messages, because I didn’t write my own.

### Every request to the café menu

{{picture 26-107-0 | Every request to the café menu. GET/ 200 OK GET /menu 200 OK GET /menu?max=3 200 OK 200 OK GET /menu/2 GET /menu/9 404 Not Found}}

And a request that isn’t JSON at all: `--data`, without the content type, sends a form instead. 415, Unsupported Media Type: this endpoint only reads JSON. Another status code worth recognising.

{{picture 26-108-0 | Every request to the café menu. GET/ 200 OK GET /menu 200 OK GET /menu?max=3 200 OK 200 OK GET /menu/2 GET /menu/9 404 Not Found POST /menu 201 Created POST /menu 400 Bad Request POST /menu 400 Bad Request POST /menu 415 Unsupported Media Type DELETE /menu/1 204 No Content DELETE /menu/1 404 Not Found GET /menu 200 OK}}

Here’s every request I sent to the café menu, with its real status, in order. The café’s name. The whole menu. Up to three: two items. Item two. Item nine: `NotFound`. Adding a flat white: created. An empty name and a price of 99: bad request. No name at all: bad request. Required catches a missing field, and an empty one. Not JSON: unsupported media type. Deleting item one: `NoContent`. Deleting it again: `NotFound`. And the menu at the end: espresso is gone, and the flat white is there. Notice the invalid item from the experiment with internal records isn’t here: that was a separate copy of the lab.

### CHECKPOINT - PAUSE AND THINK

{{picture 26-109-0 | CHECKPOINT - PAUSE AND THINK. group.MapGet('/', (decimal? max) > ...) — where does max come from in GET /menu?max=3? © The JSON body rB The route A simple parameter that isn't in the route template is read from the query string.}}

A checkpoint. In the menu endpoint, where does max come from, in `/menu`, question mark, `max=3`?

<details class="answer" markdown="1"><summary>Show the answer</summary>

C. The query string. A simple parameter, like a number, that isn’t named in the route template, is read from the query string. That’s why max is nullable: without it, the whole menu comes back.

</details>

### The surprise: one word, and no validation at all

{{picture 26-110-0 | The surprise: one word, and no validation at all. Cx x) Real output - .NET SDK 10.0.114 - the same lab with 'record' instead of 'public record' $ # Program.cs: record NewMenuItem(...) € no 'public' dotnet build Build succeeded. 0 Warning(s) 0 Error(s) $ curl -i -X POST Localhost:5461/menu -H 'Content-Type: application/json' \ --data '('name':'','price':99)' HTTP/1.1 201 Created Location: /menu/4 ('id':4,'name':'','pr…}}

Now the surprise. My first version of this lab wrote record New MenuItem, without the word public. Records declared like that are internal: visible only inside the project. That’s normally fine. Here’s what happened. The build: succeeded, zero warnings, zero errors. Then the same bad request: an empty name, and a price of 99. 201 Created. The invalid item was added to the menu. No error, no warning in the log. The validation simply didn’t run.

Why? `AddValidation` works with a source generator: code that runs during the build, and writes extra code describing which types to check. In my test, it didn’t pick up the internal records, so there was nothing to check. Microsoft’s documentation says it plainly: when that information is missing, invalid input reaches the endpoint, and nothing is logged. Adding public fixed it. The lesson is bigger than this one case: never assume validation works. Send a bad request, and see it fail. That takes ten seconds, and it’s the only proof.

### Controllers or minimal APIs?

{{picture 26-111-0 | Controllers or minimal APIs?. Shape a class, an action per method a Map... call per endpoint Validation automatic with [ApiController] AddValidation (.NET 10): check it works Status codes for [ProducesResponseType] Results<...> and TypedResults OpenAPI Filters, model binding the full MVC system simpler, lighter Good for larger APIs, shared rules small services, quick endpoints}}

So which should you use? Both are fully supported, and many apps mix them, as TaskFlow does. Shape: a controller groups actions in a class. A minimal API is one Map call per endpoint. Validation: automatic with `ApiController`. With minimal APIs, `AddValidation`, which you now know to test. Describing status codes: attributes for controllers, typed results for minimal APIs. Controllers come with the full MVC system: filters, like the anti-forgery filter, and model binding from many sources. Minimal APIs are simpler and a little faster to start.

A reasonable rule: for an API that’s part of a larger MVC app, like TaskFlow, controllers keep things consistent. For a small separate service, minimal APIs are less code. Neither is wrong.

### CHECKPOINT - PAUSE AND THINK

{{picture 26-112-0 | CHECKPOINT - PAUSE AND THINK. In a minimal API, which return type lets OpenAPI see both 200 and 404? A) object rB IResult Results<...> lists every possible answer in the type itself.}}

A checkpoint. In a minimal API, which return type lets OpenAPI see both 200 and 404?

<details class="answer" markdown="1"><summary>Show the answer</summary>

C. Results of Ok of MenuItem, and `NotFound`. The possible answers are part of the type, so the compiler checks them, and OpenAPI can read them.

</details>
