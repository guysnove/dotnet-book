---
chapter: 29
lesson: 2
---

# Running in Production

### Configuring the published app: environment variables

| Variable | Value in this chapter | Means |
| --- | --- | --- |
| `ASPNETCORE_ENVIRONMENT` | Production | which environment |
| `ASPNETCORE_URLS` | http://127.0.0.1:5000 | where Kestrel listens |
| `ConnectionStrings__TaskFlow` | Data Source=/srv/…/taskflow.db | the database file |
| `ASPNETCORE_HTTPS_PORT` | 443 | where HTTPS redirects point |
| `DataProtection__KeysPath` | /srv/…/keys | where cookie keys live (new) |

On a server, a published app is configured with environment variables, as you learned in Chapter 27. Here are the five used in this chapter. `ASPNETCORE_ENVIRONMENT`: Production. `ASPNETCORE_URLS`: where Kestrel, ASP.NET Core’s web server, listens. 127.0.0.1 means: only this machine. Only the proxy, running on the same server, can reach it. The connection string, with the double underscore, pointing at a database file in a folder for data, outside the app’s folder, so a new version of the app never overwrites it. `ASPNETCORE_HTTPS_PORT`: when `UseHttpsRedirection` redirects to HTTPS, which port to use. 443 is HTTPS’s standard port.

It plays a big part in the case study. And a new one, which you’ll add in this chapter: where to keep the keys that protect cookies.

### Where Kestrel listens: the settings

| Setting | Example | Meaning |
| --- | --- | --- |
| `ASPNETCORE_URLS` | http://127.0.0.1:5000 | full addresses |
| `ASPNETCORE_HTTP_PORTS` | 8080 | HTTP on these ports, all addresses |
| `ASPNETCORE_HTTPS_PORTS` | 443 | HTTPS ports (needs a certificate) |
| `--urls` (command line) | `--urls http://0.0.0.0:5000` | the same, as an argument |

There are a few ways to tell Kestrel where to listen. You’ll meet them in different documentation. `ASPNETCORE_URLS`: complete addresses, like this chapter’s 127.0.0.1, port 5000. `ASPNETCORE_HTTP_PORTS`: just port numbers, on every network address. The Dockerfile uses this, with 8080, the default for Microsoft’s container images. `ASPNETCORE_HTTPS_PORTS`: the same for HTTPS, which also needs a certificate configured. Don’t confuse it with `ASPNETCORE_HTTPS_PORT`, singular, which only tells the redirection middleware where to send people.

And the command-line option, `--urls`, which you used in Chapter 27. `0.0.0.0` means: every network address, so other machines can connect.

### Quick check

{{ask ch29-q21}}

### Secrets in production, revisited

| Option | How the app reads it | Good for |
| --- | --- | --- |
| Environment variables | configuration, automatically | most deployments |
| Platform settings pages | become environment variables | PaaS |
| Secret stores (e.g. Azure Key Vault) | a configuration provider package | teams, rotation, auditing |
| Files mounted by the platform | a JSON file or a folder of files | containers, Kubernetes |

Chapter 27 introduced secrets. Here’s how they reach a deployed app. Environment variables: read into configuration automatically, as you’ve seen all chapter. Platform settings pages, which simply become environment variables. Secret stores, like Azure Key Vault: a configuration provider package reads them, and they can be rotated and audited centrally. And files mounted by the platform, common with containers. In every case, the code reads `Configuration`, with colon-separated keys, and never knows where the value came from. That’s why TaskFlow’s code didn’t change at all to support the new keys path variable.

