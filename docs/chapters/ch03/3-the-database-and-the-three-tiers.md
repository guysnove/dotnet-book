---
chapter: 3
lesson: 3
---

# The database and the three tiers

## The database {: data-t="1876" }

### Why do applications need a database?

{{picture 03-031-0 | Why do applications need a database? A database keeps information safe, organised and searchable, for many users at once. Memory forgets when a program stops. A database remembers.}}

Now the third part: the database. Why can’t the backend just keep everything in memory, like Sunny Shop’s product list? Remember Chapter 1. Memory is temporary. If the server restarts, for an update, or a crash, or a power cut, everything in memory is gone. Every order, every customer, every task. A database keeps information safe and permanent, organised so it can be searched quickly, and it can serve many users at the same time without mixing up their information.

In short: memory forgets when a program stops. A database remembers. Sunny Shop’s backend forgets its orders as soon as it stops. A real shop could never work like that.

### A relational database stores data in tables

{{picture 03-032-0 | A relational database stores data in tables. id name price; 1 Umbrella 18.50 2 Sunglasses 24.00 3 Water bottle 9.99; Table = products. Each row = one product. Each column = one piece of information.}}

The most common kind of database is a relational database. It stores information in tables, a lot like a spreadsheet. Here’s a table called products. Each row is one product. This row is the umbrella. This row is the sunglasses, and this row is the water bottle. Each column holds one piece of information: the id, the name, and the price. The id column is special. It’s called the primary key, a value that’s unique for every row, so each product can be identified exactly, even if two products had the same name.

A shop would also have tables for customers and orders, linked together by these ids. That linking is what relational means. You’ll design TaskFlow’s tables in Chapter 22.

### SQL: the language of databases

{{code 03/database/shop.sql 1-6}}

To talk to a relational database, we use a language called SQL. Some people say sequel, some say SQL. Both are fine. It stands for structured query language. Here’s the SQL that creates Sunny Shop’s database. Lines starting with two dashes are comments in SQL. Create table makes a new table. Here, a products table with an id, a name, and a price, and an orders table that records which product was ordered, and how many. Insert into adds rows.

Here, our three products, and two orders. Order 10:01 is for product two, three times. Product two, you’ll remember, is the sunglasses. Notice that SQL reads almost like English. Create table products. Insert into orders. That was a deliberate design choice, made in the 19 seventies, so that people could ask questions of their data without being expert programmers.

### Asking the database questions

{{picture 03-034-0 | Asking the database questions. Terminal - real output from SQLite 3.45; sqlite3 -box shop.db "SELECT name, price FROM products WHERE price < 20;"; name price; Umbrella 18.5; Water bottle 9.99; $ sqlite3 shop.db "SELECT orders.id, products.name, orders.quantity, products.price * orders.quantity AS total; FROM orders JOIN products ON products.id = orders.product_id;"; 1001 72.0; 1002 Water bottle 9.99}}

Now let’s ask the database some questions. These are real queries, run with SQLite, a small database that keeps everything in a single file. You’ll use SQLite for TaskFlow too. The question: select the name and price, from products, where the price is less than 20. The database answers with two rows: the umbrella and the water bottle. The sunglasses, at 24 dollars, were left out. Select is how you read data, and where filters it.

A more powerful question. For each order, show the order’s id, the product’s name, the quantity, and the total. The orders table only stores the product’s id number, so we join it to the products table, matching each order’s product id to a product’s id. And the database calculates each total for us. Order 10:01: three sunglasses, 72 dollars, the same answer our backend calculated. Joining tables like this is the real power of relational databases, and you’ll practise it in Chapter 22.

### SQLite and SQL Server: two databases you’ll meet

{{picture 03-035-0 | SQLite and SQL Server: two databases you’ll meet. SQLite SQL Server; Small, simple, a single file Microsoft's professional database; No separate server to install Runs as its own server; Perfect for learning and small apps Built for many users and huge data; Used inside phones and browsers Common in companies using .NET; TaskFlow uses it in development Azure SQL is its cloud version; Both understand SQL. Others you'll hear of: PostgreSQL, MySQL, and non-relational (NoSQL) databases.}}

There are many database products. In this course, you’ll meet two. SQLite is small and simple. The whole database is a single file, and there’s no separate server to install, which makes it perfect for learning and for small applications. It’s also hidden inside nearly every smartphone and web browser. TaskFlow will use SQLite while you develop it. SQL Server is Microsoft’s professional database. It runs as its own server, handles many users and huge amounts of data, and is very common in companies that use .NET.

Its cloud version on Azure is called Azure SQL. Both understand SQL, so what you learn works with both. You’ll also hear of PostgreSQL and My SQL, other popular relational databases, and of non-relational databases, often called No SQL, which store data in other shapes, such as JSON documents. The relational ideas you’ll learn are the best foundation for all of them.

