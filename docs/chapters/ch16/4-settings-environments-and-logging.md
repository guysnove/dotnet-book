---
chapter: 16
lesson: 4
---

# Settings, environments and logging

## Settings {: data-t="2465" }

### Settings: appsettings.json

{{code 16/Settings/appsettings.json 1-14}}

Next, settings. Real applications have values that shouldn’t be written into the code: a database address, a business name, a limit. ASP.NET Core reads them from a file called `appsettings.json`. Here’s one with a new section, Cafe. Lines 2 to 7 came with the template: logging levels. Information and above is shown, but for ASP.NET Core’s own messages, only warnings and above. That’s why the console has been so quiet. And lines 9 to 13: our own section, Cafe, with a name, an opening time, and a number of tables. It’s ordinary JSON, so the structure can be as deep as you need.

### Settings: reading them in Program.cs

{{code 16/Settings/Program.cs 1-12}}

And reading them. Line 5: `app.Configuration`, with square brackets and a key. A colon separates the levels: `Cafe:Name`. The value is always text, or null if the key is missing, so two question marks give a default. Line 7 uses `GetValue`, with a type, to read a number. Line 9 shows them, and line 10 shows the name of the current environment.

### Settings, and changing them without touching the code

{{picture 16-051-0 | Settings, and changing them without touching the code. Real output - .NET SDK 10.0.114 - answered by Settings $ dotnet run # then: curl / Sunny Café opens at 08:00 and has 12 tables. $ Cafe__Name='Rainy Café' dotnet run # then: curl / Rainy Café opens at 08:00 and has 12 tables.}}

The real result: Sunny Café opens at eight o’clock and has 12 tables. All three values came from the file. Settings can also come from other places, which override the file. One of the most useful is environment variables. I started the app with an environment variable called Cafe, underscore underscore, Name, set to Rainy Café. Two underscores stand for the colon. The real result: Rainy Café opens at eight. The code didn’t change, and neither did the file. This is how real applications get their secret settings, like database passwords, on a server: from environment variables, set on that server, never written in a file that might be shared. On Windows, in PowerShell, you’d set one with `$env:` Cafe `__Name` equals, and the value, before dotnet run. You’ll handle secrets properly in Chapter 27.

### Where settings come from (later ones win)

{{picture 16-052-0 | Where settings come from (later ones win). 1. appsettings.json defaults, shared by everyone 2. appsettings. (Environment).json differences for Development or Production passwords on your own computer, outside the 3. User secrets (Development only) project 4. Environment variables values set on the server 5. Command-line arguments a quick change for one run}}

Create builder reads settings from several sources, in this order, and when the same key appears twice, the later source wins. First, `appsettings.json`: the defaults. Then app settings dot, the environment’s name, `.json`: for example `appsettings.Development.json`, which the template created. It holds only the differences for that environment. Then user secrets, a store on your own computer, outside the project folder, for passwords during development. It’s only used in Development. Then environment variables, as you just saw.

And finally, command-line arguments, after dotnet run and two dashes. That’s why Cafe `__Name` replaced the file’s value: environment variables come later.

### QUICK CHECK

{{picture 16-053-0 | QUICK CHECK. appsettings.json says Cafe:Name is 'Sunny Café'. The environment variable Cafe__Name is 'Rainy Café'. Which does the app use? Rainy Café: environment variables come A) Sunny Café: files always win Cs ) later, so they win rc) Both, joined together D Neither: it's an error Later sources override earlier ones; that's how servers change settings without editing files.}}

A quick check. The file says Sunny Café, and the environment variable says Rainy Café. Which does the app use?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Rainy Café. Environment variables come later in the list, so they win, exactly as the real test showed.

</details>

## Environments {: data-t="2706" }

### Environments: Development or Production?

