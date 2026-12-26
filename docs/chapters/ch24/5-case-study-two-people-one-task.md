---
chapter: 24
lesson: 5
---

# Case study: two people, one task

### Case study: the change that vanished

**Two people edit the same task. Both see “Saved”. One change is gone.**

Time for this chapter’s case study. Imagine TaskFlow used by a small team. Two people open the same task’s edit page, at about the same time. Each changes something different, and each clicks save. Both see the green saved message. But afterwards, one of the changes has vanished. There’s no error and no warning anywhere. It’s called a lost update, and almost every CRUD app has it, until someone notices. Let’s reproduce it with last chapter’s TaskFlow, measure it in the SQL, then fix it.

### How I played two people

- **Two browser contexts:** Chromium, driven by a script: two separate windows, like two computers, each with its own cookies.
- **Exactly the same steps:** run once against Chapter 23’s TaskFlow, once against this chapter’s. Only the app changed.

A word on method, so you can trust the result. I played both people with Chromium, driven by a script, using two separate browser contexts. Each one is like a separate browser on a separate computer, with its own cookies. And I ran exactly the same steps twice: once against the last chapter’s TaskFlow, and once against this chapter’s. Only the app changed, so any difference in the result comes from the app. That’s how a fair before-and-after comparison works.

### The timeline

1. **A opens the edit form:** Call supplier, High.
2. **B opens the edit form:** Call supplier, High.
3. **A changes the priority to Low, and saves.** The database: Low.
4. **B types a new title, and saves.** B’s form still says High.
5. **Result:** the new title, and priority High.
6. **A’s change is lost,** and nobody was told.

Here’s the timeline, with two people, A and B. I played both, with two separate browser windows. A opens the edit form for call supplier: high priority. B opens the same form. Same values. A changes the priority to low, and saves. The database now says low. B, still looking at the old form, changes the title to call supplier about prices, and saves. But B’s form still contains high, in the priority field, because that’s what it showed when it was opened. The result: the new title, and priority high. A’s change has been overwritten, and neither A nor B was told.

### A changes the priority, and saves

{{picture 24-143-0 | Screenshot of window A, after saving in the old TaskFlow: “Saved "Call supplier".”, and the priority is Low.}}

Here it is for real, in Case Lost Update, an unchanged copy of the last chapter’s TaskFlow. Window A, after saving: saved call supplier. Priority: low. Everything looks right.

### A’s form, just before saving

{{picture 24-144-0 | Screenshot of window A before saving: the edit form of Call supplier, with the priority changed to Low.}}

Here’s window A’s form just before saving, so you can see the starting point: call supplier, priority changed to low, due the ninth of November. Window B had opened the same form a moment earlier, showing high.

### B, with an old form, changes the title

{{picture 24-145-0 | Screenshot of window B, opened before A saved: the title is now “Call supplier about prices”, and the priority still says High.}}

Window B, which was opened before A saved. B has typed the new title. Look at the priority field: high. That’s out of date, but B has no way to know.

### B saves: “Saved”... and priority is High again

{{picture 24-146-0 | Screenshot of window B after saving: “Saved "Call supplier about prices".”, and the priority is High again.}}

B saves. Saved call supplier about prices. And priority: high. Then I reloaded the task in window A: the same. A’s change to low is gone. A believes it was saved, because A saw the message.

### Measure: the two UPDATE statements

```text
# A saves
SQL> UPDATE "Tasks" SET "Priority" = @p0
     WHERE "Id" = @p1
     RETURNING 1;
     parameters: @p1='?' (DbType = Int32), @p0='?' (Size = 3)
# B saves
SQL> UPDATE "Tasks" SET "Priority" = @p0, "Title" = @p1
     WHERE "Id" = @p2
     RETURNING 1;
     parameters: @p2='?' (DbType = Int32), @p0='?' (Size = 4), @p1='?' (Size = 26)
```

The SQL tells us exactly what happened. A’s save: update Tasks, set Priority, where Id equals. Only the changed column, as EF Core promised. B’s save: set Priority, and Title, where Id equals. Why Priority? `UpdateAsync` loaded the task fresh from the database, with priority low, then copied B’s form onto it, including high. EF Core saw low become high: a change. So it sent it. Nothing in the where clause asks whether the task is still the way B saw it. The last save simply wins.

### Why B’s update contained Priority

{{picture 24-148-0 | A diagram. B’s form posts the title “…about prices” and the priority High. FindAsync(2) loads the task as it is now: Low. The form’s values are copied: Priority = High. EF compares: Low became High, so it changed. UPDATE … SET Priority, Title WHERE Id = 2. A’s Low is overwritten.}}

