---
chapter: 24
lesson: 6
---

# Scaffolding, and reviewing its code

## Scaffolding: CRUD in one command {: data-t="5671" }

### Scaffolding: generated CRUD

{{picture 24-171-0 | Scaffolding: generated CRUD. One command writes a controller and five views. Useful, fast — and code you're responsible for. Let's generate it, run it, and review it.}}

You now know how to build a CRUD section by hand. There’s also a tool that writes one for you, from a model class and a context. It’s called scaffolding: like the temporary structure around a building, it gives you something to start from. It’s genuinely useful, especially for admin pages. But the code it writes becomes your code, with your name on it. So let’s generate a section for a café’s menu, run it, and review it the way a senior developer would review a colleague’s work.

### CafeAdmin: the model to scaffold from

{{code 24/CafeAdmin/Models/MenuItem.cs 7-22}}

`CafeAdmin` started as a new MVC project, from dotnet new mvc, with EF Core and SQLite added as in the last chapter. The model: a menu item, with an id, a name, a category, a price in cents, with validation attributes. And Available: whether it’s on today’s menu. There’s also a Cafe Context with one DbSet, Menu Items, registered with add Db Context, exactly like TaskFlow’s.

### Installing the scaffolder

{{picture 24-173-0 | Installing the scaffolder. Real output - .NET SDK 10.0.114 - in the CafeAdmin folder; $ dotnet tool install --global dotnet-aspnet-codegenerator; Tool 'dotnet-aspnet-codegenerator' (version '10.0.2') was successfully installed. $ dotnet add package Design; info: PackageReference for package 'Microsoft.VisualStudio.Web.CodeGeneration.Design'; version '10.0.2' added to file '../CafeAdmin.csproj'.}}

First, the tool, installed once per computer, like dotnet ef: dotnet tool install, global, dotnet aspnet codegenerator. Version 10.0 point two. And a package it needs inside the project: `Microsoft.VisualStudio.Web.CodeGeneration.Design`. Despite the name, it doesn’t need `VisualStudio`.

### Two real failures before it worked

{{picture 24-174-0 | Two real failures before it worked. Real output - dotnet-aspnet-codegenerator 10.0.2 (stack trace lines removed); $ dotnet aspnet-codegenerator controller -name MenuItemsController -m MenuItem CafeContext \; Controllers; Building project ... Finding the generator 'controller'... Running the generator 'controller'... To scaffold controllers and views using models, install Entity Framework core packages and; try again: Microsoft.EntityFrameworkCore. Tools; RunTime 00:00:17.22}}

Then the command. Controller: generate a controller. `-name`: `MenuItemsController`. Dash m: the model, `MenuItem`. `-dc`: the data context, `CafeContext`. Then the folder, and use the default layout. The first real run failed: to scaffold controllers and views using models, install `EntityFrameworkCore` packages: `Microsoft.EntityFrameworkCore.Tools`. I added it.

