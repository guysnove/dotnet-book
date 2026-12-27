---
chapter: 20
lesson: 0
---

# 20. Building Reusable Web Interfaces

TaskFlow’s pages work well, but as an app grows, the same pieces of HTML start appearing in more and more places. In the last chapter, the add and edit forms ended up with the same 20 lines, copied. In this chapter, you’ll learn ASP.NET Core’s tools for writing a piece of the interface once, and using it everywhere: partial views, tag helpers of your own, and view components.
{ .lead }

You’ll also make TaskFlow’s task list work properly on phones. As always, everything you’ll see was really built and run, on .NET 10, and checked in Chromium, including two mistakes that are very easy to make with these tools, and their real error messages.

Here’s what you need. First, TaskFlow, as you left it at the end of Chapter 19. If yours differs, the code folder has this chapter’s starting point and finished version. Second, a new playground called `UiLab`, for the examples that don’t belong in TaskFlow, like two addresses on one form, or a weather widget. You run it with `dotnet run`, like every project. Two broken copies of TaskFlow, each with one mistake made on purpose, so you can see the real errors on your own machine. And the solutions to the independent exercises. Nothing needs to be installed: everything uses what ASP.NET Core already includes.

## What you will be able to do

- Spot duplication in views, and decide which tool removes it
- Create partial views, pass them a model, and know where they’re found
- Write your own tag helper, and register it with @addTagHelper
- Build a view component with its own logic and services
- Make a table readable on phones with CSS alone
- Recognise the common errors these tools produce, and fix them

{{lessons}}
