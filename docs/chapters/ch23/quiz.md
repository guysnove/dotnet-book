---
chapter: 23
---

# Quiz and summary for chapter 23

## Quiz

{{quiz}}

## What to remember

### What you learned in this chapter

- An ORM maps classes to tables and writes the SQL, with parameters.
- DbContext + DbSet + a provider; AddDbContext registers it as scoped.
- Migrations: `dotnet ef migrations add`, read it, `database update` / MigrateAsync.
- LINQ becomes SQL: read it in the log, or with ToQueryString.
- Change tracking: Add, change, Remove… then SaveChangesAsync (one transaction).
- Include and Select avoid N+1.
- TaskFlow: async repository, SQLite, tasks survive restarts.

Let’s sum up. An ORM maps classes to tables, and writes the SQL for you, always with parameters. EF Core needs a context, `DbSet`s, and a provider, and `AddDbContext` registers the context as scoped. Migrations change the database’s design step by step: create one, read it, apply it. LINQ becomes SQL, and you can always read it. Change tracking records what you add and change, and `SaveChangesAsync` sends it all, in one transaction. `Include` and `Select` avoid the `N+1` problem. And TaskFlow now has an asynchronous repository, backed by SQLite, and its tasks survive restarts.

### Before Chapter 24: check your TaskFlow

| Check | How |
| --- | --- |
| Tasks survive a restart | add one, stop, start, look |
| Both migrations applied | `dotnet ef migrations list`: no (Pending) |
| The SQL appears in the console | info: …Database.Command lines |
| /health answers Healthy | open it in the browser |
| ITaskRepository is async everywhere | `dotnet build`: 0 warnings about await |

Before you start the next chapter, check your own TaskFlow against this list. The next chapter builds directly on it. Tasks survive a restart. Both migrations are applied: `migrations list` shows none pending. The SQL appears in the console, in Development. The health endpoint answers healthy. And the build has no warnings about a missing `await`. If all five are true, you’re ready.