{{picture 24-175-0 | Two real failures before it worked. Real output - dotnet-aspnet-codegenerator 10.0.2 (stack trace lines removed); $ dotnet add package Microsoft.EntityFrameworkCore. Tools # then the same command again; Building project ... Finding the generator 'controller'... Running the generator 'controller'... To scaffold, install the following Entity Framework core packages and try again: RunTime 00:00:13.06}}

The second run failed too: install `Microsoft.EntityFrameworkCore.SqlServer`. Our app uses SQLite, not `SqlServer`, but this version of the tool insists on the package being present. I added it as well, knowing I’d remove it afterwards. Tools have quirks like this. Read the message, do what it says, and keep notes of what you added and why.

### Third time: a controller and five views

{{picture 24-176-0 | Third time: a controller and five views. Real output - dotnet-aspnet-codegenerator 10.0.2; $ dotnet aspnet-codegenerator controller -name MenuItemsController -m MenuItem CafeContext .. Building project ... Finding the generator 'controller'... Running the generator 'controller'... Minimal hosting scenario! Attempting to figure out the EntityFramework metadata for the model and DbContext: 'MenuItem'; Using database provider 'Microsoft.EntityFrameworkCore.Sqlite'! Added Controller: '/Controllers/MenuItemsController.cs'. … The picture shows more.}}

And the third time: it worked. It found our context, noticed the provider was SQLite, and added a controller, and five views: create, edit, details, delete, and index. About half a minute. Let’s run it before reading it.

### A generated view: Delete.cshtml

{{code 24/CafeAdmin/Views/MenuItems/Delete.cshtml 5-20}}

Before running it, a quick look at one generated view. `Delete.cshtml`. A heading, Delete, a question, are you sure you want to delete this? Then a definition list, with Html dot `DisplayNameFor` and `Html.DisplayFor`, for each property. Those are the older HTML helpers, which do the same job as the tag helpers you know: the property’s display name, and its value. The generator knows nothing about your app, so it shows every property, with the class name, `MenuItem`, as a sub-heading. Generic, and correct. Making it speak to your users is your job.

### The scaffolding command, piece by piece

{{picture 24-178-0 | The scaffolding command, piece by piece. Part Meaning; dotnet aspnet-codegenerator controller generate an MVC controller (and its views); -name the new controller's class name; -m the model class to build pages for -dc CafeContext the that holds MenuItems --relativeFolderPath Controllers where to put the controller file; --useDefaultLayout the views use _Layout.cshtml}}

Here’s the command again, piece by piece, so you can adapt it to your own models. Dotnet aspnet codegenerator, controller: generate a controller, and, with a model, its views. `-name`: the class name for the new controller. By convention, the plural of the model, plus Controller. Dash m: the model class. `-dc`: the data context, which must already have a DbSet for the model, and be registered in `Program.cs`. `relativeFolderPath`: where to write the controller.

And `useDefaultLayout`, so the views use the app’s layout, menu and all. The tool has more options, which dotnet aspnet codegenerator controller, `--help`, lists.

### When is scaffolding a good idea?

{{picture 24-179-0 | When is scaffolding a good idea? Good for; admin pages for simple tables - prototypes seeing how something is usually done: first draft to edit; Think twice; pages with rules that need data forms many people edit at once - anything where the generated words reach customers unchanged}}

When is it worth using? Scaffolding is good for admin pages over simple tables, for prototypes, for seeing how a pattern is usually written, and as a first draft you intend to edit. Think twice for pages with rules that need data, for forms that several people edit, and anywhere the generated words would reach customers unchanged. You’ll rewrite so much that starting from the generated code saves little. And either way: never ship generated code you haven’t read.

### Guided exercise 6: scaffold, run, review

{{picture 24-180-0 | Guided exercise 6: scaffold, run, review. Step Do this You should see; 1 dotnet new mvc -n MyAdmin; add EF Core Sqlite +; Design; a model + a context; AddDbContext; dotnet tool install --global dotnet-aspnet-codegenerator; add CodeGeneration.Design successfully installed; 3 Run the scaffolding command; add any package it asks; for 'Added Controller five views; dotnet ef migrations add InitialCreate; apply it (or MigrateAsync at startup); AS; the table exists 5 Run it; work through the CRUD test checklist your own list of findings … The picture shows more.}}

Guided exercise six: scaffold a CRUD section of your own, for any small model you like: books, plants, films. Create a new MVC project, add EF Core with SQLite, a model, a context, and the registration. Install the scaffolding tool and its package. Run the command. If it asks for packages, add them, and note them down. Create and apply a migration, so the table exists. Run the app, and test it with the checklist you’ll see in a few minutes. Write down what you’d improve. And remove the packages that were only for the scaffolder, then build to check nothing needed them.

## The generated pages {: data-t="6055" }

### The generated list

{{picture 24-181-0 | The generated list. Screenshot. Chromium CafeAdmin /MenuItems (generated); CafeAdmin Home Privacy Menu; Index; Create New Name Category Price (cents) Available; Tea Drink 180 Edit Details Delete Coffee Drink 220 Edit Details Delete Lemon tart Cake 375 Edit Details Delete; 2026 - CafeAdmin - Privacy}}

The list, at `/MenuItems`: a heading that just says Index, a create new link, a table with every property, prices in cents, a disabled tick box for available, and edit, details, delete links on every row. It works immediately, which is impressive. It also looks like what it is: a first draft.

### The generated create form, submitted empty

{{picture 24-182-0 | The generated create form, submitted empty. Screenshot. Chromium after clicking Create; CafeAdmin Home Privacy Menu; Create; MenuItem; Name; The Name field is required. Category; The Category field is required. Price (cents); The value is invalid. Available; Back to List}}

The create form, submitted empty. The heading says Create, then `MenuItem`, the class name, shown to users. The messages are the defaults: the Name field is required. And for the price, the value, two quotes, is invalid: correct, but not friendly. These are ASP.NET Core’s default messages, because the model’s attributes don’t set friendlier ones.

### The generated edit form

{{picture 24-183-0 | The generated edit form. Screenshot. Chromium; CafeAdmin Home Privacy Menu; Edit; MenuItem; Name Coffee; Category Drink; Price (cents) 220; Available; Back to List; 2026 - CafeAdmin - Privacy}}

The edit form for coffee: every field, including the available tick box. I changed the price from 220 to 240, and saved. It returned to the list, with no message to confirm anything was saved.

## Reviewing the generated code {: data-t="6129" }

### Generated: Index and Details

{{code 24/CafeAdmin/Controllers/MenuItemsController.cs 22-37}}

Now the review. Index: return the view, with all menu items, to list async. Fine for a small menu. For a big table, you’d add paging, from the last chapter.

{{code 24/CafeAdmin/Controllers/MenuItemsController.cs 28-39}}

Details: notice int, question mark, id. The id is nullable, and checked for null. That’s how it handles `/MenuItems/Details` with no id. Then first or default, and not found if missing. Correct and careful. And the addresses use the conventional route, `/MenuItems/Details/2`.

### Testing the read pages

{{picture 24-186-0 | Testing the read pages. Real output - curl -i, against CafeAdmin; $ curl -i Localhost:5196/MenuItems/Details; HTTP/1.1 404 Not Found; $ curl -i Localhost:5196/MenuItems/Details/abc; HTTP/1.1 404 Not Found; $ curl -i Localhost:5196/MenuItems/Details/99; HTTP/1.1 404 Not Found}}

Tested: no id, 404. A word instead of a number, 404 because model binding can’t make abc into an int, so id is null. A missing item, 404. The read side is solid.

### Generated: Create, with Bind

{{code 24/CafeAdmin/Controllers/MenuItemsController.cs 52-66}}

Create. Look at the comment: to protect from overposting attacks, enable the specific properties you want to bind to. That’s the over-posting problem from Chapter 19’s case study, and the generator’s answer is the Bind attribute, listing the properties model binding may fill: Id, Name, Category, `PriceCents`, Available. The line is long, and continues with `MenuItem` menu item. Two review comments. Id is in the list: a new item’s id should always come from the database, never from a form, so I’d remove it.

And it binds straight into the entity class. That works for a simple admin page, but TaskFlow’s separate input class, listing only what a form may send, is clearer and harder to get wrong as the class grows.

### Generated: Edit, with Update()

{{code 24/CafeAdmin/Controllers/MenuItemsController.cs 88-103}}

Edit. It binds a whole menu item from the form, including the id, compares it with the id from the address, then calls `_context.Update`, of that object, and saves. Remember the last chapter’s update detached experiment: Update, on an object EF Core didn’t load, marks every property as modified. So every save overwrites every column with whatever the form sent.

{{code 24/CafeAdmin/Controllers/MenuItemsController.cs 100-115}}

And the catch for `DbUpdateConcurrencyException`: there’s no concurrency token, so this only happens when the row was deleted meanwhile. Then it returns `NotFound`, which is good. The else branch rethrows. So this page has the lost update problem from the case study.

### The generated edit form sends the Id

{{code 24/CafeAdmin/Views/MenuItems/Edit.cshtml 12-20}}

Where does the menu item’s id in the form come from? The generated edit view has a hidden input, `asp-for` Id. So the form sends the id twice: in the address, and in the form. That’s why the action compares them, and returns not found if they differ. It works, but it’s two sources for one fact. TaskFlow takes the id only from the address, with from route, so there’s nothing to compare, and nothing a changed form can confuse.

### Measured: the price change updated every column

{{picture 24-191-0 | Measured: the price change updated every column. Real output - .NET SDK 10.0.114 EF Core 10.0.14 - CafeAdmin's console, after changing Coffee's price; $ POST /MenuItems/Edit/2 (only PriceCents changed: 220 > 240); SQL> UPDATE "MenuItems" SET "Available" = @p0, "Category" = @p1, "Name" = @p2, "PriceCents" = @p3; WHERE "Id" = @p4; RETURNING 1; parameters: @p4='?' (DbType = Int32), (DbType = Boolean), (Size = 5), @p2='?' (Size = 6), @p3='?' (DbType = Int32)}}

Measured. I changed only the price. The SQL: update `MenuItems`, set Available, Category, Name, and `PriceCents`. All four columns. If another person had changed coffee’s category in the meantime, this save would have put the old category back, without a word.

### Generated: DeleteConfirmed

{{code 24/CafeAdmin/Controllers/MenuItemsController.cs 137-150}}

Delete. The POST is named `DeleteConfirmed`, with `ActionName`, Delete, so its address matches the GET, the same trick we used, written differently. It’s protected by the anti-forgery token. Good. But look at the body. Find the item. If it isn’t null, remove it. Then save, and redirect to the list, whether or not anything was found. If the item was already gone, the visitor is told nothing: it looks exactly like a successful delete.

### Two tabs, one delete

{{picture 24-193-0 | Two tabs, one delete. Screenshot. Chromium in the first tab; CafeAdmin Home Privacy Menu; Delete; Are you sure you want to delete this? MenuItem; Name Lemon tart Category Cake; Price 375 (cents) Available; Back to List; 2026 - CafeAdmin - Privacy}}

Let’s test it. Two tabs, both on the delete page for lemon tart: are you sure you want to delete this? In the second tab, I clicked delete: lemon tart was deleted. Then, in the first tab, which still showed the page, I clicked delete too.

### The second delete: a silent “Success”

{{picture 24-194-0 | The second delete: a silent “Success”. Screenshot. Real output - the first tab's network requests (Chromium); $ # clicking Delete in the first tab; POST /MenuItems/Delete/3 -> 302; GET /MenuItems -> 200; (the List, without Lemon tart, and no message)}}

The first tab’s requests: the POST answered 302 a redirect, then the list. The item didn’t exist, but the page behaved exactly as if this tab had deleted it. Not dangerous here, but misleading: a person could believe they deleted something they didn’t, or, worse, not notice that someone else did. Compare TaskFlow’s checklist: if it’s missing, 404.

### Code review: the generated CafeAdmin

{{picture 24-195-0 | Code review: the generated CafeAdmin. Good To improve; Every CRUD page, working at once; Anti-forgery token on every POST; Delete: confirm on GET, delete on POST; 404 for missing or invalid ids; Bind lists the allowed properties; Headings 'Index', written for developers; Edit: Update() overwrites every column; Delete: a missing item looks like success; No success messages; prices shown in cents; Bind includes Id; no concurrency check}}

Let’s sum up the review, fairly, because the generated code does a lot right. Good: every page works immediately. Improve: the words are written for developers: Index, `menuItem`. Good: every POST has the anti-forgery token. Improve: Edit overwrites every column. Good: delete asks first, and only deletes on POST. Improve: a missing item looks like a success. Good: 404 for missing or invalid ids. Improve: no messages after saving, and prices in cents. Good: Bind limits what the form can set. Improve: it includes Id, and there’s no concurrency check. Scaffolding gives you a working first draft in half a minute. Reviewing and improving it is your job, and you’ll do three of these improvements in the practice.

### Hand-written TaskFlow vs. generated CafeAdmin

{{picture 24-196-0 | Hand-written TaskFlow vs. generated CafeAdmin. TaskFlow (by hand) CafeAdmin (generated); Form model a separate input class the entity + [Bind]; Edit saves load, copy, save: changed columns Update(): every column Two editors version check, conflict page last save wins; Missing on delete 404 redirect, as if deleted After saving a message naming the item no message; Time to write hours half a minute}}

Let’s compare the two approaches, honestly, side by side. The form model: TaskFlow’s separate input class, or the entity itself with Bind. Saving an edit: only changed columns, or every column. Two editors at once: a version check, or the last save wins. A missing item on delete: 404 or a pretend success. After saving: a message, or nothing. And the time: hours by hand, half a minute generated. That’s the real trade. A sensible approach: generate the first draft, then fix what this review found. That’s exactly the practice exercise.

### The generated details page

{{picture 24-197-0 | The generated details page. Screenshot. Chromium - /MenuItems/Details/2; CafeAdmin Home Privacy Menu; Details; MenuItem; Name Coffee Category Drink; Price 220 (cents) Available; Edit Back to List; 2026 - CafeAdmin - Privacy}}

One more generated page, for completeness: the details of coffee. Details, then `menuItem`, then each property, with its display name, Price, in cents, from the Display attribute on the model. Then edit, and back to list. Correct, plain, and ready to be made friendlier.

### A CRUD test checklist: try these on every section

{{picture 24-198-0 | A CRUD test checklist: try these on every section. Try Expect; Submit every form empty, and with silly values messages, the values kept, nothing saved Open /.../99, /.../abc, /.../Details with no id 404; Refresh after every POST nothing happens twice (PRG); POST with curl, without the token 400; Two tabs: delete the same item twice the second: 404 or a clear message; Two windows: edit the same item a conflict, not a silent overwrite; Watch the SQL log on every page a fixed number of queries; UPDATE lists changed columns}}

The review shows the value of testing like a sceptic. Here’s a test checklist you can use on every CRUD section, hand-written or generated. Each line is something you’ve done in this chapter. Submit every form empty, and with silly values. Expect messages, your values kept, and nothing saved. Ask for an id that doesn’t exist, one that isn’t a number, and no id at all. Expect 404. Refresh after every post. Nothing should happen twice. Post with curl, without the token. Expect 400. Two tabs deleting the same item.

The second should get a 404 or a clear message, never a pretend success. Two windows editing the same item. Expect a conflict, not a silent overwrite. And watch the SQL log on every page: the number of queries shouldn’t grow with the data, and updates should list only the columns that changed. 15 minutes with this list finds most of the problems we found today. In Chapter 28, you’ll automate checks like these.

### Reviewing code you didn’t write

{{picture 24-199-0 | Reviewing code you didn’t write. 1. Run it 3. Question it click through every page what if missing? twice? at once? 6. Fix, then retest 4. Test the doubts the same tests curl, two tabs, the SQL log}}

Step back for a moment: what we just did is a code review, and the same routine works for any code you didn’t write, from a tool, a colleague, a tutorial, or an AI assistant. One: run it, and click through everything. Two: read it, one action at a time. Three: question it. What if the item is missing? What if this happens twice? What if two people do it at once? Four: test each doubt, with curl, two tabs, and the SQL log, instead of guessing. Five: write down what’s good, and what to improve. Be fair: generated code often gets the important security details right. And six: fix it, and run the same tests again, to prove the fix.

### Afterwards: removing the scaffolding packages

{{picture 24-200-0 | Afterwards: removing the scaffolding packages. Text in a terminal window. The text of the lesson describes it.}}

One last step. The three packages added only for the scaffolder aren’t needed to run the app. While they were installed, the build also printed two warnings, NU 1901: a known low-severity vulnerability in two NuGet packages that came in with them. So I removed all three. And built again: zero warnings, zero errors. The generated code needs nothing from the scaffolding packages. Fewer packages means less to update, and less that can go wrong. If you want to scaffold again later, add them back for the occasion.

### Scaffolding: what to remember

{{picture 24-201-0 | Scaffolding: what to remember. One command: a controller and five working views; It may ask for packages; remove them afterwards; The code is yours: read it and test it; Typical fixes: Update(), delete, words, messages}}

Scaffolding, in four lines. One command writes a controller and five views that work immediately. The tool may ask for extra packages; add them, then remove them afterwards. The code becomes yours: read it, and test it with the checklist. Typical fixes: edits that overwrite every column, deletes that pretend, and words written for developers.

### Every project in this chapter builds cleanly

{{picture 24-202-0 | Every project in this chapter builds cleanly. Real output - .NET SDK 10.0.114 - dotnet build, before the captures; $ dotnet build TaskFlow; 0 Warning(s); 0 Error(s); $ dotnet build # CaseLostUpdate; 0 Warning(s); 0 Error(s); $ dotnet build # CafeAdmin; 0 Warning(s); 0 Error(s); $ dotnet build # Solutions/CafeAdminImproved; 0 Warning(s); 0 Error(s)}}

And a final check across the chapter: before every capture, each project was built: TaskFlow, the case study copy, `CafeAdmin`, and the practice solution. All four: zero warnings, zero errors. Warnings are worth keeping at zero: then a new one is noticed immediately.

## Independent practice {: data-t="6823" }

### Independent practice: improve CafeAdmin

{{picture 24-203-0 | Independent practice: improve CafeAdmin. A — Honest delete; A missing item gives 404, not a silent redirect. After a delete: 'Deleted Lemon tart.' on the list; Prices for people; Show 220 cents as 2.20 on the list, details and delete pages; C — Edit only what changed; Load the item, copy the form's values, save: the UPDATE lists only changed columns. Id never from the form}}

Your independent practice: improve the generated `CafeAdmin`, using what you learned. Work in a copy of the `CafeAdmin` folder. The solution is `Solutions/CafeAdminImproved`. Practice A: an honest delete. If the item is already gone, return 404. After a real delete, show a message on the list, naming what was deleted. Test it with two tabs, as I did. Practice B: prices for people. Show 220 cents as 2.20, on the list, details, and delete pages. Hint: a read-only property on the model can do the formatting once. Practice C: edit only what changed. Instead of Update, load the item, tracked, copy the form’s values onto it, and save. Check the SQL: only the changed columns should appear. And make sure the id can never come from the form.

### Hints, before you look at the solution

{{picture 24-204-0 | Hints, before you look at the solution. A In DeleteConfirmed: if FindAsync returns null, return NotFound() before anything else A TempData["Message"] in the POST; show it in Index.cshtml, like TaskFlow's list B A property with only a getter isn't mapped to a column: no migration needed; B Format with so it's always a dot; Remove Id from [Bind]; the id parameter comes from the address; FindAsync, copy the four fields, SaveChangesAsync; then read the UPDATE in the console}}

Some hints before you look at the solution. A: in `DeleteConfirmed`, check for null first, and return `NotFound`. Then put a message in `TempData`, and display it on the index page, the way TaskFlow’s list does. B: a property with only a getter isn’t mapped to a column, so you don’t need a migration. Format it with the invariant culture, so the decimal point doesn’t change with the server’s language. C: remove Id from the Bind list.

The id parameter already comes from the address. And load, copy, save. Then check the update statement in the console: it should list only the columns you changed.

### How to work on the practice

{{picture 24-205-0 | How to work on the practice. Step Do this; 1 Copy ch24/code/CafeAdmin to a new folder, and work there; 2 Delete cafe.db if it exists: the app recreates it with three items; 3 Before changing anything, write down what you expect to see after each change 4 Change one thing; run; test it with the checklist; read the SQL; 5 Only then compare with Solutions/CafeAdminImproved}}

A few practical steps, so the practice goes smoothly. Copy the `CafeAdmin` folder, and work in the copy, so you can always compare with the original. Delete `cafe.db` if it exists. The app recreates it, with the three sample items, when it starts. Before each change, write down what you expect to see afterwards: the status code, the message, the SQL. Change one thing at a time. Run, test, and read the SQL log, then move on. And only then compare with the solution. There’s more than one good answer: if yours passes the same tests, it’s right.

### Solution A and C: the controller

{{code 24/Solutions/CafeAdminImproved/Controllers/MenuItemsController.cs 85-102}}

The solution for C. Bind no longer includes Id: the id comes from the address only. If the form is invalid, show it again. Otherwise, find the item, 404 if it’s missing, copy the four fields onto it, and save. EF Core compares, and updates only what changed. Plus a message.

### Solution A: DeleteConfirmed, honestly

{{code 24/Solutions/CafeAdminImproved/Controllers/MenuItemsController.cs 129-144}}

And A: if the item is null, return `NotFound`, and stop. Otherwise remove it, save, and set the message, deleted, and its name. Three changed lines, and the page tells the truth.

### Solution B: PriceText

{{code 24/Solutions/CafeAdminImproved/Models/MenuItem.cs 10-25}}

B: a property called `PriceText`, with only a getter, so it’s never a column, because EF Core ignores read-only computed properties like this one. It divides the cents by 100 as a decimal, and formats with two decimals, using the invariant culture, so it’s always a dot, whatever the server’s language settings. The views show `Item.Price` Text instead of the cents.

### Solution B: the views use PriceText

{{code 24/Solutions/CafeAdminImproved/Views/MenuItems/Index.cshtml 9-34}}

And the views. In the list, the message from `TempData` at the top, like TaskFlow’s. The column heading becomes simply Price, and each row shows `Item.Price` Text. The details and delete views changed the same way.

### The improved list, after editing Coffee

{{picture 24-210-0 | The improved list, after editing Coffee. Screenshot. Chromium CafeAdminimproved /MenuItems; CafeAdmin Home Privacy Menu; Index; Saved Coffee. Create New; Name Category Price Available; Tea Drink 1.80 Edit Details Delete Coffee Drink 2.40 Edit Details Delete Lemon tart Cake 3.75 Edit Details Delete; 2026 - CafeAdmin - Privacy}}

The improved version, after the same price edit: saved coffee, and prices shown as 1.80 2.40 3.75 with a decimal point.

### Checking the solution

{{picture 24-211-0 | Checking the solution. Screenshot. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - CafeAdminImproved's console and Chromium; $ # Edit: only the price changed; SQL> UPDATE "MenuItems" SET "PriceCents" = @p0; WHERE "Id" = @p1; RETURNING 1; parameters: @p1='?' (DbType = Int32), @p0='?' (DbType = Int32); $ # the second tab's Delete, after the first had deleted it; POST /MenuItems/Delete/3 -> 404}}

The edit’s SQL now: update `MenuItems`, set `PriceCents`, where Id equals. Only the changed column. And the two-tab delete test: the second POST answered 404. The page no longer pretends. The app shows the browser’s plain empty page for that 404; adding a friendly error page, as TaskFlow did in Chapter 18, is a good extra exercise.

### Challenges (no solution provided)

{{picture 24-212-0 | Challenges (no solution provided). 1— Versions for projects 2 Move tasks, then delete; Give Project a Version, with a migration, a On a project's delete page, offer to move hidden field and a conflict message. Prove its tasks to another project in one step, it with the two-window test. then delete it.}}

Two challenges, for when you’ve finished the practice. There’s no solution provided for these: you have everything you need. One: give projects a version, exactly like tasks, and prove it works with the two-window test. Two: on a project’s delete page, offer to move all its tasks to another project, chosen from a drop-down, and then delete the project. Hint: Execute Update Async can move all the tasks in one statement, and think about what should happen if the project you’re moving them to is deleted at the same moment.

## Common mistakes {: data-t="7173" }

### Common mistakes, and how to spot them

{{picture 24-213-0 | Common mistakes, and how to spot them. Mistake Symptom Fix; Deleting on a GET link crawlers or prefetch delete data GET confirms, POST deletes Trusting the hidden button deletes or saves on a stale page check again in the POST Unique only checked in C# duplicates when two save at once a unique index too Default collation for names 'Office move' and 'office move' NOCASE (or normalise) Update() with a form object every column overwritten load, copy, save; No concurrency check changes silently lost a version token … The picture shows more.}}

This chapter’s common mistakes, with the symptom you’d notice. Deleting with a GET link: data disappears when something follows the link. Trusting that a hidden button means the action can’t happen: pages go out of date. Checking uniqueness only in C#: two people saving at the same moment get duplicates. The index is the guarantee. Using the default comparison for names people type: duplicates that differ only in capitals. Calling Update with an object built from a form: every column overwritten. No concurrency check: changes silently lost. And tightening a rule on data that breaks it: a migration that fails halfway. Clean the data first, and back up.

### Error messages you’ll meet in this chapter

{{picture 24-214-0 | Error messages you’ll meet in this chapter. Message (start) Usually means; Assets file '...project.assets.json' not found the project wasn't restored: dotnet build first; SQLite Error 19: 'UNIQUE constraint failed: a duplicate name, or duplicates in the data; SQLite Error 19: KEY constraint failed! Or; HTTP 400 POST the anti-forgery token is missing; the row changed (or vanished) since it was; DbUpdateConcurrencyException loaded; To scaffold install; Microsoft.EntityFrameworkCore... the needs that package}}

And the error messages from this chapter, with what they usually mean. Assets file not found: the project hasn’t been restored. Build it first. Unique constraint failed: a duplicate, either one you tried to add, or ones already in the data when you add a rule. Foreign key constraint failed: a reference to a row that doesn’t exist, or a delete that restrict refused. A 400 on a POST: the anti-forgery token is missing. Check that the form uses the form tag helper, with method post. `DbUpdateConcurrencyException`: the row changed, or was deleted, since it was loaded. And to scaffold, install a package: the scaffolder’s requirement. Add it, and remove it afterwards.

### This chapter’s words, in one place

{{picture 24-215-0 | This chapter’s words, in one place. Word Meaning; CRUD create, read, update, delete; one-to-many one project, many tasks, through a foreign key OnDelete: Restrict Cascade SetNull refuse delete the children too clear their key collation (NOCASE) the rules for comparing text (ignore capitals) table rebuild SQLite's copy, drop, rename, to change a table lost update a later save silently overwrites an earlier one optimistic concurrency save only if the version is still the one you saw; scaffolding generating a first draft of code from a model}}

And this chapter’s vocabulary, in one place. CRUD: create, read, update, and delete. One to many: one project, many tasks, through a foreign key. On delete: restrict refuses, cascade deletes the children too, and set null clears their key. A collation: the rules for comparing text. NOCASE ignores capitals, for A to Z. A table rebuild: SQLite’s way of changing a table, by copying it. A lost update: a later save that silently overwrites an earlier one. Optimistic concurrency: saving only if the version is still the one you saw. And scaffolding: generating a first draft of code from a model.
