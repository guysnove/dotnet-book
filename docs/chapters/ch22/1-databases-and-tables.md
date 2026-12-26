---
chapter: 22
lesson: 1
---

# Databases and tables

## Why this matters {: data-t="173" }

### TaskFlow, after adding a task

{{picture 22-003-0 | TaskFlow, after adding a task. ° e TaskFlow (dev) Home My tasks About overdue task - 1 due in the next 2 days My tasks Added 'Book dentist'. 5 of 5 tasks still to do. Show: all - still todo | Sort by: due date - priority - title Task Priority Due Write report Thu 5 Nov GEIS Call supplier Sun 8 Nov Renew licence Thu 12 Nov Plan team lunch Book dentist}}

Let’s start with the problem, for real. I started TaskFlow, and added a task: book dentist, with low priority. There it is, at the bottom of the list, with the message: added book dentist. Five tasks, five still to do.

### The same app, after a restart

{{picture 22-004-0 | The same app, after a restart. overdue task - 1 due in the next 2 days TaskFlow (dev) Home My tasks About My tasks 4 of 4 tasks still to do. Show: all - still todo | Sort by: due date « priority - title Task Priority Due Write report Thu 5 Nov @XExrap Call supplier Sun 8 Nov Renew licence Thu 12 Nov Plan team lunch © 2026 - TaskFlow - Privacy - Chapter 22}}

Then I stopped the app, as happens every time you install a new version, or the server restarts, and started it again. Here’s the list. Four tasks. Book dentist is gone. The four sample tasks are back, because the repository creates them in its constructor every time the app starts. That’s because the in-memory repository keeps tasks in a list, in the app’s memory, and memory is cleared when a program ends. For a real app, that’s unacceptable. We need somewhere that keeps data safely, on disk, whether the app is running or not, and lets many requests read and change it at the same time. That’s a database.

## What a database is {: data-t="242" }

{{picture 22-005-0 | What a database is. An organised collection of data, kept on disk, managed by a program that answers questions about it The program is a database management system (DBMS). You send it requests; it reads and writes the files.}}

A database is an organised collection of data, stored on disk, so it survives restarts. But the files themselves aren’t the clever part. The clever part is the program that manages them, called a database management system. Your app never edits the database files directly. It sends requests: add this task, find the overdue ones, mark this one done. The database management system does the work, safely, even when many requests arrive at once, and even if the power fails halfway through a change.

### The words you need: one table, explained

{{picture 22-006-0 | The words you need: one table, explained. Id Title Priority Due Done Write report High 2026-11-05 Call supplier High 2026-11-08 Renew licence Medium 2026-11-12 Plan team lunch Low (nothing)}}

Most databases you’ll meet are relational databases, and they store data in tables. You already know what a table looks like. Here’s TaskFlow’s data as one. Each row is one thing: one task. Write report is a row. Each column is one piece of information that every row has: a title, a priority, a due date. Every value in a column has the same type: the Due column always holds a date, or nothing. And the Id column is special. It’s the primary key: a value that’s different for every row, and never changes, so each row can be identified exactly. Two tasks could have the same title, but never the same id.

In TaskFlow’s URLs, like `/tasks/3`, the three is exactly this. And the fourth task has no due date: in a database, a missing value is called NULL.

### Designing TaskFlow’s data, step by step

{{picture 22-007-0 | Designing TaskFlow’s data, step by step. 1. Nouns 2. Facts 3. Identity 4. Rules what does the app keep? tasks what do we know about each? how is each one found? a required? which values? (later: projects, users) title, priority, due, done, notes primary key, Id defaults?}}

How do you decide what tables and columns an app needs? Here’s a simple method, which we’ll apply to TaskFlow. One: list the nouns: the things the app keeps. TaskFlow keeps tasks. Later, projects, and in Chapter 25, users. Each noun usually becomes a table. Two: list the facts about each one. For a task: a title, a priority, a due date, whether it’s done, and notes. Each fact becomes a column. You already did this in C#: they’re the properties of task item. Three: identity.

How do we point at exactly one task? With a primary key, the id. Four: rules. Which facts are required? Which values are allowed? What’s the default? Those become not null, check, and default. Let’s see the table these four steps produce.

