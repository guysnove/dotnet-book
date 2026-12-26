---
chapter: 30
lesson: 8
---

# What comes next

### You’ve finished the course

{{picture 30-207-0 | You’ve finished the course. From "what is a computer?" to a tested, secured, deployed web application. That's the whole path of a web developer — in miniature. Now it's yours to extend.}}

And that’s the end of the capstone, and of the course. Instead of a preview of the next chapter, let’s talk about what comes next for you. You started with: what is a computer? You’ve finished with a web application that is tested, secured and deployed, with accounts, a database, an API, and a real upgrade. That’s the whole path of a web developer, in miniature. Every professional project uses the same pieces, just more of them.

### The course in ten ideas (1)

{{picture 30-208-0 | The course in ten ideas (1). Idea Where you met it; Computers follow instructions exactly; programs are those instructions; The web is requests and responses; Data has types; code makes decisions and repeats; classes group data with the code that uses it; HTML is structure, CSS is looks, JavaScript is behaviour; Chapters 1, 5; Chapters 2, 3, 18; Chapters 6-9; Chapter 10; Chapters 11-15}}

Before we look ahead, let’s gather the course into ten ideas. If you remember only these, you remember what matters. One. Computers follow instructions exactly, and programs are those instructions. Every bug is the computer doing exactly what it was told. Two. The web is requests and responses. Every page, every form, every API call in this course was one request, and one response. Three. Data has types, and code makes decisions and repeats things. Everything else is built from those. Four. Classes group data with the code that uses it. Task item and its Is Overdue method, for example. Five. HTML is structure, CSS is looks, and JavaScript is behaviour. Keep them separate, and each stays simple.

### The course in ten ideas (2)

