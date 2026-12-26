---
chapter: 29
---

# Quiz and summary for chapter 29

## Quiz

{{quiz}}

## What to remember

### What you learned in this chapter

- Production differs: settings, errors, data, HTTPS at a proxy.
- `dotnet publish`: framework-dependent (53 MB), self-contained, single file.
- Configure with environment variables; JSON logs in appsettings.Production.json.
- Behind a proxy: `UseForwardedHeaders` first, trusting only known proxies.
- Data protection keys in lasting storage, or everyone is signed out.
- Migrations as a watched step (efbundle); safe, checked SQLite backups.
- Containers, systemd, nginx: the same settings in different places.

Let’s summarise. Production differs from Development: settings, error pages, real data, and HTTPS usually handled by a proxy. `dotnet publish` makes the files a server runs: framework-dependent, self-contained, or a single file. Configure with environment variables, and use a Production settings file for things like JSON logs. Behind a proxy: `UseForwardedHeaders`, first, trusting only known proxies. Keep data protection keys in lasting storage, or everyone is signed out. Run migrations as a watched step, and make safe, checked backups. And containers, systemd and nginx are just different places to put the same settings.

### A deployment checklist for TaskFlow

| Before going live | Done in this chapter |
| --- | --- |
| Published in Release; tests green | ✓ `dotnet publish`; 30 tests |
| ASPNETCORE_ENVIRONMENT=Production; no sample data | ✓ fixed |
| Secrets and settings from environment variables | ✓ connection string, keys path |
| Forwarded headers, trusting only your proxy | ✓ `UseForwardedHeaders` |
| HTTPS at the proxy; HSTS from the app | ✓ checked with taskflow.example |
| Data protection keys on lasting storage | ✓ `DataProtection__KeysPath` |
| Migrations as a step; backup first, checked | ✓ efbundle, .backup, integrity_check |
| /health returns 200; logs readable | ✓ JSON logs |

Before the summary, the checklist: everything TaskFlow needed before going live, with where this chapter did it. Published in Release, with the tests green. Production environment, and no sample data. Settings and secrets from environment variables. Forwarded headers, trusting only your proxy. HTTPS at the proxy, and HSTS from the app. Data protection keys on storage that lasts. Migrations as a separate step, after a checked backup. And a health check that answers 200 plus logs you can read. Keep this list; use it for every app you deploy.

### Quick check

{{ask ch29-loop}}

### Key terms from this chapter

| Term | In one sentence |
| --- | --- |
| Publish | build the exact files a server runs |
| Framework-dependent / self-contained | needs .NET on the server / carries its own |
| Kestrel | the web server inside every ASP.NET Core app |
| Reverse proxy | receives requests first and passes them to the app |
| Forwarded headers | X-Forwarded-For / -Proto: the real client and scheme |
| Data protection keys | encrypt cookies and tokens; must survive restarts |
| Migration bundle | an executable that applies EF Core migrations |
| Container image | the app plus everything it needs to run |

And the key terms, one sentence each. Publish: build the exact files a server runs. Framework-dependent or self-contained: needs .NET on the server, or carries its own. Kestrel: the web server inside every ASP.NET Core app. Reverse proxy: receives requests first, and passes them on. Forwarded headers: the real client, and the real scheme. Data protection keys: they encrypt cookies, and must survive restarts. Migration bundle: an executable that applies migrations. And a container image: the app, plus everything it needs to run.

### Four real surprises from this chapter

- Behind the proxy, every request, even /health, got 307.
- One client’s sign-in attempts gave another client 429.
- The first production user adopted four sample tasks.
- A fresh home folder signed everyone out.

The real surprises from this chapter. All 30 tests passed, every time. Each problem appeared only when the app ran the way production runs it. Behind the proxy, every request got 307, even the health check. One client’s sign-in attempts gave a completely different client 429. The first real user adopted four sample tasks, and two sample projects. And a restart with a fresh home folder signed everyone out.

### This chapter’s code

| File or folder | What’s inside |
| --- | --- |
| code/TaskFlow | forwarded headers, keys path, dev-only samples, Production settings |
| code/Deploy | proxy.py, Dockerfile, taskflow.service, nginx-taskflow.conf |
| code/TaskFlow.Tests | the 30 tests, still green |
| code/Solutions | TaskFlowPractice (JSON health), backup.sh |

You find all this in the `code/29` folder of the [book’s code](https://github.com/guysnove/dotnet-book/tree/main/code/29). TaskFlow with this chapter’s changes. The Deploy folder: the experiment proxy, and the three example files. The tests. And the solutions. To read more, use Microsoft’s documentation on hosting, proxies, data protection and containers.
