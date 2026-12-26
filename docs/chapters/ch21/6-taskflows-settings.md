---
chapter: 21
lesson: 6
---

# TaskFlow’s settings

### TaskFlow: Settings/TaskFlowOptions.cs

{{code 21/TaskFlow/Settings/TaskFlowOptions.cs 3-18}}

Now TaskFlow gets settings of its own, in a new folder called Settings. Line 9: a constant with the section’s name, TaskFlow, so the name is written in one place only. Lines 12 and 13: `SiteName`, the name shown in the menu and the browser tab. Required, between one and 40 characters, with TaskFlow as the default. Lines 16 and 17: `DueSoonDays`. Tasks due within this many days are counted as due soon in the menu. Between zero and 30 with a default of two.

### TaskFlow’s appsettings.json, and its registration

{{code 21/TaskFlow/Program.cs 17-21}}

`appsettings.json` gets a TaskFlow section, with site name TaskFlow, and due soon days two. `appsettings.Development.json` sets the site name to TaskFlow, dev, so you can always tell, at a glance, which environment you’re looking at. And `Program.cs` registers it exactly like Arch Lab: add options, bind to the section, `ValidateDataAnnotations`, and `ValidateOnStart`.

### Using the settings: the layout and the view component

{{picture 21-110-0 | Using the settings: the layout and the view component. TaskFlow/Views/Shared/_Layout.cshtml @inject Microsoft.Extensions.Options.I0ptions<TaskFlowOptions> Options <title>@ViewData['Title'] - @O0ptions.Value.SiteName</title> <a class='navbar-brand' asp-area='' asp-controller='Home' asp-action='Index'>@0ptions.Va..}}

The layout uses the site name. Line 1: `@inject`, I Options of TaskFlow Options, called Options. Then the browser tab’s title, and the brand in the menu, both use `Options.Value.SiteName`. The text TaskFlow is no longer hard-coded in the layout. And the overdue summary view component now asks for the options too, in its constructor, and also counts the unfinished tasks due between today and today plus due soon days. Its view adds one more short line to the menu.

### The view component, with three services

{{code 21/TaskFlow/ViewComponents/OverdueSummaryViewComponent.cs 8-23}}

Here’s the view component in full, because it uses almost everything in this chapter. Line 8: a record called `OverdueSummary`, with three numbers: overdue, `DueSoon`, and days. A record is a short way to write a small class that just holds values. It’s the component’s model. Lines 17 to 23: the constructor asks for three services: the repository, through its interface; the time provider; and the options. It keeps `options.Value`, the settings object itself.

{{code 21/TaskFlow/ViewComponents/OverdueSummaryViewComponent.cs 19-34}}

Lines 25 to 33: Invoke. Today, from the clock. The last day that counts as soon. The unfinished tasks. How many are overdue, and how many are due between today and the last day. And the model goes to the view. No `DateTime.Today`, no hard-coded two, and no particular repository class: everything arrives from outside, which is exactly what makes it testable.

### Its view: one more line

{{code 21/TaskFlow/Views/Shared/Components/OverdueSummary/Default.cshtml 1-14}}

And its view. Line 1: the model is now the record, so the overdue count is `Model.Overdue`. Lines 2 to 10 are the same as in Chapter 20. Lines 11 to 14 are new: if any tasks are due soon, a small grey line: a dot, then the number, due in the next, the number of days, days. The number of days comes from the settings, through the model, so changing the setting changes the text too.

### TaskFlow, Development

{{picture 21-114-0 | TaskFlow, Development. ° e overdue task - 1 due in the next 2 days TaskFlow (dev) Home My tasks About My tasks 4 of 4 tasks still to do. Show: all - still todo | Sort by: due date « priority - title Task Priority Due Write report Thu 5 Nov @XExrap Call supplier Sun 8 Nov Renew licence Thu 12 Nov Plan team lunch © 2026 - TaskFlow - Privacy - Chapter 21}}

Here’s TaskFlow in Development. Top left: TaskFlow, dev, from the Development file. The browser tab’s title was My tasks, dash, TaskFlow (dev). And at the top right: one overdue task, then, 1 due in the next 2 days: call supplier, due tomorrow. When the same app ran in Production, the title of the same page was My tasks, dash, TaskFlow, without dev. Same code, different settings, chosen by the environment.

