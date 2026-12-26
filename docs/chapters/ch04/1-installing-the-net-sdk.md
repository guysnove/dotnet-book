---
chapter: 4
lesson: 1
---

# Installing the .NET SDK

## Your developer toolkit {: data-t="101" }

### The tools in your workshop

| Tool | What it does | In a workshop |
| --- | --- | --- |
| .NET SDK | builds and runs C# programs | the power tools |
| Visual Studio Code | the editor where you write code | your workbench |
| Terminal | gives instructions to the computer by typing | talking directly to the workshop manager |
| Git | saves snapshots of your work | photos of each stage of a build |
| GitHub | stores your snapshots online, and shares them | a safe storage unit you can share |
| Web browser | tests your web applications | the showroom |

All of these are free. You’ll install four of them today. You already have a browser.

A carpenter can’t build furniture without a workshop and tools. A developer is the same. Here are the tools you’ll use throughout this course. The .NET SDK. SDK stands for software development kit. It’s the set of tools that turns your C# code into a working program, and runs it. Think of it as the workshop’s power tools. Visual Studio Code, often just called VS Code. It’s an editor, the program where you write and organise your code.

Your workbench. The terminal, which lets you give instructions to the computer by typing. You met it briefly in Chapter 1. It’s like talking directly to the workshop manager, instead of pointing at things. Git, which saves snapshots of your work, so you can always go back to an earlier version. Like taking photos of each stage of a build. GitHub, a website that stores your Git snapshots online, keeps them safe if your laptop breaks, and lets you share your work with others.

And a web browser, to test your web applications. The showroom, where you see the finished product. Every one of these tools is free. You already have a browser, so today you’ll install the other four, and create a GitHub account.

### Before you start: check your computer

- **Operating system:** Windows 11, a recent macOS, or a recent Linux (such as Ubuntu 24.04).
- **Free space:** at least 5 GB for the tools and your projects.
- **Permission:** an account that’s allowed to install software (administrator).
- **Internet:** to download the tools. After that, most work happens offline.

Before installing anything, let’s check that your computer is ready. Four quick checks. One. Your operating system. You’ll need Windows 11, a recent version of mac OS, or a recent Linux, such as Ubuntu 24.04. Dot NET ten supports all of these. If you’re on an older system, the practice materials explain your options. Two. Free space. Make sure you have at least 5 gigabytes free, for the tools and your projects. You checked how much storage you have back in Chapter 1. Three. Permission. Installing software usually needs an administrator account. On a personal laptop, you probably have one. On a school or work computer, you may need to ask your IT department. And four. An internet connection, to download the tools. Once they’re installed, most of your work happens offline.

### Package managers: app stores for developers

| System | Package manager | Example |
| --- | --- | --- |
| Windows | winget (built in) | `winget install Microsoft.DotNet.SDK.10` |
| macOS | Homebrew (you install it first) | `brew install git` |
| Ubuntu Linux | apt (built in) | `sudo apt-get install -y git` |

You can install everything in this chapter either way: with installers, or with a package manager.

Before we install anything, a quick word about package managers, because you’ll see them mentioned in this chapter, and everywhere online. A package manager is like an app store for developers, operated by typing. Instead of visiting a website, downloading an installer, and clicking through it, you type one command, and the package manager downloads and installs the software for you. Windows 11 has one built in, called winget. Macs don’t have one built in, but many developers install a free one called Homebrew, and then type brew install.

And Ubuntu Linux has apt, which you’ll often see with the word sudo in front, meaning: do this as an administrator. You don’t have to use package managers. For everything in this chapter, you can choose between a normal installer you download from a website, or a single package manager command. I’ll show both, and you can pick whichever feels more comfortable.

## Installing the .NET SDK {: data-t="337" }

### SDK or runtime: which do you need?

| Runtime | SDK |
| --- | --- |
| Only **runs** programs | **Builds** and runs programs |
| Needed by people who use .NET apps | Needed by developers: that’s you |
| Like being able to eat a meal | Like having a whole kitchen |
| Installed on servers that run your app | Includes the runtime inside it |

Install the .NET 10 **SDK**. It includes everything you need.

On the .NET download page, you’ll see two kinds of download: the runtime, and the SDK. Which one do you need? The runtime only runs programs that have already been built. It’s what a user, or a server, needs to run a .NET application. Like being able to eat a meal that someone else cooked. The SDK builds programs and runs them. It’s what developers need. Like having a whole kitchen, with the ability to cook any meal you like.

And the SDK includes the runtime inside it. So the answer is simple: install the .NET 10 SDK. It includes everything you need. `.NET` ten is a long term support release, which means Microsoft supports it with security updates for three years from its release in November 2025. That makes it the right choice for learning, and for real projects.

### Windows: installing the .NET 10 SDK

1. **Download:** go to dotnet.microsoft.com/download, choose .NET 10, and download the SDK installer for Windows (x64 for most PCs, Arm64 for Arm laptops).
2. **Run it:** open the downloaded file and click Install. Approve the administrator prompt.
3. **Finish:** wait for “Installation was successful”, then click Close.
4. **Or, with one command:** in PowerShell, type `winget install Microsoft.DotNet.SDK.10`.

Then open a **new** terminal window, so it can find the dotnet command.

