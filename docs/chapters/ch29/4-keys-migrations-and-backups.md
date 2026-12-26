---
chapter: 29
lesson: 4
---

# Keys, migrations and backups

## Data protection keys {: data-t="3279" }

### Who encrypts the cookies?

{{picture 29-074-0 | Who encrypts the cookies? Sign-in cookies, anti-forgery tokens and TempData are encrypted with keys ASP.NET Core creates itself. Lose the keys, and every cookie becomes unreadable: everyone is signed out.}}

Next, something you’ve relied on since Chapter 25 without seeing it. The sign-in cookie is encrypted and signed, so nobody can read or change it. You saw a tampered cookie rejected. But encrypted with what key? ASP.NET Core’s data protection system creates its own keys, the first time it needs them, and stores them somewhere. On Linux and macOS, by default, in a folder in the user’s home directory. If those keys are lost, every existing cookie becomes unreadable. On a normal computer, that never happens. On a server, it can happen easily. Let’s see when.

### What the keys protect in TaskFlow

{{picture 29-075-0 | What the keys protect in TaskFlow. Data Since If the keys are lost; The sign-in cookie Chapter 25 everyone is signed out; Anti-forgery tokens and cookie Chapters 19, 26 open forms fail with 400 when submitted; TempData ("Task added") Chapter 19 one-time messages disappear; Anything you protect yourself it can't be read back}}

Here’s everything in TaskFlow that depends on those keys. The sign-in cookie: lose the keys, and everyone is signed out. The anti-forgery tokens: a form that was open during a restart fails with 400 when it’s submitted. TempData, the one-time messages like task added. And anything you protect yourself, with the I `DataProtector` service, for example a link in an email. All of it depends on the same key ring.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-076-0 | Question: A user had the add-task form open during a deployment that lost the keys. What happens when they click Add? A) The task is added. B) 400: the anti-forgery token can't be read. C) 500. D) The form clears. Note: Anti-forgery tokens are protected by the same keys.}}

A checkpoint. A user had the add-task form open during a deployment that lost the keys. What happens when they click Add?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. 400: the anti-forgery token in the form was protected with the old keys, and can’t be read. Then they’d discover they’ve been signed out too.

</details>

### An experiment: a restart with a fresh home folder

{{picture 29-077-0 | An experiment: a restart with a fresh home folder. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow (Chapter 29), Production, without DataProtection:KeysPath; $ # run 1 (HOME=home-dp1): register Ana, then GET /tasks; register: 302 > /tasks; /tasks: 200 (No tasks yet. Add your first one!); $ home-dp1/.aspnet/DataProtection-Keys; xml; $ # run 2 (HOME=home-dp2, a new empty folder): the same cookie, GET /tasks; /tasks: 302; Location: http://127.0.0.1:5000/account/signin?ReturnUrl=%2Ftasks}}

The experiment. Run one: I started TaskFlow with its home folder set to an empty folder, registered Ana, and opened her tasks: 200 and No tasks yet, add your first one, the empty-start fix working too. And in the home folder: a `.aspnet/DataProtection-Keys` folder, with one file: key, dash, a GUID, dot xml. That’s the key ring. Run two: I stopped TaskFlow and started it again, with a new, empty home folder.

Why would that happen? Because that’s exactly what a container does: every new container starts from a clean image, so anything written inside it, including that keys folder, is gone. Same for many hosting platforms when they move your app. Then Ana’s browser, with the same cookie, asked for her tasks: 302 to the sign-in page. Her cookie couldn’t be decrypted. After every deployment or restart, every user would be signed out, and every half-filled form would fail its anti-forgery check.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-078-0 | Question: Why did run 2 send Ana to the sign-in page, when the database still had her account? A) Her password was deleted. B) The new key ring couldn't decrypt her cookie. C) The database was reset. D) Her account was locked.}}

A checkpoint. Why did run two send Ana to the sign-in page, when the database still had her account?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 29-078-2 | Question: Why did run 2 send Ana to the sign-in page, when the database still had her account? A) Her password was deleted. B) The new key ring couldn't decrypt her cookie. C) The database was reset. D) Her account was locked. Note: The account was fine; the cookie was unreadable.}}

