---
chapter: 29
lesson: 1
---

# Development and Production

## A motivating example {: data-t="168" }

### A motivating example: “It works on my machine”

{{picture 29-003-0 | A motivating example: “It works on my machine”. Published, started in Production, behind a proxy: every page answers 307. Even /health. And the first real user found four sample tasks in their account.}}

Every developer has said it: it works on my machine. Here’s what happened when I took TaskFlow, exactly as it was at the end of the last chapter, all 30 tests passing, and deployed it the way a real server would run it. Behind a proxy, every single page answered three 07, a redirect, including the health check, so a hosting platform would think the app was broken. With that fixed, one user’s failed sign-ins blocked everyone else’s.

And the first real user found four sample tasks in their account: write report, call supplier, and so on. None of this happens in Development. All of it is fixable in a few lines, once you understand why.

### The plan for this chapter

{{picture 29-004-0 | The plan for this chapter. 1. Development vs Production 2. Publishing 3. Running in Production what changes three kinds of output environment variables, logs 6. Containers and servers 5. Keys, migrations, backups 4. Case study: behind a proxy Dockerfile, systemd, nginx data that must survive 307s, shared limits, samples}}

Here’s the plan. What changes between Development and Production. Publishing: turning the project into something a server can run. Running the published app in Production, configured by environment variables. The case study: TaskFlow behind a proxy, and its fixes. Data that must survive: data protection keys, migrations and backups. And containers and Linux servers, with a checklist to finish.

## Development and Production {: data-t="254" }

### Two environments, two sets of priorities

{{picture 29-005-0 | Two environments, two sets of priorities. Development Production your computer a server, real users e detailed error pages e friendly error pages, details in logs @ sample data, OpenAPI, /debug/routes @ real data only: backups matter e dotnet run, one user: you e@ apublished app, kept running e@ HTTPS with a dev certificate @ HTTPS from a real certificate, often at a proxy ASP.NET Core reads ASPNETCORE_ENVIRONMENT. C…}}

You’ve seen the word Production many times. Let’s be precise about what changes. Development, on your computer: detailed error pages, sample data, the OpenAPI document and the routes list, started with dotnet run, and one user: you. Production, on a server: friendly error pages, with details only in the logs. Real data, so backups matter. A published app, kept running by the server. And HTTPS from a real certificate, often handled by a proxy in front of the app. ASP.NET Core learns which environment it’s in from a variable, `ASPNETCORE_ENVIRONMENT`. And code that checks `app.Environment.IsDevelopment` decides the differences. You’ll find one difference that was missing from TaskFlow.

### Everything TaskFlow does differently in Production

{{picture 29-006-0 | Everything TaskFlow does differently in Production. Feature Development Production UseExceptionHandler: friendly Errors developer exception page page HSTS off UseHsts OpenAPI, /debug/routes on off Sample tasks added to an empty database never (new in this chapter) Logs text, EF SQL at Information JSON, EF at Warning (new) Settings file appsettings.Development.json appsettings.Production.json (new)}}

Here’s every difference in TaskFlow between the two environments, from its `Program.cs` and settings files. Errors: the detailed developer page, or the friendly error page. HSTS: only in Production, as you saw in Chapter 27. The OpenAPI document and the routes list: Development only. Sample tasks: Development only, from this chapter on. Logs: plain text with every SQL command, or JSON with less noise, also new in this chapter. And each environment’s own settings file. Every row is a decision someone made on purpose. When you add a feature, ask: should this behave differently in Production?

### CHECKPOINT - PAUSE AND THINK

{{picture 29-007-0 | CHECKPOINT - PAUSE AND THINK. You forget to set ASPNETCORE_ENVIRONMENT on a server. Which environment does the app use? A) Development rB Production rc) Staging D None: it refuses to start}}

A checkpoint. You forget to set the environment variable on a server. Which environment does the app use?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 29-007-2 | CHECKPOINT - PAUSE AND THINK. You forget to set ASPNETCORE_ENVIRONMENT on a server. Which environment does the app use? A) Development rc) Staging D None: it refuses to start Production is the default when nothing is set — the safe choice.}}

B. Production. It’s the default when nothing is set, which is the safe choice: no detailed error pages for strangers. On your computer, the launch profile is what sets Development, as you discovered in Chapter 27.

</details>

### What deploying involves

{{picture 29-008-0 | What deploying involves. Publish Copy to a host Configure build the files a server runs a server, a platform, a container environment variables, secrets Watch Run and expose Prepare the data health checks, logs a service, a proxy, HTTPS migrations, backups}}

