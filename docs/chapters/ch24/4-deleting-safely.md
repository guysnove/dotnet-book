---
chapter: 24
lesson: 4
---

# Deleting safely

> **A GET must never delete anything.**
>
> GET shows “are you sure?”. Only a POST, with the anti-forgery token, deletes.

Now deleting, which needs more care than any other operation, because it can’t be undone. The first rule: a GET request must never delete anything. Why? Because GET requests happen without anyone deciding to make them. Search engines follow every link they find. Browsers fetch links in advance to make pages feel faster. Someone can put your delete address inside an image tag on another site. If visiting `/tasks/4/delete` deleted the task, any of these could delete your data.

So a GET shows a confirmation page, and only a POST, a deliberate form submission, carrying the anti-forgery token from Chapter 19, really deletes.

### TempData: a message that survives one redirect

| Step | What happens to `TempData["Message"]` |
| --- | --- |
| POST: `TempData["Message"] = "Deleted …"` | stored (in a cookie), for the next request |
| 302, then GET /tasks | the list reads it, and shows the green box |
| Refresh the list | gone: TempData is deleted once it has been read |
| Error and Message | two keys, two colours: red alert, green status |

Every action in this chapter ends with a message after a redirect, using `TempData`, from Chapter 17. A quick reminder of how it behaves, because deleting depends on it. The POST stores the message. By default, `TempData` is kept in a cookie, just until the next request reads it. The browser follows the redirect, and the list reads the message and shows it. Refresh, and it’s gone, because `TempData` is removed once it has been read. That’s exactly right for a one-time message.

And the project pages use two keys: `Message`, shown in green, and `Error`, shown in red, so a refused delete looks different from a successful one.

### Testing the rule with curl

```text
$ curl -i localhost:5135/tasks/4/delete
HTTP/1.1 200 OK
…(the confirmation page)
$ curl -i -X POST localhost:5135/tasks/4/delete --data ''
HTTP/1.1 400 Bad Request
Content-Type: text/html; charset=utf-8
Date: (the date and time)
Server: Kestrel
Transfer-Encoding: chunked
$ curl -i localhost:5135/tasks/4
HTTP/1.1 200 OK
…(Plan team lunch is still there)
```

Let’s test, rather than trust. A GET to `/tasks/4/delete`: 200 OK. It only shows the confirmation page. A POST to the same address, from curl, without the anti-forgery token: 400 bad request. The `ValidateAntiForgeryToken` attribute refused it, before the action ran. That’s what protects you from another website submitting a hidden form to your app. And task 4 is still there. Neither request deleted anything.

### Quick check

{{ask ch24-link}}

### A project that doesn’t exist

```text
$ curl -i localhost:5135/projects/99
HTTP/1.1 404 Not Found
…(TaskFlow's friendly 'page not found' page, from Chapter 18)
```

And while we’re testing with curl: `/projects/99`, which doesn’t exist. It’s a 404, with TaskFlow’s friendly page from Chapter 18, because Details returns `NotFound` when `FindWithTasksAsync` returns `null`. Every action that takes an id answers this way.

### TasksController: Delete and DeleteConfirmed

{{code 24/TaskFlow/Controllers/TasksController.cs 180-195}}

The two actions. The GET, `Delete`: find the task, 404 if it doesn’t exist, otherwise show the confirmation view, with the task. The POST, `DeleteConfirmed`. Same address, different method. In C#, two methods with the same name and the same parameters aren’t allowed, so the POST has a different name: `DeleteConfirmed`. The route attribute gives it the same address.

{{code 24/TaskFlow/Controllers/TasksController.cs 189-204}}

It finds the task first, to know its title for the message, then deletes it. If either fails, 404: never pretend something was deleted. Then it logs, sets a message naming what was deleted, and redirects to the list.

### Views/Tasks/Delete.cshtml: are you sure?

{{code 24/TaskFlow/Views/Tasks/Delete.cshtml 1-16}}

