---
chapter: 24
---

# Quiz and summary for chapter 24

## Quiz

{{quiz}}

## What to remember

### What you learned in this chapter

{{picture 24-221-0 | What you learned in this chapter. CRUD: five pages, eight actions; GET shows, POST changes; A related entity: Project, a foreign key, Include, OnDelete(Restrict) Rules that need data: ModelState errors + a unique index (NOCASE) Deleting safely: confirm, POST, check again, 404, a message Optimistic concurrency: a version token stops lost updates Migrations on SQLite can rebuild tables, and fail halfway; Scaffolding writes a first draft; review it like any code}}

Let’s sum up. A CRUD section has five pages, and eight actions. GET requests show things; POST requests change them. You added a related entity, with a foreign key, loaded it with Include, and chose what happens on delete. Rules that need data become model errors, with the database’s unique index as the real guarantee, and a collation that ignores capitals. Deleting safely: confirm, delete only on POST, check again, 404 when it’s missing, and a clear message. Optimistic concurrency, with a version token, stops changes being lost silently. Migrations on SQLite can rebuild tables, and can fail halfway, so clean the data first, and back up. And scaffolding writes a useful first draft, which you review and improve like any other code.

### Before Chapter 25: check your TaskFlow

{{picture 24-222-0 | Before Chapter 25: check your TaskFlow. Check How; All five migrations applied dotnet ef migrations list: none (Pending) Projects: list, details, add, edit, delete click through /projects; 'OFFICE is refused if 'Office move' exists try it in the add form; Deleting asks first; curl POST gives 400 the delete pages, and curl; The two-window test shows the conflict page Guided exercise 5}}

Before the next chapter, check your TaskFlow against this list, because Chapter 25 builds on it. All five migrations applied. The five project pages working. Names compared without capitals. Deleting asks first, and a POST without the token is refused. And the two-window test shows the conflict page. If all five are true, you’re ready.

### What changed in TaskFlow in this chapter

{{picture 24-223-0 | What changed in TaskFlow in this chapter. File Change; Models/Project.cs, ProjectInput.cs new: the project, its form, its list row; TaskInput.cs Projectid, Project, Version; Data/TaskFlowDbContext.cs + 3 migrations relationship, NOCASE, unique index, concurrency token; Services/*ProjectRepository.cs new: projects in the database Services/*TaskRepository.cs Include, DeleteAsync, SaveResult, the version check Controllers/ProjectsController.cs new: eight actions; TasksController.cs + Views project drop-down, delete pages, conflict page}}

Here’s everything that changed in TaskFlow in this chapter, so you can check your own copy. New model classes for projects. Task item and task input got a project, and a version. The context, and three migrations. A new project repository, in two files. The task repositories: Include, delete, and the version check. A new controller, with eight actions. And the tasks controller and views: the drop-down, the delete pages, and the conflict page. The full code is in this chapter’s TaskFlow folder.