### A spreadsheet, but stricter, and shared

{{picture 22-008-0 | A spreadsheet, but stricter, and shared. Rules Many users at once Questions in a language Each column has a type, Hundreds of requests can SQL: 'the overdue tasks, and rules: required, unique, one of a list. Bad data is read and change data at oldest first'. The database the same time, safely. finds them, fast. refused.}}

If that looks like a spreadsheet, you’re right. But a database is different in three important ways. Rules. A database table knows that Title is required, and that Priority must be High, Medium, or Low. If someone tries to save something else, the database refuses. A spreadsheet would accept anything in any cell. Many users at once. A web app has many visitors, and the database lets all their requests work with the data at the same moment, without corrupting it.

And a language for questions. Instead of scrolling and filtering by hand, you ask: show me the unfinished tasks whose due date has passed, oldest first. The database works out how to find them. That language is SQL.

### SQL is useful far beyond web apps

{{picture 22-009-0 | SQL is useful far beyond web apps. Reports Phones and browsers Data work ‘sales per month’, ‘overdue many apps keep their data tools for data analysis, and invoices’: analysts write in SQLite, on the device many cloud services, SQL every day itself accept SQL}}

One more reason this chapter is worth your effort: SQL is useful far beyond building web apps. People who analyse data, in finance, marketing, or science, write SQL every day, to answer questions like sales per month. Many phone and desktop apps keep their data in SQLite, on the device itself. And many data tools and cloud services accept SQL as their query language. Of everything in this course, SQL may be the skill you use in the most different places. It’s also one of the most stable: queries written decades ago still run today.

### SQL

{{picture 22-010-0 | SQL. SELECT Title FROM Tasks WHERE Priority — — 'High'; Structured Query Language: you describe the result you want; the database decides how to get it.}}

SQL stands for Structured Query Language. People say it as letters, SQL, or as a word, sequel. Both are fine. Here’s a complete SQL statement: select title from tasks where priority equals High. You can almost read it as English. SQL is declarative: you describe the result you want, not the steps to get it. You don’t write a loop over every row, like you would in C#. The database decides the fastest way. SQL is around 50 years old, and it’s still everywhere, so what you learn today works with almost any relational database.

### Some relational databases you’ll hear about

{{picture 22-011-0 | Some relational databases you’ll hear about. Database How it runs Typical use a library inside your app; the learning, small sites, phones, SQLite database is one file desktop apps SQL Server a separate server program business apps, Azure SQL (Microsoft) a separate server program (open PostgreSQL web apps of every size source) MySQL / MariaDB a separate server program (open web hosting, WordPress source)}}

There are many relational databases. Here are four you’ll hear about. SQLite is different from the others: there’s no separate server. It’s a small library that runs inside your app, and the whole database is a single file. That makes it perfect for learning, and for many small and medium apps. It’s also the most widely deployed database in the world, inside phones and browsers. SQL Server, PostgreSQL, and MySQL are server programs: they run separately, and many apps connect to them over the network. They’re used for large, busy systems.

This chapter and the next use SQLite, because there’s nothing to install or configure beyond one small tool. Almost all the SQL you’ll learn works the same in the others. Where SQLite is different, I’ll say so.

### The same idea, written differently: SQL dialects

{{picture 22-012-0 | The same idea, written differently: SQL dialects. SQLite SQL Server PostgreSQL TOP 2 / OFFSET ... first 2 rows LIMIT 2 FETCH LIMIT 2 INTEGER PRIMARY GENERATED ... AS auto-numbered id IDENTITY KEY IDENTITY true / false 0/1 bit boolean a date text 'YYYY-MM-DD' date date}}

A word of warning before we start: the core of SQL is shared, but each database has its own dialect, small differences in how some things are written. To get the first two rows, SQLite and PostgreSQL say limit two. SQL Server says top two, or uses offset and fetch. Automatic ids are declared differently in each. SQLite has no true or false type, while the others do. And SQLite stores dates as text, while the others have a real date type. Everything else in this chapter, select, where, joins, group by, insert, update, delete, transactions, is the same everywhere. And a tool like Entity Framework Core writes the right dialect for you.

### Relational, and the others