The confirmation view. The heading asks the question with the task’s title in it. Then a sentence saying whether the task is done, and that deleting can’t be undone. A form with `method="post"`, to `DeleteConfirmed`. The form tag helper adds the anti-forgery token for you. A red button with a clear label, “Yes, delete it”, and a way out, “No, keep it”, which goes back to the task. Clear words on both choices matter more than they seem: “OK” and “Cancel” are easy to click without reading.

### The task page: a Delete link

{{picture 24-116-0 | Screenshot of /tasks/5, Book dentist, with the new red button Delete next to Edit.}}

In the browser, the page of “Book dentist” now has a red-outlined Delete next to Edit. It’s a link to the confirmation page.

### Are you sure?

{{picture 24-117-0 | Screenshot of /tasks/5/delete: “Delete "Book dentist"?” “This task isn’t done yet. Deleting it can’t be undone.” The buttons are “Yes, delete it” and “No, keep it”.}}

The confirmation says that this task isn’t done yet, and that deleting it can’t be undone. The choices are “Yes, delete it” and “No, keep it”. I clicked yes.

### Deleted, with a message

{{picture 24-118-0 | Screenshot of My tasks after the delete, with the green message “Deleted "Book dentist".” The task is no longer in the list.}}

I was redirected to the list, with a message naming “Book dentist”. The task is gone from the list. Telling people exactly what was deleted helps them notice a mistake at once.

### Another option: don’t really delete

- **Hard delete (TaskFlow):** DELETE removes the row. Simple; gone for good (except from backups).
- **Soft delete:** a DeletedOn column is set instead. Every query skips those rows; “undo” and “bin” become possible.

TaskFlow really deletes: the row is gone, and only a backup could bring it back. That’s called a hard delete. Many apps choose a soft delete instead. Nothing is removed: a column like `DeletedOn` is filled in, and every query leaves out rows that have it. That makes an undo button, or a recycle bin, possible, and keeps a history. The cost: every query must remember the filter, and the data grows forever. EF Core has a feature for this, called global query filters, which you can read about in Microsoft’s documentation. For TaskFlow, the confirmation page is enough.

### The DELETE statement

```text
# Remove(task); SaveChangesAsync()
SQL> DELETE FROM "Tasks"
     WHERE "Id" = @p0 AND "Version" = @p1
     RETURNING 1;
     parameters: @p0='?' (DbType = Int32), @p1='?' (DbType = Int32)
```

And the SQL: `DELETE FROM Tasks WHERE Id = @p0 AND Version = @p1`. The id, as expected. The version is there because it’s a concurrency token, which you’ll understand fully in the case study: EF Core checks that the task hasn’t been changed since it was loaded, even when deleting.

### Guided exercise 4: deleting tasks and projects

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | Add DeleteAsync to ITaskRepository, and both repositories | `dotnet build`: succeeded |
| 2 | Add Delete (GET) and DeleteConfirmed (POST) to TasksController, and the Delete view | /tasks/4/delete: `Delete "…"?` |
| 3 | `curl -i -X POST localhost:5135/tasks/4/delete --data ''` | HTTP/1.1 400 Bad Request |
| 4 | Delete a task through the pages | `Deleted "…".` on the list |
| 5 | Add the project delete pages; try one with tasks | no button; an explanation |
| 6 | Two tabs: open an empty project’s delete page; add a task in the other tab; confirm | “… still has tasks …” |

Guided exercise four: deleting, done properly. Add `DeleteAsync` to the interface, and to both repositories. The compiler will remind you of the in-memory one. The two actions, and the confirmation view. Test the anti-forgery rule with curl. Use your app’s port. Delete a task through the pages, and check the message. Add the project delete pages, and try deleting a project that has tasks. And the two-tab test, which proves that the POST checks again. If your app deletes the project anyway, or crashes, the check in the POST is missing.