B. Her account was fine. Her cookie was encrypted with the old key ring, which was gone, so the new one couldn’t read it, and she counted as signed out. She could simply sign in again; but every user, after every restart, would have to.

</details>

### Fix: keep the keys in a known folder

{{code 29/TaskFlow/Program.cs 100-108}}

The fix, in `Program.cs`. `AddDataProtection`, with `SetApplicationName` TaskFlow, so every copy of the app shares the same keys, even if they run from different folders. Then, if the setting `DataProtection:KeysPath` exists, `PersistKeysToFileSystem`, in that folder. In production, it points to a folder that survives: next to the database, on a mounted volume in a container. In Development, the setting isn’t there, and the default stays.

### Several copies of the app? Share the keys

{{picture 29-080-0 | Several copies of the app? Share the keys. Two servers behind a load balancer must use the same key ring and the same application name. Otherwise a cookie made by server A is rejected by server B — users seem signed out at random.}}

{{picture 29-080-1 | Question: Why does the code call SetApplicationName("TaskFlow")? A) To change the page title. B) So every copy of the app uses the same key ring, wherever it's installed. C) To name the database. D) It's required for cookies.}}

This matters even more with several copies of the app. Behind a load balancer, one request may go to server A, and the next to server B. If each server has its own keys, a cookie made by A is rejected by B, and users seem to be signed out at random, which is very confusing to debug. So they must share one key ring, in a shared folder, a database, or a cloud store, and the same application name. That’s why the code calls `SetApplicationName`.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-081-0 | Question: Why does the code call SetApplicationName("TaskFlow")? A) To change the page title. B) So every copy of the app uses the same key ring, wherever it's installed. C) To name the database. D) It's required for cookies. Note: By default the name is derived from the app's location; copies in different folders would differ.}}

A checkpoint. Why does the code call `SetApplicationName`, TaskFlow?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. So every copy of the app uses the same key ring, wherever it’s installed. Without it, the name depends on details like the app’s folder, and two copies in different folders would refuse each other’s cookies.

</details>

### With DataProtection_KeysPath: still signed in

{{picture 29-082-0 | With DataProtection_KeysPath: still signed in. Text in a terminal window. The text of the lesson describes it.}}

Run three: with the keys path set, Ben registers, and opens his tasks: 200. Run four: a brand-new home folder again, the same keys path. Ben’s cookie: 200. Still signed in. And the key file itself: XML, with a creation date, an activation date, and an expiration date about 90 days later. ASP.NET Core rotates keys automatically, and keeps old ones, so old cookies stay readable.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-083-0 | Question: In the Dockerfile, where do the keys go, and why there? A) /app/keys, next to the code. B) /data/keys, on the volume, so they outlive the container. C) In memory. D) In the image.}}

A checkpoint. In the Dockerfile, where do the keys go, and why?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 29-083-2 | Question: In the Dockerfile, where do the keys go, and why there? A) /app/keys, next to the code. B) /data/keys, on the volume, so they outlive the container. C) In memory. D) In the image. Note: DataProtection_KeysPath=/data/keys, and VOLUME /data.}}

B. In `/data/keys`, on the volume, so they outlive the container, together with the database. Never in the image, and never in the app folder, which is replaced by every new version.

</details>

### A warning in the log

