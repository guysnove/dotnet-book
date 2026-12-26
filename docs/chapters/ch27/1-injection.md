---
chapter: 27
lesson: 1
---

# Injection

## A motivating example {: data-t="180" }

### A motivating example: a name

{{picture 27-003-0 | A motivating example: a name. Ben registers. His name is 60 characters of HTML. When Ana, the administrator, opens the accounts page, her whole page is replaced by: Ben was here.}}

Let’s start with a short story, which you’ll see for real in the case study. Ben registers an account. In the box for his name, he doesn’t type Ben. He types 60 characters of HTML: an image tag, with a small piece of JavaScript inside it. Later, Ana, the administrator, opens the accounts page, which lists every user’s name. In a version of TaskFlow with one careless line, her whole page disappears, and is replaced by three words: Ben was here. Ben’s code ran in Ana’s browser, signed in as Ana, with her permissions.

A message is harmless. But code that can change Ana’s page can also do anything Ana can do. That’s the kind of problem this chapter is about.

### Security in layers

{{picture 27-004-0 | Security in layers. Input rules Safe output Access checks validation, input models encoding, parameters sign-in, owner filters; Limits and secrets Transport Browser rules rate limits, no secrets in code HTTPS, HSTS security headers, CSP}}

The most important idea in this chapter is layers. Every defence can fail: a developer forgets a line, a library has a bug. So we put several defences in a row, and an attack has to get through all of them. Security people call this defence in depth. Input rules: validation, and input models that only accept the fields you expect. Safe output: encoding text before it goes into HTML, and parameters before it goes into SQL. Access checks: who is signed in, and whose data is this? Browser rules: headers that tell the browser what it may run and load. Transport: HTTPS, so nobody can read or change the traffic.

And limits and secrets: slowing down attackers, and keeping keys and passwords out of your code. TaskFlow already has the first three. This chapter adds the rest, and tests each one.

### Thinking like an attacker: three questions

{{picture 27-005-0 | Thinking like an attacker: three questions. Question For TaskFlow What is worth protecting? accounts and passwords; each person's tasks; the admin's powers Who might attack? a curious user (Ben); an outsider; automated bots; guess passwords, change ids, inject code or SQL, read traffic, How could they try? abuse the API}}

Before adding defences, it helps to ask three questions. Security people call this threat modelling. For a small app, it can be one page. What is worth protecting? For TaskFlow: accounts and their passwords, each person’s tasks, and the administrator’s extra powers. Who might attack? A curious user, like Ben, who already has an account. An outsider, who doesn’t. And bots: automated programs that try the same attacks on millions of sites, all day, without anyone choosing TaskFlow in particular.

And how could they try? Guess passwords, change ids in addresses, inject code or SQL, read traffic on a shared network, or flood the API. Every section of this chapter answers one of those hows.

### “Nobody would attack my little app”

