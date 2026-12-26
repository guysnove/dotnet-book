---
chapter: 23
---

# Quiz and summary for chapter 23

## Quiz

{{quiz}}

## What to remember

### What you learned in this chapter

{{picture 23-163-0 | What you learned in this chapter. An ORM maps classes to tables and writes the SQL, with parameters; DbContext + DbSet + a provider; AddDbContext registers it as scoped; Migrations: dotnet ef migrations add, read it, database update MigrateAsync; LINQ becomes SQL: read it in the log, or with ToQueryString; Change tracking: Add, change, Remove... then SaveChangesAsync (one transaction) Include and Select avoid N+1; TaskFlow: async repository, SQLite, tasks survive restarts}}

Let’s sum up. An ORM maps classes to tables, and writes the SQL for you, always with parameters. EF Core needs a context, DbSets, and a provider, and add `DbContext` registers the context as scoped. Migrations change the database’s design step by step: create one, read it, apply it. LINQ becomes SQL, and you can always read it. Change tracking records what you add and change, and Save Changes sends it all, in one transaction. Include and Select avoid the `N+1` problem. And TaskFlow now has an asynchronous repository, backed by SQLite, and its tasks survive restarts.

### Before Chapter 24: check your TaskFlow

{{picture 23-164-0 | Before Chapter 24: check your TaskFlow. Check; Tasks survive a restart; Both migrations applied; The SQL appears in the console; /health answers Healthy; ITaskRepository is async everywhere; How; add one, stop, start, look; dotnet ef migrations list: no (Pending) info: ...Database.Command lines open it in the browser; dotnet build: warnings about await}}

Before you start the next chapter, check your own TaskFlow against this list. The next chapter builds directly on it. Tasks survive a restart. Both migrations are applied: migrations list shows none pending. The SQL appears in the console, in Development. The health endpoint answers healthy. And the build has no warnings about missing awaits. If all five are true, you’re ready.

