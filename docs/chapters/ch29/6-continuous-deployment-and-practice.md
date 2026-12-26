---
chapter: 29
lesson: 6
---

# Continuous deployment and practice

## Continuous deployment {: data-t="5097" }

### From a commit to production, automatically

{{picture 29-116-0 | From a commit to production, automatically. Push to main Publish build image after review the same output every time; Healthy? Done Backup + migrate unhealthy? roll back efbundle}}

The last idea: continuous deployment. Chapter 28’s workflow tested every push. Teams often go one step further, and deploy automatically. A reviewed change is pushed to main. CI builds and tests it, exactly as in the last chapter. If green, it publishes, or builds a container image. Then backs up the database, and runs the migration bundle. Starts the new version, and checks `/health`. Healthy: done. Unhealthy: go back to the previous version, which is easy when every version is a published folder or an image with a version number. That’s why the health check returning 200, and not 307, mattered so much.

### Deploying without downtime

{{picture 29-117-0 | Deploying without downtime. Technique How Needs; Rolling replace copies one by one 2+ copies, shared keys; start the new version beside the old, then; Blue-green switch the proxy; a switchable proxy; Slots (Azure App Service) deploy to a staging slot, then swap a platform feature; Backward-compatible; add columns first; remove old ones later planning migrations}}

Restarting the app means a few seconds when nobody is answering. Bigger sites avoid even that. Rolling deployments: replace copies of the app one at a time, so some are always answering. They must share data protection keys, as you saw. Blue green: start the new version next to the old one, test it, then switch the proxy over in one step. Switching back is just as quick. Platforms often build this in: Azure App Service calls them deployment slots.

And the database: change it in steps that both versions can live with. Add a column first; remove an old one only in a later deployment. For TaskFlow, a few seconds of restart is perfectly acceptable. Knowing the options matters when it isn’t.

### What to watch after deploying

{{picture 29-118-0 | What to watch after deploying. Watch Why TaskFlow has; /health is it up, and can it reach the database? yes; Error logs new exceptions after a release JSON logs; Error); Response times slow pages, slow queries RequestTimingMiddleware Disk space SQLite and backups grow (the server's job); Certificate expiry an expired certificate stops everyone (the proxy's job)}}

Deploying isn’t the end. Here’s what to watch afterwards. Health: up, and connected to its database. Platforms can call it every few seconds. Errors in the logs, especially new ones right after a release. Response times: TaskFlow’s `RequestTimingMiddleware`, from [Chapter 21](../ch21/2-the-pipeline-in-depth.md), already logs them. Disk space: the database and the backups grow, and a full disk stops everything. And certificate expiry. Many monitoring services can check all of these, and send you a message when something goes wrong, before your users do.

### Two kinds of health check

{{picture 29-119-0 | Two kinds of health check. Kind Question If it fails; Liveness is the process alive and answering? restart it Readiness stop sending it traffic for now reachable? TaskFlow's /health alive + database check both meanings at once}}

Platforms like Kubernetes distinguish two questions. Liveness: is the process alive, and answering at all? If not, restart it. Readiness: can it do real work right now, for example, can it reach the database? If not, stop sending it users, without restarting it, maybe the database is just busy. TaskFlow’s `/health` answers both at once, which is fine for one server. ASP.NET Core’s health checks can be tagged, and mapped to two separate addresses, when a platform needs them apart.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-120-0 | Question: The database file is deleted by mistake while TaskFlow runs. What should /health report? A) Healthy: the process is alive. B) Unhealthy: the database check fails. C) Nothing. D) A redirect.}}

A checkpoint. Suppose the database becomes unreachable while TaskFlow runs. What should `/health` report?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 29-120-2 | Question: The database file is deleted by mistake while TaskFlow runs. What should /health report? A) Healthy: the process is alive. B) Unhealthy: the database check fails. C) Nothing. D) A redirect. Note: That's what AddDbContextCheck is for.}}

B. Unhealthy, with 503, because the database check fails. That’s exactly why TaskFlow’s health check includes the database: an app that’s alive but can’t reach its data isn’t really working.

