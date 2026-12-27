---
chapter: 29
lesson: 1
---

# Development and Production

## A motivating example {: data-t="168" }

### A motivating example: “It works on my machine”

> **Published, started in Production, behind a proxy: every page answers 307.**
>
> Even /health. And the first real user found four sample tasks in their account.

Every developer has said it: “It works on my machine.” Here’s what happened when I took TaskFlow, exactly as it was at the end of the last chapter, all 30 tests passing, and deployed it the way a real server would run it. Behind a proxy, every single page answered 307, a redirect, including the health check, so a hosting platform would think the app was broken. With that fixed, one user’s failed sign-ins blocked everyone else’s.

And the first real user found four sample tasks in their account: “Write report”, “Call supplier”, and so on. None of this happens in Development. All of it is fixable in a few lines, once you understand why.

### The plan for this chapter

1. **Development and Production:** what changes.
2. **Publishing:** three kinds of output.
3. **Running in Production:** environment variables, logs.
4. **Case study, behind a proxy:** 307s, shared limits, samples.
5. **Keys, migrations, backups:** data that must survive.
6. **Containers and servers:** Dockerfile, systemd, nginx.

Here’s the plan. What changes between Development and Production. Publishing: turning the project into something a server can run. Running the published app in Production, configured by environment variables. The case study: TaskFlow behind a proxy, and its fixes. Data that must survive: data protection keys, migrations and backups. And containers and Linux servers, with a checklist to finish.

## Development and Production {: data-t="254" }

### Two environments, two sets of priorities

| What to compare | Development: your computer | Production: a server, real users |
| --- | --- | --- |
| Errors | detailed error pages | friendly error pages, details in logs |
| Data | sample data, OpenAPI, /debug/routes | real data only: backups matter |
| Running | `dotnet run`, one user: you | a published app, kept running |
| HTTPS | with a dev certificate | from a real certificate, often at a proxy |

ASP.NET Core reads `ASPNETCORE_ENVIRONMENT`. Code like `app.Environment.IsDevelopment()` decides the differences.

You’ve seen the word Production many times. Let’s be precise about what changes. Development, on your computer: detailed error pages, sample data, the OpenAPI document and the routes list, started with `dotnet run`, and one user: you. Production, on a server: friendly error pages, with details only in the logs. Real data, so backups matter. A published app, kept running by the server. And HTTPS from a real certificate, often handled by a proxy in front of the app. ASP.NET Core learns which environment it’s in from a variable, `ASPNETCORE_ENVIRONMENT`. And code that checks `app.Environment.IsDevelopment` decides the differences. You’ll find one difference that was missing from TaskFlow.

### Everything TaskFlow does differently in Production

| Feature | Development | Production |
| --- | --- | --- |
| Errors | developer exception page | UseExceptionHandler: friendly page |
| HSTS | off | UseHsts |
| OpenAPI, /debug/routes | on | off |
| Sample tasks | added to an empty database | never (new in this chapter) |
| Logs | text, EF SQL at Information | JSON, EF at Warning (new) |
| Settings file | appsettings.Development.json | appsettings.Production.json (new) |

Here’s every difference in TaskFlow between the two environments, from its `Program.cs` and settings files. Errors: the detailed developer page, or the friendly error page. HSTS: only in Production, as you saw in Chapter 27. The OpenAPI document and the routes list: Development only. Sample tasks: Development only, from this chapter on. Logs: plain text with every SQL command, or JSON with less noise, also new in this chapter. And each environment’s own settings file. Every row is a decision someone made on purpose. When you add a feature, ask: should this behave differently in Production?

### Quick check

{{ask ch29-q11}}

### What deploying involves

1. **Publish:** build the files a server runs.
2. **Copy to a host:** a server, a platform, a container.
3. **Configure:** environment variables, secrets.
4. **Prepare the data:** migrations, backups.
5. **Run and expose:** a service, a proxy, HTTPS.
6. **Watch:** health checks, logs.

Whatever the platform, deploying involves the same six steps. Publish: build the exact files a server needs. Copy them to a host: a server, a cloud platform, or a container image. Configure: environment variables and secrets, as you learned in Chapter 27. Prepare the data: apply migrations, and make sure backups exist. Run it, and expose it: as a service that restarts by itself, behind a proxy that handles HTTPS. And watch it: health checks, and logs. We’ll do each of these for real, except copying to an actual internet server, which I’ll describe.

### Kestrel: the web server inside your app

> **Every ASP.NET Core app contains a web server called Kestrel.**
>
> It’s fast, and secure enough to face the internet. But a reverse proxy usually stands in front of it anyway.