Let’s slow down B’s save, step by step, because it’s subtle. B’s form arrives, with the new title, and the old priority, high. `UpdateAsync` loads task two from the database, as it is now. A’s save already happened, so priority is low. It copies every form field onto the task. Priority becomes high again. EF Core compares with the values it loaded. Low became high: that’s a change. So the update sets priority and title, where Id is two. Nothing checks what B had seen.

And A’s change is gone. Every step did exactly what it was written to do. The bug is in what’s missing: knowing which version of the task the form was based on.

### Two ways to stop it

| Pessimistic: lock it | Optimistic: check on save |
| --- | --- |
| “B can’t edit while A has the form open” | “save only if nobody saved since you looked” |
| needs a lock, and someone to release it | a Version number on each row |
| what if A goes to lunch? | `UPDATE … WHERE Id = @id AND Version = @v` |
| rarely used for web forms | 0 rows changed: tell the user |

Web apps usually choose optimistic concurrency: conflicts are rare, and handled when they happen.

There are two classic solutions. Pessimistic: lock the task while someone edits it. But on the web, people open a form and walk away, or close the tab. Who releases the lock? It’s rarely used for web forms. Optimistic: let everyone edit, but when saving, check that nobody has saved since you looked. Each row gets a version number. The update says: where Id is this, and Version is the one I saw. If someone else saved first, the version has moved on, the update changes zero rows, and we can tell the user. It’s called optimistic, because it assumes conflicts are rare, and deals with them when they happen. That’s the usual choice for web apps, and it’s what we’ll build.

## The fix: a version number {: data-t="4892" }

### The fix, in five small pieces

| Where | What |
| --- | --- |
| TaskItem | `public int Version { get; set; }` |
| TaskFlowDbContext | `Property(t => t.Version).IsConcurrencyToken()` |
| TaskInput + Edit view | the version the form was shown with, in a hidden field |
| EfTaskRepository.UpdateAsync | check it, increase it, catch DbUpdateConcurrencyException |
| TasksController.Edit | on Conflict: explain, show the saved values, let them decide |

The fix has five small pieces, and you’ve already seen two of them. A Version property on task item, and the migration, Add Task Version, which gave every existing task version zero. In the context: `IsConcurrencyToken`. That tells EF Core to add the version to the where clause of every update and delete for tasks. That’s why the delete statement had it. Then the form must remember which version it showed: a hidden field. The repository uses it when saving. And the controller tells the user what happened. Let’s see the last three.

### Views/Tasks/Edit.cshtml: the hidden version

{{code 24/TaskFlow/Views/Tasks/Edit.cshtml 10-25}}

In the edit view, inside the form: an input for Version, of type hidden. The visitor doesn’t see it, but it goes back with the form. Task Input got a Version property, and `TaskInput.From` copies the task’s version into it when the form is first shown. Above the form, a yellow box, shown only after a conflict, with the values saved now. You’ll see it in action.

### Editing, as a conversation, with the version

{{picture 24-152-0 | A diagram. GET /tasks/2/edit gives the form, with Version 1 hidden. POST sends the values, and Version 1. UPDATE … AND Version = 1 sets Version = 2. If one row matched, it’s saved: 302 to /tasks/2. If 0 rows matched, it’s a conflict: 200, the form with a warning and the current version. Saving again is then a deliberate choice.}}

Here’s editing as a conversation, now with the version in it. The GET sends the form, with the task’s current version in the hidden field. The POST sends the values back, with that version. The update includes, and `Version = 1`, and sets the next version. If one row changed: saved, and the usual redirect with a message. If zero rows changed: the form again, with the warning, the saved values, and the hidden version updated to the current one. From there, saving again is a deliberate choice, made with full information.

### EfTaskRepository.UpdateAsync, with the check

{{code 24/TaskFlow/Services/EfTaskRepository.cs 65-80}}

The repository. As before, find the task, tracked. Then the key line: `_db.Entry`, task, `.Property` Version, `.OriginalValue`, equals the version from the form. EF Core keeps an original value for every tracked property, to compare when saving. We replace it with the version the visitor saw, so the update’s where clause uses that. Then copy the form’s values, as before, and set the version to the next number. Save, in a try. If the update changed zero rows, because the version in the database is no longer the one the visitor saw, EF Core throws a `DbUpdateConcurrencyException`. We catch it, and return Conflict. Nothing was written.

### TasksController.Edit: telling the user

{{code 24/TaskFlow/Controllers/TasksController.cs 144-159}}

And the controller. When the result is Conflict: load the task as it is now, log a warning, and add a model error with no field name, so it appears in the summary at the top. It says what happened, that nothing was saved, and what to do. Then it updates the hidden version to the current one, so that saving again is a deliberate decision to replace the saved values. `ModelState.Remove` is needed first: otherwise the form would redisplay the old posted value, as you learned in Chapter 19.