{{picture 27-006-0 | “Nobody would attack my little app”. Bots don't choose you. They try everyone. A site on the internet is probed by automated scanners soon after it appears — whatever its size.}}

A common thought: nobody would bother attacking my little app. Unfortunately, most attacks aren’t chosen by a person at all. Automated programs scan the internet constantly, trying common passwords on sign-in pages, known bugs in popular software, and leaked keys. They don’t care what your app does; they try everyone. That’s why the basics in this chapter matter even for a course project, the moment it’s online, and why we add them before Chapter 29 gets TaskFlow ready for the internet.

### Common risks, and where this course covers them

{{picture 27-007-0 | Common risks, and where this course covers them. Risk (OWASP-style name); Broken access control Injection (SQL, scripts) Cryptographic failures Security misconfiguration Vulnerable components; Authentication failures; Where in this course; Ch 25 (IDOR, owner filters), Ch 26 (API); this chapter; Ch 23 (EF parameters); Ch 25 (password hashing); this chapter (HTTPS) this chapter (headers, environments); this chapter (dotnet list package); Ch 25 (lockout); this chapter (rate limits)}}

The OWASP Top Ten groups the most common web risks into categories. Here are six of them, with the chapters where you’ve met them. Broken access control: reading or changing data that isn’t yours. Chapters 25 and 26. Injection: SQL, and scripts in pages. This chapter, and the parameters EF Core has used since Chapter 23. Cryptographic failures: storing passwords badly, or sending data unencrypted. Chapter 25 and HTTPS in this chapter. Security misconfiguration: missing headers, the wrong environment.

This chapter. Vulnerable components: packages with known problems. This chapter. And authentication failures: weak protection of sign-in. Chapter 25’s lockout, and this chapter’s rate limits. You’ve been doing security since long before this chapter.

### CHECKPOINT - PAUSE AND THINK

{{picture 27-008-0 | Question: TaskFlow already encodes output. Why add a Content Security Policy as well? A) Encoding is slow. B) In case some view, some day, doesn't encode. C) CSP replaces encoding. D) Browsers require both. Note: Defence in depth: the case study shows exactly that situation.}}

A checkpoint, to test the idea of layers. TaskFlow already encodes its output. Why add a Content Security Policy as well?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. In case some view, some day, doesn’t encode: a new developer, a quick fix, a friendly feature request. Each layer assumes the others might fail. The case study shows exactly that situation.

</details>

### What TaskFlow already does

{{picture 27-009-0 | What TaskFlow already does. Protection Chapter Stops; Validation attributes, input models 19, 26 bad input, over-posting Razor's automatic HTML encoding 18 most cross-site scripting Anti-forgery tokens 19, 26 cross-site request forgery EF Core queries with parameters 23 SQL injection; Salted, slow password hashes; lockout 25 stolen passwords, guessing; Sign-in for every page; owner filters 25 reading other people's data (IDOR)}}

Before adding anything, let’s be fair to what you’ve already built. TaskFlow already has six protections. Validation and input models, which stop bad input and over-posting. Razor’s automatic encoding, which you met in [Chapter 17](../ch17/3-views-and-razor.md). It stops most cross-site scripting, as you’ll see. Anti-forgery tokens, against cross-site request forgery. EF Core’s queries, which always use parameters. That’s the main defence against SQL injection. Salted, slow password hashes, and lockout. And sign-in for every page, plus owner filters on every query. That’s a good start. Now let’s see the attacks those protections stop, and add the layers that are still missing.

### Five words security people use

{{picture 27-010-0 | Five words security people use. Word; Vulnerability; Exploit; Attack surface; Least privilege; Defence in depth; Meaning; a weakness that could be abused; a way of actually abusing it; every place input enters the app; give each part only the access it needs; several independent layers; Example; the missing owner filter (Ch 25); changing /tasks/1 in the address; forms, addresses, JSON, cookies, headers; only admins see /admin; this whole chapter}}

Five words you’ll meet whenever people talk about security. A vulnerability: a weakness that could be abused. The missing owner filter in Chapter 25 was one. An exploit: a way of actually abusing it. Changing the number in the address was the exploit. The attack surface: every place where input enters your app. Forms, addresses, JSON bodies, cookies, headers. The more you have, the more you must check. Least privilege: give each person, and each part of the system, only the access it needs. Only admins see the admin pages. On a real server, the database account used by the app shouldn’t be allowed to drop tables, which would also have limited the damage in the drop table experiment. And defence in depth: several independent layers. That’s this whole chapter.

### The plan for this chapter

{{picture 27-011-0 | The plan for this chapter. 1. Injection 2. Cross-site scripting 3. Security headers SQL, in a real database encoding, Html.Raw CSP and friends; 6. Case study 4. HTTPS and HSTS one line, two layers and a surprise}}

Here’s the plan. Injection: what happens when user input becomes part of a SQL command. Cross-site scripting: when user input becomes part of a page’s code. Security headers, including a Content Security Policy. HTTPS and HSTS, with a surprise about how they behave on your own computer. Rate limits, secrets, and checking your packages. And the case study: one dangerous line, and two layers that stop it.

## Injection {: data-t="672" }

### Injection: when data becomes code

{{picture 27-012-0 | Injection: when data becomes code. SELECT WHERE Title LIKE + term +; lf the text a user typed is glued into a command, the user can change the command.}}

Let’s start with injection, one of the oldest and most damaging attacks on the web. It appears on every list of the most serious web security risks, including the well-known OWASP Top Ten, published by the Open Worldwide Application Security Project. The idea is simple. A program builds a command, like a SQL query, by gluing in text that a user typed. If the user types something that looks like part of the command, the database can’t tell the difference. The user’s data becomes code. Let’s see it for real, in Security Lab.

### SecurityLab: the test data

{{code 27/SecurityLab/Program.cs 65-71}}

First, the lab’s data. Every experiment starts by calling Setup, which drops the table if it exists, creates it again, and inserts four tasks. That way, each run starts from the same state, even after the experiment that destroys the table. Two tasks for ana, and two for ben, including one that should stay private: salary review, Carl. If Ana’s search ever shows that row, the owner check has been bypassed.

### SecurityLab: a search, built by gluing strings

{{code 27/SecurityLab/Program.cs 73-83}}

`SecurityLab` creates a small table of tasks, owned by two people, ana and ben. Two for Ana, write report and call supplier. Two for Ben, including a private one: salary review, Carl. Then Search, which finds Ana’s tasks whose title contains a word. Here’s the mistake. The SQL is built with plus signs: where `Owner = 'ana'`, and Title like percent, plus the search term, plus percent. The term goes straight into the command. It’s the kind of code people write when they’ve never seen an injection attack. Let’s run it.

### Three searches

{{picture 27-015-0 | Three searches. Real output - .NET SDK 10.0.114 - SecurityLab: dotnet run -- search; $ dotnet run -- search # term: report; SQL> SELECT Owner, Title FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%report%'; 1 row(s); ana: Write report; $ term: ' OR '1'='1; SQL> SELECT Owner, Title FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%' OR '1'='1%'; 2 row(s); ana: Write report; ana: Call supplier}}

First, a normal search: report. The SQL looks fine. One row: Ana’s write report. Now an attacker’s search, a classic one: `' OR '1'='1`. Look at the SQL: the quote in the search text closed the string early, and the rest became part of the command. The result: two rows, both Ana’s. My first attempt didn’t leak anything, because of the percent sign that followed, and the order in which SQL combines AND and OR. Attackers don’t give up after one try.

{{picture 27-016-0 | Three searches. Real output - .NET SDK 10.0.114 - SecurityLab: dotnet run -- search; $ term: ' OR 1=1 --; SQL> SELECT Owner, Title FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%' OR 1=1 --%'; 4 row(s); ana: Write report; ana: Call supplier; ben: Salary review: Carl; ben: Fix bike}}

Third try: `' OR 1=1 --`. Two dashes start a comment in SQL, so everything after them is ignored, including the closing percent and quote. The where clause now says: Ana’s tasks whose title is like anything, `OR 1=1`. That is always true. Four rows: Ben’s tasks too, including his private salary review. One search box, and the owner filter is gone.

### CHECKPOINT - PAUSE AND THINK

{{picture 27-017-0 | Question: Why did ' OR 1=1 -- return Ben's tasks, when 'OR '1'='1 didn't? A) SQLite ignores the second one. B) -- turned the rest of the command into a comment. C) 1=1is faster. D) The second one was blocked. Note: The comment removed the trailing %' that broke the first attempt.}}

A checkpoint. Why did the attack with `--return` Ben’s tasks, when the first attack didn’t?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Two dashes start a comment, so the rest of the original command, the closing percent and quote, was ignored. In the first attempt, that leftover percent made the extra condition false. Small details decide whether an attack works, so never rely on an attack being hard.

</details>

### Worse: a second command

{{picture 27-018-0 | Worse: a second command. Real output - .NET SDK 10.0.114 - SecurityLab: dotnet run -- drop; $ dotnet run -- drop # term: x'; DROP TABLE Tasks; --; SQL> SELECT Owner, Title FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%x'; DROP TABLE Tasks; --%'; 0 row(s); Tasks table still there? False}}

{{picture 27-018-1 | Question: Which rule would have prevented BOTH the leak and the dropped table? A) Limit the search box to 20 characters. B) Send the search text as a parameter. C) Remove the word DROP from input. D) Use a faster database.}}

It can be worse. This search text closes the string, ends the command with a semicolon, and adds a second command: drop table tasks. Then two dashes, to ignore the rest. Zero rows. Then the lab checks: is the tasks table still there? False. It’s gone. The SQLite library ran both commands, because they arrived as one piece of text. The search box deleted the whole table. Not every database library runs several commands at once, but you should never rely on that.

### CHECKPOINT - PAUSE AND THINK

{{picture 27-019-0 | Question: Which rule would have prevented BOTH the leak and the dropped table? A) Limit the search box to 20 characters. B) Send the search text as a parameter. C) Remove the word DROP from input. D) Use a faster database. Note: Length limits and word filters can be bypassed; parameters make the text data, always.}}