A word about the server itself. Every ASP.NET Core app contains a web server, called Kestrel. When the log says “Now listening on”, that’s Kestrel. When you ran `dotnet run` in every chapter, Kestrel answered the browser directly. Kestrel is fast, and can face the internet directly. Many deployments still put a reverse proxy in front of it, for HTTPS certificates, for running several apps on one address, or simply because the hosting platform provides one. That proxy is where this chapter’s surprises come from.

### Where can an ASP.NET Core app run?

| Option | You manage | Examples |
| --- | --- | --- |
| Platform as a service (PaaS) | the app and its settings | Azure App Service, AWS Elastic Beanstalk |
| Containers | an image; the platform runs it | Azure Container Apps, AWS ECS, Fly.io, Kubernetes |
| A Linux server (VPS) | everything: OS, proxy, service, updates | any Linux VPS provider |
| Windows + IIS | Windows server, IIS | a company’s own servers |

Where can TaskFlow run? There are four common choices, from least to most work for you. A platform as a service: you upload the app and set its settings; the platform handles servers, HTTPS and restarts. Azure App Service is Microsoft’s. Containers: you build an image, a package with the app and everything it needs, and a platform runs it. Very popular, and portable between clouds. Your own Linux server: you manage everything, the operating system, the proxy, the service, the updates.

The most control, and the most work. And Windows with IIS, common in companies that already run Windows servers. The published output even includes a `web.config` file for it. The good news: the steps in this chapter apply to all of them.

### Quick check

{{ask ch29-q12}}

### Example: deploying to a platform (described, not done here)

| Step | On a PaaS like Azure App Service |
| --- | --- |
| Create the app | choose .NET 10 and Linux; the platform installs the runtime |
| Settings | add ASPNETCORE_ENVIRONMENT, connection string, keys path as “application settings” |
| Upload | `dotnet publish`, then upload the folder (or connect GitHub Actions) |
| Storage | put the SQLite file and keys in the persistent storage path |
| HTTPS, proxy, health | provided; set the health check path to /health |

To make this concrete, here’s what deploying TaskFlow to a platform as a service involves. I haven’t done this for the book, since it needs a paid cloud account; your platform’s documentation will have the exact screens. Create the app, choosing .NET 10 on Linux. The platform installs the runtime, so framework-dependent publishing is right. Add the settings, which the platform turns into environment variables: exactly the ones from this chapter. Upload the published folder, or let a GitHub Actions workflow do it on every push. Put the SQLite file and the keys on the platform’s persistent storage, not in the app’s folder.

And the platform provides HTTPS and the proxy. It sends forwarded headers, so this chapter’s fix matters there too, and it can check `/health`.

### Quick check

{{ask ch29-q13}}

### What does hosting cost?

| Cost | Depends on |
| --- | --- |
| Compute | how many copies run, how large, how many hours |
| Storage | database size, backups, images |
| Traffic | data sent out to users (often the first gigabytes are free) |
| Managed services | a managed database, a key vault, monitoring |
| Your time | patching and fixing a server yourself is a cost too |

Choosing where to host is partly about money. Here’s what you pay for, roughly, on any cloud. Compute: how many copies of the app run, how large, and for how many hours. Storage: the database, the backups, container images. Traffic: the data sent to users. Often the first gigabytes each month are free. Managed services, like a managed database server. And your own time. A cheap server you must patch and repair at night can cost more, overall, than a platform that does it for you. Many platforms have free or very cheap tiers, ideal for a course project like TaskFlow.

## Publishing {: data-t="742" }

### dotnet publish

```text
$ dotnet publish -c Release -o variants/pub/after
TaskFlow -> TaskFlow/bin/Release/net10.0/TaskFlow.dll
TaskFlow -> pub/after/
```

Step one: publishing. `dotnet publish` builds the app in Release configuration, optimised and without debugging helpers, and copies everything a server needs into one folder. `-c Release` chooses the configuration, and `-o` the output folder. Two lines of interest: the first shows the `.dll` in the usual `bin` folder, and the second shows the output folder. That folder is the deployable app. Nothing else from your project is needed on the server: no source code, no project file.

### Debug and Release

| What to compare | Debug (`dotnet run`, `dotnet build`) | Release (`dotnet publish`) |
| --- | --- | --- |
| For | developing | running |
| The code | easy to debug: no optimisations | optimised by the compiler |
| Extra checks and information | yes | no: smaller, faster |
| Who runs it | you | your users |

`dotnet publish` uses Release by default since .NET 8; `-c Release` makes it explicit.

