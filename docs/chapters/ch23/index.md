---
chapter: 23
lesson: 0
---

# 23. Entity Framework Core

In the last chapter, you learned SQL, and you designed TaskFlow’s Tasks table. You also wrote C# code that sent SQL by hand, and saw how much code that takes, and how one careless line opens the door to SQL injection. In this chapter, TaskFlow finally gets its database. You’ll use Entity Framework Core, Microsoft’s library that maps C# classes to database tables, writes the SQL for you, always with parameters, and keeps the database’s design in step with your code, through migrations.
{ .lead }

And you’ll see the promise from the last two chapters come true: a task added to TaskFlow survives a restart. As always, everything was really run, on .NET 10, with the real SQL that Entity Framework Core sent, which you’ll be able to read, because you now know SQL.

Here’s what you’ll need. TaskFlow, as you left it. A console app called EF Lab, which uses the café database from the last chapter’s practice, so you can experiment without touching TaskFlow. A command-line tool called dotnet ef, installed once with dotnet tool install, `--global`, `dotnet-ef`. It creates and applies migrations. It’s a NuGet package like any other, so it needs an internet connection the first time.

And sqlite3, from the last chapter, to look inside the database and check what Entity Framework Core really did. These examples were run on Sunday 8 November 2026, which matters for the due dates you’ll see.

Here’s the plan, so you always know where you are. This is a long chapter, with many small steps, and it’s fine to take it in several sittings. First, what an object-relational mapper is, and why the hand-written code from the last chapter was hard work. Then we add EF Core to TaskFlow: the packages, a context class, and a connection string.

Then migrations: how the database is created from your classes, and how it’s changed later, without losing data. Then TaskFlow’s repository becomes asynchronous, and uses the database. And we do the test we’ve been waiting for: stop the app, start it again, and check the tasks are still there. Then we leave TaskFlow for a while, and run experiments in a small lab app, to see exactly how querying, saving and change tracking work.

And finally a case study about a page that sent 31 queries instead of one, your practice exercises, and the usual mistakes, quiz and summary.

## What you will be able to do

- Explain what an ORM does, and what EF Core writes for you
- Add EF Core to a project, with a DpContext and a connection string
- Create and apply migrations, and read the SQL they produce
- Query with LINQ, and see the SQL it becomes
- Add, change and save data, and understand change tracking
- Load related data with Include, and avoid the N+1 problem
- Make TaskFlow’s repository asynchronous, backed by SQLite
- Recognise EF Core’s common mistakes from their symptoms

{{lessons}}