{{picture 22-013-0 | Relational, and the others. Kind Stores Examples tables with fixed columns, linked by SQLite, PostgreSQL, SQL relational (SQL) Server keys document JSON-like documents, flexible shape MongoDB, Cosmos DB key-value a value per key, very fast Redis}}

You’ll also hear about databases that aren’t relational, often called NoSQL. Briefly, so you can place them. Relational databases, this chapter’s subject, store tables with fixed columns, linked by keys, and use SQL. Document databases store JSON-like documents, whose shape can vary from one to the next. Key-value stores keep a value for each key, very fast, and are often used as caches. Each has its uses. For data with clear structure and relationships, like tasks, projects, users, and orders, a relational database is the usual choice, and it’s what this course uses.

## Your tools {: data-t="737" }

### Getting the sqlite3 tool

{{picture 22-014-0 | Getting the sqlite3 tool. macOS already installed: type sqlite3 in Terminal Linux (Ubuntu, Debian) sudo apt install sqlite3 sqlite.org/download.html > 'sqlite-tools-win-x64' zip > copy sqlite3.exe Windows into the Sql folder; run .\sqlite3 Check sqlite3 --version}}

To practise SQL, you’ll use sqlite3, SQLite’s official command-line tool. It lets you type SQL and see the results immediately. On a Mac, it’s already installed. On Ubuntu or Debian Linux: sudo apt install sqlite3. On Windows, go to `sqlite.org/download.html`, and download the zip file of command-line tools for Windows. Open the zip, and copy the file `sqlite3.exe` into the Sql folder of this chapter’s code. In a terminal in that folder, start it with `.\sqlite3`.

If you’d like to use it from any folder, you can add its folder to the PATH setting, but it isn’t necessary for this course. Then check it with sqlite3, `--version`. In this chapter, the tool was version 3.45.1. A slightly different version will give the same results for everything here.

### Where the database sits in a web app

{{picture 22-015-0 | Where the database sits in a web app. Browser HTTP ASP.NET Core app SQL Database sends requests, shows pages controllers, repository: sends SQL SQLite file, or a database server}}

Before we install anything, let’s place the database in the picture from Chapter 3. The browser talks to your ASP.NET Core app, over HTTP. And your app talks to the database, in SQL. The browser never talks to the database directly: only your server code does, and it decides what each visitor is allowed to see or change. That’s why database security, which you’ll see later in this chapter, is your code’s responsibility.

### sqlite3: the commands you’ll use

{{picture 22-016-0 | sqlite3: the commands you’ll use. sqlite3 taskflow.db opens the file (creates it when you first save something) any SQL ending in; runs it; without ; it waits for more (...> ) headers on .mode table shows column names and neat tables tables .schema Tasks lists tables; shows how a table was created read 01_schema.sql runs every statement in a file quit leaves sqlite3}}

Here are the sqlite3 commands you’ll use most. Start it with sqlite3 and a file name. If the file doesn’t exist, SQLite creates it when you first save something. Then type SQL. A statement ends with a semicolon. If you press Enter without one, the prompt changes to three dots, which means: I’m waiting for the rest. That’s the most common surprise for beginners: if nothing happens, type a semicolon and press Enter. Commands starting with a dot belong to the tool itself, not to SQL. `.headers` on, and `.mode` table, make results readable. All the results in this chapter use them. `.tables` lists the tables, and `.schema` shows how a table was created.

`.read` runs a whole file of SQL, which is how you’ll run the files in your code folder. And dot quit leaves.

### Prefer windows to terminals? Optional tools

{{picture 22-017-0 | Prefer windows to terminals? Optional tools. DB Browser for SQLite Extensions for VS Code a free, Open-source program: browse several can open .db files; search the Extensions view for 'SQLite' tables, run SQL, edit rows}}

If you prefer windows and buttons, there are graphical tools for SQLite too. They’re optional, and this chapter doesn’t depend on them. DB Browser for SQLite is a popular, free, open-source program for browsing tables, running SQL, and editing rows. And VS Code has extensions that can open database files. Search the extensions view for SQLite. Whatever you use, the SQL is the same. I use sqlite3 in this chapter because its output can be shown exactly, and it’s the same on every computer.

## Creating a table {: data-t="959" }

### TaskFlow’s first table: 01_schema.sql

