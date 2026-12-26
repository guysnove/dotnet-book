---
chapter: 29
lesson: 5
---

# Containers and servers

## Containers {: data-t="4354" }

### Containers: the app and everything it needs

{{picture 29-099-0 | Containers: the app and everything it needs. An image = an operating system layer + the .NET runtime + your published app + its settings. Build it once; run the same image on your laptop, a test server, or any cloud.}}

Containers are the most popular way to deploy web apps today. A container image is a package containing a small operating system layer, the .NET runtime, your published app, and its default settings. Docker is the best-known tool for building and running them. Build the image once, and the same image runs on your laptop, on a test server, or on any cloud. No more: it works on my machine. One honest note: I couldn’t build an image in my recording environment.

Its network only allows package registries, and when I tried to download Microsoft’s base image, the answer was: Forbidden. So the Dockerfile you’re about to see is real and standard, but untested here.

### A virtual machine, or a container?

{{picture 29-100-0 | A virtual machine, or a container? Virtual machine; a whole computer, simulated; its own full operating system minutes to start gigabytes; you patch the OS inside; Container; an isolated process; shares the host's OS kernel seconds to start tens to hundreds of MB; rebuild the image to update; Both isolate apps; containers are lighter, which is why platforms love them.}}

You’ll hear containers compared with virtual machines. A virtual machine simulates a whole computer, with its own full operating system. It takes minutes to start, and gigabytes of space, and you patch its system yourself. A container is an isolated process, sharing the host’s operating system kernel. It starts in seconds, and its image is far smaller. To update it, you rebuild the image from a newer base, and replace the container. Both keep apps apart. Containers are lighter, which is why cloud platforms are built around them.

### Scaling out: more than one copy

{{picture 29-101-0 | Scaling out: more than one copy. More users > more copies of the app, behind a load balancer. Possible when copies share everything that matters: the database, the data protection keys, uploaded files.}}

Containers make one more thing easy: running several copies of the app, behind a load balancer, when one isn’t enough. That’s called scaling out. It only works if the copies share everything that matters. One database, which rules out a SQLite file on one machine. One data protection key ring, as you learned. And any uploaded files, in shared storage. TaskFlow, as it stands, is a one-copy app, which is perfectly fine for its size, and now you know exactly what would need to change.

### Deploy/Dockerfile (not built in this course)

{{code 29/Deploy/Dockerfile 4-19}}

A Dockerfile is a recipe for an image, read from top to bottom. This one has two stages. Stage one starts FROM the .NET SDK image, the one with the compiler. It copies the project file first, and restores packages, then copies the rest of the code and publishes. Copying the project file alone first is a classic trick: Docker caches each step, so if only your code changed, the slow restore step is reused. Stage two starts again, FROM the smaller ASP.NET runtime image, without the SDK, and copies only the published output from stage one. The final image is much smaller, and contains no source code and no compiler.

{{code 29/Deploy/Dockerfile 11-26}}

Then the settings you know: Production, the port, the connection string, and the keys path, both inside `/data`. VOLUME `/data` marks it as storage that lives outside the container, so the database and the keys survive when the container is replaced. That’s the data protection lesson, applied. And it runs as the image’s non-root user, App UID, which limits the damage if the app is ever compromised; least privilege again. The entry point: dotnet `TaskFlow.dll`. You’d build it with docker build, and run it with docker run, mapping a port and a volume.

### The Docker commands you’d use (not run here)

{{picture 29-104-0 | The Docker commands you’d use (not run here). docker build -f Deploy/Dockerfile -t taskflow; docker run -d -p 8080:8080 -v taskflow-data:/data taskflow; docker logs -f <container>; docker stop docker rm; build the image, named taskflow; run it; port 8080; a named volume for /data; follow the app's JSON log; stop and remove a container (the volume stays)}}

For reference, here are the Docker commands you’d use with this Dockerfile. I couldn’t run them here, so treat them as the standard pattern to try on your own computer with Docker installed. Docker build, with the Dockerfile’s path, and a name for the image. Docker run: `-d`, in the background; `-p`, connect port 8080 outside to 8080 inside; and `-v`, a named volume mounted at `/data`, where the database and keys live. Docker logs, to follow the JSON log.

And docker stop and remove. The volume survives, with the data, ready for the next version of the container. That’s the whole point of VOLUME `/data`.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-105-0 | Question: Why does the Dockerfile copy TaskFlow.csproj and run dotnet restore before copying the rest of the code? A) The SDK requires it. B) So Docker can reuse the cached restore step when only code changes. C) To make the image smaller. D) To hide the code. Note: Each Dockerfile step is cached until something it depends on changes.}}

A checkpoint. Why does the Dockerfile copy the project file and restore, before copying the rest of the code?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. So Docker can reuse that step from its cache. Restoring packages is slow, and only depends on the project file. If only your code changed, Docker skips straight to the publish step.

</details>

### .dockerignore: what not to send

{{code 29/.dockerignore 1-8}}

Next to the Dockerfile’s build context, a file called `.dockerignore` lists what Docker must not copy in, like `.gitignore` for Git. Bin and obj: build output, which the Dockerfile rebuilds anyway. Database files: a developer’s local data, with users’ emails and password hashes, must never end up inside an image that might be shared. The Git history, and the tests, which the image doesn’t need. Smaller, faster builds, and no accidental data leaks.

## A Linux server {: data-t="4725" }

### Deploy/taskflow.service: keeping it running

{{code 29/Deploy/taskflow.service 6-21}}

