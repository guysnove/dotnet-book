---
chapter: 17
lesson: 2
---

# Routes, controllers and results

## Routing {: data-t="1283" }

### The default route

{{picture 17-018-0 | The default route. (controller=Home)/(action=Index)/(id?) Part 1 of the path names the controller, part 2 the action, part 3 an optional id.}}

Let’s take apart the most important line in `Program.cs`: the default route’s pattern. A route is a rule that matches an address, and decides which code answers it. The pattern has three parts, separated by slashes, each in curly brackets. The first part of the path names the controller. The second part names the action, which is a method inside that controller. And the third part is an optional value called id, usually a number, like the number of a task.

The equals signs give default values. If the address has no controller part, the controller is Home. If it has no action part, the action is Index. And the question mark after id means id is optional: the address can leave it out completely. Routes like this one, defined once in `Program.cs`, are called conventional routes. Chapter 18 is all about routing, and shows other ways too.

### How addresses become controllers and actions

{{picture 17-019-0 | How addresses become controllers and actions. Address Controller class Action method id HomeController Index /Home/Privacy HomeController Privacy /Tasks TasksController Index /Tasks/Details/2 TasksController Details /Hello/Greet?name=Ana HelloController Greet — (name = Ana)}}

Here are some addresses, and where the default route sends them. Just slash, with nothing after it. There’s no controller part, so it’s the default, Home. And no action, so Index. The home controller’s index method answers it. That’s the home page you just saw. `/Home/Privacy`: the home controller, and its privacy method. Notice that the address says Home, but the class is called `HomeController`. ASP.NET Core adds the word Controller for you. You never write it in addresses. `/Tasks`: a tasks controller, and the default action, Index.

The template doesn’t have a tasks controller yet. You’ll write it later in this chapter. `/Tasks/Details/2`: the tasks controller, the details method, and id equals two. The method will receive the number two, and show task number two. And `/Hello` `/greet`, question mark, `Name=Ana`. The part after the question mark is the query string, from Chapter 16. It isn’t part of the route, but an action can still read it, as you’ll see in a moment.

### Addresses that match nothing