Whatever the platform, deploying involves the same six steps. Publish: build the exact files a server needs. Copy them to a host: a server, a cloud platform, or a container image. Configure: environment variables and secrets, as you learned in Chapter 27. Prepare the data: apply migrations, and make sure backups exist. Run it, and expose it: as a service that restarts by itself, behind a proxy that handles HTTPS. And watch it: health checks, and logs. We’ll do each of these for real, except copying to an actual internet server, which I’ll describe.

### Kestrel: the web server inside your app

{{picture 29-009-0 | Kestrel: the web server inside your app. Every ASP.NET Core app contains a web server called Kestrel. It's fast and secure enough to face the internet — but a reverse proxy usually stands in front of it anyway.}}

A word about the server itself. Every ASP.NET Core app contains a web server, called Kestrel. When the log says now listening on, that’s Kestrel. When you ran dotnet run in every chapter, Kestrel answered the browser directly. Kestrel is fast, and can face the internet directly. Many deployments still put a reverse proxy in front of it, for HTTPS certificates, for running several apps on one address, or simply because the hosting platform provides one. That proxy is where this chapter’s surprises come from.

### Where can an ASP.NET Core app run?

{{picture 29-010-0 | Where can an ASP.NET Core app run?. Option You manage Examples Platform as a service Azure App Service, AWS (PaaS) the app and its settings Elastic Beanstalk Containers an image; the platform runs it Azure Container Apps, AWS ECS, Fly.io, Kubernetes everything: OS, proxy, service, A Linux server (VPS) any Linux VPS provider updates Windows + IIS Windows server, IIS a company's own servers}}

Where can TaskFlow run? There are four common choices, from least to most work for you. A platform as a service: you upload the app and set its settings; the platform handles servers, HTTPS and restarts. Azure App Service is Microsoft’s. Containers: you build an image, a package with the app and everything it needs, and a platform runs it. Very popular, and portable between clouds. Your own Linux server: you manage everything, the operating system, the proxy, the service, the updates.

The most control, and the most work. And Windows with IIS, common in companies that already run Windows servers. The published output even includes a `web.config` file for it. The good news: the steps in this chapter apply to all of them.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-011-0 | CHECKPOINT - PAUSE AND THINK. Which option leaves you responsible for operating-system security updates? A) Platform as a service BY Your own Linux server (VPS) rc) Containers on a managed platform D None of them}}

A checkpoint. Which hosting option leaves you responsible for the operating system’s security updates?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 29-011-2 | CHECKPOINT - PAUSE AND THINK. Which option leaves you responsible for operating-system security updates? A) Platform as a service rc) Containers on a managed platform D None of them With a VPS, the OS is yours to patch.}}

B. Your own Linux server. With a platform as a service, or a managed container platform, the provider patches the operating system. With a server of your own, that’s your job, and forgetting it is a classic way to get hacked.

</details>

### Example: deploying to a platform (described, not done here)

{{picture 29-012-0 | Example: deploying to a platform (described, not done here). Create the app choose .NET 10 and Linux; the platform installs the runtime Settings add ASPNETCORE_ENVIRONMENT, connection string, keys path as 'application settings' Upload dotnet publish, then upload the folder (or connect GitHub Actions) Storage put the SQLite file and keys in the persistent storage path HTTPS, proxy, health provided; set the health chec…}}

To make this concrete, here’s what deploying TaskFlow to a platform as a service involves. I haven’t done this in the lesson, since it needs a paid cloud account; your platform’s documentation will have the exact screens. Create the app, choosing .NET 10 on Linux. The platform installs the runtime, so framework-dependent publishing is right. Add the settings, which the platform turns into environment variables: exactly the ones from this chapter. Upload the published folder, or let a GitHub Actions workflow do it on every push. Put the SQLite file and the keys on the platform’s persistent storage, not in the app’s folder.

And the platform provides HTTPS and the proxy. It sends forwarded headers, so this chapter’s fix matters there too, and it can check `/health`.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-013-0 | CHECKPOINT - PAUSE AND THINK. A platform's health check calls /health and gets 307. What will the platform probably do? Consider the app unhealthy, and restart A) Nothing cs ) or replace it & Follow the redirect forever D ) Fix the app}}

A checkpoint. A platform’s health check calls `/health` and gets three 07. What will it probably do?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 29-013-1 | CHECKPOINT - PAUSE AND THINK. A platform's health check calls /health and gets 307. What will the platform probably do? Consider the app unhealthy, and restart A) Nothing Oo or replace it rc) Follow the redirect forever D Fix the app Health checks expect 200.}}

