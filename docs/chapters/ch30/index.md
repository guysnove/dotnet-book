---
chapter: 30
lesson: 0
---

# 30. Capstone — Build a Complete Web Application

Welcome to Chapter 30, the last chapter of the book: the capstone. A capstone is the final stone placed on top of a wall. It holds the others together. In this chapter you won’t learn many new tools. Instead, you’ll use almost everything you’ve learned, together, on one piece of work. That piece of work is a new feature for TaskFlow: checklists.
{ .lead }

A task like “Pack the old office” is big. With a checklist, you break it into small steps (“Buy boxes”, “Pack books”, “Label every box”), and tick them off as you go. You’ll build it all the way: plan it, store it in the database, show it on pages, offer it through the API, secure it, test it, keep it in Git, and deploy it to a server that already has real users. Everything you’ll see was really built, run and tested for this chapter, commit by commit, including the mistakes.

And there were real mistakes: the tests found three problems I didn’t expect. You’ll see each one, exactly as it appeared, and how it was fixed. That, more than any single tool, is what real development looks like.

Here’s what you’ll need. TaskFlow, with the finished checklist feature. Its test project, now with 41 tests: the 30 from Chapter 28, ten new ones for checklists, and one for a bug this chapter uncovered in older code. Chapter 29’s TaskFlow, which is where we start. If you want to build the feature yourself while you read, and I recommend it, make a copy of that folder now.

And three tools you installed in earlier chapters: Git, sqlite3, and the `dotnet ef` tool. These examples were run on Sunday 8 November 2026, with .NET SDK 10.0.114.

## What you will be able to do

- Turn a feature idea into a user story, acceptance criteria and a design
- Add a related table with EF Core: entity, relationship, migration
- Build the pages: a controller, partial views, forms and validation
- Offer the same feature through the JSON API
- Keep it secure: ownership, anti-forgery, encoding, limits
- Prove it works: a unit test first, then integration tests
- Work on a `git branch`, in small commits, and merge
- Deploy an upgrade safely: backup, migrate, check, roll back

{{lessons}}