### After adding a task and marking one done

{{picture 21-115-0 | After adding a task and marking one done. ° e Rea screenhot- chromium Tasklow asks, ater wo actions No overdue tasks - 1 due in the next 2 days TaskFlow (dev) Home My tasks About My tasks 4 of 5 tasks still to do. Show: all - still todo | Sort by: due date « priority - title Task Priority Due Call supplier Sun 8 Nov Renew licence Thu 12 Nov Plan team lunch Book dentist scscepet © 2026 - TaskFlow - Privacy - Chapter 2…}}

And after Chromium added book dentist, and marked write report done: the menu now says no overdue tasks, in green, and still, one due in the next two days. Write report sits at the bottom, crossed out, with its Done badge. Every piece of this page now gets its data, its clock, and its settings through dependency injection, and the visitor can’t tell. That’s how architecture changes should feel from the outside: invisible.

### TaskFlow with bad settings

{{picture 21-116-0 | TaskFlow with bad settings. Real output - .NET SDK 10.0.114 - TaskFlow, two runs with a wrong environment variable $ TaskFlow__DueSoonDays=99 dotnet run OptionsValidationException: DataAnnotation validation failed for 'TaskFlowOptions' members: 'DueSoonDays' with the error: 'The field DueSoonDays must be between 0 and 30.'. $ TaskFlow__SiteName='' dotnet run OptionsValidationException: DataAnnotation validation faile…}}

And the validation works for TaskFlow too. With `DueSoonDays` set to 99: hosting failed to start, the field `DueSoonDays` must be between zero and 30. With an empty site name: the `SiteName` field is required. In both cases, the app never started listening. Imagine a hosting service where someone typed the setting wrong: the deployment fails immediately, with a message that says exactly what to fix.

## Guided exercise 3 {: data-t="5081" }

### Guided exercise 3: TaskFlow’s settings

{{picture 21-117-0 | Guided exercise 3: TaskFlow’s settings. TaskFlowOptions, the TaskFlow section, ValidateOnStart, and the site name in the layout Test: Development vs Production names, TaskFlow__DueSoonDays=5 (more 'due soon’), and =99 (refuses to start).}}

Guided exercise three. Add the TaskFlow Options class, the TaskFlow sections in both settings files, and the registration with `ValidateOnStart`. Use the site name in the layout with `@inject`, and give the overdue summary the due soon count. Then test, using environment variables. With `DueSoon` days set to five, the menu should count two tasks as due soon: call supplier and renew licence. With 99 the app should refuse to start, with the message you just saw.

And run it once in Production, with dotnet run, `--no` launch profile, and the variable `ASPNETCORE_ENVIRONMENT` set to Production, to see the plain TaskFlow name. You may notice the page has no styles in that run: that’s the Production static files detail from Chapter 18, not a problem with your settings.

### Recap: configuration and options

{{picture 21-118-0 | Recap: configuration and options. Sources: appsettings.json > (Environment).json > user secrets > environment variables > command line Keys: Section:Key in code and on the command line; Section_Key in environment variables Secrets: never in appsettings.json Options: a class per section, Bind, ValidateDataAnnotations, Validate(...), ValidateOnStart IOptions (fixed) - IOptionsSnapshot (per request) - IOptionsMonitor (l…}}

And a recap of configuration. Five default sources, each overriding the ones before. Keys use colons, except in environment variables, which use two underscores. Lists use numbers. Secrets never go in `appsettings.json`. Important settings get an options class, bound to a section, and validated at startup, including rules about several values. And there are three ways to receive options, depending on whether the value may change while the app runs.

### Guided exercise 5: MoreLab experiments

{{picture 21-119-1 | Guided exercise 5: MoreLab experiments. Lists, typos, two implementations, disposal and --urls Predict each result before you run it: Menu__2=Muffin, a typo in GetValue, swapping the two AddSingleton lines.}}

An extra guided exercise, for practice with prediction. In `MoreLab`, before running each experiment, write down what you expect. Start it with Menu, two underscores, two, equals Muffin: which item changes? Change the typo in `/closing` to the right key: what does it return now? Swap the two add singleton lines for I Greeting: what does `/greet` say? Request `/order` twice: how many created and disposed lines do you expect? And start it with `--urls`, and a port of your choice. Then compare your predictions with what really happened.