B. Consider the app unhealthy, and restart it, or refuse to send it traffic. That’s what made the case study’s first problem so serious.

{{picture 29-014-1 | What hosting costs depend on. Compute how many copies run, how large, how many hours Storage database size, backups, images Traffic data sent out to users (often the first gigabytes are free) Managed services a managed database, a key vault, monitoring Your time patching and fixing a server yourself is a cost too}}

Choosing where to host is partly about money. Here’s what you pay for, roughly, on any cloud. Compute: how many copies of the app run, how large, and for how many hours. Storage: the database, the backups, container images. Traffic: the data sent to users. Often the first gigabytes each month are free. Managed services, like a managed database server. And your own time. A cheap server you must patch and repair at night can cost more, overall, than a platform that does it for you. Many platforms have free or very cheap tiers, ideal for a course project like TaskFlow.

</details>

## Publishing {: data-t="742" }

### dotnet publish

{{picture 29-015-0 | dotnet publish. Real output - .NET SDK 10.0.114 - in ch29/code/TaskFlow $ dotnet publish -c Release -o variants/pub/after TaskFlow -> TaskFlow/bin/Release/net10.0/TaskFlow.dll TaskFlow -> pub/after/}}

Step one: publishing. Dotnet publish builds the app in Release configuration, optimised and without debugging helpers, and copies everything a server needs into one folder. Dash c Release chooses the configuration, and `-o` the output folder. Two lines of interest: TaskFlow arrow, the dll in the usual bin folder, and then TaskFlow arrow the output folder. That folder is the deployable app. Nothing else from your project is needed on the server: no source code, no project file.

### Debug and Release

{{picture 29-016-0 | Debug and Release. Debug (dotnet run, dotnet build) Release (dotnet publish) for developing for running @ easy to debug: no optimisations © optimised by the compiler @ extra checks and information @ smaller, faster e@ slower @ what users should run}}

Dotnet run builds in Debug. Publish builds in Release. What’s the difference? Debug is for developing: no optimisations, so the debugger can follow every line exactly as you wrote it. Release is for running: the compiler optimises the code, so it’s smaller and faster. That’s what users should get. Dotnet publish has used Release by default since .NET 8. Writing `-c` Release anyway makes the command clear to anyone reading it.

### What’s in the published folder

{{picture 29-017-0 | What’s in the published folder. Real output - .NET SDK 10.0.114 - Is variants/pub/after $ 1s -1 after Microsoft .AspNetCore. OpenApi. dit Microsoft .Data.Sqlite.dll Microsoft .EntityFrameworkCore .Abstractions.d1L Microsoft .EntityFrameworkCore .Relational. dll Microsoft .EntityFrameworkCore .Sqlite.dl1L Microsoft .EntityFrameworkCore .d1L Microsoft .Extensions.DependencyModel.dl1 Microsoft .Extensions.Diagnostics.He…}}

{{picture 29-017-1 | CHECKPOINT - PAUSE AND THINK. Which of these do you need to copy to the server? A) The whole project with .cs files rB Only the published folder rc) bin/ and obj/ D The .git folder}}

Here’s what’s inside. `TaskFlow.dll`: your compiled code. The other dlls: the packages TaskFlow uses, EF Core, SQLite, OpenAPI. TaskFlow, without an extension: a small launcher for Linux. The appsettings files, all three, including Development’s, which is harmless, because it’s only read in Development. `runtimeconfig.json` and `deps.json`, which tell .NET what the app needs. `web.config`, used only by IIS on Windows. And two folders: runtimes, , the native SQLite engine for many operating systems, and wwwroot, , the static files.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-018-0 | CHECKPOINT - PAUSE AND THINK. Which of these do you need to copy to the server? A) The whole project with .cs files rc) bin/ and obj/ D The .git folder The published folder is self-sufficient (plus the runtime, for framework-dependent).}}

A checkpoint. Which of these do you need to copy to the server?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Only the published folder. No source code, no bin or obj, no Git history. For a framework-dependent app, the server also needs the ASP.NET Core runtime installed.

</details>

### web.config, and Windows with IIS