A checkpoint. Which rule would have prevented both the leak, and the dropped table?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Sending the text as a parameter. A twenty-character limit would still allow `' OR 1=1--`. Removing the word DROP misses drop in other spellings, and every other dangerous command. Parameters don’t try to recognise attacks. They make the text data, whatever it contains.

{{picture 27-020-0 | The fix: parameters. SecurityLab/Program.cs; static void SearchSafely(SqliteConnection c, string term); using var cmd = c.CreateCommand(); cmd.CommandText = "SELECT Owner, Title FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%' $term '%'"}}

The fix is the one you’ve seen EF Core use since Chapter 23: parameters. The SQL contains a placeholder, dollar term, and never the text itself. Then the value is attached separately, with `Parameters.AddWithValue`. The database receives the command and the value apart, so the value can only ever be data. Whatever it contains, quotes, dashes, semicolons, it’s just characters to search for.

</details>

### Allow-lists: when a value can’t be a parameter

{{picture 27-021-0 | Allow-lists: when a value can’t be a parameter. Value Can it be a parameter? Safe approach; a search word, anid, a; yes parameter (or LINQ) a column to sort by no choose from a fixed list in code (?sort=title) a table name no never from input; ASC or DESC no a bool, then pick the keyword in code}}

One subtle point. Parameters can only hold values. Some parts of a SQL command can’t be parameters. Search words, ids and dates: values. Always parameters, or LINQ. A column to sort by, from an address like question mark `sort=title`. A column name can’t be a parameter. So never paste it in. Instead, compare it with a fixed list in your code. TaskFlow’s sort links already do exactly that: the controller compares sort with priority and with title, each choosing its own ordering, and anything else means due date.

