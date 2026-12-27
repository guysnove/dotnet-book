---
chapter: 20
---

# Quiz and summary for chapter 20

## Quiz

{{quiz}}

## What to remember

### TaskFlow: everything that changed in this chapter

```text
$ diff -rq ch19/TaskFlow ch20/TaskFlow
Only in ch20: TagHelpers
Only in ch20: ViewComponents
Only in ch20: Views/Shared: Components
Files ch19/Views/Shared/_Layout.cshtml and ./Views/Shared/_Layout.cshtml differ
Only in ch20: Views/Shared: _StatusBadge.cshtml
Files ch19/Views/Tasks/Create.cshtml and ./Views/Tasks/Create.cshtml differ
Files ch19/Views/Tasks/Details.cshtml and ./Views/Tasks/Details.cshtml differ
Files ch19/Views/Tasks/Edit.cshtml and ./Views/Tasks/Edit.cshtml differ
Files ch19/Views/Tasks/Index.cshtml and ./Views/Tasks/Index.cshtml differ
Only in ch20: Views/Tasks: _TaskFields.cshtml
Files ch19/Views/_ViewImports.cshtml and ./Views/_ViewImports.cshtml differ
Files ch19/wwwroot/css/site.css and ./wwwroot/css/site.css differ
```

Before the summary, here’s every file in TaskFlow that this chapter added or changed, from a real comparison of the two project folders. Three new folders: `TagHelpers`, `ViewComponents`, and `Views/Shared/Components`. Two new partials: the status badge, and the task fields. And seven changed files: the layout, for the component; Create, Edit, Details, and Index; `_ViewImports.cshtml`, for the `@addTagHelper` line; and `site.css`, for the labels and the phone layout. No controller, no model, and no service changed. All of this chapter’s work was in the presentation layer, which is exactly where it belongs.

### What you learned in this chapter

- Measure duplication (diff), then remove it with the right tool.
- Partial views: `_Name.cshtml`, `<partial name model />`, controller folder then Shared.
- Tag helpers: …TagHelper classes, `Process()`, `@addTagHelper *, YourProject`.
- View components: their own logic and services; `Components/<Name>/Default.cshtml`.
- Compare the HTML before and after a refactoring.
- A table can become cards on phones with CSS and `data-label`.

Let’s sum up. Measure duplication, with a tool like `diff`, before removing it. Partial views hold reusable markup, take a model, and are found in the controller’s folder, then in Shared. Tag helpers are C# classes that turn custom tags into HTML, once they’re registered with `addTagHelper`. View components have their own logic, and their own services, and their views live under `Components`. After changing how code is organised, compare the output before and after. And with a little CSS, the same table can be a table on wide screens, and cards on phones.

### A checklist for any refactoring of views

1. Save the HTML of every affected page first (curl).
2. Make one change at a time, and build.
3. Open every page that uses the changed piece.
4. Compare the HTML again: only the intended lines should differ.
5. Test forms with JavaScript off, and the error cases.
6. Run axe on the changed pages.

And a checklist to take with you, for any time you reorganise views. It’s what I did for TaskFlow in this chapter. Before changing anything, save the HTML of every page affected, with curl. Make one change at a time, and build after each. Open every page that uses the changed piece, because view mistakes only appear when a page is requested. Compare the HTML with what you saved. Only the lines you meant to change should differ. Test the forms with JavaScript off, and test the error cases, like an invalid title.

And run an accessibility check, like axe, on the changed pages. That’s how you change the structure of an app with confidence.

### A preview: async view components

> **`public async Task<IViewComponentResult> InvokeAsync(…)`**
>
> When the repository reads from a database (Chapter 23), components will await it.

One last look ahead. TaskFlow’s view component calls the repository directly, because the repository is a list in memory, and answers instantly. In Chapter 23, the tasks move into a database, and reading them becomes asynchronous: something you await. View components support that with `InvokeAsync`, which returns a task. You’ll change the overdue summary to use it then, and see why it matters.
