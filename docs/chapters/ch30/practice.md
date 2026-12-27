---
chapter: 30
---

# Practice for chapter 30

Write your program in the box and select “Check my answer”. The page runs it with several tests and shows what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The book’s own answers are at the end of the page, and each one opens only when you select it.

These are the pieces of the checklist feature, one for each layer: the logic, the repository, the API, and the missing test. The database, the server and xUnit are tiny copies. The pages, the migration, Git and the upgrade still need your own computer.

All results were produced on Sunday 08 November 2026 with .NET SDK 10.0.114 and EF Core 10.0.14.
Start from the finished code in `code/30/TaskFlow` (or your own build of the checklist feature).
Run the tests with `dotnet test` in `code/30/` before you start: everything should pass.

## Guided exercise 1 — "1 of 1 step done" (test first)
1. In `TaskFlow.Tests/Unit/StepProgressTests.cs`, add `StepProgress_OneStepDone_IsSingular`: one ticked step → `"1 of 1 step done"`.
2. Run `dotnet test` → red.
3. Update the two expectations that say `"0 of 1 steps done"` (one unit test, one integration test).
4. In `TaskItem.StepProgress()`, choose `"step"` or `"steps"` with `Steps.Count == 1 ? … : …`.
5. `dotnet test` → green. Commit.

{{exercise step-progress}}

## Guided exercise 2 — "Clear ticked steps"
1. `IStepRepository`: `Task<int?> ClearDoneAsync(int taskId);` (null = no such task of yours).
2. `EfStepRepository`: check `TaskIsMineAsync`, then one `ExecuteDeleteAsync` over `MySteps()` for this task's done steps.
3. `StepsController`: `[HttpPost("clear-done")]`, `[ValidateAntiForgeryToken]`, null → 404, otherwise back to the checklist.
4. `_Steps.cshtml`: a form with a "Clear ticked steps" button, only when `Model.Steps.Any(s => s.Done)`.
5. Integration test: three steps, tick the first and last, post, check that only the middle one is left.

{{exercise steps-repository}}

## Guided exercise 3 — progress in the API
1. Add `int StepsDone, int StepsTotal` at the end of `TaskDto`, and fill them in `From()` from `task.Steps`.
2. Integration test: two steps, tick one, `GET /api/tasks/{id}` → `stepsDone: 1`, `stepsTotal: 2`.
3. Why is adding fields to an API answer safe, and renaming one not?

{{exercise steps-api}}

## Independent exercises
- **A. Move a step up.** An ↑ button on every step but the first; `POST /tasks/{taskId}/steps/{stepId}/up` swaps its `Position` with the step just above it (the highest position lower than its own). Moving the first step up does nothing and is not an error. Test both.
- **B. "All steps are done".** When every step is ticked and the task isn't done, show "All steps are done. Mark the whole task as done?" with a button that posts to the existing `Tasks/Done` action. Test that the message appears only then.

Solutions: `code/30/Solutions/Practice` (a full copy of TaskFlow with all five exercises; 47 tests pass). See also the answers at the end of this page.

