---
chapter: 29
lesson: 6
---

# Continuous deployment and practice

## Continuous deployment {: data-t="5097" }

### From a commit to production, automatically

1. **Push to main,** after review.
2. **CI: build and test.** Chapter 28’s workflow.
3. **Publish / build image:** the same output every time.
4. **Backup + migrate:** efbundle.
5. **Start the new version,** then check /health.
6. **Healthy? Done.** Unhealthy? Roll back.

The last idea: continuous deployment. Chapter 28’s workflow tested every push. Teams often go one step further, and deploy automatically. A reviewed change is pushed to `main`. CI builds and tests it, exactly as in the last chapter. If green, it publishes, or builds a container image. Then backs up the database, and runs the migration bundle. Starts the new version, and checks `/health`. Healthy: done. Unhealthy: go back to the previous version, which is easy when every version is a published folder or an image with a version number. That’s why the health check returning 200, and not 307, mattered so much.

### Deploying without downtime

| Technique | How | Needs |
| --- | --- | --- |
| Rolling | replace copies one by one | 2+ copies, shared keys |
| Blue-green | start the new version beside the old, then switch the proxy | a switchable proxy |
| Slots (Azure App Service) | deploy to a staging slot, then swap | a platform feature |
| Backward-compatible migrations | add columns first; remove old ones later | planning |

Restarting the app means a few seconds when nobody is answering. Bigger sites avoid even that. Rolling deployments: replace copies of the app one at a time, so some are always answering. They must share data protection keys, as you saw. Blue-green deployments: start the new version next to the old one, test it, then switch the proxy over in one step. Switching back is just as quick. Platforms often build this in: Azure App Service calls them deployment slots.

And the database: change it in steps that both versions can live with. Add a column first; remove an old one only in a later deployment. For TaskFlow, a few seconds of restart is perfectly acceptable. Knowing the options matters when it isn’t.

### What to watch after deploying

| Watch | Why | TaskFlow has |
| --- | --- | --- |
| /health | is it up, and can it reach the database? | yes |
| Error logs (LogLevel Error) | new exceptions after a release | JSON logs |
| Response times | slow pages, slow queries | RequestTimingMiddleware |
| Disk space | SQLite and backups grow | (the server’s job) |
| Certificate expiry | an expired certificate stops everyone | (the proxy’s job) |

Deploying isn’t the end. Here’s what to watch afterwards. Health: up, and connected to its database. Platforms can call it every few seconds. Errors in the logs, especially new ones right after a release. Response times: TaskFlow’s `RequestTimingMiddleware`, from [Chapter 21](../ch21/2-the-pipeline-in-depth.md), already logs them. Disk space: the database and the backups grow, and a full disk stops everything. And certificate expiry. Many monitoring services can check all of these, and send you a message when something goes wrong, before your users do.

### Two kinds of health check

| Kind | Question | If it fails |
| --- | --- | --- |
| Liveness | is the process alive and answering? | restart it |
| Readiness | can it do real work: database reachable? | stop sending it traffic for now |
| TaskFlow’s /health | alive + database check | both meanings at once |

Platforms like Kubernetes distinguish two questions. Liveness: is the process alive, and answering at all? If not, restart it. Readiness: can it do real work right now, for example, can it reach the database? If not, stop sending it users, without restarting it, maybe the database is just busy. TaskFlow’s `/health` answers both at once, which is fine for one server. ASP.NET Core’s health checks can be tagged, and mapped to two separate addresses, when a platform needs them apart.

### Quick check

{{ask ch29-q61}}

### Logs and privacy in production

> **Production logs are real users’ data. Keep only what you need, for as long as you need it.**
>
> No passwords, tokens or unnecessary personal data in logs. Decide a retention period.

A reminder that matters more in production: logs now contain real people’s activity. Keep the rules from Chapters 23 and 27: no passwords, no tokens, no personal data you don’t need, user ids rather than emails. And decide how long logs are kept, a retention period, because data you no longer have can’t leak. In many countries, privacy laws require exactly this kind of care.

### Is /health safe to leave public?

> **/health is anonymous on purpose: platforms don’t sign in.**
>
> Keep it boring: a status, maybe check names. No connection strings, versions or error details for strangers.

A security question about the health check: it’s anonymous, on purpose, because platforms don’t sign in. Is that safe? Yes, if it stays boring. A status, and perhaps the names of the checks, like the JSON in exercise A. Never connection strings, exact versions, or error details: those help attackers. If you need a detailed report, put it at a separate address that requires the admin role, like the admin pages from Chapter 25.

