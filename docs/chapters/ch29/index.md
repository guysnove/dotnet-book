---
chapter: 29
lesson: 0
---

# 29. Deploying ASP.NET Core Applications

So far, TaskFlow has always run on your own computer, started with dotnet run, in Development. Deploying means running it somewhere else, for real users: on a server, in Production, usually behind other software that handles HTTPS. You’ll publish TaskFlow, run the published version in Production, put a reverse proxy in front of it, and deal with the things that only appear there: settings from the environment, the keys that protect cookies, database migrations and backups.
{ .lead }

And you’ll see how containers and Linux services fit in. The case study is the most realistic one in the course: the first deploy of TaskFlow, exactly as it was at the end of the last chapter, and three problems that appeared immediately. Everything you’ll see was really run, with one honest exception I’ll point out: building a container image, which my recording environment couldn’t do.

Here’s what you’ll need. TaskFlow, with this chapter’s changes. A tiny reverse proxy, written in Python for this chapter, standing in for nginx or a cloud load balancer. It’s for learning only, and it says so at the top. Three example files for real servers: a Dockerfile, a Linux service file, and an nginx configuration. And sqlite three and curl, as before. These examples were run on Sunday 8 November 2026, with .NET SDK 10.0.114.

## What you will be able to do

- Explain what changes between Development and Production
- Publish an app: framework-dependent, self-contained, single file
- Configure a deployed app with environment variables
- Put an app behind a reverse proxy, with forwarded headers
- Keep users signed in across restarts: data protection keys
- Apply migrations safely, and back up the database
- Read a Dockerfile, a systemd service and an nginx configuration
- Use a deployment checklist

{{lessons}}