{{picture 29-019-0 | web.config, and Windows with IIS. web.config tells IIS to run the app with the ASP.NET Core Module. Ignored on Linux and in containers. On Windows servers, IIS plays the reverse proxy's role.}}

You noticed `web.config` in the published folder. It’s only for Windows servers running IIS, Microsoft’s web server. It tells IIS to start TaskFlow with the ASP.NET Core Module, and to pass requests to it. In that setup, IIS plays the reverse proxy’s role, and the module takes care of forwarding the client’s details. On Linux and in containers, the file is simply ignored.

### Two details worth seeing

{{picture 29-020-0 | Two details worth seeing. Real output - .NET SDK 10.0.114 - in variants/pub $ cat after/TaskFlow.runtimeconfig.json t “puntimeOptions': ( “tfm': 'net10.0', 'frameworks': [ t 'name': 'Microsoft.NETCore.App', 'version': '10.0.0' By t 'name': 'Microsoft.AspNetCore.App', 'version': '10.0.0' t Nn 'configProperties': ( 'System.GC.Server': true, 'System.Reflection.Metadata.MetadataUpdater.IsSupported': false, 'System.Reflec…}}

`runtimeconfig.json` says which shared frameworks the app needs: `Microsoft.NETCore.App`, and `Microsoft.ASP`.`NETCore` dot App, version ten. This is a framework-dependent app: the server must have the ASP.`NETCore` runtime installed. It also switches on server garbage collection, a memory manager tuned for servers.

{{picture 29-021-0 | Two details worth seeing. Real output - .NET SDK 10.0.114 - in variants/pub $ Ls after/wwwroot/css site.css site.css.br site.css.gz}}

And `wwwroot/css`: `site.css`, plus `site.css.br` and dot gz, compressed copies made during publishing, with Brotli and gzip. Map Static Assets, in `Program.cs`, sends the compressed version to browsers that accept it. Faster pages, for free.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-022-0 | CHECKPOINT - PAUSE AND THINK. Why does the published wwwroot contain site.css.br and site.css.gz? Pre-compressed copies, sent to A) They're backups Cs ) browsers that accept Brotli or gzip rc) For old browsers only D Leftovers from the build Smaller downloads, prepared once at publish time.}}

A checkpoint. Why does the published wwwroot contain `site.css.br`, and dot gz?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. They’re compressed copies, made once when publishing, and sent to browsers that accept Brotli or gzip. Smaller downloads, without compressing on every request.

</details>

### Three ways to publish

{{picture 29-023-0 | Three ways to publish. Real output - .NET SDK 10.0.114 - sizes and file counts $ dotnet publish -c Release -o ../after dotnet publish -c Release -r Linux-x64 --self-contained -o ../selfcontained dotnet publish -c Release -r Linux-x64 --self-contained -p:PublishSingleFile=true -o ../singlefile du -sh after selfcontained singlefile S3Mdafter 127MAselfcontained 118MAsinglefile after: 237 files selfcontained: 543 files s…}}

There are three common ways to publish. Framework-dependent, the default: 53M, 237 files. Small, but the server needs the .NET runtime installed. Self-contained, with `-r` `Linux-x64`, the target system, and `--self` contained: 127M, 543 files. It includes the whole .NET runtime, so the server needs nothing installed. But it only runs on the system you chose: Linux on x64 processors here. And single file: also self-contained, but the code is packed into one executable. 118M, 200 files: the remaining files are the settings, the static files in wwwroot, and the native SQLite library, which can’t be packed inside.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-024-0 | CHECKPOINT - PAUSE AND THINK. The self-contained output is 127 MB, framework-dependent 53 MB. Where does the difference come from? A) Debug symbols rc) Bigger images D Duplicate files Self-contained carries the runtime so the server needs nothing installed.}}

A checkpoint. Self-contained is 127 megabytes, framework-dependent 53. Where does the difference come from?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. The .NET and ASP.NET Core runtimes themselves, included in the self-contained output, so the server needs nothing installed. That’s the trade: bigger files, no installation.

</details>

### The single-file version

{{picture 29-025-0 | The single-file version. Real output - .NET SDK 10.0.114 - Is -Ih singlefile $ ls -Lh singlefile total 105M -Pwxr-xr-xX 1 root root 103M Nov 8 14:03 TaskFlow -pw-p--r-- 1 root root 464K Nov 8 13:55 TaskFlow.staticwebassets.endpoints.json -pw-p--r-- 1 root root 173 Nov 8 13:49 appsettings.Development.json -pw-p--r-- 1 root root 271 Nov 8 13:50 appsettings.Production. json -Ppw-p--r-- 1 root root 284 Nov 8 13:49 appset…}}

Here’s the single-file folder. One executable called TaskFlow, about a hundred megabytes, containing the app and the runtime. Next to it: the settings, the static assets list, libe sqlite three dot so, the native database engine, and the wwwroot folder. On a server, you’d copy this folder, and run `./TaskFlow`. No .NET installation at all.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-026-0 | CHECKPOINT - PAUSE AND THINK. Why couldn't libe_sqlite3.so be packed inside the single file? It's a native library the operating system A) It's too big cs ) must load from a real file rc) It's optional D It's a text file}}