[Write it here and check it](practice.md#startup-check){ .btn }

### Quick check

{{ask ch29-q22}}

### Starting the published app

```text
$ ASPNETCORE_ENVIRONMENT=Production ASPNETCORE_URLS=http://127.0.0.1:5000 \
  ConnectionStrings__TaskFlow="Data Source=/srv/data/taskflow.db" \
  dotnet TaskFlow.dll
{
  "EventId": 14,
  "LogLevel": "Information",
  "Category": "Microsoft.Hosting.Lifetime",
  "Message": "Now listening on: http://127.0.0.1:5000"
}
```

Starting the published app: the variables, then `dotnet TaskFlow.dll`. Not `dotnet run`: there’s no project here to build, just the compiled app. On Linux, you could also run the launcher, `./TaskFlow`. And the log looks different: every line is JSON. Here’s one, formatted: an `EventId` of 14, the `LogLevel` Information, the category, and the message, which gives the address it listens on. Why JSON? Because of a new settings file.

### Setting environment variables on Windows

> **PowerShell: `$env:ASPNETCORE_ENVIRONMENT = "Production"`**
>
> Command Prompt: `set ASPNETCORE_ENVIRONMENT=Production`. Linux/macOS: `NAME=value command`.

The commands in this chapter use the Linux and macOS style: the variable, an equals sign, and the value, before the command, for that one run. On Windows, in PowerShell, set each one first with `$env:NAME = "value"`, then run `dotnet TaskFlow.dll`. In the older Command Prompt, use `set`. Either way, they last until you close the window, which is ideal for experiments.

### Quick check

{{ask ch29-q23}}

### appsettings.Production.json

{{code 29/TaskFlow/appsettings.Production.json 1-15}}

`appsettings.Production.json` is read only in Production, on top of `appsettings.json`. Two changes. Log levels: Entity Framework Core only at warning level. In Development, seeing every SQL command was useful. In Production, it’s noise, and slower. The real numbers: starting the old version and making a few requests wrote 473 lines of log. This chapter’s version, which handled even more requests, wrote 100. And under `Console`, a `FormatterName` of `json`: one JSON object per line. Hosting platforms and log tools can read the fields directly, and search by level, category, or any value, like a user id. That’s structured logging, from [Chapter 21](../ch21/7-logging-and-background-work.md), paying off.

### Reading a JSON log line

| Field | Example | Use |
| --- | --- | --- |
| EventId | 14 | a number identifying the kind of event |
| LogLevel | Information / Warning / Error | filter: show me only errors |
| Category | Microsoft.Hosting.Lifetime | which part of the app wrote it |
| Message | Now listening on: http://… | for humans |
| State | `{ "address": "http://…" }` | the structured values: search by them |

Here are the fields in each JSON log line. `EventId`: a number identifying the kind of event. `LogLevel`: what you’ll filter on most: show me only warnings and errors. `Category`: which class wrote it. TaskFlow’s own lines have categories like `TaskFlow.Services.AccountService`. `Message`: the sentence, for humans. And `State`: the values that went into the message’s placeholders, as separate fields. You’ll see `UserId` in the adoption message later in this chapter. A log tool can then answer questions like: show me everything about user 42.

### Quick check

{{ask ch29-q24}}

### Log levels: what to keep in Production

| Level | Example from this book | In Production |
| --- | --- | --- |
| Trace / Debug | very detailed internals | off |
| Information | “First user 1 adopted…”, “Now listening on” | on for your app |
| Warning | migration in no transaction; keys unencrypted | always on |
| Error / Critical | unhandled exceptions | always on, and alerted |

A quick reminder of the log levels from [Chapter 21](../ch21/7-logging-and-background-work.md), and what to keep in Production. Trace and Debug: very detailed. Off in Production. Information: normal events, like TaskFlow’s adoption line, or “Now listening on”. Keep it for your own app; the appsettings file turned it down for EF Core. Warning: something unusual, like the two warnings this chapter read. Always on. Error and Critical: failures. Always on, and ideally they send someone a message.

### Warnings worth reading

```text
# 1
The migration operation 'PRAGMA foreign_keys = 0;
' from migration 'AddProjects' cannot be executed in a transaction. If the app is terminated
  or an unrecoverable error occurs while this operation is being executed then the migration
  will be left in a partially applied state and would need to be reverted manually before it
  can be applied again. Create a separate migration that contains just this operation.
# 2 (without ASPNETCORE_HTTPS_PORT)
Failed to determine the https port for redirect.
```

Production logs deserve reading, especially at startup. Two warnings appeared. The first, from EF Core, while applying migrations to a new database: one step of the migration `AddProjects`, `PRAGMA foreign_keys = 0`, can’t run inside a transaction. If the app is stopped while it runs, the migration may be left half applied. You saw exactly that happen in Chapter 24. It’s another reason to apply migrations as a separate, watched step, which we’ll do later.

The second appeared when `ASPNETCORE_HTTPS_PORT` wasn’t set: it couldn’t find the HTTPS port for a redirect. The app listens only on HTTP, so `UseHttpsRedirection` doesn’t know where HTTPS is, and doesn’t redirect at all. Set the variable, and it redirects. Which, as you’re about to see, isn’t always what you want either.

### Quick check

{{ask ch29-q25}}

## Reverse proxies {: data-t="2090" }

### A reverse proxy in front of the app

{{picture 29-046-0 | A diagram. The browser asks https://taskflow.example. The reverse proxy, nginx or a load balancer, handles HTTPS, and passes the request to TaskFlow, on Kestrel, at http://127.0.0.1:5000.}}

In production, apps usually sit behind a reverse proxy: a program that receives requests from the internet, and passes them on to the app. The browser connects to `taskflow.example`, over HTTPS. The proxy receives it. It holds the certificate, decrypts the HTTPS, and can also serve several apps on one server, limit request sizes, and so on. Nginx is a popular one; cloud platforms have their own, usually called load balancers. Then it passes the request to TaskFlow, over plain HTTP, on the same machine or private network. TaskFlow never sees the HTTPS, or the browser.

It sees a request from the proxy. So the proxy adds headers to explain: `X-Forwarded-For`, the real client’s address, and `X-Forwarded-Proto`, the scheme the client used: https.

### What a reverse proxy does for you

| Job | Why it helps |
| --- | --- |
| HTTPS (TLS termination) | certificates in one place; the app speaks plain HTTP inside |
| Many apps, one address | / goes to TaskFlow, /blog to another app |
| Load balancing | share traffic between several copies of the app |
| Limits and buffering | maximum request size, slow clients |
| Static files and compression | fast, without bothering the app |

Why put a proxy in front at all? It does several jobs. HTTPS, usually called TLS termination: the certificates live in one place, and the app inside speaks plain HTTP. Many apps behind one address: by path, or by host name. Load balancing: sharing traffic between several copies of the app, so one can be restarted while the others work. Limits and buffering: refusing huge requests, and dealing with slow clients so the app doesn’t have to.

And serving static files, and compressing responses. Cloud platforms give you a proxy whether you ask or not, which is why forwarded headers matter almost everywhere.

### X-Forwarded-For can be a list

> **`X-Forwarded-For: 203.0.113.7, 10.0.0.5`**
>
> Each proxy adds the address it received the request from. The middleware reads from the right, trusting only known proxies.

One detail you may meet. `X-Forwarded-For` can contain a list of addresses, when a request passes through several proxies: each proxy appends the address it received the request from. So the middleware reads the list from the right, the most recent proxy first, and only keeps going while each address belongs to a known proxy. The first unknown address it reaches is taken as the real client. That’s why trusting only known proxies matters: an attacker can put anything they like at the start of the list.

### Deploy/proxy.py: a tiny proxy for experiments

{{code 29/Deploy/proxy.py 5-20}}

For the experiments, I wrote a tiny proxy in Python, about 50 lines, which behaves like a real one in the ways that matter here. The comment at the top says it plainly: for learning only. It listens on port 8080, and passes everything to TaskFlow on port 5000. The important lines: it adds `X-Forwarded-For`, the address the client connected from, and `X-Forwarded-Proto`, with the value `https`, as a proxy handling HTTPS would. One honest simplification: my proxy itself listens on plain HTTP, and pretends the client used HTTPS. For TaskFlow, the effect is the same as a real proxy.

### Quick check

{{ask ch29-q26}}