{{picture 16-054-0 | Environments: Development or Production?. Real output - .NET SDK 10.0.114 - answered by Settings $ ASPNETCORE_ENVIRONMENT=Production dotnet run # then: curl /environment Environment: Development $ ASPNETCORE_ENVIRONMENT=Production dotnet run --no-launch-profile \ --urls http://Localhost :5108 # then: curl /environment Environment: Production}}

Every ASP.NET Core app runs in an environment, which is just a name. The usual ones are Development, on your own computer, and Production, on the real server that customers use. Apps behave differently in each, as you’ll see in a moment. The name comes from the environment variable `ASPNETCORE_ENVIRONMENT`. But here’s a real surprise. I set that variable to Production, and ran dotnet run. The answer: environment, Development! Why? Because dotnet run used the launch profile, and `launchSettings.json` sets the variable to Development, which replaced mine.

The second time, I added `--no-launch-profile`, and gave the address myself with `--urls`. Now the answer: environment, Production. Remember this when a setting seems to be ignored: during development, `launchSettings.json` has the last word for dotnet run. On a real server, launch settings isn’t used at all.

### Errors: an endpoint that can fail

{{picture 16-055-0 | Errors: an endpoint that can fail. Errara/PregraMnoes var builder = WebApplication.CreateBuilder(args); var app = builder.Build(); app.MapGet('/', () => 'Try /divide/10/2 and /divide/10/0'); app.Run();}}

Here’s why the environment matters. This tiny app divides two numbers from the path. What happens when b is zero?

### In Development: the developer exception page

{{picture 16-056-0 | In Development: the developer exception page. e e localhost:5140/divide/10/0 An unhandled exception occurred while processing the request DivideByZeroException: Attempted to divide by zero Program+<>c.<<Main>$>b_0_1(int a, int b) in Program.cs, line 7 Query Cookies Headers Routing DivideByZeroException: Attempted to divide by zero Program+<>c.<<Main>$>b_0_1(int a, int b) in Program.cs | 7. app.MapGet('/divide/(a:int)…}}

In Development, the browser showed this real page: an unhandled exception occurred. `DivideByZeroException`: attempted to divide by zero. In `Program.cs`, line 7, with the line of code itself. Tabs let you see the request’s query, cookies, headers, and routing. It’s called the developer exception page, and it’s switched on automatically in Development. It’s extremely helpful while you’re building, because it tells you exactly what went wrong, and where. The status code was 500. And the same details were written in the console, marked fail, so you can read them there too.

### The same error, in the console

{{picture 16-057-0 | The same error, in the console. Real output - .NET SDK 10.0.114 - the Errors app's console $ # after GET /divide/10/0 fail: Microsoft.AspNetCore.Diagnostics.DeveloperExceptionPageMiddleware[1] An unhandled exception has occurred while executing the request. System.DivideByZeroException: Attempted to divide by zero. at Program.<>c.<<Main>$>b__0_1(Int32 a, Int32 b) in ../Errors/Program.cs:line 7 at Lambda_method2(CIosu…}}

And here’s the same error in the app’s real console. Fail, marked in red in a real terminal, from the `DeveloperExceptionPageMiddleware`: an unhandled exception has occurred. Then the exception, divide by zero, and the stack trace, which you learned to read in Chapter 10. Read it from the top: the first line that mentions your own file is the one to look at. `Program.cs`, line 7. The odd name before it, with angle brackets and dollar signs, is the name the compiler gave to the lambda.

The lines after it are inside ASP.NET Core, and can usually be ignored. In Production, the page shows nothing, but this log is still written, which is how developers find out what went wrong.

### In Production: nothing is revealed

{{picture 16-058-0 | In Production: nothing is revealed. Real output - .NET SDK 10.0.114 - the same request, in Production $ curl -i http://localhost :5140/divide/10/0 HTTP/1.1 500 Internal Server Error Content-Length: 0 Date: (the date and time) Server: Kestrel}}

And in Production, the same request: 500 internal server error, with a content length of zero. Nothing else. The browser showed a blank page. That’s deliberate. The developer page reveals your file paths, your code, and your request headers: useful to you, but also to an attacker. So in Production, ASP.NET Core shows nothing, and you add a friendly error page of your own instead. The MVC template does exactly that, as you’ll see shortly. And the error is still logged in the console, so developers can find it. Never run a real site in Development.

## Services {: data-t="2943" }

### Services: dependency injection, a first look

{{code 16/Services/Program.cs 1-16}}

One more idea that every ASP.NET Core app uses: services, and dependency injection. A service is just an object that does a job for your app: reads the menu, sends emails, talks to the database. Instead of creating these objects yourself, you register them with the builder, and ASP.NET Core creates them and hands them to the code that needs them. Line 3 registers a menu service as a singleton: one object, shared by the whole app, for as long as it runs. It’s registered by its interface, `IMenuService`, from Chapter 10, so the code that uses it doesn’t depend on the exact class.

Line 4 registers a visit counter as scoped: a new object for every request. Lines 7 and 9: the endpoints simply ask for them, as parameters. ASP.NET Core sees that these types are registered services, and passes them in. That’s dependency injection: the dependencies are injected, from outside.

{{code 16/Services/Program.cs 18-39}}

And lines 18 to 39: the interface and the two classes. The menu service counts how many times it has been asked for the names.

### Singleton and scoped, for real

{{picture 16-061-0 | Singleton and scoped, for real. Real output - .NET SDK 10.0.114 - answered by Services $ curl /count This request's counter: 2. The menu service has answered 0 requests. $ curl /menu (twice) ['Coffee','Tea','Lemon tart' ] $ curl /count (twice) This request's counter: 2. The menu service has answered 2 requests. This request's counter: 2. The menu service has answered 2 requests.}}

Five real requests. First, `/count`: this request’s counter, two. The menu service has answered zero requests. Then `/menu`, twice, which calls `GetNames` each time. Then `/count`, twice more. Each time, this request’s counter is two, never more, because a scoped counter is brand new for every request, and this code adds one twice. But the menu service has answered two requests, and remembers it, because it’s a singleton: the same object every time. You’ll register real services from the next chapter, like TaskFlow’s database context, and Chapter 21 explains lifetimes properly. For now, recognise the pattern: register with `builder.Services`, then ask for it as a parameter.

## Logging {: data-t="3094" }

### Logging: messages from your own code

{{picture 16-062-0 | Logging: messages from your own code. Real output - .NET SDK 10.0.114 - RequestInfo's console $ # after GET /info (curl), /order/3, /order/50, and /info (Chromium) info: Program[0] Request for /info from curl/8.5.0 warn: Program[@] Unusually Large order: 50 items info: Program[0] Request for /info from Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36 (KHTML, like Gecko) HeadlessChrome/153.0.8010.12 Safari/537.36}}

Remember the logger in RequestInfo? A logger is a service too: ask for I Logger, of Program, and ASP.NET Core passes one in. Log information writes an ordinary message. Log warning writes something that deserves attention. Here’s RequestInfo’s real console, after four requests. Info, Program: request for `/info` from curl. The curly braces in the message, path and agent, were filled in with the values. Then, for the order of 50: warn, Program: unusually large order, 50 items.

The order of three wasn’t logged at all, because the code only warns above 20. Why not just `Console.WriteLine`? Because logging has levels: trace, debug, information, warning, error, and critical. `appsettings.json` chooses which levels to show, so you can see more detail while developing, and less in production, without changing code. And on a real server, logs can be sent to files or monitoring services, where you can search them. From now on, use a logger in your web apps.