And it passes the current task to the view, for the yellow box. The visitor’s typed values stay in the form: their work isn’t thrown away.

### Quick check

{{ask ch24-version}}

### The same steps, with the fix: A saves

{{picture 24-156-0 | Screenshot of window A in the new TaskFlow: “Saved "Call supplier".”, priority Low, project Office move.}}

Now the same experiment with this chapter’s TaskFlow. Both windows open the edit form. A changes the priority to low, and saves. Saved call supplier: low.

### B’s form, out of date, about to save

{{picture 24-157-0 | Screenshot of window B before saving: the title “Call supplier about prices”, and the priority still High.}}

Window B, just before saving, exactly as in the first experiment: the new title, and priority still showing high. Only one thing differs, and it’s invisible: the hidden version field holds the version B’s form was opened with.

### B saves with an old form: stopped, and told

{{picture 24-158-0 | Screenshot of window B after clicking Save. A red box: “Someone else saved this task while you were editing it. Your changes were not saved. Check the saved values below, then save again to replace them with yours.” A yellow box: “Saved now: "Call supplier", Low priority, due 9 Nov 2026, project: Office move.” The typed values are still in the form.}}

B changes the title and saves. This time: someone else saved this task while you were editing it. Your changes were not saved. Check the saved values below, then save again to replace them with yours. The yellow box: saved now, call supplier, low priority, due the ninth of November, project Office move. B’s form still has the new title B typed. B can now see that the priority was changed by someone, and decide.

### The SQL: the version in the WHERE clause

```text
# A saves (form shown with Version 1)
SQL> UPDATE "Tasks" SET "Priority" = @p0, "Version" = @p1
     WHERE "Id" = @p2 AND "Version" = @p3
     RETURNING 1;
     parameters: @p2='?' (DbType = Int32), @p0='?' (Size = 3), @p1='?' (DbType = Int32),
       @p3='?' (DbType = Int32)
# B saves (form shown with Version 1, now out of date)
SQL> UPDATE "Tasks" SET "Priority" = @p0, "Title" = @p1, "Version" = @p2
     WHERE "Id" = @p3 AND "Version" = @p4
     RETURNING 1;
     parameters: @p3='?' (DbType = Int32), @p0='?' (Size = 4), @p1='?' (Size = 26), @p2='?'
       (DbType = Int32), @p4='?' (DbType = Int32)
```

A’s update: set priority, and version, where Id equals, and Version equals. The version matched, so one row was changed, and the version moved on. B’s update: the same shape, with B’s old version in the where clause. It no longer matches, so zero rows were changed. EF Core noticed, through returning one, which returned nothing, and threw the concurrency exception. The repository returned Conflict.

```text
# …and the log
Edit conflict on task 2
```

And our warning in the log: edit conflict on task two. Useful to know how often this happens.

### How does EF Core know that 0 rows changed?

- **UPDATE … RETURNING 1:** SQLite returns one row (the number 1) for each row it updated.
- **Expected 1, got 0:** EF Core counts them. Fewer than expected gives a DbUpdateConcurrencyException, and nothing is saved.

A detail you may have noticed: every update and delete ends with returning one. How does that help? Returning one asks SQLite to send back a row, containing just the number one, for each row the statement actually changed. EF Core expected one row back, because it was updating one task. When none comes back, it knows the where clause matched nothing: the version had moved on. It throws the concurrency exception, and, because Save Changes is a transaction, nothing from that save is kept.

### B decides: keeps A’s priority, adds the title

{{picture 24-162-0 | Screenshot of window B, after choosing Low and saving again: “Call supplier about prices” with priority Low. Both changes are kept.}}

B saw that someone had chosen low, agreed, chose low in the form, and saved again. Saved call supplier about prices, with low priority. Both people’s changes are kept.

### The deliberate second save

```text
# B saves again (now with the current Version)
SQL> UPDATE "Tasks" SET "Title" = @p0, "Version" = @p1
     WHERE "Id" = @p2 AND "Version" = @p3
     RETURNING 1;
     parameters: @p2='?' (DbType = Int32), @p0='?' (Size = 26), @p1='?' (DbType = Int32),
       @p3='?' (DbType = Int32)
```

The final update: set title, and version, where the version is the current one. Only the title changed, because B chose the same priority as A. It matched, and was saved. If B had kept high, it would have saved high: that’s allowed, because B saw the conflict and chose. What we prevented is changes being lost without anybody knowing.

### What the database saw: task 2, step by step

| Step | Version in the form | Version in the database | Result |
| --- | --- | --- | --- |
| Both open the edit form | 1 (both) | 1 | – |
| A saves (priority Low) | 1 | 1 → 2 | 1 row: saved |
| B saves (new title) | 1 | 2 | 0 rows: Conflict |
| B saves again, from the conflict page | 2 | 2 → 3 | 1 row: saved |

