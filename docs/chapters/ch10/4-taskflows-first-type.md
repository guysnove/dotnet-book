---
chapter: 10
lesson: 4
---

# TaskFlow’s first type

### One class per file, grouped in folders

{{picture 10-069-0 | One class per file, grouped in folders. uses gontaing Program.cs Models folder Taskitem.cs namespace TaskFlowModel.Models using TaskFlowModel.Models; public class TaskItem ntains TaskPriority.cs public enum TaskPriority}}

So far, every class has lived at the bottom of `Program.cs`. In real projects, each class or enum gets its own file, named after it, and related files are grouped into folders. Let’s see how the pieces fit together, before you see TaskFlow’s first real type. The project has a folder called Models. Model is the usual word for a class that describes the data your application is about. TaskFlow’s model is tasks. Inside are two files: `Taskitem.cs`, holding the TaskItem class, and `TaskPriority.cs`, holding the priority enum.

One type per file makes them easy to find. Each file starts with a namespace line: `TaskFlowModel.Models`. A namespace is a family name for a group of types, so that two different libraries can both have a class called Task without clashing. By convention, it matches the project name and the folder. And `Program.cs` starts with using `TaskFlowModel.Models`, which means: let me use the types in that namespace by their short names. You’ve actually seen this already: List lives in a namespace called `System.Collections.Generic`, which .NET includes for you automatically.

### Try it: a project with a Models folder