### How the backend talks to the database

{{picture 03-036-0 | How the backend talks to the database. Your C# code Database library sa Database; e.g. Entity Framework; get products under $20 Core: writes the SQL; runs the SQL, returns rows; You'll learn SQL first (Chapter 22), so you understand what the library does for you (Chapter 23).}}

How does C# code on the backend actually talk to the database? Through a library. Your C# code says what it wants, for example: give me the products under 20 dollars. A database library translates that into SQL, sends it to the database, and turns the rows that come back into C# objects. In the .NET world, the most popular library for this is Entity Framework Core. The database runs the SQL and returns the rows.

So why learn SQL at all, if a library writes it for you? Because when something goes wrong, or runs slowly, you need to understand what the library is doing underneath. That’s why you’ll learn SQL in Chapter 22 and then Entity Framework Core in Chapter 23.

## Three-tier architecture {: data-t="2280" }

{{picture 03-037-0 | Three-tier architecture. Tier 1: Tier 2: Application Tier 3: Data; browser: HTML, CSS, server: C# and ASP.NET; JavaScript Core database: SQL; Each tier only talks to its neighbour. The browser never talks to the database.}}

We can now name the overall design that almost every web application follows. It’s called three-tier architecture. A tier is a layer that can run on its own machine. Tier one is the presentation tier, the frontend in the browser, built with HTML, CSS, and JavaScript. Tier two is the application tier, the backend on a server, which you’ll build with C# and ASP.NET Core. It talks to the browser using HTTP, sending HTML pages or JSON data.

And tier three is the data tier, the database, which the backend talks to using SQL. The most important rule: each tier only talks to its neighbour. The browser never talks to the database directly. Everything goes through the backend, which checks every request. That’s like customers never walking into the pantry: the kitchen controls what goes in and out.

### Why split an application into tiers?

{{picture 03-038-0 | Why split an application into tiers? Security; Only the backend can reach the database. Every request is checked first. Teamwork; Frontend and backend developers can work in parallel. Scaling; Busy? Add more backend servers without touching the others. Change; Redesign the pages, or replace the database, without rewriting everything.}}

Why do developers split applications this way? Four big reasons. Security. Because only the backend can reach the database, every request is checked before any data is read or changed. Users can’t simply go around the rules. Scaling. If a shop gets very busy, say, on a holiday sale, the company can add more backend servers, without changing the frontend or the database. Teamwork. Frontend developers and backend developers can work at the same time, as long as they agree how the tiers will talk to each other.

And change. You can redesign every page of the frontend, or even replace the database, without rewriting the whole application. In software, change is constant, so designs that make change easy are valuable.

### Where each tier lives when the app goes live

| Tier | Lives on | For an app like TaskFlow |
| --- | --- | --- |
| **Presentation** | Each user’s own browser | Any browser, anywhere |
| **Application** | A web server in a data center | For example Azure App Service |
| **Data** | A database server | A cloud database, or a SQLite file |

During development, all three tiers run on your own laptop.

When an application goes live on the internet, where do the three tiers actually run? The presentation tier runs in each user’s own browser, on their own laptop or phone, wherever they are in the world. The application tier runs on a web server in a data center. Azure App Service is one example, a cloud service from Microsoft. In Chapter 29, you’ll rehearse this step on your own computer. And the data tier runs on a database server, often a separate machine, managed by the cloud provider. While you’re developing, though, all three tiers will run on your own laptop: your browser, your app on localhost, and a SQLite database file in your project folder. That’s normal, and it’s how almost every developer works day to day.

### A real-world example: online banking

{{picture 03-040-0 | A real-world example: online banking. Web and phone apps; balances, transfers, statements; Front door; HTTPS, login, rate limits; Logs and audit; who did what, and when; Banking services; accounts, payments, fraud checks; Databases; accounts, transactions, customers}}

Large real-world systems are still built on these same three tiers, just with more pieces in each. Here’s a simplified picture of online banking. The presentation tier includes both the bank’s website and its phone apps. Requests arrive at a front door that enforces HTTPS, checks logins, and limits how many requests anyone can make, to stop attacks. Behind it, the application tier is split into several services: one for accounts, one for payments, one for fraud checks. Each is a backend with its own job. That’s separation of concerns again, on a bigger scale.

The data tier holds the accounts, every transaction, and customer details, usually with copies kept in other locations, in case one fails. And everything important is written to logs and audit trails, recording who did what, and when. Banks are legally required to keep these. You’ll add logging to TaskFlow in Chapter 21, and security logging in Chapter 27. Bigger, yes. But the same shape you’ve just learned.

### When one tier has a problem

{{picture 03-041-0 | When one tier has a problem. Problem What the user sees Where to look; JavaScript error in the A button does nothing Browser developer tools > browser Console Bug in the backend code An error page, status 500 The server's logs; Database is down or; Errors on every page that needs data Server logs; database status; Start the app; check the; Backend not running "This site can't be reached" port}}

Thinking in tiers also helps you fix problems. When something goes wrong, ask: which tier has the problem? If there’s a mistake in the JavaScript, the user might click a button and nothing happens at all. Look in the browser’s developer tools, in the tab called Console, where JavaScript errors are shown in red. If there’s a bug in the backend code, the user sees an error page, with status 500. Look in the server’s logs.

If the database is down, every page that needs data fails. The server’s logs will say it couldn’t connect to the database. And if the backend isn’t running at all, the browser says the site can’t be reached. While developing, that usually means you forgot to start your app, or you’re using the wrong port. Notice how this connects to the troubleshooting table in Chapter 2. Each layer of knowledge you add makes problems easier to locate.

## Languages and frameworks {: data-t="2631" }

### Programming language vs. framework

{{picture 03-042-0 | Programming language vs. framework. Language; The words and grammar; How you write instructions Examples: C#, JavaScript, SQL Like knowing English; You can build anything, from scratch; Framework; A ready-made structure; Solves common problems for you Examples: ASP.NET Core, React Like a house's pre-built frame; in the parts unique to your app; A library is a toolbox you call when you choose. A framework calls your code when it needs it.}}

You’ll hear the words language and framework constantly, so let’s make the difference crystal clear. A programming language is the words and grammar you use to write instructions. C#, JavaScript, and SQL are languages. With a language, you can build anything, but you’d have to build everything from scratch. It’s like knowing English: necessary, but knowing English doesn’t build you a house. A framework is a ready-made structure, written in a language, that already solves the common problems for a particular kind of software. ASP.NET Core is a framework for building web applications in C#.

It already knows how to receive HTTP requests, read headers, send responses, serve files, and much more. Remember the 404 in Chapter 2 that we got for free? That was the framework at work. It’s like a house kit with the frame already standing: you add the rooms that make your house unique. You’ll also hear the word library. A library is a toolbox of ready-made code that you call when you choose to. A framework is the other way around: it runs the show, and calls your code when it needs it. Don’t worry if that distinction feels subtle right now. It’ll become natural as you use them.

### The five languages of this course

{{picture 03-043-0 | The five languages of this course. Language Job Runs in Chapters; HTML Structure and content of pages Browser 11-12; CSS How pages look Browser 13-14 JavaScript How pages behave Browser 15; C# Backend logic, with ASP.NET Core Server 5-10, 16-30; SQL Store and query data Database 22-24}}

Here are the five languages you’ll learn in this course, and where they fit. HTML, for the structure and content of pages. It runs in the browser. Chapters 11 and 12. CSS, for how pages look. Also in the browser. Chapters 13 and 14. JavaScript, for how pages behave. In the browser. Chapter 15. C#, for the backend logic, using the ASP.NET Core framework. It runs on the server. You’ll start learning it in Chapter 5, and use it for the rest of the course.

And SQL, to store and query data in the database. Chapters 22 to 24. Five languages may sound like a lot. But HTML and CSS are simpler than general programming languages, and the big ideas, like variables, conditions, and loops, are shared between C# and JavaScript. Learning one makes the next much easier.

### Who builds what on a real team

{{picture 03-044-0 | Who builds what on a real team. Role Focus; UX Ul designer How the app should look and feel; designs the screens Frontend developer Builds the screens in HTML, CSS and JavaScript Backend developer Builds the server logic and API, e.g. in C#; Database specialist Designs tables, keeps data fast and safe; QA test engineer Finds problems before users do; platform engineer Deployment, servers, monitoring; On small teams, one full-stack developer may do many of these jobs. That's what this course prepares you for.}}

On a real software team, the work across the tiers is often shared between people with different roles. Knowing these roles helps you understand job adverts, and the people you’ll work with. A UX or UI designer decides how the application should look and feel, and designs the screens, often before any code is written. A frontend developer builds those screens with HTML, CSS, and JavaScript. A backend developer builds the server logic and the API, for example in C#.

A database specialist designs the tables, and keeps the data fast and safe. AQA or test engineer finds problems before users do. QA stands for quality assurance. And a dev ops or platform engineer looks after deployment, servers, and monitoring. On a small team or in a startup, one full stack developer may do many of these jobs. That’s exactly what this course prepares you for: you’ll design, build, test, and deploy TaskFlow yourself. And when you join a bigger team, you’ll understand what everyone else is doing.