`dotnet run` builds in Debug. `dotnet publish` builds in Release. What’s the difference? Debug is for developing: no optimisations, so the debugger can follow every line exactly as you wrote it. Release is for running: the compiler optimises the code, so it’s smaller and faster. That’s what users should get. `dotnet publish` has used Release by default since .NET 8. Writing `-c Release` anyway makes the command clear to anyone reading it.

### What’s in the published folder

```text
$ ls -1 after
Microsoft.AspNetCore.OpenApi.dll
Microsoft.Data.Sqlite.dll
Microsoft.EntityFrameworkCore.Abstractions.dll
Microsoft.EntityFrameworkCore.Relational.dll
Microsoft.EntityFrameworkCore.Sqlite.dll
Microsoft.EntityFrameworkCore.dll
Microsoft.Extensions.DependencyModel.dll
Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore.dll
Microsoft.OpenApi.dll
SQLitePCLRaw.batteries_v2.dll
SQLitePCLRaw.core.dll
SQLitePCLRaw.provider.e_sqlite3.dll
TaskFlow
TaskFlow.deps.json
TaskFlow.dll
TaskFlow.pdb
TaskFlow.runtimeconfig.json
TaskFlow.staticwebassets.endpoints.json
appsettings.Development.json
appsettings.Production.json
appsettings.json
runtimes
web.config
wwwroot
…
33M  after/runtimes
13M  after/wwwroot
```

Here’s what’s inside. `TaskFlow.dll`: your compiled code. The other `.dll` files: the packages TaskFlow uses, EF Core, SQLite, OpenAPI. TaskFlow, without an extension: a small launcher for Linux. The appsettings files, all three, including Development’s, which is harmless, because it’s only read in Development. `runtimeconfig.json` and `deps.json`, which tell .NET what the app needs. `web.config`, used only by IIS on Windows. And two folders: `runtimes`, with the native SQLite engine for many operating systems, and `wwwroot`, with the static files.

### Quick check

{{ask ch29-q14}}

### web.config, and Windows with IIS

> **web.config tells IIS to run the app with the ASP.NET Core Module.**
>
> Ignored on Linux and in containers. On Windows servers, IIS plays the reverse proxy’s role.

You noticed `web.config` in the published folder. It’s only for Windows servers running IIS, Microsoft’s web server. It tells IIS to start TaskFlow with the ASP.NET Core Module, and to pass requests to it. In that setup, IIS plays the reverse proxy’s role, and the module takes care of forwarding the client’s details. On Linux and in containers, the file is simply ignored.

### Two details worth seeing

```text
$ cat after/TaskFlow.runtimeconfig.json
{
  "runtimeOptions": {
    "tfm": "net10.0",
    "frameworks": [
      {
        "name": "Microsoft.NETCore.App",
        "version": "10.0.0"
      },
      {
        "name": "Microsoft.AspNetCore.App",
        "version": "10.0.0"
      }
    ],
    "configProperties": {
      "System.GC.Server": true,
      "System.Reflection.Metadata.MetadataUpdater.IsSupported": false,
      "System.Reflection.NullabilityInfoContext.IsSupported": true,
      "System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization": false
    }
  }
}
```

`runtimeconfig.json` says which shared frameworks the app needs: `Microsoft.NETCore.App`, and `Microsoft.AspNetCore.App`, version 10. This is a framework-dependent app: the server must have the ASP.NET Core runtime installed. It also switches on server garbage collection, a memory manager tuned for servers.

```text
$ ls after/wwwroot/css
site.css
site.css.br
site.css.gz
```

And `wwwroot/css`: `site.css`, plus `site.css.br` and `.gz`, compressed copies made during publishing, with Brotli and gzip. `MapStaticAssets`, in `Program.cs`, sends the compressed version to browsers that accept it. Faster pages, for free.

### Quick check

{{ask ch29-q15}}

### Three ways to publish

```text
$ dotnet publish -c Release -o …/after
$ dotnet publish -c Release -r linux-x64 --self-contained -o …/selfcontained
$ dotnet publish -c Release -r linux-x64 --self-contained -p:PublishSingleFile=true -o …/singlefile
$ du -sh after selfcontained singlefile
53M   after
127M  selfcontained
118M  singlefile
after: 237 files
selfcontained: 543 files
singlefile: 200 files
```

There are three common ways to publish. Framework-dependent, the default: 53 MB, 237 files. Small, but the server needs the .NET runtime installed. Self-contained, with `-r linux-x64`, the target system, and `--self-contained`: 127 MB, 543 files. It includes the whole .NET runtime, so the server needs nothing installed. But it only runs on the system you chose: Linux on x64 processors here. And single file: also self-contained, but the code is packed into one executable. 118 MB, 200 files: the remaining files are the settings, the static files in wwwroot, and the native SQLite library, which can’t be packed inside.