{{picture 22-018-0 | TaskFlow’s first table: 01_schema.sql. Sql/01_schema.sql CREATE TABLE Tasks ( Id INTEGER PRIMARY KEY, Title TEXT NOT NULL, Priority TEXT NOT NULL DEFAULT 'Medium' CHECK (Priority IN ('High', 'Medium', 'Low')), Due TEXT Notes TEXT di}}

Now let’s create TaskFlow’s first table. Here’s the file, `01_schema.sql`. Schema means the design of the database: which tables, which columns, and which rules. Line 1 is a comment: in SQL, comments start with two dashes. Line 2: create table, Tasks. By convention in this course, table names are plural, because a table holds many tasks, and words are written in capital letters for SQL keywords, so you can tell them from names. SQL doesn’t actually care about capitals in keywords.

Line 3: Id, integer, primary key. In SQLite, an integer primary key is special: if you don’t give a value, SQLite chooses the next number for you. You’ll see it. Line 4: Title, text, not null. Not null is a rule: every row must have a title. Remember NULL means no value; not null means a value is required. It’s the database version of the Required attribute from Chapter 19. Lines 5 and 6: Priority, text, not null, default Medium.

If an insert doesn’t give a priority, it gets Medium. And a check rule: priority must be in the list High, Medium, Low. Anything else is refused. Line 7: Due, text, and no not null, so it’s optional. SQLite has no special date type, so dates are stored as text in the form year, month, day, with dashes. That form has a useful property: sorting the text also sorts the dates correctly. Line 8: Done, integer, not null, default zero. SQLite has no true or false type either: zero means to do, and one means done. And line 9: Notes, optional text. Six columns, matching TaskFlow’s task item class from Chapter 19, property by property.

### SQLite’s types, and what TaskFlow uses

{{picture 22-019-0 | SQLite’s types, and what TaskFlow uses. SQLite type Holds TaskFlow / C# INTEGER whole numbers Id (int), Done (bool as 0/1) TEXT text Title, Priority, Notes (string), Due (DateOnly as 'VYYY-MM-DD') — (money in cents instead: see the REAL numbers with decimals (approximate) practice) BLOB raw bytes, stored as given — (not used in TaskFlow) NULL no value null, e.g. a task with no due date}}

SQLite has just five storage types. Other databases have many more, like dedicated date or money types, but these five are enough to learn with. Integer, for whole numbers: TaskFlow’s Id, and Done, as zero or one. Text: title, priority, notes, and the due date, as year, month, day. Real, for numbers with decimals. They’re approximate, like double in C#, so they’re not good for money. The café practice stores prices in whole cents instead. Blob, for raw bytes, and NULL, for no value at all.

One honest note: SQLite is more relaxed about types than other databases. By default, it may accept a value of the wrong type in a column. That’s why the check rules, and your C# code, matter.

### Proof: SQLite’s flexible types, and STRICT tables

{{picture 22-020-0 | Proof: SQLite’s flexible types, and STRICT tables. Real output - sqlite3 3.45.1 $ # sqlite3 extra.db sqlite> INSERT INTO Tasks (Title, Done) VALUES ('Odd row', ‘yes'); sqlite> SELECT Id, Title, Done, typeof(Done) AS StoredAs FROM Tasks WHERE Title = ‘Odd row'; dhe Sa adh SS SSS SEES SOS StS SSS SS Sah | Id | Title | Done | StoredAs I fis ecodke sa sss ss She sss soit soes sssouh | 5 | Odd row I yes I text I do coads …}}

I promised honesty about types, so here’s the proof. In a normal SQLite table, I inserted a task whose Done is the text yes. Done is declared as an integer. SQLite accepted it, and stored it as text: type of Done says text. Most other databases would refuse. Since version 3.37, SQLite has STRICT tables: add the word strict after the closing bracket. In a strict table, the same insert was refused: cannot store TEXT value in INTEGER column. Our TaskFlow table isn’t strict, to keep the schema simple and compatible with the tools in the next chapter, so the check rules, and the C# types, protect it instead.

### Creating the table, for real

{{picture 22-021-0 | Creating the table, for real. Real output - sqlite3 3.45.1 $ # sqlite3 taskflow.db sqlite> CREATE TABLE Tasks ( wee? Id INTEGER PRIMARY KEY, -- a unique number for each row aes Title TEXT NOT NULL, -- required 2. Priority TEXT NOT NULL DEFAULT 'Medium' 2? CHECK (Priority IN ('High', 'Medium', 'Low')), wee? Due TEXT, -- 'YYYY-MM-DD', or NULL: no due date 5 oP Done INTEGER NOT NULL DEFAULT 0, -- 0 = to do, 1 = done ooo…}}

I opened a new file, `taskflow.db`, and ran the schema file. Creating a table prints nothing at all when it works. In SQL tools, silence usually means success.

### Checking what we made

{{picture 22-022-0 | Checking what we made. Real output - sqlite3 3.45.1 $ # sqlite3 taskflow.db sqlite> .tables Tasks}}

To check, `.tables` lists one table: Tasks.

{{picture 22-023-0 | Checking what we made. Real output - sqlite3 3.45.1 $ # sqlite3 taskflow.db sqlite> .schema Tasks CREATE TABLE Tasks ( Id INTEGER PRIMARY KEY, -- a unique number for each row Title TEXT NOT NULL, -- pequired Priority TEXT NOT NULL DEFAULT 'Medium' CHECK (Priority IN ('High', 'Medium', 'Low')), Due TEXT, -- 'YYYY-MM-DD', or NULL: no due date Done INTEGER NOT NULL DEFAULT 0, -- @ = to do, 1 = done Notes TEXT de}}

And `.schema` Tasks shows the statement that created it, comments included. SQLite keeps the original text. When you open a database you didn’t create, `.tables` and `.schema` are the first two things to type: they show you its whole design.

### sqlite3 tips that save time

{{picture 22-024-0 | sqlite3 tips that save time. 4 (up arrow) brings back the previous command, to edit and rerun ; then Enter finishes a statement that's waiting at ...> -help lists every dot command -nullvalue NULL shows NULL as the word NULL instead of nothing Ctrl+C, or .quit cancels a statement / leaves sqlite3}}

A few tips that make sqlite3 much more pleasant. The up arrow brings back the previous command, so you can fix a typo and run it again, instead of retyping it. If the prompt shows three dots, sqlite3 is waiting for the end of a statement: type a semicolon and press Enter. Dot help lists every dot command. And dot null value, followed by a word, shows that word wherever a value is NULL, instead of an empty cell. In this chapter’s results, NULL is shown as empty, which is the default. And control C cancels, `.quit` leaves.

## Adding rows {: data-t="1303" }

### The sample tasks: 02_seed.sql

{{code 22/Sql/02_seed.sql 1-5}}

An empty table isn’t much use. The second file, `02_seed.sql`, adds TaskFlow’s four sample tasks. Seed data is the word for starting data you put into a new database. Each line is an INSERT statement: insert into Tasks, then, in brackets, the columns we’re giving values for, then values, and the values in the same order. Text values go in single quotes. Single, not double: in SQL, double quotes mean something else. Notice what’s missing. No Id: SQLite chooses it. No Done: the default, zero, applies.

And on line 5, no Due either, because plan team lunch has no due date, so it will be NULL. The dates are the ones TaskFlow’s repository calculates on Saturday seven November 2026 the day these examples were run.

### Running the seed, then the first SELECT

{{picture 22-026-0 | Running the seed, then the first SELECT. Real output - sqlite3 3.45.1 $ # sqlite3 taskflow.db sqlite> SELECT * FROM Tasks; a a es | Id | Title | Priority | Due | Done | Notes I a a es | 1 | Write report | High | 2026-11-05 | 0 | | | 2 | Call supplier | High | 2026-11-08 | 0 | | | 3 | Renew Licence | Medium | 2026-11-12 | 0 | | | 4 | Plan team lunch | Low | | 0 | I t----$- 2-2 oe oo et ot ee tn ett}}

I ran the seed file. Like create table, inserts print nothing when they succeed. Then the first question: `SELECT *` from Tasks. Star means every column. And here’s the table, exactly as we pictured it. Ids one to four were chosen by SQLite, in order. Done is zero everywhere, from the default. And plan team lunch’s Due is empty: that’s how sqlite3 shows NULL.