{{picture 30-209-0 | The course in ten ideas (2). Idea Where you met it; Separate the layers: controllers decide, repositories store, views show; The database is the memory; migrations change it safely; Never trust input; check who's asking, every time; Tests and Git let you change code without fear; Production is different: plan for it; Chapters 17-21; Chapters 22-24; Chapters 19, 25-27; Chapter 28; Chapters 29-30}}

And the second five. Six. Separate the layers. Controllers decide, repositories store, views show. Each layer can change without breaking the others. Seven. The database is the application’s memory, and migrations change its shape safely, one reviewed step at a time. Eight. Never trust input, and check who’s asking, on every request. Most security bugs are a forgotten check. Nine. Tests and version control let you change code without fear. Without them, every change is a gamble. And ten. Production is different from your computer. Plan for it: settings, keys, backups, and a way back.

### Habits that make a professional

{{picture 30-210-0 | Habits that make a professional. Read the error message — slowly, all of it; Make it work, then make it right, in small steps; Write the test that would have caught the bug; Ask "who else can do this?" for every endpoint; Leave a comment where the next person would stumble; Be honest about what you haven't checked}}

And a few habits. None of them is about a particular tool; all of them will outlive the tools. Read the error message, slowly, all of it. In this course, the message usually told us exactly what was wrong: partial view not found, pending model changes. Make it work, then make it right, in small steps, committing each one. When you fix a bug, first write the test that would have caught it. For every new endpoint, ask: who else could call this, and what would happen? Leave a comment where the next person would stumble: why a full path, why the user’s id.

And be honest about what you haven’t checked. In this course, I told you when something was done by hand, or couldn’t be run. Do the same in your own work: it’s how teams trust each other.

### Practice the planning: the next request

{{picture 30-211-0 | Practice the planning: the next request. "Remind me before it's due" Story + why Ana's next request who, what, so that... Design + order of work Criteria + out of scope a background job, a setting, tests email? on the site? time zones?}}

Here’s a way to practise the most important skill of this chapter, planning, without writing any code. Ana’s next request: remind me the day before a task is due.

<details class="answer" markdown="1"><summary>Show the answer</summary>

Who, what, and above all, why. Does she want to be reminded so she doesn’t forget, or so she can plan her day? The answer changes the feature. Then the acceptance criteria, and what’s out of scope. By email, or on the site? At what time? In whose time zone? What about tasks with no due date? Each question you answer now is a bug you won’t have later. And a design, with an order of work.

You’d need something TaskFlow doesn’t have yet: code that runs on a schedule, not in response to a request. That’s called a background service, and it’s a great next thing to learn. Planning showed you that, before you wrote a line.

</details>

### Where to go from here

{{picture 30-212-0 | Where to go from here. Direction What to learn Why; Razor Pages, Blazor, ASP.NET Core other ways to build the same; More ASP.NET Core Identity kinds of apps; SQL Server or PostgreSQL, indexes, Databases bigger data, more users query plans a front-end framework; end-to-end richer pages, tested like a The browser tests with Playwright user; containers, a cloud platform, Operations monitoring; running apps for real users; reading other people's code, code; Craft review, design patterns; working well in a team}}

Here are five directions you could take next. You don’t need all of them; pick the one that interests you most. More ASP.NET Core: Razor Pages, a simpler page-based model; Blazor, interactive pages written in C#; and ASP.NET Core Identity, the full-featured version of the accounts you built by hand. Databases: a server database like SQL Server or PostgreSQL, and how indexes and query plans make big tables fast. The browser: a front-end framework, and end-to-end tests with Playwright, which drive a real browser, like the screenshots in this course were made. Operations: containers, a cloud platform, and monitoring, so you hear about problems before your users do.

And craft: reading other people’s code, giving and receiving code reviews, and the design patterns experienced developers use. This one matters in every direction.

### A glossary of this chapter (1)

{{picture 30-213-0 | A glossary of this chapter (1). Capstone a final project that brings everything together User story who wants what, and why — in one sentence Acceptance criteria yes/no statements that define "done"; Out of scope what a feature deliberately doesn't include; Cascade delete deleting a row also deletes the rows that point to it}}

A short glossary of the words this chapter used, in two parts.

<details class="answer" markdown="1"><summary>Show the answer</summary>

Capstone: a final project that brings everything together. User story: who wants what, and why, in one sentence. Acceptance criteria: yes or no statements that define done. Out of scope: what a feature deliberately doesn’t include, for now. Cascade delete: deleting a row also deletes the rows that point to it.

</details>

### A glossary of this chapter (2)

{{picture 30-214-0 | A glossary of this chapter (2). Partition key what a rate limiter counts by: an address, a user id... Regression test a test written for a fixed bug, so it can't come back; Code review a colleague reads a change before it's merged; Rollback going back to the previous version (and maybe the backup); Retrospective looking back at a piece of work: what to keep, what to change}}

And the second part. Partition key: what a rate limiter counts by. An address, or a user id, but not a display name. Regression test: a test written for a bug you fixed, so it can never quietly come back. The two Sams test is one. Code review: a colleague reads a change before it’s merged. Rollback: going back to the previous version, and maybe to the backup. And retrospective: looking back at a piece of work, to decide what to keep doing, and what to change.

### What you can build now

{{picture 30-215-0 | What you can build now. A booking system; a club's courts or a salon's slots: users, a calendar table, rules about overlaps; A team's tracker; TaskFlow, shared: teams, invitations, permissions per project; A small shop's catalogue; products, categories, an admin area, an API for a phone app; A personal tool; a reading list, a habit tracker, a recipe box — deployed, for you and a few friends}}

What could you build now, on your own, with what you know? More than you might think. Four examples. A booking system, for a club’s courts or a salon’s appointments: users, a table of bookings, and a rule that two bookings can’t overlap. A small shop’s catalogue: products, categories, an admin area, and an API for a phone app. A team’s tracker: TaskFlow, shared. Teams, invitations, and permissions per project. The ownership rules get more interesting. Or a personal tool, a reading list, a habit tracker, a recipe box, deployed, for you and a few friends. Every one of these uses exactly the pieces of this course.

### A project of your own

{{picture 30-216-0 | A project of your own. Pick a small problem Plan it Build the smallest version yours, or a friend's stories, criteria, scope one feature, all layers; Show it Listen, then add Test and deploy it; a portfolio, on GitHub one feature at a time real users, even a few}}

My strongest advice: build a project of your own, using exactly this chapter’s method. Pick a small, real problem: yours, or a friend’s. A club’s sign-up sheet, a recipe collection, a shop’s opening hours. Plan it: stories, criteria, and, above all, scope. Smaller than you think. Build the smallest useful version: one feature, through all the layers. Test it, and deploy it, for real users, even if it’s only three of them. Listen to them, and add one feature at a time, each on its own branch.

And show it: on GitHub, with a short description. A working project you built, deployed and improved says more about you than any certificate.

### How to keep learning

{{picture 30-217-0 | How to keep learning. The official documentation, learn.microsoft.com; Error messages, searched exactly; Other people's code; A community; Small, regular practice}}

And finally, how to keep learning once the course is over. The official documentation, at `learn.microsoft.com`, for ASP.NET Core and EF Core. Every chapter’s resources list points into it. It’s long, but it’s accurate, and it’s updated with every version. Error messages, searched exactly, in quotes. Someone has almost always met your error before. Other people’s code: open-source projects on GitHub. Reading good code is how you learn to write it. A community: a local meetup, an online forum. Explaining your problem to someone else often solves it before they answer. And small, regular practice. Half an hour a day on your own project teaches more than a weekend once a month.

### Thank you

{{picture 30-218-0 | Thank you. Thank you for learning with this course. Keep building. Keep testing. And when something breaks — read the message slowly, one problem at a time.}}

Thank you for learning with this course. 30 chapters is a long road, and you’ve walked all of it. Keep building. Keep testing. And when something breaks, and it will, remember what this chapter showed: read the message slowly, investigate one problem at a time, write a test that proves it, and fix it. That’s what developers do every day. You’re one of them now. Good luck.
