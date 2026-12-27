---
chapter: 22
lesson: 0
---

# 22. Introduction to Databases and SQL

Every app you’ve built so far has had the same weakness. Its data lives in the computer’s memory. Stop the app, and everything your visitors added is gone. In this chapter, you’ll learn what a database is, how data is organised into tables, rows, and columns, and how to talk to a database in SQL, the language almost every database understands.
{ .lead }

You’ll create TaskFlow’s first table, ask it questions, change its data safely, link tables together, and finally, talk to the database from C#, including the most important security rule for doing that. As always, every command you’ll see was really run, with the real output, and real error messages, including one mistake that changes every row in a table at once.

Here’s what you’ll need. The sqlite3 tool, which we’ll install together in a few minutes. The Sql folder from this chapter’s code, with every SQL file used in the chapter, so you can run them yourself instead of typing everything. A small console app called `SqlFromCSharp`, for the second half. And TaskFlow. The app itself doesn’t change much in this chapter: it gets a `Data` folder, with the design of its database, ready for the next chapter. Everything in this chapter was run on a Saturday, the seventh of November 2026, which matters for the due dates.

## What you will be able to do

- Explain what a relational database is: tables, rows, columns, keys
- Create a table with types and constraints, using sqlite3
- Ask questions with SELECT: WHERE, ORDER BY, LIMIT, COUNT, GROUP BY
- Change data with INSERT, UPDATE and DELETE, safely, with transactions
- Link tables with foreign keys, and combine them with JOIN
- Use indexes, and read a query plan
- Run SQL from C# with parameters, never by pasting text into SQL
- Write the SQL behind every TaskFlow repository method

{{lessons}}