### Quick check

{{ask ch29-q16}}

### The single-file version

```text
$ ls -lh singlefile
total 105M
-rwxr-xr-x 1 root root 103M Nov  8 14:03 TaskFlow
-rw-r--r-- 1 root root 464K Nov  8 13:55 TaskFlow.staticwebassets.endpoints.json
-rw-r--r-- 1 root root  173 Nov  8 13:49 appsettings.Development.json
-rw-r--r-- 1 root root  271 Nov  8 13:50 appsettings.Production.json
-rw-r--r-- 1 root root  284 Nov  8 13:49 appsettings.json
-rwxr--r-- 1 root root 1.5M Jul  6 22:19 libe_sqlite3.so
drwxr-xr-x 5 root root 4.0K Nov  8 14:03 wwwroot
```

Here’s the single-file folder. One executable called TaskFlow, about a hundred megabytes, containing the app and the runtime. Next to it: the settings, the static assets list, `libe_sqlite3.so`, the native database engine, and the wwwroot folder. On a server, you’d copy this folder, and run `./TaskFlow`. No .NET installation at all.

### Quick check

{{ask ch29-q17}}

### Which one should I choose?

| What to compare | Framework-dependent | Self-contained | Single file |
| --- | --- | --- | --- |
| Size (TaskFlow) | 53M | 127M | 118M |
| Server needs .NET? | yes (ASP.NET Core runtime) | no | no |
| Runs on | any OS with .NET | the `-r` you chose | the `-r` you chose |
| Runtime updates | installed on the server | re-publish your app | re-publish your app |
| Typical use | PaaS, containers built on .NET images | servers without .NET | simple copy-and-run |

So which should you choose? Size: framework-dependent is smallest. Framework-dependent needs the ASP.NET Core runtime on the server. The other two don’t. Framework-dependent runs on any operating system with .NET; the others only on the one you chose. Security updates: with framework-dependent, updating the runtime on the server updates every app using it. Self-contained apps carry their own runtime, so you must publish again to get fixes. In practice: platforms like Azure App Service, and containers built on Microsoft’s .NET images, use framework-dependent. Self-contained and single-file suit servers where you can’t install .NET.

### Quick check

{{ask ch29-q18}}

### Smaller still? Trimming and Native AOT

> **Trimming removes unused code; Native AOT compiles to machine code ahead of time.**
>
> Great for small APIs and tools. But MVC with Razor views isn’t supported by Native AOT, so TaskFlow stays as it is.

You may read about making self-contained apps much smaller. Trimming removes code the app never uses. Native AOT, ahead-of-time compilation, turns the whole app into machine code, which starts very quickly and uses little memory. They’re excellent for small minimal APIs and command-line tools. But they don’t support everything: MVC with Razor views, which TaskFlow is built on, isn’t supported by Native AOT. So TaskFlow stays framework-dependent, which is the normal choice for apps like it.

### Keeping the runtime up to date

> **.NET receives security fixes regularly, in small “servicing” releases.**
>
> Framework-dependent: update the runtime on the server or base image. Self-contained: publish again.

One more consideration when choosing how to publish: security updates. Microsoft releases small servicing updates for .NET regularly, often with security fixes. With a framework-dependent app, you update the runtime on the server, or rebuild your container on the newest base image, and every app benefits. With a self-contained app, the runtime is inside your files, so you must publish again with the new SDK. Either way: put it on a schedule, and use `dotnet list package --vulnerable`, from Chapter 27, for your packages too.

### Runtime identifiers you’ll see

| `-r` value | Means |
| --- | --- |
| `linux-x64` | Linux on Intel/AMD 64-bit (most servers) |
| `linux-arm64` | Linux on ARM 64-bit (e.g. some cloud servers, Raspberry Pi 4/5) |
| `win-x64` | Windows on Intel/AMD 64-bit |
| `osx-arm64` | macOS on Apple silicon |
| `linux-musl-x64` | Alpine Linux (small container images) |

Self-contained publishing needs a runtime identifier, the `-r` value. These are the ones you’ll meet most. `linux-x64`: most servers. `linux-arm64`: ARM processors, used by some cloud servers because they’re cheaper, and by the Raspberry Pi. `win-x64`: Windows. `osx-arm64`: macOS on Apple silicon. And `linux-musl-x64`, for Alpine Linux, a very small distribution popular for container images. Publish once per target you need.
