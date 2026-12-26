---
chapter: 21
lesson: 9
---

# Case study: “Hello Ben?”

## Case study: ’Hello Ben?’ {: data-t="6720" }

### Case study: “Hello Ben?”

{{picture 21-156-0 | Case study: “Hello Ben?”. Ana asks for her orders, and the page greets Ben; never happens when you test alone. It happens when two visitors arrive at the same moment.}}

Now this chapter’s case study. It’s based on one of the most serious kinds of bug a web app can have: showing one person’s information to someone else. And it’s sneaky, because it never appears when you test the app on your own. The app is tiny, called Case Visitor. A visitor gives their name, a stand-in for signing in, which arrives in Chapter 25, and the page says: hello, and the name, here are your orders. Let’s look at the code first, and see if you can spot the problem before I show you.

### Step 0: the bug report

{{picture 21-157-0 | Step 0: the bug report. From: Ana Subject: Wrong name? opened my orders this morning and the page said Ben'. I'm not Ben! tried again and it was fine. Is my account safe?" (an invented example, to set the scene)}}

Imagine this message arrives. It’s invented, to set the scene, but it’s typical of how these bugs are reported. Ana opened her orders, and the page greeted Ben. She tried again, and it was fine. Is her account safe? Messages like this are hard. You can’t reproduce it by trying once. The customer is worried about privacy, and rightly so. A developer’s first instinct is often: it works for me. Let’s do better: follow the evidence.

### CaseVisitor/Program.cs

{{code 21/CaseVisitor/Program.cs 4-28}}

Lines 25 to 28: a class called `CurrentVisitor`, with a name. Line 4 registers it as a singleton.

{{code 21/CaseVisitor/Program.cs 8-23}}

Lines 10 to 15: a middleware. For every request, it gets the `CurrentVisitor` service, and sets its name from the address: the `name=` part of the query string. Then it calls next. Lines 17 to 21: the orders endpoint. It asks for the current visitor. Line 19 waits half a second, pretending to look up the orders in a database. Then it greets the visitor by name.


### Step 1: testing alone, everything works

{{picture 21-160-0 | Step 1: testing alone, everything works. Real output - .NET SDK 10.0.114 - CaseVisitor; $ curl "Localhost:5302/orders?name=Ana"; Ana, here are your orders.}}

Step one: test it the way most developers do, alone. Ana asks for her orders, and she’s greeted correctly: hello Ana, here are your orders. Ben could do the same, and it would work. If this were your only test, you’d ship it.

### Why does it work when you test alone?

{{picture 21-161-0 | Why does it work when you test alone? One request at a time Two requests overlapping; The middleware sets the name, the The half-second wait leaves a gap, and endpoint reads it: nothing else can change another request can write into the same it in between. object.}}

Before running the real test, think about why testing alone works. With one request at a time, the middleware sets the name, and the endpoint reads it half a second later. Nobody else is using the app, so nothing can change it in between. But the half second, which stands for a database query, leaves a gap. If another request arrives during that gap, and writes into the same object, the first request will read the wrong value. On a real site with many visitors, overlapping requests are normal, not rare.

### Step 2: two visitors, a tenth of a second apart

{{picture 21-162-0 | Step 2: two visitors, a tenth of a second apart. Real output .NET SDK 10.0.114 - CaseVisitor, Ana then Ben 0.1s later, three rounds; $ # Ana's request starts; Ben's starts 0.1 seconds later; Round 1: Ana got "Hello Ana, here are your orders."; Ben got "Hello Ana, here are your orders."; Round 2: Ana got "Hello Ben, here are your orders."; Ben got "Hello Ben, here are your orders."; Round 3: Ana got "Hello Ben, here are your orders."; Ben got "Hello Ben, here are your orders."}}

Step two: two visitors at almost the same moment, which is completely normal on a real site. My capture script started Ana’s request, and a tenth of a second later, Ben’s. It did that three times. Here are the real answers. In every round, someone got the wrong greeting: 3 wrong answers out of six. In round one, Ben was greeted as Ana. In rounds two and three, Ana was greeted as Ben. Which one goes wrong depends on tiny differences in timing, which is exactly why this kind of bug seems random, and is so hard to reproduce when a customer reports it.

### Step 3: what happened, in order

{{picture 21-163-0 | Step 3: what happened, in order. Ana's request Ana's endpoint waits Ben's request visitor.Name = "Ana" 0.5 s: 'database' visitor.Name = "Ben" (the same object!); Ana sees Ana's endpoint wakes "Hello Ben, here are your orders." reads visitor.Name: "Ben"}}

Step three: understand it. Let’s follow one round, step by step. Ana’s request arrives. The middleware sets the visitor’s name to Ana. Her endpoint starts, and waits half a second for the pretend database. Meanwhile, Ben’s request arrives. The middleware asks for the current visitor, and because it’s a singleton, it gets the very same object, and sets its name to Ben. Ana’s endpoint wakes up, and reads the name. It’s Ben now. And Ana sees Ben’s greeting. With a real database, she could have seen Ben’s orders.

There was only ever one `CurrentVisitor` object, shared by everyone, and data about one request was stored in it. That’s the bug.

### Step 4: the fix is one word

{{picture 21-164-0 | Step 4: the fix is one word. Real output diff, CaseVisitor vs CaseVisitorFixed; diff CaseVisitor/Program.cs CaseVisitorFixed/Program.cs; // Remembers who is making the current request. builder.Services.AddSingleton<CurrentVisitor>(); // Remembers who is making the current request: one object PER REQUEST. builder.Services.AddScoped<CurrentVisitor>()}}

Step four: the fix. `CaseVisitorFixed` differs in exactly one line: add scoped, instead of add singleton. Now every request gets its own `CurrentVisitor` object. Ana’s request sets the name on her object, Ben’s on his, and they can’t interfere.

### Step 5: the same test, after the fix

{{picture 21-165-0 | Step 5: the same test, after the fix. Real output - .NET SDK 10.0.114 - CaseVisitorFixed, the same three rounds; # Ana's request starts; Ben's starts 0.1 seconds later; Round 1: Ana got "Hello Ana, here are your orders."; Ben got "Hello Ben, here are your orders."; Round 2: Ana got "Hello Ana, here are your orders."; Ben got "Hello Ben, here are your orders."; Round 3: Ana got "Hello Ana, here are your orders."; Ben got "Hello Ben, here are your orders."}}

Step five: run exactly the same test again. Three rounds, and every visitor got their own greeting: 0 wrong answers out of six. One honest caution about testing: three good rounds don’t prove a concurrency bug is gone. They show the test now passes. The real proof is the reasoning: a scoped object can’t be shared between requests. When you fix a bug like this, understand why the fix works, not just that the test went green.

### The lessons

{{picture 21-166-0 | The lessons. Singletons are shared by everyone; Never store data about one; request or one visitor in a singleton, or middleware's fields. Test with two at once; Bugs between requests don't appear when you test alone. Two quick requests can reveal them. ASP.NET Core does this right; Sign-in (Chapter 25) gives; each request its own User. You won't need your own CurrentVisitor.}}

Three lessons to take with you. First: a singleton is shared by every request, from every visitor, at the same time. Never store data about one request, or one person, in a singleton, or in the fields of a middleware class, which is created once too. Second: some bugs only appear when two requests overlap. Testing alone, even carefully, can’t find them. Sending two requests at nearly the same time is a simple test that can.

And third, good news: in Chapter 25 ASP.NET Core’s sign-in system gives each request its own user, correctly. You’ll use that instead of a class like current visitor. But you’ll now understand why it has to work that way.

### Step 6: is TaskFlow safe from this bug?

{{picture 21-167-0 | Step 6: is TaskFlow safe from this bug? The repository: a singleton on purpose Messages like 'Added TempData; It holds the tasks everyone shares, protected by a lock. Not data about one request. kept per visitor (in a cookie by default), not in a shared object.}}

Step six: after fixing a bug, look for the same bug elsewhere. Does TaskFlow have it? TaskFlow’s repository is a singleton, but deliberately: it holds the one shared list of tasks, and the lock makes it safe to use from many requests at once. It doesn’t hold anything about one request or one visitor. And the messages like added, book dentist, use `TempData`, which ASP.NET Core keeps per visitor, in a cookie by default, not in a shared object.

So TaskFlow is fine today. But notice: in Chapter 25, when TaskFlow gets users, every task will belong to someone, and the question which tasks belong to this visitor must be answered per request. You’ll be ready for it.

## Independent practice {: data-t="7179" }

### Independent practice (in your practice materials)

{{picture 21-168-0 | Independent practice (in your practice materials). A — A limit on open tasks B — Your own health check; Add MaxOpentasks (1-100, default 10) to TaskFlowOptions. Refuse to add a task when that many are unfinished, with a clear message. OverdueHealthCheck IHealthCheck. Healthy with no overdue tasks, Degraded otherwise, with a description.}}

Two independent exercises. The solution is the Task Flow Practice project, under Solutions, and I ran it, with max open tasks set to four through an environment variable. Practice A: a new setting, max open tasks, between one and a hundred, default ten. When that many tasks are unfinished, the add form refuses, with a message in the summary. This uses options, a controller asking for them, and a model state error from Chapter 19. Practice B: your own health check.

A class that implements `IHealthCheck`, asks for the repository and the time provider, and reports Healthy when nothing is overdue, or Degraded otherwise. Register it with add health checks, `.AddCheck`.

### Practice A, running

{{picture 21-169-0 | Practice A, running. Screenshot. Chromium TaskFlowPractice with TaskFlow__MaxOpenTasks=4; TaskFlow (dev) Home My tasks About task due in the next 2 days; Add a task; You have 4 unfinished tasks. Finish one before adding more. Title; Book dentist; Priority; Medium; Due date (optional) mm/dd/yyyy 6; Notes (optional); Add task Cancel}}

Here’s Practice A. With the limit at four, and four unfinished tasks, I tried to add book dentist. The form came back with the message: You have 4 unfinished tasks. Finish one before adding more. After I marked write report done, adding the same task worked.

### Practice B: HealthChecks/OverdueHealthCheck.cs

{{code 21/Solutions/TaskFlowPractice/HealthChecks/OverdueHealthCheck.cs 4-19}}

And Practice B’s solution. Line 7: it implements `IHealthCheck`. Lines 9 to 16: it asks for the repository and the time provider, through its constructor, like any service.

{{code 21/Solutions/TaskFlowPractice/HealthChecks/OverdueHealthCheck.cs 13-28}}

Lines 18 to 26: `CheckHealthAsync` counts the overdue tasks, and returns Healthy with a description, or Degraded, with the number. It returns `Task.FromResult`, because there’s nothing to await here. A database check would be truly asynchronous. The real results: before any change, `/health` said Degraded, with status 200, because write report was overdue. After I marked it done: Healthy. Degraded still returns 200 by default. Only Unhealthy returns 503, which tells a hosting platform to stop sending visitors.

## Common mistakes {: data-t="7321" }

### Common mistakes, and how to spot them

{{picture 21-172-0 | Common mistakes, and how to spot them. Mistake; Per-request data in a singleton Singleton depends on scoped UseAuthorization before UseRouting Typo in a configuration key Secrets in appsettings.json $"..." in log messages; Forgetting in environment variables; What happens; visitors see each other's data, randomly; consume scoped service...' (Development); authorization can't see the endpoint GetValue returns the default, silently they travel with the code; no structured fields to search; the setting is never seen; Fix … The picture shows more.}}

Here are this chapter’s common mistakes. Data about one request in a singleton: the case study. A singleton that depends on a scoped service: the captive dependency, caught at startup in Development only. Middleware in the wrong order, like authorization before routing. A typo in a configuration key, which gives you a default value silently. Options with `ValidateOnStart` catch it. Secrets in `appsettings.json`. Dollar-sign strings in log messages, which lose the structure. And environment variable names with a single underscore, or a colon on systems that don’t allow it. Use two underscores between the section and the key.

### Four myths about ASP.NET Core’s architecture

{{picture 21-173-0 | Four myths about ASP.NET Core’s architecture. Myth Reality; means faster, so use it lifetime is about sharing, not speed; wrong sharing causes bugs; it shows error details to strangers; servers default to; 'Development is fine on the server' Production; any source works; secrets belong in environment; 'Settings must be i must be in variables or a store; it's nested boxes: order decides what each one sees; order doesn't matter'}}

And four myths you may hear, with the reality. Singleton is faster, so use it everywhere. Creating small objects is very cheap. The lifetime is about who shares the object, and wrong sharing causes the worst bugs in this chapter. Development mode is fine on the server. It shows developer error pages, with code and file paths, to anyone. That’s why the default is Production. Settings must be in `appsettings.json`. Any configuration source works, and secrets must not be in that file. And middleware order doesn’t matter. You’ve seen with your own eyes that it does.

### Where should this code go?

{{picture 21-174-0 | Where should this code go? If the code... must see every request (timing, headers, maintenance); answers one address; is a rule or job used by several places; is a value that differs between places; runs on timer, without requests; draws part of a page; middleware; an endpoint or controller action; a service, registered in configuration, read through options; a BackgroundService; a view, partial, tag helper or view component (Chapter 20)}}

As your apps grow, the hardest question is often not how, but where. Here’s a guide, based on everything in this chapter. Code that must see every request, like timing, or maintenance mode: middleware. Code that answers one address: an endpoint, or a controller action. A rule or job used in several places, like counting overdue tasks, or sending an email: a service, registered with dependency injection. A value that differs between your computer and the real site: configuration, through options. Work on a timer: a background service.

And anything that draws part of a page: the tools from Chapter 20. When in doubt, ask: who needs this, and how often does it run?

### What needs a restart while you develop?

{{picture 21-175-0 | What needs a restart while you develop? Picked up while running Needs Ctrl+C and dotnet run; appsettings*json changes (via C# code, Program.cs, service registrations, as you environment variables, command-line saw) arguments}}

A practical question while developing: when do I need to restart? Changes to the settings files can be picked up while the app runs, through the snapshot or the monitor, as you saw in the reload test. Everything else needs a restart: changed C# code, `Program.cs`, service registrations, which are fixed at build, and environment variables or command-line arguments, which are read once, at startup. If a change seems to have no effect, the first question is: did I restart?