Let’s install it. First, on Windows. Open your browser and go to `.NET` dot `microsoft.com/download`. Choose .NET 10, and download the SDK installer for Windows. Most PCs need the x 64 version. If you have one of the newer laptops with an Arm processor, choose Arm 64. If you’re not sure, Settings, then System, then About, tells you, next to System type. Open the downloaded file, and click Install. Windows will ask whether you want to allow this app to make changes. That’s the administrator prompt. Choose yes. Wait for the message saying the installation was successful, and click close.

There’s also a faster way, if you prefer. Windows includes a package manager called winget, which installs software from the command line. In PowerShell, type: winget install `Microsoft.DotNet.SDK.10`. This does the same thing in one command. Either way is fine. One important tip. After installing, open a new terminal window. A terminal that was already open won’t know about the new dotnet command until it’s restarted. Forgetting this is the most common reason beginners think the installation failed.

### macOS and Linux

**macOS: use the installer package (.pkg)**

- Go to dotnet.microsoft.com/download, choose .NET 10, and then the SDK for macOS.
- Apple silicon (M1, M2 and later): choose Arm64. Older Intel Macs: choose x64.
- Open the .pkg file and follow the steps.

Not sure which Mac you have? Open the Apple menu, then About This Mac. It says “Chip” (Apple) or “Processor” (Intel).

**Linux (Ubuntu 24.04): use the package manager**

```text
sudo apt-get update
sudo apt-get install -y dotnet-sdk-10.0
```

For other distributions, see Microsoft’s Linux install guide.

On a Mac or on Linux, the steps are just as simple. On a Mac, go to the same download page, choose .NET 10 and download the SDK installer for mac OS. If your Mac has an Apple chip, such as M one, M two, or later, choose Arm 64. Older Macs with Intel processors need x 64. Open the downloaded package file, and follow the installer’s steps. On Ubuntu Linux 24.04, you can install it with the package manager.

In a terminal, type sudo apt get update, and then sudo apt get install, `-y`, dotnet dash SDK dash 10.0. Sudo means: run this as an administrator, so it will ask for your password. For other Linux distributions, Microsoft’s Linux install guide lists the exact steps. In fact, the computer used to prepare this course’s examples is an Ubuntu 24.04 machine, and .NET was installed exactly this way. Not sure which kind of Mac you have? Click the Apple menu, then About This Mac. It will say Chip, followed by Apple M something, or Processor, followed by Intel.

### Check that it worked

```text
$ dotnet --version
10.0.114
$ dotnet --list-sdks
10.0.114 [/usr/lib/dotnet/sdk]
```

Your numbers may be newer. Anything starting with 10 is correct.

Now, the most important habit in this chapter: after installing something, check that it worked. Open a new terminal. On Windows, that’s PowerShell or Windows Terminal. On a Mac, it’s the Terminal app. We’ll explore the terminal properly in a moment. For now, just type what you see. Type dotnet, space, `--version`, and press enter. The computer answers with the version of the SDK: here, 10.0 point 114. This is real output, from the computer used to make this course.

Then type dotnet, `--list` dash SDKs. It lists every SDK installed, and where. On Windows, the folder will look different, something like C, colon, Program Files, dotnet. That’s fine. Your version number may be newer, because Microsoft releases updates every month with security fixes. Anything that starts with ten is correct. If you see an error instead, don’t worry. We’ll cover the common problems in the troubleshooting section.

### What did we just install?

{{picture 04-009-0 | Three parts in a row. The dotnet command, for new, build, run and test. The compiler, which turns C# into a runnable form. The runtime, which runs your programs. There are also project templates, for console apps, web apps and test projects, and the ASP.NET Core framework.}}

Let’s pause and look at what the SDK actually put on your computer. Three main parts. The dotnet command, which you type in the terminal. It’s like a control panel, with sub-commands: new to create projects, build to build them, run to run them, and test to run tests, which you’ll use in Chapter 28. The compiler, which translates your C# source code into a form the runtime can execute. Remember the translator from Chapter 1? This is it.

And the runtime, which actually runs your programs on your computer. The SDK also includes ready-made project templates, and the ASP.NET Core framework you saw in Chapters 2 and 3. So with this single installation, you’re ready to build every kind of application in this course.

{{ask ch4-sdk}}

### Version numbers you’ll see (and how they fit)

| Name | Version in this course | What it is |
| --- | --- | --- |
| .NET | 10 (LTS) | the platform: runtime, libraries, tools |
| C# | 14 | the language; each .NET version brings a C# version |
| ASP.NET Core | 10 | the web framework, versioned with .NET |
| Entity Framework Core | 10 | the database library (Chapter 23) |
| SDK | 10.0.1xx | the developer kit; the last digits change with monthly updates |

When you search online, add “.NET 10” or “ASP.NET Core 10”, because older articles may show outdated ways of doing things.

You’ll see several version numbers in documentation and online articles. Here’s how they fit together, so they don’t confuse you. `.NET` ten is the platform: the runtime, the libraries, and the tools. It’s a long term support release. C# 14 is the version of the language that comes with .NET 10. Each new .NET brings a new C# version with a few new features. ASP.NET Core ten is the web framework, and its version always matches .NET’s. Entity Framework Core ten is the database library you’ll use in Chapter 23 again with a matching version.

And the SDK’s own version, like 10.0 point 114, starts with ten, and its last digits increase with the monthly updates. A practical tip: when you search online, add .NET 10 or ASP.NET Core ten, to your search. `.NET` has been around for many years, and older articles may show outdated ways of doing things that don’t match what you see.