{{picture 17-020-0 | Addresses that match nothing. Cx x) Real output - .NET SDK 10.0.114 - asking the fresh template $ curl -i http://localhost:5135/Home/Privacy HTTP/1.1 200 OK $ curl -i http://Localhost :5135/Home/Nope HTTP/1.1 404 Not Found Content-Length: 0 $ curl -i http://localhost:5135/Tasks HTTP/1.1 404 Not Found Content-Length: 0}}

Let’s test this on the fresh template, with curl, showing just the start of each real response. `/home` `/Privacy`: 200 OK. The home controller has a privacy method. `/home` `/Nope`: 404 not found. The home controller exists, but it has no method called Nope. And the content length is zero: the response has no body at all. And `/tasks`: also 404 because there’s no tasks controller yet. When a route can’t find a matching controller and action, the answer is 404. Keep this in mind: when you get an unexpected 404 the first thing to check is the spelling of the controller and the action.

## Controllers {: data-t="1491" }

### The template’s HomeController

{{code 17/TaskFlow_0_Template/Controllers/HomeController.cs 1-16}}

Now let’s look at a controller. Here’s the template’s home controller. Lines 1 to 3: using lines, for the namespaces this file needs. `Microsoft.ASP`.NET Core dot MVC contains the controller base class. And line 5 puts this class in the namespace `TaskFlow.ControLlers`. Line 7: public class `HomeController`, colon, controller. The colon means inherits from, which you learned in Chapter 10. Home controller inherits from a class called Controller, which ASP.NET Core provides. It gives our class lots of useful methods, like View, that you’ll use in every action. Two rules: the class must be public, and its name must end in Controller.

Lines 9 to 12: the Index action. Every public method in a controller is an action, which means it can answer requests. It returns an `IActionResult`: an interface for any kind of answer, a page, text, a redirect, or an error. And return View means: find the view for this action, and send it as the page.

{{code 17/TaskFlow_0_Template/Controllers/HomeController.cs 9-24}}

Lines 14 to 17: the Privacy action, which works the same way. And lines 19 to 23: the Error action, used by the friendly error page in Production. The line above it, in square brackets, is an attribute. Attributes add extra information to a method or class. This one tells browsers not to keep a copy of the error page. You’ll use attributes a lot, starting in this chapter.

### A practice project: MvcBasics

{{picture 17-023-0 | A practice project: MvcBasics. dotnet new mvc -n MvcBasics, plus one HelloController A small playground for trying every kind of action result before we build TaskFlow.}}

Before we build TaskFlow’s pages, let’s practise in a playground. I created a second project, with dotnet new MVC, `-n` MVC Basics, and added one controller of my own, called `HelloController`. It’s in this chapter’s code folder. It contains one small action for each kind of answer a controller can give. Trying them in a separate project means you can experiment freely, without breaking TaskFlow.

### MvcBasics: HelloController

{{code 17/MvcBasics/Controllers/HelloController.cs 3-18}}

Here’s hello controller. Let’s read it a few actions at a time. Lines 6 and 7 are comments that sum up the rules: a controller is a class whose name ends in Controller, and each public method is an action that answers one kind of request. Lines 11 to 14: Index. It returns Content, with the text hello from a controller. Content sends plain text, with no HTML. Because Index is the default action, the address `/Hello` is enough to reach it.

{{code 17/MvcBasics/Controllers/HelloController.cs 34-49}}

Lines 17 to 25: Greet. Look at its parameters: a string called name, and an int called id, both with question marks, so both can be missing. ASP.NET Core fills them in automatically, from the request. Name can come from the query string, and id from the route. This automatic filling-in is called model binding, and Chapter 19 explains it fully. The method creates a Greeting object, a small model, with a default name of friend. Then return View, greeting: show the Greet view, and give it this model.

{{code 17/MvcBasics/Controllers/HelloController.cs 48-63}}

Lines 28 to 32: Menu. It returns Json, with two items. Json turns C# objects into JSON data, exactly like returning an object from map get in Chapter 16.

### Three addresses, one action

{{picture 17-027-0 | Three addresses, one action. Real output - .NET SDK 10.0.114 - answered by MvcBasics $ curl -i http://localhost :5267/Hello HTTP/1.1 200 OK Content-Length: 24 Content-Type: text/plain; charset=utf-8 Date: (the date and time) Server: Kestrel Hello from a controller!}}

Lines 35 to 43: Item, with an id. If the id is less than one, or bigger than the number of cakes, it returns `NotFound`, which means 404. Otherwise, it returns the cake’s name as text. Lines 46 to 49: Old. It returns `RedirectToAction`, index, which tells the browser to go to another address instead.

And the last two actions, Razor and Missing, both return View. We’ll use them when we look at views. Missing contains a mistake, on purpose.

Let’s call it. Curl `-i`, `/Hello`. 200 OK. Content type: `text/plain`. And the body: hello from a controller. The default action, Index, answered.

{{picture 17-030-0 | Three addresses, one action. Real output - .NET SDK 10.0.114 - answered by MvcBasics $ curl -i http://Localhost :5267/hello/index HTTP/1.1 200 OK Content-Length: 24 Content-Type: text/plain; charset=utf-8 Date: (the date and time) Server: Kestrel Hello from a controller!}}

Now `/hello/index`, all in small letters. Exactly the same answer. Routes in ASP.NET Core don’t care about capital letters.

And `/Hello` in capitals, `/Index`, with an extra /at the end. Still the same. So all three addresses reach the same action. That’s convenient, but it’s good style to pick one form, usually the one with capitals, like `/hello/index`, and to always write links that way.

## Action results {: data-t="1845" }

### What an action can return

{{picture 17-032-0 | What an action can return. You write The response Use it for return View(); 200, HTML from the action's view web pages: most actions return View(model); 200, the view, filled with the model pages that show data return Content('text'); 200, text/plain quick tests return Json(data); 200, application/json data for JavaScript return NotFound(); 404, empty body a missing item return RedirectToAction('Index'); 302, Locatio…}}

Every one of these methods creates an action result: a description of the answer. The controller class provides them all. Here are the ones you’ll use most. View, with nothing inside the brackets: show the view for this action. And View, with a model: show the view, and give it this data. These two are what most actions return. Content sends plain text. It’s handy for quick tests. Json sends data as JSON, for JavaScript to use. `NotFound` sends 404, with an empty body. `RedirectToAction` sends 302, found, with a header called Location, that tells the browser where to go instead.

You’ll use this after every form, as you’ll see later. And `BadRequest` sends 400 for a request that makes no sense. Let’s see the real answers.

### JSON, text and 404

{{picture 17-033-0 | JSON, text and 404. Real output - .NET SDK 10.0.114 - answered by MvcBasics $ curl -i http://Localhost:5267/Hello/Menu HTTP/1.1 200 OK Content-Type: application/json; charset=utf-8 [('name': 'Coffee', 'price':2.20),('name':'Tea', 'price':1.80)] $ curl -i http://Localhost:5267/Hello/Item/2 HTTP/1.1 200 OK Cake 2: Carrot cake $ curl -i http://Localhost:5267/Hello/Item/9 HTTP/1.1 404 Not Found Content-Length: 0}}

`/Hello/Menu`: 200 content type `application/json`, and the two items. Notice that the names became small letters at the start: name and price, not Name and Price. ASP.NET Core does this on purpose, because small first letters are the usual style in JavaScript. `/Hello/Item/2`: the id, two, came from the address. The answer: cake two, carrot cake. Slash `Item/9`: 404 with an empty body. Our own code returned `NotFound`, because there are only three cakes.

{{picture 17-034-0 | JSON, text and 404. Real output - .NET SDK 10.0.114 - answered by MvcBasics $ curl -i http://localhost :5267/Hello/Item/abc HTTP/1.1 404 Not Found Content-Length: 0}}

And `/item/abc`. Also 404. But be careful about why, because it’s not what you might guess. The route matched: item, with an id of abc. Then ASP.NET Core tried to turn abc into an int, and couldn’t. When that happens, the parameter gets its default value, which for an int is zero. Then our own check saw zero, which is less than one, and returned `NotFound`. So this 404 came from our code. Without that check, the action would have happily looked for cake number zero. Never assume that a parameter was filled in correctly: check it.

### A 404 from NotFound(), in a browser

{{picture 17-035-0 | A 404 from NotFound(), in a browser. e e localhost:5267/Hello/Item/9}}

And here’s the same 404 `/Hello/Item/9`, opened in Chromium. A completely blank page. That’s because `NotFound` sends no body: no HTML at all. The browser has nothing to draw. It’s correct, but not very friendly. A visitor would think the site is broken. In Chapter 18, you’ll add a proper not found page, with a helpful message. For now, just remember: an empty white page often means a 404 and you can check by looking at the status code, with curl, or in the browser’s developer tools, on the Network tab.

### A redirect, and an unknown controller

{{picture 17-036-0 | A redirect, and an unknown controller. Cx x) Real output - .NET SDK 10.0.114 - answered by MvcBasics $ curl -i http://Localhost :5267/Hello/O1d HTTP/1.1 302 Found Location: /Hello Content-Length: 0 $ curl -i http://localhost:5267/Goodbye HTTP/1.1 404 Not Found Content-Length: 0}}

`/Hello/Old`: 302 found, and a Location header: `/Hello`. Curl doesn’t follow redirects unless you ask it to, so it just shows us the redirect itself. A browser does follow it. When I opened `/Hello/Old` in Chromium, it immediately asked for `/Hello`, and the address bar ended up showing /Hello. `RedirectToAction` used the name of the action, Index, and the routing system worked out the address, `/Hello`. Index is the default, so it isn’t written. And `/Goodbye`: 404. There’s no goodbye controller, so no route matches.
