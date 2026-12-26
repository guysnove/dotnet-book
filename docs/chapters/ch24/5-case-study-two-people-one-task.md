---
chapter: 24
lesson: 5
---

# Case study: two people, one task

### Case study: the change that vanished

{{picture 24-140-0 | Case study: the change that vanished. Two people edit the same task. Both see "Saved". One change is gone.}}

Time for this chapter’s case study. Imagine TaskFlow used by a small team. Two people open the same task’s edit page, at about the same time. Each changes something different, and each clicks save. Both see the green saved message. But afterwards, one of the changes has vanished. There’s no error and no warning anywhere. It’s called a lost update, and almost every CRUD app has it, until someone notices. Let’s reproduce it with last chapter’s TaskFlow, measure it in the SQL, then fix it.

### How I played two people

{{picture 24-141-0 | How I played two people. Screenshot. Two browser contexts Exactly the same steps; Chromium, driven by a script: two separate run once against Chapter 23's TaskFlow, windows, like two computers, each with its once against this chapter's: only the app own cookies changed}}

A word on method, so you can trust the result. I played both people with Chromium, driven by a script, using two separate browser contexts. Each one is like a separate browser on a separate computer, with its own cookies. And I ran exactly the same steps twice: once against the last chapter’s TaskFlow, and once against this chapter’s. Only the app changed, so any difference in the result comes from the app. That’s how a fair before-and-after comparison works.

### The timeline

{{picture 24-142-0 | The timeline. A opens the edit form A: priority > Low, Save Call supplier, High the database: Low; A's change is lost B: new title, Save and nobody was told B's form still says High}}

Here’s the timeline, with two people, A and B. I played both, with two separate browser windows. A opens the edit form for call supplier: high priority. B opens the same form. Same values. A changes the priority to low, and saves. The database now says low. B, still looking at the old form, changes the title to call supplier about prices, and saves. But B’s form still contains high, in the priority field, because that’s what it showed when it was opened. The result: the new title, and priority high. A’s change has been overwritten, and neither A nor B was told.

### A changes the priority, and saves