{{picture 29-084-0 | A warning in the log. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 the Production log (JSON, message shown); $ # when a new key was created; No XML encryptor configured. Key {3fc7fdea-356d-412f-99b3-a9ef20673898} may be persisted to; storage in unencrypted form.}}

And one more warning to read: no XML encryptor configured. Key, its id, may be persisted to storage in unencrypted form. The key file itself isn’t encrypted. Anyone who can read that folder could forge cookies for TaskFlow. So: protect the folder’s permissions, like the database’s. Larger deployments go further, with Protect Keys With Certificate, or keys stored in a cloud key vault. For a single server with careful file permissions, a private folder is a reasonable start. The resources link to the options.

### Structured data in the log

{{picture 29-085-0 | Structured data in the log. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - Production log, the first registration (JSON, formatted); $ # one Line of TaskFlow's own log; 0, "LogLevel": "Information", "Category": "TaskFlow.Services.AccountService", "Message": "First user 1 adopted 0 tasks and projects", "State": {; "UserId": 1, "Tasks": 0, "Projects": 0, _logger.LogInformation("First user {UserId} adopted {Tasks} tasks and {Projects} projects",}}

While we’re reading the Production log, here’s one of TaskFlow’s own lines, written by `AccountService` when the first user registered, formatted for reading. The message: first user one adopted zero tasks and zero projects. Zero, because there are no samples in Production any more. And look at State: `UserId` one, Tasks zero, Projects zero, as separate fields, plus the original message template with its placeholders. That’s what structured logging from [Chapter 21](../ch21/7-logging-and-background-work.md) gives you in production: a log tool can search for every line about user one, without parsing sentences. And, as promised in Chapter 23, no email address in sight.

## Migrations in production {: data-t="3774" }

### When should migrations run?

{{picture 29-086-0 | When should migrations run? At startup (TaskFlow until now); MigrateAsync in Program.cs; simple: nothing to remember every copy of the app tries it at once failure means the app won't start; the app needs permission to change tables; As a separate step; a migration bundle; run once, watched, before the new version backup just before it the app's account can have fewer rights; the usual choice for real deployments; TaskFlow keeps MigrateAsync for simplicity; this section shows the separate step.}}

Since Chapter 23, TaskFlow has applied migrations when it starts, with `MigrateAsync`. Is that a good idea in production? It’s simple: nothing to remember. But if a platform starts several copies of the app at once, they all try to migrate. EF Core ten even takes a lock for that, you saw the lock table in the logs. A failed migration means the app won’t start. And the app needs permission to change tables, which, following least privilege from Chapter 27, it shouldn’t really have.

The alternative: run migrations as a separate step of the deployment, once, watched by a person or a script, right after a backup, and before starting the new version. TaskFlow keeps `MigrateAsync`, for simplicity, and because a single-server app with SQLite is a reasonable place for it. But let’s see the separate step for real.

### A migration bundle

{{picture 29-087-0 | A migration bundle. Real output - .NET SDK 10.0.114 EF Core 10.0.14; $ dotnet ef migrations bundle -o efbundle --force; Build started... Build succeeded. Building bundle... Done. Migrations Bundle: efbundle; Don't forget to copy appsettings.json alongside your bundle if you need it to apply migrations.}}

Dotnet ef migrations bundle builds a single executable, called efbundle, containing all of TaskFlow’s migrations. The message reminds you to copy `appsettings.json` next to it if it needs settings; we’ll pass the connection string directly instead.

{{picture 29-088-0 | A migration bundle. Real output - .NET SDK 10.0.114 - EF Core 10.0.14; ./efbundle --connection Source=/srv/data/fresh.db'; [Migration("20261108045217_InitialCreate")]; [Migration("20261108045440_AddCreatedOn")]; [Migration("20261108052810_AddProjects")]; [Migration("20261108052841_ProjectNamesIgnoreCase")]; [Migration("20261108052901_AddTaskVersion")]; [Migration("20261108061435_AddUsers")]; Done. $ ./efbundle --connection 'Data Source=/srv/data/fresh.db' # again; No migrations were applied. The database is already up to date. Done.}}

{{picture 29-088-1 | Question: Why Is it safe to run efbundle on every deployment, even when nothing changed? A) It deletes the database first. B) It checks __EFMigrationsHistory and applies only missing migrations. C) It asks for confirmation. D) It's not safe.}}

Running it against a new, empty database: applying migration, Initial Create, Add Created On, Add Projects, and so on, all of them, in order, from Chapter 23 to Chapter 25. Then Done. And running it a second time: no migrations were applied. The database is already up to date. Like Migrate Async, it checks the migrations history table, so it’s safe to run on every deployment. On a server, you’d copy efbundle along with the app, and run it just before starting the new version.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-089-0 | Question: Why Is it safe to run efbundle on every deployment, even when nothing changed? A) It deletes the database first. B) It checks __EFMigrationsHistory and applies only missing migrations. C) lt asks for confirmation. D) It's not safe. Note: The second run said: No migrations were applied.}}

A checkpoint. Why is it safe to run the bundle on every deployment, even when no migration changed?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. It reads the migrations history table, and applies only migrations that are missing. The second run said: no migrations were applied, the database is already up to date.

</details>

### A safe order for a deployment with a migration

{{picture 29-090-0 | A safe order for a deployment with a migration. Step Why; 1. Back up the database (and check way back if anything goes wrong; 2. Stop the old version (or use a; rites during the change compatible migration) the chang; 3. Run efbundle watched: stop if it fails; 4. Start the new version it expects the new schema; 5. Check /health and the logs confirm, or restore and roll back}}

Putting it together: a safe order for a deployment that changes the database. First, a backup, checked. Stop the old version, or design the migration so the old version still works with it, which is how big sites avoid downtime. Run the bundle, watching for errors. Start the new version. And check health and the logs. If anything is wrong: restore the backup, and start the old version. Practise this once before you need it.

### When it goes wrong: rolling back

{{picture 29-091-0 | When it goes wrong: rolling back. New version unhealthy /health, errors in logs; Schema changed? Stop the new version restore the backup; Then investigate Check /health Start the previous version calmly: logs, a test, a fix users can work again the previous folder or image}}

{{picture 29-091-1 | Question: Which is NOT a reason to run migrations as a separate step? A) Several copies of the app might migrate at once. B) You can take a backup right before. C) The app can run with fewer database rights. D) Migrations are faster that way.}}

