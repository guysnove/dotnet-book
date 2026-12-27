---
chapter: 29
---

# Practice for chapter 29

Write your program in the box and select “Check my answer”. The page runs it with several tests and shows what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The book’s own answers are at the end of the page, and each one opens only when you select it.

A web page can’t run a server, a proxy or Linux commands. So here you write the rules behind them: which address to believe, which backups to delete, which settings are missing. The health page has a tiny copy of ASP.NET Core. Publishing, the proxy and the real backup still need your own computer.

All results were produced on Sunday 08 November 2026 with .NET SDK 10.0.114.
Commands use Linux/macOS syntax (`NAME=value command`). In PowerShell: `$env:NAME="value"` then the command.

## Guided exercise 1 — publish and run in Production
1. In `code/29/TaskFlow`: `dotnet publish -c Release -o ../publish`
2. In `../publish`: set `ASPNETCORE_ENVIRONMENT=Production`, `ASPNETCORE_URLS=http://127.0.0.1:5000`, `ConnectionStrings__TaskFlow="Data Source=prod.db"`.
3. `dotnet TaskFlow.dll` — JSON log lines, including "Hosting environment: Production".
4. Open http://127.0.0.1:5000, register: the task list is empty (no sample data in Production).

{{exercise startup-check}}

## Guided exercise 2 — the proxy experiments
1. Start as in 1, plus `ASPNETCORE_HTTPS_PORT=443`.
2. Another terminal: `python3 code/29/Deploy/proxy.py` (listens on 8080).
3. `curl -s -D - -o /dev/null http://127.0.0.1:8080/` and `/health` → 200.
4. Comment out `app.UseForwardedHeaders();`, publish, restart, repeat → 307 to https://…  Put the line back.
   On Linux, try two clients with `curl --interface 127.0.0.3 …` and `--interface 127.0.0.4 …` against `POST /account/signin`.

{{exercise client-address}}

## Guided exercise 3 — the keys experiment (Linux/macOS)
1. Run with `HOME` set to an empty folder; register; open /tasks (signed in).
2. Restart with `HOME` set to another empty folder; reload /tasks → sent to sign in.
3. Set `DataProtection__KeysPath=/some/folder`; register; restart with a new `HOME` → still signed in.
4. Look at the `key-….xml` file in that folder.

## Independent exercises
- **A.** Make `/health` answer JSON: overall status, total time, each check's name and status (`HealthCheckOptions.ResponseWriter`).
- **B.** `backup.sh`: a timestamped SQLite backup with `.backup`, checked with `PRAGMA integrity_check`, keeping the newest 7.

Solutions: `code/29/Solutions/TaskFlowPractice` (Program.cs) and `code/29/Solutions/backup.sh`. See also the answers at the end of this page.

{{exercise health-json}}

{{exercise old-backups}}

## Not run for this book (read and try on your own machine)
`code/29/Deploy/Dockerfile` (+ `code/29/.dockerignore`), `code/29/Deploy/taskflow.service`, `code/29/Deploy/nginx-taskflow.conf`.
The computer used for this book could not download Microsoft's container images:
```
Error response from daemon: failed to resolve reference "mcr.microsoft.com/dotnet/aspnet:10.0": failed to do request: Head "https://mcr.microsoft.com/v2/dotnet/aspnet/manifests/10.0": Forbidden
```

## Answers

<details class="answer" markdown="1"><summary>A. JSON health report (Solutions/TaskFlowPractice/Program.cs)</summary>

```csharp
// Independent exercise A (Chapter 29): /health answers JSON, with each check's result.
app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new
        {
            status = report.Status.ToString(),
            totalMs = Math.Round(report.TotalDuration.TotalMilliseconds),
            checks = report.Entries.Select(e => new { name = e.Key, status = e.Value.Status.ToString() }),
        });
    },
}).AllowAnonymous();   // hosting platforms don't sign in
```
Tested in Production:
```
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Server: Kestrel
Cache-Control: no-store, no-cache
Expires: Thu, 01 Jan 1970 00:00:00 GMT
Pragma: no-cache
Transfer-Encoding: chunked

{"status":"Healthy","totalMs":103,"checks":[{"name":"TaskFlowDbContext","status":"Healthy"}]}
```

</details>

<details class="answer" markdown="1"><summary>B. backup.sh</summary>

```bash
#!/usr/bin/env bash
## Independent exercise B (Chapter 29): a safe, timestamped SQLite backup that keeps the newest 7.
## Usage: ./backup.sh /srv/taskflow/data/taskflow.db /srv/taskflow/backups
set -euo pipefail
db="$1"; dir="$2"
mkdir -p "$dir"
file="$dir/taskflow-$(date +%Y%m%d-%H%M%S).db"
sqlite3 "$db" ".backup '$file'"                       # safe even while TaskFlow is running
check=$(sqlite3 "$file" "PRAGMA integrity_check;")
if [ "$check" != "ok" ]; then echo "Backup is damaged: $check" >&2; exit 1; fi
echo "Backed up to $file"
ls -1t "$dir"/taskflow-*.db | tail -n +8 | xargs -r rm --   # delete all but the newest 7
echo "Backups kept: $(ls -1 "$dir"/taskflow-*.db | wc -l)"

```
Tested nine times, a second apart (last two runs):
```
Backed up to variants/practice/backups/taskflow-20261108-140843.db
Backups kept: 7
Backed up to variants/practice/backups/taskflow-20261108-140844.db
Backups kept: 7
```

Folder afterwards:
```
taskflow-20261108-140837.db
taskflow-20261108-140838.db
taskflow-20261108-140840.db
taskflow-20261108-140841.db
taskflow-20261108-140842.db
taskflow-20261108-140843.db
taskflow-20261108-140844.db
```

</details>

<details class="answer" markdown="1"><summary>Reference: the case study's real results</summary>

- Chapter 28's TaskFlow behind the proxy, ASPNETCORE_HTTPS_PORT=443: `GET /` and `/health` → 307
- Sign-in burst (client .3 ×5, then .4): ['127.0.0.3: 400', '127.0.0.3: 400', '127.0.0.3: 400', '127.0.0.3: 400', '127.0.0.3: 429', '127.0.0.4: 429']
- Chapter 29's TaskFlow: ['127.0.0.3: 400', '127.0.0.3: 400', '127.0.0.3: 400', '127.0.0.3: 400', '127.0.0.3: 400', '127.0.0.4: 400']
- Data protection: before restart 200, after a fresh HOME 302; with KeysPath 200 → 200

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/29).