{{picture 24-143-0 | A changes the priority, and saves. Screenshot. Chromium CaseLostUpdate (Chapter 23's TaskFlow) window A; TaskFlow (dev) Home My tasks About 1overdue task - due in the next 2 days; Call supplier; Saved "Call supplier". Priority Low; Due Monday 9 November 2026 Status To do; Notes; Added Sun 8 Nov 2026; Back to my tasks; 2026 - TaskFlow - Privacy - Chapter 23 (case study copy)}}

Here it is for real, in Case Lost Update, an unchanged copy of the last chapter’s TaskFlow. Window A, after saving: saved call supplier. Priority: low. Everything looks right.

### A’s form, just before saving

{{picture 24-144-0 | A’s form, just before saving. Screenshot. Chromium window A; TaskFlow (dev) Home My tasks About overdue task 1 due in the next 2 days; Edit task; Title Call supplier Priority Low; Due date (optional); 11/09/2026 6; Notes (optional)}}

Here’s window A’s form just before saving, so you can see the starting point: call supplier, priority changed to low, due the ninth of November. Window B had opened the same form a moment earlier, showing high.

### B, with an old form, changes the title

{{picture 24-145-0 | B, with an old form, changes the title. Screenshot. Chromium - window B, opened before A saved; TaskFlow (dev) Home My tasks About task 1 due in the next 2 days; Edit task; Priority; High; Due date (optional); 11/09/2026 6; Notes (optional)}}

Window B, which was opened before A saved. B has typed the new title. Look at the priority field: high. That’s out of date, but B has no way to know.

### B saves: “Saved”... and priority is High again

{{picture 24-146-0 | B saves: “Saved”... and priority is High again. Screenshot. Chromium - window B, after saving; TaskFlow (dev) Home My tasks About 1overdue task - due in the next 2 days; Call supplier about prices; Saved "Call supplier about prices". Priority; Due Monday 9 November 2026 Status To do; Notes; Added Sun 8 Nov 2026; Back to my tasks; 2026 - TaskFlow - Privacy - Chapter 23 (case study copy)}}

B saves. Saved call supplier about prices. And priority: high. Then I reloaded the task in window A: the same. A’s change to low is gone. A believes it was saved, because A saw the message.

### Measure: the two UPDATE statements

{{picture 24-147-0 | Measure: the two UPDATE statements. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - CaseLostUpdate's console; $ # A saves; SQL> UPDATE "Tasks" SET "Priority" = @p0; WHERE "Id" = @p1; RETURNING 1; parameters: @p1='?' (DbType = Int32), @p0='?' (Size = 3); $ saves; SQL> UPDATE "Tasks" SET "Priority" = @p0, "Title" = @p1; WHERE "Id" = @p2; RETURNING 1; parameters: @p2='?' (DbType = Int32), @p0='?' (Size = 4), @p1='?' (Size = 26)}}

The SQL tells us exactly what happened. A’s save: update Tasks, set Priority, where Id equals. Only the changed column, as EF Core promised. B’s save: set Priority, and Title, where Id equals. Why Priority? `UpdateAsync` loaded the task fresh from the database, with priority low, then copied B’s form onto it, including high. EF Core saw low become high: a change. So it sent it. Nothing in the where clause asks whether the task is still the way B saw it. The last save simply wins.

### Why B’s update contained Priority

{{picture 24-148-0 | Why B’s update contained Priority. B's form posts FindAsync(2) copy the form Title: ...about prices - Priority: High loads the task as it is now: Low Priority = High, Title =; UPDATE SET Priority, Title EF compares WHERE Id = 2 Low High: changed!}}

Let’s slow down B’s save, step by step, because it’s subtle. B’s form arrives, with the new title, and the old priority, high. `UpdateAsync` loads task two from the database, as it is now. A’s save already happened, so priority is low. It copies every form field onto the task. Priority becomes high again. EF Core compares with the values it loaded. Low became high: that’s a change. So the update sets priority and title, where Id is two. Nothing checks what B had seen.

And A’s change is gone. Every step did exactly what it was written to do. The bug is in what’s missing: knowing which version of the task the form was based on.

### Two ways to stop it

{{picture 24-149-0 | Two ways to stop it. Pessimistic: lock it; "B can't edit while A has the form open"; needs a lock, and someone to release it what if A goes to lunch? rarely used for web forms; Optimistic: check on save; "save only if nobody saved since you looked"; a Version number on each row UPDATE WHERE Id = @id AND Version = @v; changed tell the user; Web apps usually choose optimistic concurrency: conflicts are rare, and handled when they happen.}}

There are two classic solutions. Pessimistic: lock the task while someone edits it. But on the web, people open a form and walk away, or close the tab. Who releases the lock? It’s rarely used for web forms. Optimistic: let everyone edit, but when saving, check that nobody has saved since you looked. Each row gets a version number. The update says: where Id is this, and Version is the one I saw. If someone else saved first, the version has moved on, the update changes zero rows, and we can tell the user. It’s called optimistic, because it assumes conflicts are rare, and deals with them when they happen. That’s the usual choice for web apps, and it’s what we’ll build.

## The fix: a version number {: data-t="4892" }

### The fix, in five small pieces

{{picture 24-150-0 | The fix, in five small pieces. Taskitem; TaskFlowDbContext; + Edit view; EfTaskRepository.UpdateAsync; TasksController.Edit; public int Version get; set; Property(t > t.Version).IsConcurrencyToken(); the version the form was shown with, in a hidden field; check it, increase it, catch; on Conflict: explain, show the saved values, let them decide}}

The fix has five small pieces, and you’ve already seen two of them. A Version property on task item, and the migration, Add Task Version, which gave every existing task version zero. In the context: `IsConcurrencyToken`. That tells EF Core to add the version to the where clause of every update and delete for tasks. That’s why the delete statement had it. Then the form must remember which version it showed: a hidden field. The repository uses it when saving. And the controller tells the user what happened. Let’s see the last three.

### Views/Tasks/Edit.cshtml: the hidden version

{{code 24/TaskFlow/Views/Tasks/Edit.cshtml 10-25}}

In the edit view, inside the form: an input for Version, of type hidden. The visitor doesn’t see it, but it goes back with the form. Task Input got a Version property, and `TaskInput.From` copies the task’s version into it when the form is first shown. Above the form, a yellow box, shown only after a conflict, with the values saved now. You’ll see it in action.

### Editing, as a conversation, with the version

{{picture 24-152-0 | Editing, as a conversation, with the version. GET /tasks/2/edit POST /tasks/2/edit UPDATE AND Version = 1 the form, with Version 1 hidden the values, and Version 1 SET Version = 2; no mat; Save again 0 rows: conflict a deliberate choice 200: the form, the warning, Version = current; matched; 1row: saved; 302 to /tasks/2, 'Saved}}

Here’s editing as a conversation, now with the version in it. The GET sends the form, with the task’s current version in the hidden field. The POST sends the values back, with that version. The update includes, and `Version = 1`, and sets the next version. If one row changed: saved, and the usual redirect with a message. If zero rows changed: the form again, with the warning, the saved values, and the hidden version updated to the current one. From there, saving again is a deliberate choice, made with full information.

### EfTaskRepository.UpdateAsync, with the check

{{code 24/TaskFlow/Services/EfTaskRepository.cs 65-80}}

The repository. As before, find the task, tracked. Then the key line: `_db.Entry`, task, `.Property` Version, `.OriginalValue`, equals the version from the form. EF Core keeps an original value for every tracked property, to compare when saving. We replace it with the version the visitor saw, so the update’s where clause uses that. Then copy the form’s values, as before, and set the version to the next number. Save, in a try. If the update changed zero rows, because the version in the database is no longer the one the visitor saw, EF Core throws a `DbUpdateConcurrencyException`. We catch it, and return Conflict. Nothing was written.

### TasksController.Edit: telling the user

{{code 24/TaskFlow/Controllers/TasksController.cs 144-159}}

{{picture 24-154-1 | Question: Why does the controller call ModelState.Remove("Version") before setting input. Version? A) To delete the task's version. B) Otherwise the form would show the old, posted Version. C) To skip validation. D) It's required by EF Core.}}

And the controller. When the result is Conflict: load the task as it is now, log a warning, and add a model error with no field name, so it appears in the summary at the top. It says what happened, that nothing was saved, and what to do. Then it updates the hidden version to the current one, so that saving again is a deliberate decision to replace the saved values. `ModelState.Remove` is needed first: otherwise the form would redisplay the old posted value, as you learned in Chapter 19.

And it passes the current task to the view, for the yellow box. The visitor’s typed values stay in the form: their work isn’t thrown away.

### CHECKPOINT - PAUSE AND THINK

{{picture 24-155-0 | Question: Why does the controller call ModelState.Remove("Version") before setting input. Version? A) To delete the task's version. B) Otherwise the form would show the old, posted Version. C) To skip validation. D) It's required by EF Core. Note: Tag helpers prefer the posted value in ModelState over the model's property (Chapter 19).}}

Checkpoint. Why does the conflict code remove Version from `ModelState` before changing it?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Because when a form is shown again after a POST, the tag helpers use the posted values in `ModelState` first. Without the remove, the hidden field would still hold the old version, and the next save would conflict again, forever.

{{picture 24-156-0 | The same steps, with the fix: A saves. Screenshot. Chromium TaskFlow (Chapter 24) - window A; TaskFlow (dev) Home My tasks Projects About No overdue tasks in the next 2 days; Call supplier; Saved "Call supplier". Priority Low; Due Monday 9 November 2026 Status To do; Project Office move; Notes; Added before this was recorded; Back to my tasks; 2026 - TaskFlow - Privacy - Chapter 24}}

Now the same experiment with this chapter’s TaskFlow. Both windows open the edit form. A changes the priority to low, and saves. Saved call supplier: low.

</details>

### B’s form, out of date, about to save

{{picture 24-157-0 | B’s form, out of date, about to save. Screenshot. Chromium window B, before saving; TaskFlow (dev) Home My tasks Projects About No overdue tasks in the next 2 days; Edit task; Title; Call supplier about prices Priority; High Due date (optional); 11/09/2026; Project (optional); Office move; Notes (optional)}}

Window B, just before saving, exactly as in the first experiment: the new title, and priority still showing high. Only one thing differs, and it’s invisible: the hidden version field holds the version B’s form was opened with.

### B saves with an old form: stopped, and told

{{picture 24-158-0 | B saves with an old form: stopped, and told. Screenshot. localhd; Chromium window B, after clicking Save; TaskFlow (dev) Home My tasks Projects About No overdue tasks in the next 2 days; Edit task; Someone else saved this task while you were editing it. Your changes were not saved. Check the saved values below, then save again to replace them with yours. Saved now: "Call supplier", Low priority, due 9 Nov 2026, project: Office move. Title; Call supplier about prices Priority; High Due date (optional); 11/09/2026 0}}

B changes the title and saves. This time: someone else saved this task while you were editing it. Your changes were not saved. Check the saved values below, then save again to replace them with yours. The yellow box: saved now, call supplier, low priority, due the ninth of November, project Office move. B’s form still has the new title B typed. B can now see that the priority was changed by someone, and decide.

### The SQL: the version in the WHERE clause

{{picture 24-159-0 | The SQL: the version in the WHERE clause. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow's console; $ A saves (form shown with Version 1); SQL> UPDATE "Tasks" SET "Priority" = @p0, "Version" = @p1; WHERE "Id" = @p2 AND "Version" = @p3; RETURNING 1; parameters: @p2='?' (DbType = Int32), @p0='?' (Size = 4), @p1='?' (Size = 26); @p3='?' (DbType = Int32); $ saves (form shown with Version 1, now out of date); SQL> UPDATE "Tasks" SET "Priority" = @p0, "Title" = @p1, "Version" = @p2; WHERE "Id" = @p3 AND "Version" = @p4; RETURNING 1 … The picture shows more.}}

A’s update: set priority, and version, where Id equals, and Version equals. The version matched, so one row was changed, and the version moved on. B’s update: the same shape, with B’s old version in the where clause. It no longer matches, so zero rows were changed. EF Core noticed, through returning one, which returned nothing, and threw the concurrency exception. The repository returned Conflict.

{{picture 24-160-0 | The SQL: the version in the WHERE clause. Real output - NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow's console; # the log; Edit conflict on task 2}}

And our warning in the log: edit conflict on task two. Useful to know how often this happens.

### How does EF Core know that 0 rows changed?

{{picture 24-161-0 | How does EF Core know that 0 rows changed? UPDATE RETURNING 1 Expected 1, got; EF Core counts them; fewer than expected DbUpdateConcurrencyException; nothing is saved; SQLite returns one row (the number 1) for each row it updated}}

A detail you may have noticed: every update and delete ends with returning one. How does that help? Returning one asks SQLite to send back a row, containing just the number one, for each row the statement actually changed. EF Core expected one row back, because it was updating one task. When none comes back, it knows the where clause matched nothing: the version had moved on. It throws the concurrency exception, and, because Save Changes is a transaction, nothing from that save is kept.

### B decides: keeps A’s priority, adds the title

{{picture 24-162-0 | B decides: keeps A’s priority, adds the title. Screenshot. Chromium - window B, after choosing Low and saving again; TaskFlow (dev) Home My tasks Projects About No overdue tasks in the next 2 days; Call supplier about prices; Saved "Call supplier about prices". Priority Low; Due Monday 9 November 2026 Status To do; Project Office move; Notes; Added before this was recorded; Back to my tasks; 2026 - TaskFlow - Privacy - Chapter 24}}

B saw that someone had chosen low, agreed, chose low in the form, and saved again. Saved call supplier about prices, with low priority. Both people’s changes are kept.

### The deliberate second save

{{picture 24-163-0 | The deliberate second save. Real output .NET SDK 10.0.114 EF Core 10.0.14 - TaskFlow's console; $ saves again (now with the current Version); SQL> UPDATE "Tasks" SET "Title" = @p0, "Version" = @p1; WHERE "Id" = @p2 AND "Version" = @p3; RETURNING 1; parameters: @p2='?' (DbType = Int32), (Size = 26), (DbType = Int32), @p3='?' (DbType = Int32)}}

The final update: set title, and version, where the version is the current one. Only the title changed, because B chose the same priority as A. It matched, and was saved. If B had kept high, it would have saved high: that’s allowed, because B saw the conflict and chose. What we prevented is changes being lost without anybody knowing.

### What the database saw: task 2, step by step

{{picture 24-164-0 | What the database saw: task 2, step by step. Step Version in the form database Result; Both open the edit form 1 (both) 1 A saves (priority Low) 1 1>2 1 row: saved B saves (new title) 1 2 rows: Conflict; B saves again, from the; 2 273 1 row: saved conflict page}}

Here’s the whole story, as the version numbers saw it. Task two started at version one, because it had been edited once earlier in the run. Both forms are opened, both with version one. A saves. The form’s version matches the database’s, so the update changes one row, and the version becomes two. B saves, still with version one. The database says two. Zero rows: conflict. B saves again from the conflict page, whose hidden field now says two.

It matches, and the version becomes three. Every successful save moves it on by one, so a form can only save over the exact version it was based on.

### Guided exercise 5: the two-window test

{{picture 24-165-0 | Guided exercise 5: the two-window test. Step Do this You should see; 1 TaskFlow; open /tasks/2/edit in two browser the same form, twice; 2 Window A: change the priority, Save 'Saved; 3 Window B: change the title, Save me conflict message and the yellow 4 Window B: choose what to keep, Save again 'Saved with both changes; 5 Watch the console UPDATE WHERE AND "Version"; = @p...; conflict on task 2'; 6 Try it in CaseLostUpdate (port 5421) A's change silently lost}}

Guided exercise five: the two-window test, which you should run on every edit page you build from now on. Open the same task’s edit page in two windows. Two separate browser windows work, or one normal and one private window. In window A, change the priority, and save. In window B, change the title, and save. You should get the conflict message, and the saved values in yellow. In window B, decide what to keep, and save again. Read the console: the version in the where clause, and the warning. And run the same test on `CaseLostUpdate`, to see the lost update happen with your own eyes.

### Every change moves the version on

{{code 24/TaskFlow/Services/EfTaskRepository.cs 84-91}}

One more detail. `MarkDoneAsync` uses Execute Update, which bypasses change tracking, so it must increase the version itself: set done to true, and version to version plus one. Otherwise, someone with an edit form open could save, and quietly set done back to false, because their form had an old copy. Every code path that changes a task must move its version on.

### The lessons

{{picture 24-167-0 | The lessons. "Saved" isn't proof A version per row Tell, don't overwrite; Two successful saves can IsConcurrencyToken + a On keep their still lose data. Test with hidden field: UPDATE input, show what's saved, two windows. AND Version = @v let them decide.}}

Three lessons. First: a saved message isn’t proof that nothing was lost. Lost updates are silent. Test your edit pages with two windows, as we did. Second: a version per row, as a concurrency token, plus a hidden field, makes the database check for you, with a single extra condition in the update. And third: when a conflict happens, don’t overwrite, and don’t throw away the visitor’s work either. Keep their input, show what’s saved now, and let them decide.

### What about projects?

{{picture 24-168-0 | What about projects? Tasks: version checked Projects: no version (yet); and a description, rarely edited. Same technique if needed: Version + IsConcurrencyToken + hidden field; edited often, by different people; several fields}}

You may wonder: projects can be edited too. Why don’t they have a version? It’s a judgement call. Tasks are edited often, possibly by different people, and have several fields, so a silent loss is likely and costly. Projects have a name and a description, and are rarely edited. A lost update is possible, but unlikely, and easy to notice. If it starts to matter, the same five pieces apply: a version property, is concurrency token, a hidden field, the check in the repository, and the conflict message. Good engineering isn’t adding every protection everywhere; it’s knowing which risks matter for your app, and why.

### The case study: what to remember

{{picture 24-169-0 | The case study: what to remember. A lost update: two saves, one change silently gone; The cause: nothing checks what the form was based on The fix: Version as a concurrency token; The UPDATE adds: AND Version = @v; rows explain, keep their input, let them decide}}

The case study, in five lines. A lost update: two successful saves, and one change silently gone. The cause: nothing checks which version the form was based on. The fix: a version column, marked as a concurrency token, carried in a hidden field. EF Core adds the version to the update’s where clause. Zero rows changed means a conflict: explain it, keep the visitor’s input, and let them decide.

### Lost updates aren’t only a TaskFlow problem

{{picture 24-170-0 | Lost updates aren’t only a TaskFlow problem. Shared documents Stock levels Settings pages; two admins change different settings on one form; two people edit the same two orders both read '1 page; the last save wins left', both sell it}}

Once you know the pattern, you’ll recognise lost updates in many places. Shared documents and wiki pages: two people edit the same page, and the last save wins. That’s why many wikis show an edit conflict page, very like ours. Stock levels in a shop: two customers’ orders both read one left, and both sell it. The same version check, or an update that subtracts in the database, prevents it. And settings pages, where two administrators change different settings on the same form. Whenever a form shows data that someone else could change before it’s saved, ask yourself: what happens if they do?

{{sim versions}}