</details>

### Logs and privacy in production

{{picture 29-121-0 | Logs and privacy in production. Production logs are real users' data. Keep only what you need, for as long as you need it. No passwords, tokens or unnecessary personal data in logs (Chapters 23, 27). Decide a retention period.}}

A reminder that matters more in production: logs now contain real people’s activity. Keep the rules from Chapters 23 and 27: no passwords, no tokens, no personal data you don’t need, user ids rather than emails. And decide how long logs are kept, a retention period, because data you no longer have can’t leak. In many countries, privacy laws require exactly this kind of care.

### Is /health safe to leave public?

{{picture 29-122-0 | Is /health safe to leave public? /health is anonymous on purpose — platforms don't sign in. Keep it boring: a status, maybe check names. No connection strings, versions or error details for strangers.}}

A security question about the health check: it’s anonymous, on purpose, because platforms don’t sign in. Is that safe? Yes, if it stays boring. A status, and perhaps the names of the checks, like the JSON in exercise A. Never connection strings, exact versions, or error details: those help attackers. If you need a detailed report, put it at a separate address that requires the admin role, like the admin pages from Chapter 25.

### Deployment is never “done”

{{picture 29-123-0 | Deployment is never “done”. Deploy > watch learn > improve > deploy again. Each release teaches you something: a log line, a slow page, a user's question. Small, frequent releases keep the lessons small too.}}

One last thought before the exercises. Deployment isn’t a single event at the end of a project. It’s a cycle: deploy, watch, learn, improve, and deploy again. Each release teaches you something: a warning in the log, a slow page, a question from a user. Teams that release small changes often find that each release is less risky, because each one changes less, and if something breaks, it’s easy to see what. Everything in the last four chapters, security, tests, Git, and deployment, exists to make that cycle safe.

### A staging environment

{{picture 29-124-0 | A staging environment. Staging: a copy of production, with fake or copied data, where every release goes first. Same proxy, same settings, same kind of server. Problems like this chapter's are found there, not by users.}}

The case study’s lesson, made into a habit: a staging environment. It’s a copy of production, set up the same way, with test data or a safe copy of real data, where every release goes first. Same proxy, same settings, same kind of server. ASP.NET Core even has an environment name for it: Staging, with `app.Environment` dot Is Staging. Every problem in this chapter’s case study would have appeared there, in front of the team, rather than in front of users.

### A deployment runbook: write it down

{{picture 29-125-0 | A deployment runbook: write it down. The exact steps, in order, with commands; How to check it worked; How to roll back; Who to tell; Automate it when it's stable}}

Even with automation, teams keep a written runbook: a short document saying exactly how to deploy. The exact steps, in order, with the commands to type. Nobody remembers them perfectly at the moment it matters. How to check it worked: which address, which log lines, which numbers. How to roll back, step by step, tested at least once. Who to tell, before and after. Users like to know about planned downtime. And once the runbook has been followed successfully a few times, turn it into a script or a CI workflow. Automation is a runbook that can’t skip a step.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-126-0 | Question: In the continuous deployment flow, why does CI test before publishing? A) Testing is faster after. B) So only versions that passed every test can reach users. C) Publishing deletes tests. D) It doesn't matter.}}

A checkpoint. In the flow, why do the tests run before publishing?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 29-126-2 | Question: In the continuous deployment flow, why does CI test before publishing? A) Testing is faster after. B) So only versions that passed every test can reach users. C) Publishing deletes tests. D) It doesn't matter. Note: The pipeline stops at the first red step.}}

B. So only versions that passed every test can ever reach users. The pipeline stops at the first red step. And the case study showed why a staging check after deployment still matters too.

</details>

## Guided exercises {: data-t="5563" }

### Guided exercise 1: publish and run in Production

{{picture 29-127-0 | Guided exercise 1: publish and run in Production. Step Do this You should see; In ch29/code/TaskFlow: dotnet publish -c Release -o; 1 a publish folder ../publish cd ../publish; set ASPNETCORE_ENVIRONMENT=Production, 2 ASPNETCORE_URLS =http://127.0.0.1:5000, ConnectionStrings_TaskFlow="Data (PowerShell: $env:NAME="value") Source=prod.db" JSON log lines; "Hostin 3 dotnet TaskFlow.dll; environment: Production"; 4 Open http://127.0.0.1:5000, register; check the list no sample tasks}}

Guided exercise one: publish TaskFlow and run it in Production on your own computer. Publish to a folder next to the project. In that folder, set the three environment variables. In PowerShell, use `$env:` `Name=value`. Start it with dotnet `TaskFlow.dll`, and read the JSON log: find hosting environment Production, and the warnings we discussed. Open it in a browser, and register. The task list is empty: no samples in Production.

### Guided exercise 2: the proxy experiments

{{picture 29-128-0 | Guided exercise 2: the proxy experiments. Step Do this You should see; Start TaskFlow as in exercise 1, plus ASPNETCORE_HTTPS_PORT=443; 2 In another terminal: python3 Deploy/proxy.py listening on 8080; curl -s -D - -o /dev/null http://127.0.0.1:8080/ and; /health 200 (with forwarded headers); Comment out app.UseForwardedHeaders(), publish; and run again; repeat 307 to https://...}}

Guided exercise two: repeat the case study’s proxy experiment. Start the published TaskFlow, now with the HTTPS port set to 443. In a second terminal, start the tiny proxy. Ask for the home page and the health check through port 8080: 200. Then comment out `UseForwardedHeaders`, publish again, restart, and repeat: 307. Put the line back. On Linux, you can also try two client addresses with curl `--interface`, as in the case study.

### Guided exercise 3: the keys experiment

{{picture 29-129-0 | Guided exercise 3: the keys experiment. Step Do this You should see; Run the published app with HOME; set to an empty folder; register signed In; Stop it; start again with HOME set to another empty; folder; reload /tasks sent to; Now set DataProtection_KeysPath to a folder; register again; restart with a new HOME; 4 Look inside the keys folder key-...xml}}

Guided exercise three: the data protection experiment, on Linux or macOS. Run the published app with the home folder variable pointing at an empty folder, and register. Restart it with a different empty home folder, and reload your tasks: you’re signed out. Then set the keys path to a fixed folder, register again, and restart with yet another home folder: still signed in. And open the key file, to see what protects every cookie. On Windows, the default location is different, but the keys path setting works the same way.

## Independent practice {: data-t="5693" }

{{picture 29-130-0 | Independent practice. A. Make /health answer JSON: the overall status, the time it took, and each check's name and status (hint: HealthCheckOptions.ResponseWriter). B. Write backup.sh: a timestamped, checked SQLite backup that keeps only the newest 7 copies. Solutions: ch29/code/Solutions (TaskFlowPractice, backup.sh)}}

Two exercises on your own. A: make `/health` answer with JSON: the overall status, how long the checks took, and each check’s name and status. Monitoring tools love that. Hint: `HealthCheckOptions` has a `ResponseWriter`. B: a backup script: a timestamped SQLite backup, checked with integrity check, that keeps only the newest seven copies. The solutions are in the Solutions folder.


### Hints, before you look

{{picture 29-131-0 | Hints, before you look. A: new HealthCheckOptions ResponseWriter = async (context, report); A: report.Status, report.TotalDuration, report.Entries; B: set -euo pipefail; sqlite3 db ".backup ''file'"; B: Is -1t tail -n +8 lists all but the newest 7}}

Some hints, if you’re stuck. For A: Map Health Checks accepts options. Set `ResponseWriter` to an async lambda that receives the context and the report. The report has a status, a total duration, and Entries: a dictionary of each check’s result. For B: start the script with set `-euo` pipefail, and use the same `.backup` command as in the chapter. And to keep the newest seven: ls `-1t` lists newest first; tail plus eight skips the first seven lines.

## Independent practice: solutions {: data-t="5775" }

### Solution A: a JSON health report

{{code 29/Solutions/TaskFlowPractice/Program.cs 155-166}}

Solution A. `MapHealthChecks` takes options, and `ResponseWriter` replaces the default plain-text answer. It receives the context and the report. Set the content type, then `WriteAsJsonAsync`, with an anonymous object: the status, the total time in milliseconds, and one entry per check, with its name and status. The status code doesn’t change: 200 when healthy, 503 when not, which is what platforms check.

### Solution A, tested

{{picture 29-133-0 | Solution A, tested. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlowPractice, Production; $ curl -i http://127.0.0.1:5000/health; HTTP/1.1 200 OK; Content-Type: application/json; charset=utf-8; Server: Kestrel; Cache-Control: no-store, no-cache; Expires: Thu, 01 Jan 1970 00:00:00 GMT; Pragma: no-cache; Transfer-Encoding: chunked; {"status":"Healthy","totalMs":103,"checks":[{"name":"TaskFlowDbContext","status":"Healthy"}]} }}

Tested in Production: 200 `application/json`. Cache control no store: health answers must never be cached, which ASP.NET Core sets for you. And the body: status Healthy, a total in milliseconds, and one check, `TaskFlowDbContext`, Healthy. That’s the database check TaskFlow already had: `AddDbContextCheck`, in `Program.cs`.

### Solution B: backup.sh

{{code 29/Solutions/backup.sh 1-13}}

Solution B, a Bash script. Set `-euo` pipefail makes it stop at the first error, which is exactly what you want from a backup script. The database and the backup folder come from the arguments. The file name includes the date and time. Then sqlite three `.backup`, the safe copy. Then PRAGMA integrity check on the copy; if it isn’t ok, print an error and exit with one, so whatever runs the script knows it failed.

And the clean-up line: list the backups, newest first, skip the first seven with tail plus eight, and remove the rest. On a server, you’d run it every night, with a scheduler like cron or a systemd timer, and copy the backups to another machine.

### Solution B, tested: nine runs

{{picture 29-135-0 | Solution B, tested: nine runs. Real output .NET SDK 10.0.114 - ./backup.sh practice.db backups, nine times; $ ./backup.sh practice.db backups # runs 1 and 2; Backed up to variants/practice/backups/taskflow-20261108-140843.db; Backups kept: 7; Backed up to variants/practice/backups/taskflow-20261108-140843.db; Backups kept: 7; 8 and 9; Backed up to variants/practice/backups/taskflow-20261108-140843.db; Backups kept: 7; Backed up to variants/practice/backups/taskflow-20261108-140844.db; Backups kept: 7}}

Tested: I ran it nine times, a second apart. The first runs: backed up, and backups kept: one, then two. Runs eight and nine: backups kept: seven, each time.

{{picture 29-136-0 | Solution B, tested: nine runs. Real output - .NET SDK 10.0.114 - ./backup.sh practice.db backups, nine times; $ -1 backups; taskflow-20261108-140837.db; taskflow-20261108-140838.db; taskflow-20261108-140840.db; taskflow-20261108-140841.db; taskflow-20261108-140842.db; taskflow-20261108-140843.db; taskflow-20261108-140844.db}}

And the folder: exactly seven files, the newest seven. The two oldest were removed.

## Common mistakes {: data-t="5921" }

### Common mistakes, and how to spot them

{{picture 29-137-0 | Common mistakes, and how to spot them. Mistake How it shows Fix; No forwarded headers behind a redirect loops; wrong client IP; no UseForwardedHeaders, first proxy HSTS Trusting X-Forwarded-* from attackers fake their address KnownProxies anyone KnownNetworks; DataProtection_KeysPath on; Keys lost on restart everyone signed out after deploys lasting storage; Data inside the container app a volume or separate data; database gone after an update … The picture shows more.}}

Common mistakes. No forwarded headers behind a proxy: redirect loops, the wrong client address, and no HSTS. Trusting forwarded headers from anyone: attackers fake their address. Trust only your proxy. Keys lost on restart: everyone signed out after every deployment. Data inside the container or the app folder: the database vanishes with the next update. Sample data in production. And backups that were never tested. Check them, and keep a copy somewhere else.
