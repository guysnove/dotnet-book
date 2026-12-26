---
chapter: 21
lesson: 3
---

# Dependency injection

### Dependency injection, properly

{{picture 21-045-0 | Dependency injection, properly. classes say what they need. The container decides what to give them, and when to make a new one. You register: 'when someone asks for X, give them Y, with this lifetime’.}}

Now the biggest topic of the chapter: dependency injection. You’ve used it since Chapter 17: the tasks controller’s constructor asks for a repository, and somehow gets one. Let’s understand how. The container, the list of services the host owns, works like a very organised assistant. You register services: when someone asks for this type, give them that object, and create a new one this often. Then, whenever ASP.NET Core creates a controller, a view component, a middleware, or an endpoint, it looks at what that thing asks for, and supplies it. Nobody writes new task repository anywhere.

### An everyday picture: the café kitchen

{{picture 21-046-0 | An everyday picture: the café kitchen. Without DI With DI The registrations Each cook builds their own The recipe says 'needs: an The manager's notebook oven'. The kitchen oven before cooking. Every which oven, and whether recipe says how to build it. manager provides one, cooks share it (lifetime). shared or new.}}

A picture that may help. Think of a café kitchen. Without dependency injection, every cook would have to build their own oven before cooking, and every recipe would include instructions for building ovens. Changing the oven model would mean rewriting every recipe. With dependency injection, a recipe just says: needs an oven. The kitchen manager provides one. The cook doesn’t know or care which model it is. And the registrations in `Program.cs` are the manager’s notebook: which oven to give for each request, and whether cooks share one big oven, which is a singleton, or each order gets its own pan, which is scoped, or a fresh spoon every time someone asks, which is transient.

### Why not just write new InMemoryTaskRepository()?

{{picture 21-047-0 | Why not just write new InMemoryTaskRepository()?. One shared object Easy to swap Easy to test Every controller would make Chapter 23 replaces the its own list of tasks. Tasks in-memory list with a Chapter 28's tests can give database: one line in the controller a fake added in one place would be Program.cs, not every repository, or a fake clock. missing in another. controller.}}

Why go to this trouble? Why not just write new `InMemoryTaskRepository`, inside the controller? Three reasons. First, sharing. If every controller created its own repository, each would have its own list of tasks. A task added through the tasks controller would be missing from the overdue summary. The container gives everyone the same one. Second, swapping. In Chapter 23 the tasks move into a database. With dependency injection, that’s a change to one line in `Program.cs`.

The controllers don’t change at all. And third, testing. In Chapter 28 a test can give the controller a fake repository, or a fake clock, and check what it does, without a real database, and without waiting for a real date.

### Interfaces everywhere? Not quite

{{picture 21-048-0 | Interfaces everywhere? Not quite. Worth an interface Not worth one simple classes with one obvious things you may swap or fake in tests: implementation, like a settings class or a storage, email, payment, the clock small record}}

Should every service get an interface? No. Like reuse in Chapter 20, an interface has a cost: one more file, and one more step when someone reads the code. Give an interface to things you’re likely to swap, or replace with a fake in tests: storage, sending email, taking payments, and the clock, which .NET already provides as the Time Provider class. Don’t bother for simple classes with one obvious implementation, like TaskFlow Options, or a record that just holds values. You can always add an interface later, when a second implementation actually appears.

### Services/ITaskRepository.cs: what TaskFlow needs

{{code 21/TaskFlow/Services/ITaskRepository.cs 1-15}}

To make swapping possible, TaskFlow now has an interface. You met interfaces in Chapter 10: a list of methods, without their code, that a class promises to provide. Line 8: public interface, `ITaskRepository`. The I at the start is the usual naming style for interfaces. Lines 10 to 14: the five things TaskFlow needs from somewhere that stores tasks: get all, find, add, update, and mark done. These are exactly the public methods the repository already had.

And the comment explains why it exists: controllers and components ask for this interface, not for a particular class. They don’t know, or care, whether the tasks live in memory, in a database, or anywhere else.

### The class: InMemoryTaskRepository

{{code 21/TaskFlow/Services/InMemoryTaskRepository.cs 5-20}}

The old task repository class is renamed: `InMemoryTaskRepository`, which says honestly what it is. Line 7: colon, `ITaskRepository`. The class promises to provide everything in the interface. If it forgot a method, the build would fail. Line 12 is new too. The constructor asks for a time provider, and line 15 uses it to get today’s date, for the sample tasks. A service can ask for other services, just like a controller. The container works out the whole chain: to make the repository, it first needs a time provider.

### Registering them: Program.cs

{{code 21/TaskFlow/Program.cs 11-15}}

And the registration, in `Program.cs`. Line 12: add singleton, with two types: `ITaskRepository`, and `InMemoryTaskRepository`. Read it as: when anyone asks for an `ITaskRepository`, give them the single `InMemoryTaskRepository`. In Chapter 23, the second type will change, and that’s all. Line 15: add singleton, `TimeProvider.System`. `TimeProvider` is a class built into .NET, since version eight, that answers what time is it. `TimeProvider.System` is the real clock. Here, instead of a type, we give the container a ready-made object.

### What the container does for GET /tasks

{{picture 21-052-0 | What the container does for GET /tasks. ...which needs TimeProvider TasksController ITaskRepository new TasksController(...) needs ITaskRepository, registered > InMemoryTaskRepository registered > TimeProvider.System with all three filled in TimeProvider, Logger (singleton)}}

Let’s watch the container work, for one request to `/tasks`. Routing chose the tasks controller. Its constructor needs three things. The first is an `ITaskRepository`. The notebook says: `InMemoryTaskRepository`, singleton. If it already exists, the container uses it. If not, it must create it. To create it, it looks at that class’s constructor: it needs a `TimeProvider`, which is registered too. So the container gets that first. It works through the whole chain, however long. With everything ready, it calls the tasks controller’s constructor, with all three filled in.

You never wrote new for any of them. If any link in the chain were missing, you’d get the unable to resolve service message, naming the missing type.

### A small helper: TimeProvider. Today()

{{code 21/TaskFlow/Services/TimeProviderExtensions.cs 1-8}}

And a small helper, so TaskFlow can write `Time.Today`. It’s an extension method: a static method whose first parameter has the word this, on line 6. That lets you call it as if it were a method of `TimeProvider` itself. Line 7: get local now gives the current date and time, and `DateOnly.FromDateTime` keeps just the date. Why bother? Because until now, TaskFlow called `DateTime.Today` in five different files. With a `TimeProvider`, tests can pretend that today is any date they like, for example, to check what happens on the day a task becomes overdue. You’ll do exactly that in Chapter 28.

### TasksController: asking for three services

{{code 21/TaskFlow/Controllers/TasksController.cs 9-21}}

And the tasks controller now asks for three things in its constructor, on line 16: an `ITaskRepository`, a `TimeProvider`, and an `ILogger` of tasks controller. It stores each one in a private read only field. This style is called constructor injection, and it’s the normal way to receive services in ASP.NET Core. You can read a class’s constructor, and know exactly what it depends on. Nothing is hidden.

### Services in a view: @inject

{{code 21/TaskFlow/Views/Tasks/Details.cshtml 1-5}}

Views can ask for services too. Line 2 of the details view: `@inject`, `TimeProvider`, Time. It means: give this view a `TimeProvider`, and call it Time. Then line 5 uses it: `Time.Today`. The status badge partial does the same, and the layout injects TaskFlow’s settings, which you’ll see later. Use `@inject` for small things a view needs, like a clock or a setting. The data a page is about should still come from the controller, as its model.

### Four places where services are given to you

{{picture 21-056-0 | Four places where services are given to you. Where How In this course Controllers, view components, TasksController, middleware, services constructor parameters InMemoryTaskRepository Minimal API endpoints parameters of the function ArchLab's /host, /lifetimes Details.cshtml, Views @inject Type Name _Layout.cshtml Middleware's — extra parameters (for scoped services) InvokeAsync}}

So services can reach your code in four ways. Constructors: the normal way, for controllers, view components, middleware classes, and services themselves. Parameters of a minimal API endpoint, as in `ArchLab`. `@inject` in views. And extra parameters of a middleware’s `InvokeAsync` method. That one matters for lifetimes, as you’re about to see: a middleware class is created once, so a service that must be new for each request has to arrive through `InvokeAsync`, not the constructor.

### MoreLab: one interface, two classes

{{code 21/MoreLab/LabTypes.cs 5-11}}

What happens if two classes implement the same interface, and both are registered? This happens for real: imagine an email sender for development, which only writes to the log, and a real one for Production. `MoreLab` has an `IGreeting` interface, and two classes: `EnglishGreeting`, and `FrenchGreeting`.

### Both registered, in this order

{{picture 21-058-0 | Both registered, in this order. MoreLab/Program.cs builder. Services. Adds Leton<IGreet EnglishGreeting> (); builder. Services. AddSingleton<IGreeting FrenchGreeting>}}

Line 7 registers `EnglishGreeting` for `IGreeting`. Line 8 registers `FrenchGreeting`, for the same interface, last. Then one endpoint asks for one `IGreeting`, and another asks for I Enumerable of `IGreeting`: all of them.

### Last one wins; or ask for all of them

{{picture 21-059-0 | Last one wins; or ask for all of them. Real output - .NET SDK 10.0.114 - MoreLab $ curl Localhost:5304/greet Bonjour, Ana ! $ curl Localhost :5304/greetings EnglishGreeting: Hello, Ana! FrenchGreeting: Bonjour, Ana !}}

Asking for one `IGreeting` gave: Bonjour, Ana. The last registration wins. That’s exactly how you swap an implementation: register the new one, or better, change the one line, as TaskFlow will in Chapter 23. And asking for I Enumerable gave both, in the order they were registered: English, then French. That’s useful when you want to run every implementation, for example, every rule that checks an order, or every place that should be told about a new task.

### And if a service isn’t registered at all?

{{picture 21-060-0 | And if a service isn’t registered at all?. Real error - Chapter 17's NoRegister project, GET /tasks $ # the repository's AddSingleton line removed InvalidOperationException: Unable to resolve service for type 'TaskFlow.Services.TaskRepository' while attempting to activate 'TaskFlow.Controllers.TasksController'.}}

And if nothing is registered for what a class asks for? You saw this in Chapter 17 with the `NoRegister` project. The message reads: unable to resolve service for type, `TaskRepository`, while attempting to activate `TasksController`. Read it as: I tried to create the tasks controller, it asked for a task repository, and nobody registered one. Now you know the fix is always in the services part of `Program.cs`. And notice the type in the message: if TaskFlow’s controller asks for I `TaskRepository`, but `Program.cs` registered only the class, you’d get this same message, naming the interface.