And when a release goes wrong anyway, a plan for rolling back, decided in advance. The new version is unhealthy: the health check fails, or errors flood the log. Stop it. If its migration changed the database, restore the backup made just before. Start the previous version: keep the previous publish folder, or image, for exactly this moment. Check health: users can work again. And only then, calmly, investigate: read the logs, write a failing test, fix it, and deploy again. Restoring service first, and investigating second, is the professional order.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-092-0 | Question: Which is NOT a reason to run migrations as a separate step? A) Several copies of the app might migrate at once. B) You can take a backup right before. C) The app can run with fewer database rights. D) Migrations are faster that way. Note: Speed isn't the point; control and safety are.}}

A checkpoint. Which of these is not a reason to run migrations as a separate step?

<details class="answer" markdown="1"><summary>Show the answer</summary>

D. Speed. A bundle applies the same SQL as Migrate Async. The reasons are control and safety: one runner, a fresh backup, and an app account with fewer rights.

</details>

## Backups {: data-t="4053" }

### Backing up SQLite, safely

{{picture 29-093-0 | Backing up SQLite, safely. Real output - .NET SDK 10.0.114 - sqlite3; $ sqlite3 /srv/data/taskflow.db ".backup '/srv/data/taskflow-backup.db'"; sqlite3 /srv/data/taskflow-backup.db 'PRAGMA integrity_check; SELECT count(*) FROM Users;'; ls /srv/data grep taskflow; ok; 1 root root 61440 Nov 8 14:07 after-backup.db; 1 root root 61440 Nov 8 14:05 after.db}}

Before any migration, and every day anyway: a backup. With SQLite, don’t simply copy the file while the app is running: you might copy it in the middle of a write, and the copy can be damaged. And TaskFlow’s database uses write-ahead logging, as the line `PRAGMA journal_mode = 'wal'` in the startup log shows, so recent changes may even be in a second file. Instead, sqlite three’s `.backup` command makes a consistent copy, safely, even while TaskFlow is running.

Then check it: PRAGMA integrity check says ok, and the users are there: one. Two files of the same size. A backup you’ve never checked isn’t a backup; it’s a hope. And keep copies somewhere else too: a backup on the same disk disappears with the disk. Independent exercise B turns this into a script.

### The 3-2-1 rule for backups

{{picture 29-094-0 | The 3-2-1 rule for backups. 3 copies of your data; 2 different kinds of storage; 1 copy somewhere else; Plus: test a restore regularly}}