[Write it here and check it](practice.md#delete-project){ .btn }

### EfTaskRepository.DeleteAsync

{{code 24/TaskFlow/Services/EfTaskRepository.cs 94-104}}

The repository side of deleting a task. `FindAsync`, tracked. It returns `false` if there’s no such task. Otherwise `Remove`, which marks it deleted, then `SaveChangesAsync`, which sends the `DELETE`. The four states from the last chapter’s table: loaded as unchanged, marked deleted, then gone. You might ask: why not `ExecuteDeleteAsync`, one statement without loading? It would work. Loading first means the concurrency token is checked, and that the same pattern works for anything with rules, like the project’s check for tasks. For deleting one row at a time, the extra `SELECT` costs almost nothing.

### The in-memory repository keeps up

{{code 24/TaskFlow/Services/InMemoryTaskRepository.cs 70-85}}

And the in-memory repository, kept for Chapter 28’s tests, must follow the same interface. Its `UpdateAsync` checks the version itself, and returns `Conflict` if it doesn’t match, then increases it after saving.

{{code 24/TaskFlow/Services/InMemoryTaskRepository.cs 95-110}}

And `DeleteAsync` is one line: `RemoveAll`, where the id matches, which returns how many were removed. One means deleted. Two implementations, one behaviour: that’s what lets tests use the fast one, and trust the result.

## Deleting a project {: data-t="4085" }

### Deleting something that others depend on

> **A task can be deleted on its own. A project has tasks that point to it.**
>
> Deleting it raises a question the code must answer: what happens to them?

Deleting a task is simple, because nothing depends on a task. A project is different: tasks point to it, through their `ProjectId`. So deleting a project raises a question that the code, and the database, must answer: what happens to those tasks? Let’s look at the choices, and at how TaskFlow answers.

### What happens to the tasks? Three choices

| OnDelete | When the project is deleted | Good for |
| --- | --- | --- |
| Restrict (TaskFlow) | refused while it has tasks | data you mustn’t lose by accident |
| Cascade | its tasks are deleted too | parts that make no sense alone (order lines) |
| SetNull | its tasks stay, with ProjectId = NULL | optional links |

Deleting a project raises a question: what should happen to its tasks? The foreign key’s `OnDelete` setting decides, and there are three common choices. `Restrict`, which TaskFlow uses: deleting a project that still has tasks is refused. Nothing is lost by accident; the user has to decide about the tasks first. `Cascade`: the tasks are deleted along with the project. Right for things that make no sense on their own, like an order’s lines when the order is deleted. Dangerous for anything people care about: one click deletes many rows.

And `SetNull`: the project is deleted, and its tasks stay, with no project. Reasonable for optional links. For TaskFlow, I chose `Restrict`, because a project’s tasks are real work, and the person deleting the project should decide what happens to them.

### Restrict, in the database itself

```text
$ sqlite3 taskflow.db ".schema Tasks"   # the last lines
    CONSTRAINT "CK_Tasks_Priority" CHECK (Priority IN ('High', 'Medium', 'Low')),
    CONSTRAINT "FK_Tasks_Projects_ProjectId" FOREIGN KEY ("ProjectId") REFERENCES "Projects" ("Id") ON DELETE RESTRICT
```

Where does `Restrict` actually live? In the table’s definition, from the migration. The last constraint: `FOREIGN KEY` on `ProjectId`, which `REFERENCES` the `Id` in `Projects`, with `ON DELETE RESTRICT`. So even a tool like sqlite3, or a bug in a future version of TaskFlow, can’t delete a project that still has tasks, as long as foreign keys are switched on, which EF Core does for every connection, as you saw in the last chapter.

### After a delete, where should the visitor go?

| After… | TaskFlow goes to | Why |
| --- | --- | --- |
| creating a project | its new page | to see it, and add tasks |
| editing | the item’s page | to see the result |
| deleting | the list, with a message | the item’s page no longer exists |
| a refused delete | the delete page, with the reason | to understand what to do |

A small design question, which every CRUD section must answer: after each action, where should the visitor go? Here are TaskFlow’s choices. After creating: the new item’s page, so they see it, and can continue, for example by adding tasks. After editing: the item’s page, to see the result. After deleting: the list, with a message, because the item’s page doesn’t exist anymore. Redirecting to a deleted item’s page would show a 404. And after a refused delete: back to the delete page, which explains why. There’s no single right answer, but being consistent across the app helps people feel at home.

### Views/Projects/Delete.cshtml

{{code 24/TaskFlow/Views/Projects/Delete.cshtml 5-20}}

The project’s confirmation view has two forms of answer. First, an error message from `TempData`, if there is one: you’ll see when. If the project still has tasks, it explains why it can’t be deleted, how many tasks, and what to do, and offers only a way back. No delete button at all.

{{code 24/TaskFlow/Views/Projects/Delete.cshtml 13-28}}

Otherwise, the usual confirmation, with the form that sends the POST.

### A project with tasks can’t be deleted

{{picture 24-131-0 | Screenshot of /projects/1/delete: “This project still has 3 task(s). Move them to another project, or delete them, before deleting the project.” There is no delete button, only “Back to the project”.}}

The delete page of “Office move” says that this project still has three tasks, and that you must move or delete them first. And it offers only a link back. There are three tasks, because “Pack boxes” joined it a moment ago.

### ProjectsController: DeleteConfirmed checks again

{{code 24/TaskFlow/Controllers/ProjectsController.cs 118-133}}

But hiding the button isn’t enough. The POST must check again, because the situation can change between showing the page and clicking. `DeleteConfirmed` calls `DeleteAsync`, which refuses when the project has tasks. When the result is `HasTasks`: an error message in `TempData`, and a redirect back to the delete page, which shows it. Otherwise, the success message, and back to the list.

### An empty project: Team events

{{picture 24-133-0 | Screenshot of /projects/3/delete in the first tab: “Delete "Team events"?” “The project has no tasks. Deleting it can’t be undone.” The buttons are “Yes, delete it” and “No, keep it”.}}

Let’s test that second check for real. I created an empty project, “Team events”, and opened its delete page in one browser tab. It has no tasks, so it offers “Yes, delete it”. Then, in a second tab, before clicking anything in the first, I added a task to “Team events”: “Book a venue”. Now the first tab’s page is out of date. It still shows the delete button. Then I clicked it.

### Refused: the check on POST caught it

{{picture 24-134-0 | Screenshot after the POST in the first tab: a red box says “"Team events" still has tasks. Move them to another project, or delete them, first.”}}

Refused, with a message that “Team events” still has tasks. And the page, reloaded, now shows the one task, and no button. Without the check in the POST, the database’s `Restrict` rule would still have refused, but the visitor would have seen an error page instead of an explanation.

### After deleting its task: deleted

{{picture 24-135-0 | Screenshot of /projects with the green message “Deleted the project "Team events".” Office move and Quarterly report are left.}}

Finally, through the pages, I deleted “Book a venue”, then deleted “Team events”. A message confirmed it. The list is back to two projects.

### The project’s DELETE

```text
# Remove(project); SaveChangesAsync()
SQL> DELETE FROM "Projects"
     WHERE "Id" = @p0
     RETURNING 1;
     parameters: @p0='?' (DbType = Int32)
```

And its SQL: `DELETE FROM Projects WHERE Id = @p0`. Projects have no version column, so only the id.

### Deleting safely: the checklist

- **GET confirms, POST deletes:** with `[ValidateAntiForgeryToken]`; never a link that deletes.
- **Say what will happen:** name the item; “can’t be undone”; clear button words.
- **Check again on POST:** the page may be out of date; return a clear answer.
- **Missing? 404:** never a silent success; then a message naming what was deleted.

Here’s the checklist for any delete you build. A GET shows the confirmation, and only a POST, with the anti-forgery token, deletes. The confirmation names the item, says it can’t be undone, and uses clear words on the buttons. The POST checks the rules again, because pages go out of date. And if the item is already gone, a 404, never a pretend success. After a real delete, a message naming what was deleted. You’ll find that a generated delete page misses one of these, later in the chapter.

### Quick check

{{ask ch24-check}}

### Deleting: what to remember

- GET shows “are you sure?”; POST + token deletes.
- OnDelete decides what happens to children.
- Restrict + a friendly check = clear refusals.
- Check again in the POST; 404 if it’s gone.
- A message naming what was deleted.

Deleting, in five lines. A GET only asks; a POST, with the anti-forgery token, deletes. `OnDelete` decides what happens to the rows that point to the deleted one. `Restrict`, plus a friendly check, gives clear refusals instead of errors. The POST checks again, and answers 404 if the item is already gone. And a message, naming exactly what was deleted.
