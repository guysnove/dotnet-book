---
chapter: 21
lesson: 5
---

# Configuration and secrets

## Configuration {: data-t="3631" }

{{picture 21-081-0 | Configuration. Settings live outside the code, so the same app can run differently in different places A shop's name, a limit, a database address, a secret key: never hard-coded.}}

Now, configuration. Some values shouldn’t be written in your C# code: the café’s name, a limit like the longest queue, the address of a database, or a secret key for a payment service. They may be different on your laptop, on a test server, and on the real site. And secrets must never be in your code at all, because code gets shared. ASP.NET Core’s configuration system reads settings from several places, merges them into one big set of keys and values, and lets your code ask for them by name. Let’s see where they come from, and which one wins when two places disagree.

### ArchLab’s settings files

{{code 21/ArchLab/appsettings.json 3-14}}

You know `appsettings.json` from the templates. `ArchLab`’s has a new section, Cafe, on lines 9 to 12, with a name, Sunny Café, and a max queue of 20. Sections can contain other sections, as deep as you like. And `appsettings.Development.json`, read only in the Development environment, sets a different name: Sunny Café, dev. It doesn’t repeat max queue. A later file only needs the keys it wants to change. Everything else comes from earlier sources.

### Where settings come from, in order (later wins)

{{picture 21-083-0 | Where settings come from, in order (later wins). # Source Example appsettings.json 'Cafe': ( 'Name': 'Sunny Café' ) appsettings. (Environment).json appsettings.Development.json user secrets (Development only) dotnet user-secrets set 'Cafe:ApiKey' '...' environment variables Cafe_Namez-... command-line arguments --Cafe:Name=...}}

Here are the default sources, in the order they’re read. When the same key appears in more than one, the later one wins. First, `appsettings.json`: the defaults, shared by everyone, and committed with the code. Second, the file for the current environment, like `appsettings.Development.json`. Third, user secrets: a file stored outside your project folder, used only in Development. You’ll see it shortly. Fourth, environment variables, which is how most hosting services pass settings to an app.

And fifth, command-line arguments, given when the app starts. Each later source can override the earlier ones. Let’s prove that order, one source at a time.

### ArchLab: which sources have a value?

{{code 21/ArchLab/Program.cs 78-91}}

`ArchLab` has an endpoint that shows it. Line 78: it asks for `IConfiguration`, the merged settings. Line 81: config, square bracket, `Cafe:Name`. In code, a colon separates the levels: the Name key inside the Cafe section. Then lines 83 to 89 look behind the scenes. The configuration keeps a list of providers, one for each source, in order. For each one that has a value for `Cafe:Name`, it adds a line. So we’ll see every source that tried, and the final answer at the top.

### Two files, Development

{{picture 21-085-0 | Two files, Development. Real output - .NET SDK 10.0.114 - ArchLab, dotnet run $ curl Localhost:5301/config Cafe:Name = Sunny Café (dev) Providers that have a value for Cafe:Name: JsonConfigurationProvider for ‘appsettings.json' (Optional) -> Sunny Café JsonConfigurationProvider for ‘appsettings.Development.json' (Optional) -> Sunny Café (dev)}}

The normal run, in Development. Two providers have a value: `appsettings.json` says Sunny Café, and the Development file says Sunny Café, dev. The Development file comes later, so it wins: `Cafe:Name = Sunny` Café, dev.

### Adding an environment variable

{{picture 21-086-0 | Adding an environment variable. Real output - .NET SDK 10.0.114 - ArchLab, with Cafe_Name set $ Cafe__Name='Sunny Café (environment variable)' dotnet run Cafe:Name = Sunny Café (environment variable) Providers that have a value for Cafe:Name: JsonConfigurationProvider for ‘appsettings.json' (Optional) -> Sunny Café JsonConfigurationProvider for ‘appsettings.Development.json' (Optional) -> Sunny Café (dev) Environment…}}

Next, I set an environment variable before starting the app. Its name is Cafe, two underscores, Name. Environment variable names can’t contain colons on every operating system, so two underscores stand for the colon. Remember that: it’s the most common way settings reach an app on a real server. Now three providers have a value, and the environment variables provider comes last, so its value wins. Notice that the files weren’t changed at all. On Windows PowerShell, you set it first with `$env:` Cafe `__Name` equals, and the value.

### Setting an environment variable for one run

{{picture 21-087-0 | Setting an environment variable for one run. macOS / Linux (bash, zsh) export Cafe_.Name='Sunny Café (test)' Windows PowerShell $env:Cafe_Name = 'Sunny Café (test)' Windows Command Prompt set Cafe_Name=Sunny Café (test) Any system dotnet run -- --Cafe:Name='Sunny Café (test)' (command line instead)}}

Since the exercises use environment variables a lot, here’s how to set one in each kind of terminal. It lasts until you close that terminal window. On Mac or Linux: export, the name, equals, and the value in quotes. In Windows PowerShell, which is the default terminal in VS Code on Windows: `$env:`, the name, equals, the value in quotes. In the older Windows Command Prompt: set, the name, equals, the value, without quotes. Or, on any system, use a command-line argument instead, after two dashes. To check what the app really received, an endpoint like `ArchLab`’s `/config` is the most reliable test.

### Adding a command-line argument

{{picture 21-088-0 | Adding a command-line argument. Real output - .NET SDK 10.0.114 - ArchLab, environment variable and command line $ dotnet run -- --Cafe:Name='Sunny Café (command line)' Cafe:Name = Sunny Café (command line) Providers that have a value for Cafe:Name: CommandLineConfigurationProvider -> Sunny Café (command line) JsonConfigurationProvider for ‘appsettings.json' (Optional) -> Sunny Café JsonConfigurationProvider for ‘app…}}

Finally, the command line, with the environment variable still set. After dotnet run, two dashes mean: everything after this goes to my app, not to dotnet itself. Then `--Cafe:Name` equals, and the value. The command line won. And here’s a real detail I didn’t expect: the command-line provider appears twice, first and last. `CreateBuilder` reads the command line early, for a few settings the host itself needs, and again at the end, so that it overrides everything. It’s the last one that counts. This is why you check with real output, rather than trusting a diagram.

### Production: only appsettings.json

{{picture 21-089-0 | Production: only appsettings.json. Real output - .NET SDK 10.0.114 - ArchLab, ASPNETCORE_ENVIRONMENT=Production $ curl localhost:5301/config Cafe:Name = Sunny Café Providers that have a value for Cafe:Name: JsonConfigurationProvider for 'appsettings.json' (Optional) -> Sunny Café}}

And in Production, with no other settings: only one provider has a value. `appsettings.Development.json` still exists in the folder, but it isn’t read, because the environment isn’t Development. If you create `appsettings.Production.json`, it will be read only in Production. One app, different settings in each place, without changing a line of code.

### Reading settings in code

{{picture 21-090-0 | Reading settings in code. config['Cafe:Name'] config.GetValue<bool>('Maintenance:Enabled') a string, or null if the key doesn't exist converted to a type; the type's default anywhere (false) if missing}}

You’ve now seen the two simplest ways to read a setting. Square brackets, with the key, give you a string, or null if the key doesn’t exist in any source. `GetValue`, with a type, converts it for you: here, to a bool. If the key is missing, you get the type’s default, false for a bool, zero for an int. That’s convenient, but also dangerous: a typo in the key name gives you the default, silently, with no error. The options pattern, in a moment, fixes that.

### Settings you’ll meet soon

{{picture 21-091-0 | Settings you’ll meet soon. ConnectionStrings Logging 'Logging': ( 'LogLevel': ( ...) ) — read by 'ConnectionStrings': ( 'TaskFlow': '...' ) > builder.Configuration.GetConnectionString('TaskFlow'). the logging system itself. Later in this Chapter 23. chapter.}}

Two sections of configuration have special support, and you’ll use both soon. Connection strings: the address and details of a database. They live in a section called `ConnectionStrings`, and there’s a shortcut to read one: get connection string, with its name. In Chapter 23 TaskFlow’s database will be found this way, with a simple local database in Development, and a real one, from an environment variable, in Production. And the Logging section, which the logging system reads by itself, to decide which messages to show. You’ll see that later in this chapter.

### Lists in configuration

{{picture 21-092-0 | Lists in configuration. MoreLab/Program.cs -MapGet (° /menu” ' ' (iConfi uration sails ?? st n oin confi etSection 'Menu .Get<st n}}

Settings can be lists too. `MoreLab`’s `appsettings.json` has a Menu, with tea, coffee, and cake, in square brackets, as a JSON array. Line 64 reads it: get section, Menu, then get, as an array of strings. Get converts a whole section into a C# type, the same way options binding does. If the section is missing, it returns null, so the two question marks give an empty array instead.

### Overriding one item of a list

{{picture 21-093-0 | Overriding one item of a list. Real output - .NET SDK 10.0.114 - MoreLab, GET /menu $ dotnet run Tea, Coffee, Cake $ Menu__1='Hot chocolate' dotnet run Tea, Hot chocolate, Cake}}

Normally: tea, coffee, cake. Then with an environment variable, Menu, two underscores, one. Inside configuration, a list is stored as keys numbered from zero: Menu colon zero, Menu colon one, and so on. So Menu colon one is coffee, and the variable replaced just that item: tea, hot chocolate, cake. The other items still came from the file.

### A typo in a key

{{picture 21-094-0 | A typo in a key. MoreLab/Program.cs app.MapGet('/closin ' (IConfiguration config TOptions<OpeningHours> hours) => $'GetValue with a typo: (conf GetValue<int>('OpeningHours:close'))\n' + 'Options: hours.Value.closes '}}

Now, the danger I mentioned with `GetValue`. Line 68 reads `OpeningHours:Close`, a typo: the real key is Closes, with an s. Line 69 reads the same value through options.

### No error, just a wrong number

{{picture 21-095-0 | No error, just a wrong number. Real output - .NET SDK 10.0.114 - MoreLab, GET /closing $ curl Localhost:5304/closing GetValue with a typo: 0 Options: 17}}

`GetValue` with the typo returned zero: the default for an int. No exception, no warning, nothing in the log. The café would apparently close at midnight, and you’d only find out when a customer complained. Options gave 17 because the property name is checked by the compiler. A typo in a property name doesn’t build. That’s the real reason to prefer options for anything important: mistakes either fail the build, or fail at startup, never silently.

{{sim config}}

## User secrets {: data-t="4227" }

### User secrets: keeping keys out of your code

{{picture 21-096-0 | User secrets: keeping keys out of your code. dotnet user-secrets set 'Cafe:ApiKey' '...' Stored in your user profile, outside the project folder, and read only in Development.}}

Now, secrets. Imagine the café uses a payment service, which gives you an API key: a password for programs. If you put it in `appsettings.json`, it ends up in your project, then in version control, which you’ll learn in Chapter 28, and maybe on a public website. Leaked keys are one of the most common security mistakes. For development, .NET has user secrets. The value is stored in a file in your user profile, outside the project folder, so it never travels with the code.

And it’s only read in the Development environment. On a real server, secrets come from environment variables, or a secret store, which is Chapter 29’s subject.

### Setting a secret, for real

{{picture 21-097-0 | Setting a secret, for real. Real output - .NET SDK 10.0.114 - in the ArchLab folder $ dotnet user-secrets init Set UserSecretsId to '900a079b-8bea-4924-a976-a7585ba4d212' for MSBuild project '/home/you/projects/ArchLab/ArchLab.csproj'. $ dotnet user-secrets set 'Cafe:Apikey' 'demo-1234-not-a-real-key' Successfully saved Cafe:Apikey to the secret store.}}

Two commands, in the project folder. First, dotnet user secrets init. It adds an id to the project file, a random GUID, which names this project’s secrets. Then, dotnet user secrets set, the key, and the value. The value went into a file called `secrets.json`, in a folder named after that id: on Windows, under your app data folder, and on Mac and Linux, under a hidden folder in your home directory called dot microsoft. My value says demo, not a real key, on purpose. Never show a real key in a video, a screenshot, or a chat message.

### Development reads it; Production doesn’t

{{picture 21-098-0 | Development reads it; Production doesn’t. Real output - .NET SDK 10.0.114 - GET /secret (prints only the first four characters) $ # Development Apikey is set: demo.. $ # Production Apikey is not set}}

`ArchLab`’s `/secret` endpoint says whether the key is set, showing only its first four characters. Even in a demo, an app should never print a whole secret. In Development: `ApiKey` is set, demo, then an ellipsis. In Production: `ApiKey` is not set. User secrets are a development tool only. Because the secret isn’t in the project, someone who downloads this course’s code won’t have it: they need to run the set command themselves. That’s not a bug. It’s exactly the point.

## The options pattern {: data-t="4367" }

{{picture 21-099-0 | The options pattern. A class for each group of settings, filled from configuration, and checked Typed properties instead of strings like 'Cafe:MaxQueue' scattered through your code.}}

Reading settings with strings like `Cafe:MaxQueue` works, but it spreads magic strings through your code, and a typo silently gives you a default. The options pattern is the better way. You write a small class for each group of settings, with a property for each key. ASP.NET Core fills it from a configuration section, can check it with the same validation attributes you used for forms in Chapter 19, and gives it to any class that asks.

### ArchLab: Services/CafeOptions.cs

{{code 21/ArchLab/Services/CafeOptions.cs 1-15}}

Here’s `ArchLab`’s options class. Name, with Required. `MaxQueue`, with Range, 1 to 50. And `ApiKey`, the secret, which can be null. The property names match the keys inside the Cafe section exactly. That’s how they’re connected.

### Registering it, with validation

{{code 21/ArchLab/Program.cs 12-16}}

And the registration. Line 13: add options, of `CafeOptions`. Line 14: bind, to the Cafe section of the configuration. Line 15: `ValidateDataAnnotations`: check the attributes. And line 16: `ValidateOnStart`. Without `ValidateOnStart`, the checks would only happen the first time some code asked for the options, maybe hours later, in the middle of a visitor’s request. With it, a bad setting stops the app from starting at all. That sounds harsh, but it’s exactly what you want: you find out immediately, while you’re deploying, not from an angry customer.

### A bad setting: the app refuses to start

{{picture 21-102-0 | A bad setting: the app refuses to start. Real output - .NET SDK 10.0.114 - ArchLab with Cafe__MaxQueue=0 $ Cafe__MaxQueue=0 dotnet run fail: Microsoft.Extensions.Hosting.Internal.Host[11] Hosting failed to start OptionsValidationException: DataAnnotation validation failed for 'CafeOptions' members: 'MaxQueuve' with the error: 'The field MaxQueuve must be between 1 and 50.'.}}

I started `ArchLab` with max queue set to zero, through an environment variable. Here’s the real result: fail, hosting failed to start, an `OptionsValidationException`. Data annotation validation failed for `CafeOptions` members: Max Queue, with the error, the field Max Queue must be between one and 50. The message names the class, the property, and the rule. And the app stopped: no address was listened on, so no visitor could reach a half-working app. Compare that with `GetValue`, which would have quietly returned zero.

### A rule about two settings together

{{code 21/MoreLab/Program.cs 13-18}}

Attributes check one value at a time. But some rules involve two values. `MoreLab`’s opening hours have Opens and Closes, each with its own range. And a rule about both: the café must open before it closes. Line 17: `.Validate`, with a lambda that receives the options, and returns true when they’re valid: opens is less than closes. Then the message to show when it isn’t. It’s the options equivalent of I Validatable Object, from Chapter 19.

### Opening at 18:00, closing at 17:00

{{picture 21-104-0 | Opening at 18:00, closing at 17:00. Real output - .NET SDK 10.0.114 - MoreLab with OpeningHours_Opens=18 $ OpeningHours__Opens=18 dotnet run fail: Microsoft.Extensions.Hosting.Internal.Host[11] Hosting failed to start Microsoft.Extensions.Options.OptionsValidationException: Opens must be earlier than closes. Unhandled exception. Microsoft.Extensions.Options.OptionsValidationException: Opens must be earlier than close…}}

With opens set to 18 both values pass their own ranges. But the app still refused to start: `OptionsValidationException`, opens must be earlier than closes. Your own message, exactly as written. Notice the message appears twice: once as a log message, fail, hosting failed to start, and again as an unhandled exception, as the program ends. Both say the same thing. On a server, the log is usually where you’d find it.

### Three ways to receive options

{{code 21/ArchLab/Program.cs 93-97}}

When a class asks for options, it can ask in three ways. `ArchLab`’s `/options` endpoint asks for all three, and prints the café’s name from each. `IOptions`: the value is read once, the first time, and never changes while the app runs. `IOptionsSnapshot`: read again for each request. And `IOptionsMonitor`: always the current value, and it can even tell you when the value changes. To see the difference, I changed a settings file while the app was running.

### The three options interfaces have lifetimes too

{{picture 21-106-0 | The three options interfaces have lifetimes too. IOptionsSnapshot<T> IOptions<T> IOptionsMonitor<T> singleton: safe to use scoped: not inside singleton: live values, safe anywhere singletons (captive!) anywhere}}

A detail that connects two parts of this chapter: these three interfaces are services too, with their own lifetimes. `IOptions` is a singleton, so you can use it anywhere, including in other singletons, like TaskFlow’s layout and view component do. `IOptionsSnapshot` is scoped, because it’s read again for each request. So a singleton must not ask for it: that would be a captive dependency, and Development would refuse to start, as you saw with the basket.

And `IOptionsMonitor` is a singleton that always gives the current value. If a singleton needs settings that can change while the app runs, the monitor is the one to use.

### Editing a settings file while the app runs

{{picture 21-107-0 | Editing a settings file while the app runs. Real output - .NET SDK 10.0.114 - ArchLab: appsettings.Development.json edited, then put back $ # before IOptions: Sunny Café (dev) IO0ptionsSnapshot: Sunny Café (dev) IO0ptionsMonitor: Sunny Café (dev) $ # after changing the name to ‘Sunny Café (edited)' and waiting 3 seconds I0ptions: Sunny Café (dev) IO0ptionsSnapshot: Sunny Café (edited) IOptionsMonitor: Sunny Café (edi…}}

Before the edit, all three say Sunny Café, dev. Then my capture script changed the name in `appsettings.Development.json` to Sunny Café, edited, waited three seconds, and asked again. `IOptions` still said dev: it read the value once, and keeps it. But the snapshot and the monitor both showed the new name. ASP.NET Core noticed the file change, and reloaded the configuration, without a restart. And after the file was put back, all three agreed again.

So: use `IOptions` for settings that only change when you redeploy, which is most of them, and it’s the simplest. Use the snapshot or the monitor when a setting really needs to change while the app runs. One caution: reloading only works for sources that can change, like files. Environment variables and command-line arguments are read once, at startup.