A classic rule of thumb, used by professionals everywhere: three, two, one. Three copies of your data: the live database, and two backups. On two different kinds of storage, so one failure can’t destroy both. And one copy somewhere else entirely: another server, another building, a cloud storage service. Plus a rule people forget: actually restore a backup, now and then, to check that it works. Independent exercise B checks every backup it makes.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-095-0 | Question: Why not just copy taskflow.db with cp while TaskFlow runs? A) cp is slow. B) The copy might be taken mid-write, and recent changes may be in the -wal file. C) cp can't copy databases. D) SQLite locks the file forever.}}

A checkpoint. Why not just copy the database file with cp while TaskFlow is running?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 29-095-2 | Question: Why not just copy taskflow.db with cp while TaskFlow runs? A) cp is slow. B) The copy might be taken mid-write, and recent changes may be in the -wal file. C) cp can't copy databases. D) SQLite locks the file forever. Note: sqlite3 .backup makes a consistent copy.}}

B. The copy might be taken in the middle of a write, and recent changes may still be in the separate write-ahead log file. `.backup` takes care of both, and produces a consistent copy.

</details>

### Practise a restore (do it once, before you need it)

{{picture 29-096-0 | Practise a restore (do it once, before you need it). Step Command (Linux); 1. Stop TaskFlow sudo systemctl stop taskflow; 2. Keep the broken file, just in mv taskflow.db taskflow-broken.db; case 3. Copy the backup into place cp taskflow.db 4. Check it sqlite3 taskflow.db 'PRAGMA integrity_check;'; 5. Start, and check /health sudo systemctl start taskflow; curl .../health}}

A backup is only useful if you can restore it, under pressure. Here’s the procedure; practise it once on a test copy. Stop TaskFlow, so nothing writes during the restore. Rename the current file rather than deleting it: you might need it to investigate. Copy the backup into place, with the name the app expects. Check it. Start TaskFlow, and check health. Then sign in, and look at your data. Writing these five steps into your runbook takes two minutes; working them out at three in the morning takes much longer.

### SQLite in production: fine, until...

{{picture 29-097-0 | SQLite in production: fine, until. SQLite is fine when... Consider a database server when... one server runs the app; modest traffic: a team, a small business; you can back up; simplicity matters most; several servers run the app at once; many simultaneous writers; you need managed backups, replicas, failover; the platform offers PostgreSQL or SQL Server cheaply}}

Is SQLite good enough for production? Honestly, often yes. Here’s how to decide. It’s fine when one server runs the app. A database server is needed when several servers share one database, because a SQLite file lives on one machine. Fine for modest traffic. A server handles many simultaneous writers better. Fine when backing up a file is enough. Managed database services offer automatic backups, copies in other places, and automatic failover. And when simplicity matters most. Moving later is realistic, because TaskFlow talks to EF Core, not to SQLite directly: you’d change the provider package, the connection string, and create new migrations. Chapter 23’s choice to use EF Core makes that door easy to open.

### Troubleshooting a deployment

{{picture 29-098-0 | Troubleshooting a deployment. Symptom; 502 Bad Gateway (from the proxy); Too many redirects; 500 right after starting; Everyone signed out after a deploy "Database is locked" disk errors; Styles missing; Usual cause; the app isn't running, or listens elsewhere; no forwarded headers behind HTTPS; a setting or migration failed; data protection keys lost; disk full, or file permissions; static files not published or not served; Look at; service status, ASPNETCORE_URLS; UseForwardedHeaders; the first log lines; DataProtection_KeysPath … The picture shows more.}}

When a deployment goes wrong, the symptoms are usually one of these. 502 Bad Gateway, comes from the proxy: it couldn’t reach the app. Is the service running? Is the app listening on the address the proxy uses? Too many redirects: the case study’s problem. Forwarded headers. 500 right after starting: read the first lines of the log. A missing setting, or a failed migration, are the usual suspects. Everyone signed out after deploying: the keys. Database locked, or disk errors: a full disk, or a data folder the app’s user can’t write to.

And missing styles: check that wwwroot is in the publish folder. Most of these are found in the first ten lines of the log, which is why we read them carefully in this chapter.