A checkpoint. Why is libe sqlite three dot so still a separate file next to the single-file app?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 29-026-2 | CHECKPOINT - PAUSE AND THINK. Why couldn't libe_sqlite3.so be packed inside the single file? It's a native library the operating system A) It's too big Cs ) must load from a real file rc) It's optional D It's a text file Native libraries are loaded by the OS, which needs a file on disk.}}

B. It’s a native library, machine code for Linux, which the operating system loads itself, from a real file on disk. Single-file publishing packs the .NET code, not native libraries, unless you ask it to extract them at run time.

</details>

### Which one should I choose?

{{picture 29-027-0 | Which one should I choose?. Framework-dependent Self-contained Single file Size (TaskFlow) 53M 127M 118M Server needs .NET? yes (ASP.NET Core ie) no runtime) Runs on any OS with .NET the -r you chose the -r you chose Runtime updates installed on the server re-publish your app re-publish your app PaaS, containers built Typical use servers without .NET simple copy-and-run on .NET images}}

So which should you choose? Size: framework-dependent is smallest. Framework-dependent needs the ASP.NET Core runtime on the server. The other two don’t. Framework-dependent runs on any operating system with .NET; the others only on the one you chose. Security updates: with framework-dependent, updating the runtime on the server updates every app using it. Self-contained apps carry their own runtime, so you must publish again to get fixes. In practice: platforms like Azure App Service, and containers built on Microsoft’s .NET images, use framework-dependent. Self-contained and single-file suit servers where you can’t install .NET.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-028-0 | CHECKPOINT - PAUSE AND THINK. You publish with -r linux-x64 --self-contained and copy it to a Windows server. What happens? A) Itruns rc) It converts itself @ It downloads .NET Self-contained output is tied to the runtime identifier you chose.}}

A checkpoint. You publish self-contained for Linux x64 and copy it to a Windows server. What happens?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. It doesn’t run. Self-contained output contains a runtime for one operating system and processor. For Windows you’d publish with `-r` win dash x64. Framework-dependent output doesn’t have this problem.

</details>

### Smaller still? Trimming and Native AOT

{{picture 29-029-0 | Smaller still? Trimming and Native AOT. Trimming removes unused code; Native AOT compiles to machine code ahead of time. Great for small APIs and tools — but MVC with Razor views isn't supported by Native AOT, so TaskFlow stays as it is.}}

You may read about making self-contained apps much smaller. Trimming removes code the app never uses. Native AOT, ahead-of-time compilation, turns the whole app into machine code, which starts very quickly and uses little memory. They’re excellent for small minimal APIs and command-line tools. But they don’t support everything: MVC with Razor views, which TaskFlow is built on, isn’t supported by Native AOT. So TaskFlow stays framework-dependent, which is the normal choice for apps like it.

### Keeping the runtime up to date

{{picture 29-030-0 | Keeping the runtime up to date. -NET receives security fixes regularly, in small 'servicing' releases. Framework-dependent: update the runtime on the server or base image. Self-contained: publish again.}}

One more consideration when choosing how to publish: security updates. Microsoft releases small servicing updates for .NET regularly, often with security fixes. With a framework-dependent app, you update the runtime on the server, or rebuild your container on the newest base image, and every app benefits. With a self-contained app, the runtime is inside your files, so you must publish again with the new SDK. Either way: put it on a schedule, and use dotnet list package `--vulnerable`, from Chapter 27, for your packages too.

### Runtime identifiers you’ll see

{{picture 29-031-0 | Runtime identifiers you’ll see. linux-x64 Linux on Intel/AMD 64-bit (most servers) linux-arm64 Linux on ARM 64-bit (e.g. some cloud servers, Raspberry Pi 4/5) win-x64 Windows on Intel/AMD 64-bit osx-arm64 macOS on Apple silicon linux-musl-x64 Alpine Linux (small container images)}}

Self-contained publishing needs a runtime identifier, the dash r value. These are the ones you’ll meet most. Linux x64: most servers. Linux arm64: ARM processors, used by some cloud servers because they’re cheaper, and by the Raspberry Pi. Windows x64. macOS on Apple silicon. And linux musl x64 for Alpine Linux, a very small distribution popular for container images. Publish once per target you need.