Here’s the whole story, as the version numbers saw it. Task two started at version one, because it had been edited once earlier in the run. Both forms are opened, both with version one. A saves. The form’s version matches the database’s, so the update changes one row, and the version becomes two. B saves, still with version one. The database says two. Zero rows: conflict. B saves again from the conflict page, whose hidden field now says two.

It matches, and the version becomes three. Every successful save moves it on by one, so a form can only save over the exact version it was based on.

### Guided exercise 5: the two-window test

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | Run your TaskFlow; open /tasks/2/edit in two browser windows | the same form, twice |
| 2 | Window A: change the priority, Save | “Saved …” |
| 3 | Window B: change the title, Save | the conflict message and the yellow box |
| 4 | Window B: choose what to keep, Save again | “Saved …” with both changes |
| 5 | Watch the console | `UPDATE … WHERE … AND "Version" = @p…`; “Edit conflict on task 2” |
| 6 | Try it in CaseLostUpdate (port 5421) | A’s change silently lost |

Guided exercise five: the two-window test, which you should run on every edit page you build from now on. Open the same task’s edit page in two windows. Two separate browser windows work, or one normal and one private window. In window A, change the priority, and save. In window B, change the title, and save. You should get the conflict message, and the saved values in yellow. In window B, decide what to keep, and save again. Read the console: the version in the where clause, and the warning. And run the same test on `CaseLostUpdate`, to see the lost update happen with your own eyes.

[Write it here and check it](practice.md#lost-update){ .btn }

### Every change moves the version on

{{code 24/TaskFlow/Services/EfTaskRepository.cs 84-91}}

One more detail. `MarkDoneAsync` uses Execute Update, which bypasses change tracking, so it must increase the version itself: set done to true, and version to version plus one. Otherwise, someone with an edit form open could save, and quietly set done back to false, because their form had an old copy. Every code path that changes a task must move its version on.

### The lessons

- **“Saved” isn’t proof:** two successful saves can still lose data. Test with two windows.
- **A version per row:** IsConcurrencyToken + a hidden field: `UPDATE … AND Version = @v`.
- **Tell, don’t overwrite:** on a conflict, keep their input, show what’s saved, let them decide.

Three lessons. First: a saved message isn’t proof that nothing was lost. Lost updates are silent. Test your edit pages with two windows, as we did. Second: a version per row, as a concurrency token, plus a hidden field, makes the database check for you, with a single extra condition in the update. And third: when a conflict happens, don’t overwrite, and don’t throw away the visitor’s work either. Keep their input, show what’s saved now, and let them decide.

### What about projects?

- **Tasks, version checked:** edited often, by different people; several fields.
- **Projects, no version (yet):** a name and a description, rarely edited. The same technique if needed: Version + IsConcurrencyToken + hidden field.

You may wonder: projects can be edited too. Why don’t they have a version? It’s a judgement call. Tasks are edited often, possibly by different people, and have several fields, so a silent loss is likely and costly. Projects have a name and a description, and are rarely edited. A lost update is possible, but unlikely, and easy to notice. If it starts to matter, the same five pieces apply: a version property, is concurrency token, a hidden field, the check in the repository, and the conflict message. Good engineering isn’t adding every protection everywhere; it’s knowing which risks matter for your app, and why.

### The case study: what to remember

- A lost update: two saves, one change silently gone.
- The cause: nothing checks what the form was based on.
- The fix: Version as a concurrency token.
- The UPDATE adds: `AND Version = @v`.
- 0 rows: explain, keep their input, let them decide.

The case study, in five lines. A lost update: two successful saves, and one change silently gone. The cause: nothing checks which version the form was based on. The fix: a version column, marked as a concurrency token, carried in a hidden field. EF Core adds the version to the update’s where clause. Zero rows changed means a conflict: explain it, keep the visitor’s input, and let them decide.

### Lost updates aren’t only a TaskFlow problem

- **Shared documents:** two people edit the same page; the last save wins.
- **Stock levels:** two orders both read “1 left”, both sell it.
- **Settings pages:** two admins change different settings on one form.

Once you know the pattern, you’ll recognise lost updates in many places. Shared documents and wiki pages: two people edit the same page, and the last save wins. That’s why many wikis show an edit conflict page, very like ours. Stock levels in a shop: two customers’ orders both read one left, and both sell it. The same version check, or an update that subtracts in the database, prevents it. And settings pages, where two administrators change different settings on the same form. Whenever a form shows data that someone else could change before it’s saved, ask yourself: what happens if they do?

{{sim versions}}