The text from the address never reaches the SQL. A table name: never from input. And the sort direction: read it as true or false, then pick the keyword in code. The idea is called an allow-list: accept only values you listed in advance.

### Two common myths about injection

{{picture 27-022-0 | Two common myths about injection. use an ORM, safe; mostly true, with exceptions; LINQ: parameters, always + strings: not safe ExecuteSqlRaw + strings: not safe; the analyzer warns you (EF1003); escape quotes, safe"; fragile; easy to forget once different databases, different rules numbers and names need no quotes at all; parameters make escaping unnecessary; The only rule you need: values travel as parameters, never as part of the command text.}}

Two myths you’ll hear. I use an ORM, like EF Core, so I’m safe. Mostly true: LINQ always uses parameters. But the raw SQL methods, used with string concatenation, aren’t safe, as you saw. Fortunately, the analyzer warns you. I escape the quotes, so I’m safe. Fragile: one forgotten place is enough, different databases have different rules, and some values, like numbers in a where clause, don’t even need quotes to be attacked. Parameters make all of that unnecessary. The only rule you need: values travel as parameters, never as part of the command text.

### The same attack, with a parameter

{{picture 27-023-0 | The same attack, with a parameter. Real output - .NET SDK 10.0.114 SecurityLab: dotnet run -- params; dotnet run -- params; SQL> SELECT Owner, Title FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%' $term '%' $term = report; 1 row(s); ana: Write report; SQL> SELECT Owner, Title FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%' $term '%' $term = ' OR 1=1 --; 0 row(s)}}

The same two searches, with a parameter. Report: one row, as before. And the attack: zero rows. The database looked for a title that literally contains `' OR 1=1 --`. There’s no such task. The attack became a harmless, failed search.

### TaskFlow’s own queries: parameters everywhere

{{picture 27-024-0 | TaskFlow’s own queries: parameters everywhere. Real output .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow's console, registering Ana; $ # EF Core, checking whether an email is taken; SQL> SELECT EXISTS; SELECT 1; FROM "Users" AS "u"; WHERE = @Trim); parameters: @Trim='?' (Size = 15)}}

TaskFlow itself has been safe `FromSql` injection all along. Here’s a real query from this chapter’s run, when Ana registered: does a user with this email exist? `WHERE u.Email = @Trim`. A parameter, named after the Trim method the C# code called on the email. And the parameter’s value is shown as a question mark. You learned why in Chapter 23: EF Core hides parameter values in the log, unless you turn on sensitive data logging, because values can be personal data. Every LINQ query you write is built this way. The danger only appears when you write SQL text yourself.

### Injection isn’t only SQL

{{picture 27-025-0 | Injection isn’t only SQL. Kind What gets injected; SQL database commands; HTML JavaScript tags and scripts in pages; (XSS); operating-system commands (Process.Start with user text) Log fake lines in log files (text containing; line breaks); Defence; parameters; encoding; CSP; don't build commands from input; structured logging}}

Injection is a family of attacks, with the same root: data that becomes code. Four members you should recognise. SQL injection, which you just saw. HTML and JavaScript injection, better known as cross-site scripting: next section. Command injection: an app that starts other programs, and builds the command line from user text. The defence: don’t. Pass arguments separately, and check them against a list of allowed values. And log injection: text containing line breaks, which can add fake lines to a plain text log file.

The structured logging you’ve used since [Chapter 21](../ch21/7-logging-and-background-work.md), with placeholders like curly braces User Id, keeps values apart from the message, which helps for the same reason parameters help in SQL.

## Injection in EF Core {: data-t="1268" }

### EF Core: two raw SQL methods

{{code 27/SecurityLab/Program.cs 36-51}}

You might think: I use EF Core, so I’m safe. Normally, yes. Every LINQ query you’ve written turns into SQL with parameters. But EF Core also lets you write SQL yourself, for the rare cases where LINQ isn’t enough. And there, the same mistake is possible. `FromSqlRaw`, with string concatenation: exactly the mistake from before, through EF Core. And `FromSql`, with an interpolated string: a dollar sign before the quotes, and the term in curly braces.

It looks almost the same. But `FromSql` doesn’t paste the value into the text. It turns every value in curly braces into a parameter, automatically.

### From Sql Raw versus From Sql

{{picture 27-027-0 | From Sql Raw versus From Sql. Real output - .NET SDK 10.0.114 - EF Core 10.0.14; $ dotnet build; warning EF1003: Method 'FromSqlRaw' inserts concatenated strings directly into the SQL, without any protection against SQL injection. Consider using 'FromSql' instead, which; protects against SQL injection, or make sure that the value is sanitized and suppress the; warning. dotnet run -- ef-raw; SELECT * FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%' OR 1=1 --%'; 4 row(s); ana: Write report; ana: Call supplier; ben: Salary review: Carl … The picture shows more.}}

First, something pleasant. When I built the lab, the compiler printed a warning, EF 1,003: method `FromSqlRaw` inserts concatenated strings directly into the SQL, without any protection against SQL injection. Consider using `FromSql` instead. EF Core’s analyzer spotted the mistake for me. Never ignore that warning. `FromSqlRaw`: `ToQueryString` shows the SQL, with the attack pasted in. Four rows, including Ben’s.

{{picture 27-028-0 | From Sql Raw versus From Sql. Real output - .NET SDK 10.0.114 EF Core 10.0.14; dotnet run -- ef-sql; .param set p0 ''' OR 1=1 --'; SELECT * FROM Tasks WHERE Owner = 'ana' AND Title LIKE '%' @p0 '%'; 0 row(s)}}

{{picture 27-028-1 | Question: Which of these EF Core calls is NOT protected against injection? A) db.Tasks.Where(t > t.Title.Contains(term)). B) db.Tasks.FromSql($"... {term} ..."). C) db.Tasks.FromSqlRaw("... '" + term + "' er J i. D) db.Database.ExecuteSql($"... {term} ...").}}

`FromSql`: the SQL has a parameter, at p zero, and the value is set separately. Zero rows. The rule for EF Core: prefer LINQ. If you must write SQL, use `FromSql`, or `ExecuteSql`, with interpolated strings. And treat `FromSqlRaw` with string concatenation as a bug.

### CHECKPOINT - PAUSE AND THINK

{{picture 27-029-0 | Question: Which of these EF Core calls is NOT protected against injection? A) db.Tasks.Where(t > t.Title.Contains(term)). B) db.Tasks.FromSql($"... {term} ..."). C) db.Tasks.FromSqlRaw("... '" + term + "" x). D) db.Database.ExecuteSql($"... {term} ..."). Note: FromSqlRaw with concatenation pastes the text in; the others use parameters.}}

A checkpoint. Which of these EF Core calls is not protected against injection?

<details class="answer" markdown="1"><summary>Show the answer</summary>

C. `FromSqlRaw` with string concatenation. LINQ, `FromSql`, and `ExecuteSql` all turn values into parameters. The names are confusingly similar, which is exactly why the analyzer warning exists.

</details>