On your own Linux server, something must start TaskFlow at boot, and restart it if it crashes. On most Linux systems, that’s systemd, configured with a service file like this one. It’s a typical example, not run in this chapter. `ExecStart`: the command, dotnet, and the published dll. Restart always, after five seconds. User taskflow: a dedicated account with no other rights. And the environment variables from this chapter: Production, the address, the HTTPS port, the database and the keys, both in a data folder outside the app folder, so deploying a new version means replacing only the app folder. Then systemctl enable `--now` starts it, now and at every boot, and journalctl shows its logs.

### Managing the service (systemd commands)

{{picture 29-108-0 | Managing the service (systemd commands). sudo systemctl enable --now taskflow start now, and at every boot sudo systemctl status taskflow running? since when? last log lines sudo systemctl restart taskflow restart (after deploying a new version); journalctl -u taskflow -f follow the logs}}

Once the service file is in place, four commands cover daily life. Again, a standard pattern, not run in this chapter. Enable `--now`: start it now, and at every boot. Status: is it running, since when, and its last log lines. Restart: after copying a new version. And journalctl, dash u taskflow, `-f`: follow the logs, which systemd collects from the app’s console output, our JSON lines.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-109-0 | Question: TaskFlow crashes at 3 a.m. on a server with this service file. What happens? A) It stays down until someone notices. B) systemd restarts it after 5 seconds. C) The server reboots. D) nginx restarts it.}}

A checkpoint. TaskFlow crashes at three in the morning, on a server with this service file. What happens?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 29-109-2 | Question: TaskFlow crashes at 3 a.m. on a server with this service file. What happens? A) It stays down until someone notices. B) systemd restarts it after 5 seconds. C) The server reboots. D) nginx restarts it. Note: Restart=always, RestartSec=5.}}

B. Systemd restarts it after five seconds, because of Restart always. The crash is still in the logs, so someone can find out why the next morning.

</details>

### Deploying a new version to the server (by hand)

{{picture 29-110-0 | Deploying a new version to the server (by hand). Step Command (typical); 1. Publish on your computer (or in CI); dotnet publish -c Release -o publish; rsync -a publish/ server:/srv/taskflow/releases/v42/ server 3. Back up, then migrate ./backup.sh ./efbundle --connection; 4. Point the app folder at the new; In -sfn .../releases/v42 /srv/taskflow/app release; 5. Restart and check sudo systemctl restart taskflow; curl .../nealth}}

And a typical manual deployment to such a server, described step by step. Keeping each release in its own folder makes rolling back trivial. Publish. Copy it to a new release folder on the server, here with rsync. Back up, then run the migration bundle. Point the app folder at the new release, with a symbolic link, a kind of shortcut. Restart, and check health. To roll back: point the link at the previous release, and restart. This is what deployment tools automate.

### Deploy/nginx-taskflow.conf: the real proxy

{{code 29/Deploy/nginx-taskflow.conf 1-15}}

And the real reverse proxy: nginx, with a configuration like this. Again, a typical example, not run here. Listen 443 with SSL: HTTPS, with certificate files from Let’s Encrypt. Proxy pass, to TaskFlow on 127.0.0.1, port 5000. And the headers our tiny proxy imitated: X Forwarded For, and X Forwarded Proto, set to the scheme the browser used.

{{code 29/Deploy/nginx-taskflow.conf 6-21}}

And a second server block, on port 80 plain HTTP, which sends every browser to HTTPS with a 301. With that at the proxy, and HSTS from the app, users end up on HTTPS, and stay there.

### HTTPS certificates with Let’s Encrypt

{{picture 29-113-0 | HTTPS certificates with Let’s Encrypt. Point the domain at the server Run a client (certbot) Prove you control the domain DNS: taskflow.example IP asks Let's Encrypt a file it checks over HTTP; Automatic renewal nginx uses it Certificate issued before it expires lines free, valid about 90 days}}

Where do those certificate files come from? On your own server, usually from Let’s Encrypt, a free certificate authority. The general flow, described rather than run here: Point your domain name at the server’s address, in your domain’s DNS settings. Run a client program, commonly certbot, which asks Let’s Encrypt for a certificate. Let’s Encrypt checks that you really control the domain, for example by fetching a file the client puts on your server. The certificate is issued: free, and valid for a short time, typically about 90 days. Nginx uses it, through the two certificate lines.

And the client renews it automatically before it expires. Platforms like Azure App Service do all of this for you. The one job left to you: notice if renewal ever fails, before visitors do.

### Going live: a domain name

{{picture 29-114-0 | Going live: a domain name. taskflow.example > DNS your server's IP address; Buy a domain from a registrar; add an A record (or a CNAME to your platform). Changes can take a while to spread.}}

{{picture 29-114-1 | Question: nginx sends X-Forwarded-Proto $scheme. Over HTTPS, what value does TaskFlow receive? A) http. B) https. C) nginx. D) 443.}}

To be reachable by name, TaskFlow needs a domain name. You rent one from a registrar, for a yearly fee, and then add a DNS record pointing it at your server’s address, or, on a platform, at the name the platform gives your app. DNS, the domain name system, then tells every browser where `taskflow.example` lives. Changes can take a while to spread around the world, from minutes to hours. `taskflow.example` itself, used in this chapter, is a reserved name that can never be registered, which is why documentation uses it.

### CHECKPOINT - PAUSE AND THINK

{{picture 29-115-0 | Question: nginx sends X-Forwarded-Proto $scheme. Over HTTPS, what value does TaskFlow receive? A) http. B) https. C) nginx. D) 443. Note: $scheme is the scheme the browser used to reach nginx.}}

A checkpoint. Nginx sends X Forwarded Proto, dollar scheme. When the browser uses HTTPS, what value does TaskFlow receive?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. https. Dollar scheme is the scheme the browser used to reach nginx. That’s exactly what our tiny proxy imitated, and what Use Forwarded Headers reads.

</details>
