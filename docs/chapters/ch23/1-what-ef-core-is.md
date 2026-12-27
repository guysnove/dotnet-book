---
chapter: 23
lesson: 1
---

# What EF Core is

## Why this matters {: data-t="264" }

### What Chapter 22’s hand-written code needed

- **SQL for every action:** SELECT, INSERT, UPDATE… written, and kept in step with the classes, by hand.
- **Copying, column by column:** `reader.GetInt32(0)`, `GetString(1)`… and back again into parameters.
- **Discipline:** one concatenated string, and the database is open to injection.

Let’s remember what talking to a database by hand involved, in the last chapter. SQL for every action: a `SELECT`, an `INSERT`, an `UPDATE`, each written by hand, and kept in step with the C# classes. Add a property to `TaskItem`, and every statement must change. Copying data column by column: `reader.GetInt32(0)`, `reader.GetString(1)`, and the reverse for every parameter. Long, repetitive, and easy to get wrong. And discipline: one string joined with a plus sign, and the database is open to injection. All of this is necessary, but none of it is the interesting part of your app. An ORM takes it over.

## What EF Core is {: data-t="317" }

### An object-relational mapper, in one picture

{{picture 23-005-0 | A diagram. C# classes, like TaskItem, and LINQ, like _db.Tasks.Where(t => !t.Done), go to EF Core. It translates, tracks changes and uses parameters. It writes SQL: SELECT … FROM "Tasks" WHERE NOT "Done". The database, the Tasks table in taskflow.db, answers with rows, and they become objects again: a List<TaskItem>, filled in.}}

Here’s what an object-relational mapper, or ORM, does, in one picture. You write C# classes, like `TaskItem`, and ask questions in LINQ, which you learned in Chapter 9: `Where(t => !t.Done)`, for example. Entity Framework Core, EF Core for short, translates the LINQ into SQL, with parameters for every value. The database runs the SQL, and returns rows. And EF Core turns the rows back into objects: a list of `TaskItem` objects, with every property filled in.

You work with objects. EF Core does the copying. You’ll see the real SQL at every step in this chapter, so it never feels like magic.

### Adding one task: by hand, and with EF Core

| Chapter 22: by hand | Chapter 23: EF Core |
| --- | --- |
| you write the SQL and copy each value | you work with an object |
| `cmd.CommandText = "INSERT INTO …` | `var task = new TaskItem { … };` |
| `VALUES ($title, $priority, …)"` | `db.Tasks.Add(task);` |
| `cmd.Parameters.AddWithValue(…)`, six times | `await db.SaveChangesAsync();` |
| `cmd.ExecuteNonQuery()`, `SELECT last_insert_rowid()` | `// task.Id is now filled in` |

Both send the same kind of SQL, with parameters. EF Core writes it for you.

To make the difference concrete, here’s adding one task, both ways. On the left, the way from the last chapter. You write the `INSERT` statement as text. You add each value as a parameter, one line per column, six of them. You execute it. And then you ask the database for the id it chose. If you add a column to the table, you must remember to change this code too. On the right, with EF Core.

You create a `TaskItem`, an ordinary C# object. You add it to the `Tasks` set. You save. And afterwards, the object’s `Id` has been filled in for you. Add a property to `TaskItem`, and a migration later, this code doesn’t change at all. Both send the same kind of SQL, with parameters, to the same database. EF Core doesn’t replace SQL: it writes it, so you can spend your time on the app itself.

### What EF Core does, and what it doesn’t

| It does | It doesn’t |
| --- | --- |
| write SELECT, INSERT, UPDATE, DELETE | design your tables for you |
| use parameters | make slow queries fast |
| turn rows into objects, and track changes | stop you writing a query inside a loop |
| create and change tables (migrations) | remove the need to understand SQL |

It’s worth being clear, from the start, about what EF Core does for you, and what it doesn’t. It writes the everyday SQL: `SELECT`, `INSERT`, `UPDATE`, and `DELETE`. It always uses parameters for values that could change. It turns rows into objects and back. It keeps track of what you changed. And it creates and changes tables, through migrations. What it doesn’t do: it doesn’t design your tables. You still decide what’s required, what’s unique, which rules to check.

It doesn’t make a badly designed query fast. It won’t stop you from asking the database 31 questions where one would do, as the case study will show. And it doesn’t remove the need to understand SQL. That’s why the last chapter came first: in this chapter, you’ll read every query EF Core writes, and you’ll be able to judge it.

### The words EF Core uses

| Word | Meaning | In TaskFlow |
| --- | --- | --- |
| entity | a class whose objects are stored as rows | TaskItem |
| DbContext | the session with the database; knows the entities | TaskFlowDbContext |
| `DbSet<T>` | one table, as something you can query and add to | Tasks |
| provider | the package for one database product | …EntityFrameworkCore.Sqlite |
| migration | a recorded change to the database’s design | InitialCreate, AddCreatedOn |

EF Core has its own vocabulary. Five words cover most of it. An entity is a class whose objects are stored as rows: `TaskItem`. A `DbContext` is your app’s session with the database. It knows the entities, sends the SQL, and keeps track of changes. TaskFlow’s is called `TaskFlowDbContext`. A `DbSet` is one table, as a C# property you can query and add to. A provider is the package for one particular database: SQLite here. Change the provider, and most of the same code works with SQL Server or PostgreSQL, because the provider handles most of the dialect differences from the last chapter. And a migration is a recorded change to the database’s design, created from your code. You’ll make two.

### One library, many databases: providers

| Database | Provider package | In Program.cs |
| --- | --- | --- |
| SQLite | `Microsoft.EntityFrameworkCore.Sqlite` | `UseSqlite` |
| SQL Server | `Microsoft.EntityFrameworkCore.SqlServer` | `UseSqlServer` |
| PostgreSQL | `Npgsql.EntityFrameworkCore.PostgreSQL` | `UseNpgsql` |
| (tests) | `Microsoft.EntityFrameworkCore.InMemory` | `UseInMemoryDatabase` |

A word more about providers, because you’ll meet these names in job adverts and documentation. This book uses only SQLite, but here are the common ones. SQLite: a file, no server. Perfect for learning, and for small apps like TaskFlow. SQL Server: Microsoft’s database server, very common in companies that use .NET. PostgreSQL: a popular open-source database server. Its provider is made by the Npgsql project, not by Microsoft. And an in-memory provider, sometimes used in tests, though it doesn’t behave exactly like a real database: no check constraints, for example. Moving from one to another means changing the package and the `UseSqlite` line, then regenerating the migrations, because each database’s SQL dialect is different. Much of your LINQ can stay the same. But before you switch, check the settings that belong to one database, the SQL that EF Core writes, and the rules for comparing text. In [Chapter 24](../ch24/2-unique-names-and-a-failed-migration.md), you’ll use `NOCASE`, a rule that only SQLite knows. So run your tests on the new database too.

## Adding EF Core {: data-t="632" }

### Three packages, and one tool

```text
$ dotnet add package Microsoft.EntityFrameworkCore.Sqlite
info : PackageReference for package 'Microsoft.EntityFrameworkCore.Sqlite' version '10.0.14' added to file '…/TaskFlow.csproj'.
$ dotnet add package Microsoft.EntityFrameworkCore.Design
(needed by the dotnet ef tool at design time)
$ dotnet add package Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore
(a health check that tries the database)
$ dotnet tool install --global dotnet-ef
Tool 'dotnet-ef' (version '10.0.14') was successfully installed.
```

First, the packages. In the TaskFlow folder: `dotnet add package Microsoft.EntityFrameworkCore.Sqlite`. That’s EF Core itself, plus the SQLite provider. NuGet chose version 10.0.14, matching .NET 10. Then the `Design` package, which the migrations tool needs while you develop. And a small package that adds a health check for the database, which fulfils a promise from Chapter 21. And, once per computer, the `dotnet ef` tool. On some systems, you’ll need to open a new terminal afterwards, so it can be found. Check with `dotnet ef --version`.

### Guided exercise 1: set up EF Core in your TaskFlow

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | Open a terminal in your TaskFlow folder (where TaskFlow.csproj is) | `ls` shows TaskFlow.csproj |
| 2 | `dotnet add package Microsoft.EntityFrameworkCore.Sqlite` | …version '10.0.14' added… |
| 3 | `dotnet add package Microsoft.EntityFrameworkCore.Design` | a second PackageReference |
| 4 | `dotnet tool install --global dotnet-ef` | successfully installed (or: already installed) |
| 5 | `dotnet ef --version` | a version number, 10.0.x |
| 6 | `dotnet build` | Build succeeded, 0 errors |

Guided exercise one. Let’s do this together, in your own copy of TaskFlow.

<details class="answer" markdown="1"><summary>Show the answer</summary>

Step one: open a terminal in your TaskFlow folder, the one containing `TaskFlow.csproj`. If you’re not sure, list the files, and look for it. Running these commands in the wrong folder is the most common reason they fail. Step two: add the SQLite package. `dotnet add package Microsoft.EntityFrameworkCore.Sqlite`. You should see a message saying a package reference was added, with a version starting with 10. Step three: add the `Design` package, the same way. Step four: install the `dotnet ef` tool.

If it’s already installed, from an earlier project, you’ll be told so, and that’s fine. Step five: check that the tool can be found: `dotnet ef --version`. If the terminal says the command isn’t found, close the terminal, open a new one, and try again. On Linux and macOS, the tools folder, `.dotnet/tools`, in your home folder, must be on your path. And step six: `dotnet build`, to be sure the packages restored correctly. Build succeeded.

If you open `TaskFlow.csproj` now, you’ll see the new package references, each with its version. You’ve added EF Core to your project.

</details>

### Data/TaskFlowDbContext.cs

{{code 23/TaskFlow/Data/TaskFlowDbContext.cs 7-22}}

Now the database context, in a new folder called `Data`. Line 7: a public class, `TaskFlowDbContext`, inheriting from `DbContext`, which comes from EF Core. Lines 9 to 11: a constructor that receives options, and passes them to the base class. The options say which database to use, and where. They’ll come from `Program.cs`, through dependency injection, so this class doesn’t need to know the file name. Line 14: a `DbSet<TaskItem>`, called `Tasks`. By convention, EF Core makes it a table called `Tasks`, with a column for each property of `TaskItem`. `Id` becomes the primary key, automatically, because of its name.

Lines 17 to 28: `OnModelCreating`, where you describe the rules that can’t be guessed from the class. Line 21: the table’s name, and a `CHECK` constraint, the same rule as in the last chapter’s schema.

{{code 23/TaskFlow/Data/TaskFlowDbContext.cs 14-29}}

Line 23: `Title` is required, at most 80 characters, matching the form’s validation. Line 24: `Priority` is required, at most ten characters, with a default of Medium. Line 25: `Notes`, up to 500. And line 26: an index on `Due`, like the one you measured in the last chapter. This is the schema from Chapter 22, written in C#.

### The connection string, in appsettings.json

{{code 23/TaskFlow/appsettings.json 1-4}}

Where is the database? In configuration, as you learned in Chapter 21: a `ConnectionStrings` section, with one called `TaskFlow`. It says `Data Source=taskflow.db`: a file of that name in the content root, the project folder. On a real server, this would be overridden by an environment variable, `ConnectionStrings__TaskFlow`, pointing at a safe place for the file, or at a database server. That’s Chapter 29. For SQLite, a connection string has no password, but for server databases it does, and then it’s a secret: never in this file.

### Registering it: Program.cs

{{code 23/TaskFlow/Program.cs 13-18}}

And the registration in `Program.cs`. Line 14: `AddDbContext<TaskFlowDbContext>`, with options: `UseSqlite`, with the connection string named `TaskFlow`. `GetConnectionString` is the shortcut for the `ConnectionStrings` section, from the last chapter. `AddDbContext` registers the context as scoped: one per request. That’s the right lifetime, as Chapter 21 explained: each request gets its own session with the database, and it’s disposed, and its connection returned, when the request ends. And line 18: the one-line change promised since Chapter 21. `ITaskRepository` is now provided by `EfTaskRepository`, which you’ll write shortly.

Notice the lifetime changed too: `AddScoped`, not `AddSingleton`. The repository uses the scoped context, so by the lifetime rule from Chapter 21, it can’t live longer than the context. A singleton here would be a captive dependency.

### One request, one context

{{picture 23-016-0 | A diagram. A request arrives: GET /tasks. A scope is created, for this request only. TaskFlowDbContext is created and given to the repository. Queries and SaveChanges go through the context’s connection. The response is sent: the page, or a redirect. The scope ends: the context is disposed, and the connection returned.}}

Let’s picture what scoped means, for a context, during one request. A request arrives, for example for the task list. ASP.NET Core creates a scope for it: a small container for the services that belong to this request only. When the controller needs the repository, and the repository needs the context, a new `TaskFlowDbContext` is created, inside this scope. Another visitor, at the same moment, gets a different one. The repository uses it to query and save.

The response is sent. And when the request ends, the scope ends, and the context is disposed. Its database connection goes back to a pool, ready for the next request. You never write any of this. `AddDbContext` and `AddScoped` are enough. But knowing it helps you understand the error messages, and why a singleton must never hold a context.

{{ask ch23-words}}