{{picture 10-070-0 | Try it: a project with a Models folder. Terminal - real output (# marks a step done in VS Code) $ dotnet new console -n MyCafe The template 'Console App' was created successfully. $ cd MyCafe $ mkdir Models $ # in VS Code: add Models/Product.cs, and edit Program.cs $ find . -path ./obj -prune -o -type f -print I sort ./Models/Product.cs ./MyCafe.csproj ./Program.cs $ dotnet run Scone (2.50)}}

Here’s how to set up a project like this yourself. I did these steps for real. Create a console project called MyCafe, go into its folder, and make a folder called Models. Then, in VS Code, right-click the Models folder, choose New File, and call it `Product.cs`. Write a namespace line, `MyCafe.Models`, and a simple Product class with a name, a price, a constructor, and ToString. In `Program.cs`, add using `MyCafe.Models`, and create a product.

The full code is in this chapter’s MyCafe project. The real file list shows the three files. And dotnet run prints Scone, 250. You don’t need to tell .NET about the new file: every `.cs` file in the project folder is compiled automatically. Try it now, with a class of your own.

### TaskPriority.cs

{{code 10/TaskFlowModel/Models/TaskPriority.cs 1-8}}

Here’s the first file. Line 1 is the namespace, written with a semicolon at the end. That’s called a file-scoped namespace: it applies to everything in the file, with no extra braces. And the enum, now marked public, so code in other files and other projects can use it. Low, medium, and high, just like the Enums program.

### TaskItem.cs: TaskFlow’s task

{{code 10/TaskFlowModel/Models/TaskItem.cs 5-19}}

And this is TaskItem: the very first piece of TaskFlow. Almost everything you’ve learned in this chapter appears here, so let’s go through it slowly. The properties. Id never changes after the task is created. Title has private set, so it can only change through a method with rules. DueDate is a DateTime with a question mark: a task might have no due date at all, and that’s null. Priority uses the enum, with a default of medium.

And IsDone has private set too. The constructor insists on a real title, and trims away spaces at the ends. Notice nameof, title: it puts the parameter’s name into the exception, so the message says which argument was wrong. If someone later renames the parameter, nameof updates too.

### Taskitem.cs: TaskFlow’s task

{{code 10/TaskFlowModel/Models/TaskItem.cs 25-40}}

Rename has the same rule. So whether a task is created or renamed, it can never end up without a title. That’s encapsulation protecting your data. MarkDone is the only way to complete a task. IsOverdue answers a question: it’s overdue if it’s not done, it has a due date, and that date is before today. Notice that it takes today as a parameter, instead of reading the clock itself. That makes it easy to test, because you can pass any date you like.

### TaskFlowModel: using the class

{{code 10/TaskFlowModel/Program.cs 1-16}}

And ToString builds a tidy line: a box with an x if done, the id, the title, the priority, and the due date, formatted as day and short month.

{{code 10/TaskFlowModel/Program.cs 1-16}}

And `Program.cs`, which uses it. Line 2 brings in the Models namespace. Line 4 fixes today’s date as the fourth of November, 2026, so the output is the same whenever you run it. Three tasks, using the constructor for the id and title, plus an object initializer for the optional properties. Notice the third title has extra spaces. Then task two is marked done.

{{code 10/TaskFlowModel/Program.cs 11-26}}

The loop prints each task, adding an overdue marker where needed. And then it tries to rename the first task to just spaces.

{{output 10/TaskFlowModel}}

The real output. The report was due on the second of November and isn’t done: overdue. The meeting room is done, so it isn’t overdue. The team lunch has no due date, and its spaces were trimmed away. And the blank rename was refused, naming the parameter, newTitle. This class will grow over the coming chapters, but this is the moment TaskFlow began.

## Guided exercise 3 {: data-t="3609" }

### Exercise 3: extend Taskitem

{{picture 10-078-0 | Exercise 3: extend Taskitem. @ Reopen Add a Reopen() method that sets IsDone back to false Add int? DaysUntilDue(DateTime today): null if there's @ Days left no due date Add a Notes property that can be empty, but never © Notes longer than 200 characters Use them in Program.cs, and check every rule with a try 4) Test and catch}}

Guided exercise three: make TaskFlow’s task a little richer. Start from the TaskFlowModel project in this chapter’s code. Add a Reopen method, which sets IsDone back to false. Someone ticked a task by mistake. Add a method called DaysUntilDue, which takes today’s date and returns how many days are left. Its return type is int with a question mark, so it can return null when there’s no due date. A hint: subtracting two dates gives a TimeSpan, and its Days property is the number of whole days. Add a Notes property.

It can be empty, but refuse anything longer than 200 characters. You’ll need a full property with a private field, like the Price property in the Properties program. And test everything in `Program.cs`. The answer is in the solutions file.


### Exercise 3: extend TaskItem

{{picture 10-079-0 | Exercise 3: extend TaskItem. @ Reopen Add a Reopen() method that sets IsDone back to false Add int? DaysUntilDue(DateTime today): null if there's @ Days left no due date Add a Notes property that can be empty, but never © Notes longer than 200 characters Use them in Program.cs, and check every rule with a try 4) Test and catch}}

{{code 10/TaskItemExtended/Models/TaskItem.cs 11-23}}

Here’s one answer, in a project called TaskItemExtended. These are lines 11 to 23 of its `TaskItem.cs`: the new Notes property. A private field holds the notes, starting as an empty string, so Notes is never null. And the setter refuses anything over 200 characters, exactly like the Price property refused negative prices. Notice that nameof value is used for the parameter name here, because value is the setter’s hidden parameter.

### Exercise 3: Reopen and DaysUntilDue

{{code 10/TaskItemExtended/Models/TaskItem.cs 44-52}}

And lines 44 to 52. Reopen is one line: IsDone becomes false. Because IsDone has a private set, these two methods are still the only way to change it. DaysUntilDue returns an int with a question mark. With no due date, it returns null. Otherwise, it subtracts today’s date from the due date, which gives a TimeSpan, and returns its Days. Using dot Date on both sides ignores the time of day, so a task due tomorrow is always one day away.

### Exercise 3, running

{{output 10/TaskItemExtended}}

The real output of its `Program.cs`. The report was due two days ago, so minus two. The meeting room is two days away. And the lunch has no due date, which the program shows as none, using `?.` and double question mark. The meeting room is marked done, then reopened. A short note is accepted. A note of 201 characters is refused, and the old note is kept. If your version behaves the same, TaskFlow’s task has just grown three new features, each protected by its class.

## TaskFlow’s first type {: data-t="3812" }

### Why TaskItem is designed this way

{{picture 10-082-0 | Why TaskItem is designed this way. Id ( get; ) A task's identity must never change Title ( get; private set; ) + Rename A title can change, but never become blank DueDate is DateTime? 'No due date' is a real, valid answer Priority is an enum Only Low, Medium or High can exist IsDone only via MarkDone / Reopen One place to add rules later (e.g. a completed date) IsOverdue(today) takes the date Easy to test with any da…}}

Let’s step back and look at why TaskItem is designed the way it is. These are the kind of decisions you’ll make for every class you write. Id only has get: a task’s identity must never change. Later, a database will rely on that. Title has a private set and a Rename method: the title can change, but the class guarantees it never becomes blank. DueDate is nullable, because no due date is a perfectly valid answer, not an error. Priority is an enum, so a misspelled priority can’t exist. IsDone only changes through MarkDone and Reopen.

That gives you one place to add rules later. For example, you might record when the task was completed. And IsOverdue takes today’s date as a parameter, rather than reading the clock. That makes it easy to test: you can ask whether a task is overdue on any date you like. You’ll see this idea again when TaskFlow gets automated tests.

### Where TaskItem goes next

{{picture 10-083-0 | Where TaskItem goes next. TaskItem: from a console program to a web application Chapter 17 starts the TaskFlow repository; later chapters store tasks in a database and show them on web pages.}}

Here’s where TaskItem is going. In Chapter 17 TaskFlow becomes a real ASP.NET Core project in its own repository, and a class very much like this one moves into its Models folder. Later chapters store tasks in a database, show them on web pages, and let users add, edit, and complete them. The details will grow: a database needs a few extra things, and web pages need validation. But the core ideas you’ve used today stay the same: an id that never changes, a title that can’t be blank, a nullable due date, a priority enum, and methods that protect the rules. Keep your TaskItemExtended project. It’s a good reference.

### TaskQueries: LINQ on your own objects

{{code 10/TaskQueries/Program.cs 14-24}}

Everything you learned about LINQ in Chapter 9 works on your own objects too. This project, TaskQueries, has five tasks, created just like before, and task two is done. Here are the lines that query them. Where keeps the tasks that aren’t done. And Count, with a condition, counts the overdue ones, by calling each task’s own IsOverdue method. Then the open tasks are sorted. OrderByDescending sorts by priority, highest first. That works because enums are numbers underneath: high is three.

ThenBy sorts tasks with the same priority by due date. A task with no due date uses `DateTime.MaxValue`, the latest possible date, so it goes last. And the last line combines Where, Select, and Join, to list the titles of the high priority tasks.

{{output 10/TaskQueries}}

The real output: four open tasks out of five, two of them overdue. The two high priority tasks come first, earliest due date first, and the lunch, with no date, comes last. This is exactly the kind of list TaskFlow’s home page will show.