[Write it here and check it](practice.md#health-json){ .btn }

### Deployment is never “done”

> **Deploy → watch → learn → improve → deploy again.**
>
> Each release teaches you something: a log line, a slow page, a user’s question. Small, frequent releases keep the lessons small too.

One last thought before the exercises. Deployment isn’t a single event at the end of a project. It’s a cycle: deploy, watch, learn, improve, and deploy again. Each release teaches you something: a warning in the log, a slow page, a question from a user. Teams that release small changes often find that each release is less risky, because each one changes less, and if something breaks, it’s easy to see what. Everything in the last four chapters, security, tests, Git, and deployment, exists to make that cycle safe.

### A staging environment

> **Staging: a copy of production, with fake or copied data, where every release goes first.**
>
> Same proxy, same settings, same kind of server. Problems like this chapter’s are found there, not by users.

The case study’s lesson, made into a habit: a staging environment. It’s a copy of production, set up the same way, with test data or a safe copy of real data, where every release goes first. Same proxy, same settings, same kind of server. ASP.NET Core even has an environment name for it: `Staging`, with `app.Environment.IsStaging()`. Every problem in this chapter’s case study would have appeared there, in front of the team, rather than in front of users.

### A deployment runbook: write it down

- The exact steps, in order, with commands
- How to check it worked
- How to roll back
- Who to tell
- Automate it when it’s stable

Even with automation, teams keep a written runbook: a short document saying exactly how to deploy. The exact steps, in order, with the commands to type. Nobody remembers them perfectly at the moment it matters. How to check it worked: which address, which log lines, which numbers. How to roll back, step by step, tested at least once. Who to tell, before and after. Users like to know about planned downtime. And once the runbook has been followed successfully a few times, turn it into a script or a CI workflow. Automation is a runbook that can’t skip a step.

### Quick check

{{ask ch29-q62}}

## Guided exercises {: data-t="5563" }

### Guided exercise 1: publish and run in Production

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | In code/29/TaskFlow: `dotnet publish -c Release -o ../publish` | a publish folder |
| 2 | `cd ../publish`; set `ASPNETCORE_ENVIRONMENT=Production`, `ASPNETCORE_URLS=http://127.0.0.1:5000`, `ConnectionStrings__TaskFlow="Data Source=prod.db"` | (PowerShell: `$env:NAME="value"`) |
| 3 | `dotnet TaskFlow.dll` | JSON log lines; “Hosting environment: Production” |
| 4 | Open http://127.0.0.1:5000, register; check the list | no sample tasks |

Guided exercise one: publish TaskFlow and run it in Production on your own computer. Publish to a folder next to the project. In that folder, set the three environment variables. In PowerShell, use `$env:NAME = "value"`. Start it with `dotnet TaskFlow.dll`, and read the JSON log: find the line that says the environment is Production, and the warnings we discussed. Open it in a browser, and register. The task list is empty: no samples in Production.

### Guided exercise 2: the proxy experiments

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | Start TaskFlow as in exercise 1, plus `ASPNETCORE_HTTPS_PORT=443` | it starts |
| 2 | In another terminal: `python3 Deploy/proxy.py` | listening on 8080 |
| 3 | `curl -s -D - -o /dev/null http://127.0.0.1:8080/` and …/health | 200 (with forwarded headers) |
| 4 | Comment out `app.UseForwardedHeaders()`, publish and run again; repeat | 307 to https://… |

Guided exercise two: repeat the case study’s proxy experiment. Start the published TaskFlow, now with the HTTPS port set to 443. In a second terminal, start the tiny proxy. Ask for the home page and the health check through port 8080: 200. Then comment out `UseForwardedHeaders`, publish again, restart, and repeat: 307. Put the line back. On Linux, you can also try two client addresses with `curl --interface`, as in the case study.

### Guided exercise 3: the keys experiment

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | Run the published app with HOME (Linux/macOS) set to an empty folder; register | signed in |
| 2 | Stop it; start again with HOME set to another empty folder; reload /tasks | sent to the sign-in page |
| 3 | Now set `DataProtection__KeysPath` to a folder; register again; restart with a new HOME | still signed in |
| 4 | Look inside the keys folder | key-….xml |

Guided exercise three: the data protection experiment, on Linux or macOS. Run the published app with the `HOME` variable pointing at an empty folder, and register. Restart it with a different empty home folder, and reload your tasks: you’re signed out. Then set the keys path to a fixed folder, register again, and restart with yet another home folder: still signed in. And open the key file, to see what protects every cookie. On Windows, the default location is different, but the keys path setting works the same way.

## Independent practice {: data-t="5693" }

- **A.** Make /health answer JSON: the overall status, the time it took, and each check’s name and status (hint: `HealthCheckOptions.ResponseWriter`).
- **B.** Write backup.sh: a timestamped, checked SQLite backup that keeps only the newest 7 copies.
- Solutions: `code/29/Solutions` (TaskFlowPractice, backup.sh).

Two exercises on your own. A: make `/health` answer with JSON: the overall status, how long the checks took, and each check’s name and status. Monitoring tools love that. Hint: `HealthCheckOptions` has a `ResponseWriter`. B: a backup script: a timestamped SQLite backup, checked with `PRAGMA integrity_check`, that keeps only the newest seven copies. The solutions are in the `Solutions` folder.

### Hints, before you look

- A: `new HealthCheckOptions { ResponseWriter = async (context, report) => … }`
- A: `report.Status`, `report.TotalDuration`, `report.Entries`
- B: `set -euo pipefail`; `sqlite3 db ".backup 'file'"`
- B: `ls -1t | tail -n +8` lists all but the newest 7

Some hints, if you’re stuck. For A: `MapHealthChecks` accepts options. Set `ResponseWriter` to an `async` lambda that receives the context and the report. The report has a status, a total duration, and `Entries`: a dictionary of each check’s result. For B: start the script with `set -euo pipefail`, and use the same `.backup` command as in the chapter. And to keep the newest seven: `ls -1t` lists newest first; `tail -n +8` skips the first seven lines.

## Independent practice: solutions {: data-t="5775" }

### Solution A: a JSON health report

{{code 29/Solutions/TaskFlowPractice/Program.cs 155-166}}

Solution A. `MapHealthChecks` takes options, and `ResponseWriter` replaces the default plain-text answer. It receives the context and the report. Set the content type, then `WriteAsJsonAsync`, with an anonymous object: the status, the total time in milliseconds, and one entry per check, with its name and status. The status code doesn’t change: 200 when healthy, 503 when not, which is what platforms check.

### Solution A, tested

```text
$ curl -i http://127.0.0.1:5000/health
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Server: Kestrel
Cache-Control: no-store, no-cache
Expires: Thu, 01 Jan 1970 00:00:00 GMT
Pragma: no-cache
Transfer-Encoding: chunked

{"status":"Healthy","totalMs":103,"checks":[{"name":"TaskFlowDbContext","status":"Healthy"}]}
```

Tested in Production: 200, `application/json`. `Cache-Control: no-store`: health answers must never be cached, and ASP.NET Core sets that for you. And the body: the status Healthy, a total in milliseconds, and one check, `TaskFlowDbContext`, Healthy. That’s the database check TaskFlow already had: `AddDbContextCheck`, in `Program.cs`.

### Solution B: backup.sh

{{code 29/Solutions/backup.sh 1-13}}

Solution B, a Bash script. `set -euo pipefail` makes it stop at the first error, which is exactly what you want from a backup script. The database and the backup folder come from the arguments. The file name includes the date and time. Then sqlite3’s `.backup`, the safe copy. Then `PRAGMA integrity_check` on the copy; if it isn’t ok, print an error and exit with 1, so whatever runs the script knows it failed.

And the clean-up line: list the backups, newest first, skip the first seven with `tail -n +8`, and remove the rest. On a server, you’d run it every night, with a scheduler like cron or a systemd timer, and copy the backups to another machine.

### Solution B, tested: nine runs

```text
$ ./backup.sh practice.db backups     # runs 1 and 2
Backed up to variants/practice/backups/taskflow-20261108-140835.db
Backups kept: 1
Backed up to variants/practice/backups/taskflow-20261108-140836.db
Backups kept: 2
# … runs 8 and 9
Backed up to variants/practice/backups/taskflow-20261108-140843.db
Backups kept: 7
Backed up to variants/practice/backups/taskflow-20261108-140844.db
Backups kept: 7
```

Tested: I ran it nine times, a second apart. After the first run, one backup was kept; after the second, two. After runs eight and nine, seven were kept, each time.

```text
$ ls -1 backups
taskflow-20261108-140837.db
taskflow-20261108-140838.db
taskflow-20261108-140840.db
taskflow-20261108-140841.db
taskflow-20261108-140842.db
taskflow-20261108-140843.db
taskflow-20261108-140844.db
```

And the folder: exactly seven files, the newest seven. The two oldest were removed.

## Common mistakes {: data-t="5921" }

### Common mistakes, and how to spot them

| Mistake | How it shows | Fix |
| --- | --- | --- |
| No forwarded headers behind a proxy | redirect loops; wrong client IP; no HSTS | `UseForwardedHeaders`, first |
| Trusting X-Forwarded-* from anyone | attackers fake their address | KnownProxies / KnownNetworks |
| Keys lost on restart | everyone signed out after deploys | `DataProtection__KeysPath` on lasting storage |
| Data inside the container / app folder | database gone after an update | a volume or separate data folder |
| Sample data in production | real users see test data | seed only in Development |
| No tested backups | you find out on the worst day | backup + integrity_check + off-site copy |

Common mistakes. No forwarded headers behind a proxy: redirect loops, the wrong client address, and no HSTS. Trusting forwarded headers from anyone: attackers fake their address. Trust only your proxy. Keys lost on restart: everyone signed out after every deployment. Data inside the container or the app folder: the database vanishes with the next update. Sample data in production. And backups that were never tested. Check them, and keep a copy somewhere else.