## Challenges (no solutions)
1. Edit a step's text: a form, an action, validation, and `PUT /api/tasks/{taskId}/steps/{stepId}`.
2. Drag-and-drop reordering with JavaScript and the API — keep the ↑ buttons for keyboards and screen readers.
3. Share a task's checklist read-only with another user. Design the ownership rule first.
4. Deploy TaskFlow for real (a small cloud server or a platform's free tier), using Chapter 29's checklist and this chapter's upgrade checklist.

## Exit task — the missing test
Every acceptance criterion has an automated test, except number 3: removing a step. Write it now. You have finished the chapter when all of this is true:

1. Your integration test adds two steps, removes one through the real form, and checks that only the other one is left.
2. A second user can’t remove the step: the answer is 404, and the step is still there.
3. You have seen the test fail once. Break the remove action on purpose, run the test, then repair it.
4. You can explain in two sentences which future mistake this test would catch.

{{exercise missing-test}}

## Final assignment — archive a project
This time there are no steps to follow, and no solution. A user wants to **archive** a finished project, and to **restore** it later.

What must be true:

- The tasks of an archived project are kept.
- Archived projects don’t appear in the normal project list.
- Only the owner can archive or restore a project.

What to hand in:

1. A user story, and acceptance criteria you can test.
2. A list of what is out of scope, with a reason for one of the items.
3. A migration that you have read before applying it.
4. A working page, and the same change in the API.
5. An automated test with two users, which proves the ownership rule.
6. A plan for going back to the old version.
7. A short explanation of one bug that your tests found.

Use the method of this chapter: plan, branch, small commits, tests first, review, upgrade.

## Your own project
Pick a small real problem. Write a user story, testable acceptance criteria and an "out of scope" list.
Build the smallest version through every layer, test it, deploy it, and add one feature at a time on branches.

## Answers

All solutions live in `code/30/Solutions/Practice`, a full copy of TaskFlow. `dotnet test` there: 47 passed, 0 failed (run on 8 November 2026).

<details class="answer" markdown="1"><summary>Guided 1 — singular "step"</summary>

```csharp
    public string? StepProgress()
    {
        if (Steps.Count == 0)
        {
            return null;
        }
        int done = Steps.Count(s => s.Done);
        string word = Steps.Count == 1 ? "step" : "steps";      // Practice G1: "0 of 1 step done"
        return $"{done} of {Steps.Count} {word} done";
    }
```
Tests: `StepProgress_OneStepDone_IsSingular` added; `"0 of 1 steps done"` became `"0 of 1 step done"` in two tests.

</details>

<details class="answer" markdown="1"><summary>Guided 2 — clear ticked steps</summary>

```csharp
    // Practice G2: remove every ticked step of one task, in one DELETE.
    public async Task<int?> ClearDoneAsync(int taskId)
    {
        if (!await TaskIsMineAsync(taskId))
        {
            return null;
        }
        return await MySteps().Where(s => s.TaskItemId == taskId && s.Done).ExecuteDeleteAsync();
    }

    // Practice G2: POST /tasks/3/steps/clear-done
    [HttpPost("clear-done")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ClearDone([FromRoute] int taskId)
    {
        return await _steps.ClearDoneAsync(taskId) is null ? NotFound() : BackToChecklist(taskId);
    }
```
View: a form posting to `asp-action="ClearDone"`, shown when `Model.Steps.Any(s => s.Done)`. Test: `G2_ClearDone_RemovesOnlyTickedSteps`.

</details>

<details class="answer" markdown="1"><summary>Guided 3 — progress in TaskDto</summary>

```csharp
using TaskFlow.Models;

namespace TaskFlow.Api;

// What the API sends for a task (Chapter 26). Chosen on purpose: no UserId, no navigation properties.
public record TaskDto(
    int Id,
    string Title,
    string Priority,
    DateOnly? Due,
    bool Done,
    string? Notes,
    int? ProjectId,
    string? ProjectName,
    DateOnly? CreatedOn,
    int Version,
    int StepsDone,      // Practice G3
    int StepsTotal)
{
    public static TaskDto From(TaskItem task) => new(
        task.Id, task.Title, task.Priority, task.Due, task.Done, task.Notes,
        task.ProjectId, task.Project?.Name, task.CreatedOn, task.Version,
        task.Steps.Count(s => s.Done), task.Steps.Count);
}
```
Adding fields is safe: existing clients ignore unknown fields. Renaming or removing one breaks them. Test: `G3_TaskDto_IncludesStepCounts`.

</details>

<details class="answer" markdown="1"><summary>Independent A — move a step up</summary>

```csharp
    // Practice IA: swap this step's position with the step just above it.
    public async Task<bool> MoveUpAsync(int taskId, int stepId)
    {
        var step = await MySteps().FirstOrDefaultAsync(s => s.Id == stepId && s.TaskItemId == taskId);
        if (step is null)
        {
            return false;
        }
        var above = await MySteps().Where(s => s.TaskItemId == taskId && s.Position < step.Position)
                                   .OrderByDescending(s => s.Position)
                                   .FirstOrDefaultAsync();
        if (above is not null)                      // already first: nothing to do, but not an error
        {
            (step.Position, above.Position) = (above.Position, step.Position);
            await _db.SaveChangesAsync();           // both UPDATEs, in one transaction
        }
        return true;
    }
```
Tests: `IA_MoveUp_SwapsWithTheStepAbove`, `IA_MoveUp_FirstStep_StaysFirst`.

</details>

<details class="answer" markdown="1"><summary>Independent B — "All steps are done"</summary>

```razor
        @if (!Model.Done && Model.Steps.All(s => s.Done))   @* Practice IB *@
        {
            <div class="alert alert-info d-flex align-items-center gap-2" role="status">
                All steps are done. Mark the whole task as done?
                <form asp-controller="Tasks" asp-action="Done" asp-route-id="@Model.Id" method="post">
                    <button type="submit" class="btn btn-success btn-sm">Mark task done</button>
                </form>
            </div>
        }
```
Test: `IB_AllStepsDone_SuggestsMarkingTheTaskDone`.

</details>

<details class="answer" markdown="1"><summary>Case study fix also in the solution</summary>

The rate-limit fix (partition the API limit by `ClaimTypes.NameIdentifier`, not `Identity.Name`) is in both `code/30/TaskFlow` and the solution. Without it, these practice tests got 429, because every test user is named "Pat".

</details>

<details class="answer" markdown="1"><summary>Quiz answers</summary>

Every answer, with its reason, appears in the [quiz of this chapter](quiz.md) as soon as you choose.

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/30).
