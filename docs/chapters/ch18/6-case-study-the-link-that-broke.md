---
chapter: 18
lesson: 6
---

# Case study: the link that broke

{{picture 18-087-0 | Case study: the link that broke. 'Add your first task' leads to Page not found A real bug, kept in a copy of TaskFlow called CaseLinks: the routes changed, but one link didn't.}}

Time for this chapter’s case study. It’s about a kind of bug that appears whenever routes change, and it’s easy to miss, because nothing crashes and nothing fails to build. Imagine this. In an earlier version of TaskFlow’s About page, someone wrote a friendly sentence: new here? Add your first task. With the link typed by hand. Then the routes changed, as they did in this chapter. I kept that situation in a copy of TaskFlow, called `CaseLinks`, so you can run it yourself.

### Step 1: the symptom

{{picture 18-088-0 | Step 1: the symptom. e e Real screenshot - Chromium - CaseLinks, after cl g ‘Add your first task’ TaskFlow Home My tasks About Page not found Sorry, there's nothing at this address. It may have moved, or there may be a typo. Go to my tasks or the home page. © 2026 - TaskFlow - Privacy - Chapter 18}}

Step one: the symptom. On the About page, I clicked add your first task. And here’s what really appeared: page not found. At least it’s the friendly page now. The address bar shows  `/Tasks/Create`, with a capital T and a capital C. Curl confirmed 404 for that address. And one more check: Chapter 17’s address for a task, `/Tasks/Details/1`, was also 404 in `CaseLinks`. So old bookmarks are broken too.

### Step 2: the cause

{{code 18/CaseLinks/Views/Home/About.cshtml 1-9}}

Step two: find the cause. The About view is short, and line 9 has it: an ordinary a tag, with H ref equals `/Tasks/Create`, typed by hand. In Chapter 17, that address worked, through the default conventional route. But now, the Create action has an attribute route, `/tasks/new`. And you know the rule: an action with an attribute route can’t be reached through the conventional route any more. So `/Tasks/Create` matches nothing. The tag helper links all updated themselves.

This one couldn’t, because it wasn’t a tag helper. Fixing this one link is easy. The real question is: how many other links like this are there? In a big app, there could be dozens, in views, in emails, in JavaScript. Checking every page by hand is slow, and easy to get wrong. So let’s get the computer to do it.

### Step 3: a tool to find them all: LinkCrawler

{{code 18/LinkCrawler/Program.cs 5-19}}

Step three: a tool. `LinkCrawler` is a small C# console program, created with dotnet new console. It starts at one page, follows every link to another page on the same site, and reports the status code of each one. It’s in this chapter’s code folder. Let’s read it. Lines 5 to 9: it needs one argument, the starting address. Lines 11 to 13: an HTTP client, the class C# programs use to send requests, like a browser without a screen. `AllowAutoRedirect` is false, so we can see redirects, instead of silently following them.

Lines 15 to 18: a queue of addresses still to visit, and a dictionary that remembers, for every address, which page linked to it. That’s how the report can say where a broken link was found.

{{code 18/LinkCrawler/Program.cs 35-50}}

Lines 21 to 34: the main loop. Take the next address, send a GET request, and print its status code. A broken link adds a note saying where it was found. A redirect adds a note saying where it goes.

{{code 18/LinkCrawler/Program.cs 46-61}}

Lines 36 to 48: collect the next addresses. For a redirect, its Location. For an HTML page, every H ref inside an a tag, found with a regular expression. A regular expression is fine for a quick tool like this one. For a serious project, you’d use a proper HTML parser.

### Step 4: the crawler’s report on CaseLinks

{{picture 18-093-0 | Step 4: the crawler’s report on CaseLinks. Real output - .NET SDK 10.0.114 - LinkCrawler, run against CaseLinks $ dotnet run -- http://Localhost:5135/ 200 / 200 /tasks 200 /Home/About 200 /Home/Privacy 200 /tasks/new 200 /tasks?sort=due 200 /tasks?show=opené&sort=due 200 /tasks?show=all&sort=due 200 /tasks?show=all&sort=priority 200 /tasks?show=all&sort=title}}

Lines 50 to 57: keep only addresses on this site, starting with a slash, that haven’t been seen before. And lines 60 and 61: a summary, and an exit code, which is zero when nothing is broken. Tools that return exit codes like this can be run automatically, for example before every release, as you’ll see in Chapter 28.

Step four: run it. With `CaseLinks` running in one terminal, I ran the crawler in another: dotnet run, dash dash, and the address. The two dashes mean: everything after this is for my program, not for dotnet. Here’s the real report. It visited the home page, the list, About, Privacy, the form, and every filter and sort combination. Each answered 200.

{{picture 18-095-0 | Step 4: the crawler’s report on CaseLinks. Real output - .NET SDK 10.0.114 - LinkCrawler, run against CaseLinks $ #... the report continues 200 /tasks/1 200 /tasks/2 200 /tasks/3 200 /tasks/4 404 /Tasks/Create <- broken, Linked from /Home/About 200 /tasks?show=open&sort=priority 200 /tasks?show=open&sort=title 200 /tasks?sort=priority 200 /tasks?sort=title Checked 19 addresses, 1 broken.}}

Then every task, and then: 404 `/Tasks/Create`, broken, linked from `/Home/About`. Exactly our bug, and exactly where it is. Checked 19 addresses, one broken. And the program’s exit code was 2, meaning: problems found. In under a second, it checked every page a visitor can reach by clicking. Note what it can’t check: forms, and addresses that aren’t linked from any page, like old bookmarks. Those need the next step.

### What the crawler can’t see

{{picture 18-096-0 | What the crawler can’t see. Forms and POSTs Unlinked addresses it only follows links with GET, so it never presses Done or Add task. That's old bookmarks, emails, search engines: only the request log and 301s cover those deliberate: it must not change data. JavaScript links Other sites addresses built in scripts aren't in the it skips external links; checking those HTML it reads. needs care and permission.}}

A tool is only useful if you know its limits. Here’s what this crawler can’t see. Forms. It only sends GET requests, so it never presses Done, or Add task. That’s on purpose: a checking tool must never change data. Remember the rule from Chapter 17: GET never changes anything. The crawler relies on it. Addresses that no page links to, like old bookmarks. For those, you need the 301 redirects, and the request log. Addresses built by JavaScript, which aren’t in the HTML it reads. And other websites, which it skips. Checking someone else’s site automatically should be done slowly, and politely, if at all.

### Step 5: fix it twice

{{picture 18-097-0 | Step 5: fix it twice. 1. Fix the link 2. Keep old addresses alive About.cshtml: <a asp-controller='Tasks' OldLinksController: /Tasks/Create and asp-action='Create'>: the routing system /Tasks/Details/(id) answer 301, to the new writes /tasks/new. addresses.}}

Step five: fix it, in two layers. First, the link itself: replace the hand-typed H ref with a tag helper, `asp-controller` Tasks, `asp-action` Create. Now it can never go out of date. Second, for every copy of the old address outside the app, in bookmarks, emails, and search engines: the `OldLinksController` you saw earlier, with its 301 redirects. That’s why TaskFlow has it. Either fix alone would leave a gap. Together, they cover both the links you control, and the ones you don’t.

### Step 6: check the fix

{{picture 18-098-0 | Step 6: check the fix. Real output - .NET SDK 10.0.114 - LinkCrawler, run against the finished TaskFlow $ dotnet run -- http://Localhost:5135/ 200 /tasks/4 200 /tasks/5 200 /tasks?show=open&sort=priority 200 /tasks?show=opené&sort=title 200 /tasks?sort=priority 200 /tasks?sort=title Checked 19 addresses, O broken.}}

Step six: check the fix the same way the problem was found. Here’s the end of the crawler’s real report on the finished TaskFlow. Every address answered 200. Checked 19 addresses, zero broken, and the exit code was 0. And with curl, the old addresses answered 301, as you saw earlier. Whenever you change routes, run a crawler like this one. It turns can’t-miss-anything into a ten-second check.

### Other ways to catch broken links

{{picture 18-099-0 | Other ways to catch broken links. Tag helpers everywhere The request log the best prevention: links that can't go out 404s in the log show real visitors hitting of date. dead addresses. The browser's Network tab Automatic tests shows every request a page makes, and its Chapter 28: request every important status. address on every change.}}

The crawler is one tool. Here are others that work well together. Prevention first: use tag helpers, and redirect to action, everywhere, so that links can’t go out of date. The request log you added: 404s in the log show you real visitors arriving at dead addresses, including ones the crawler can’t see, like old bookmarks. The browser’s developer tools, on the Network tab, show every request a page makes, with its status code, which is great for one page at a time. And automatic tests, in Chapter 28, which can request every important address every time you change the code.

## Guided exercise 3 {: data-t="4819" }

### Guided exercise 3: old addresses, and the crawler

{{picture 18-100-0 | Guided exercise 3: old addresses, and the crawler. Add OldLinksController, then crawl your own TaskFlow 301s for /Tasks/Details/(id) and /Tasks/Create; dotnet new console -n LinkCrawler; fix every broken link it finds.}}

Guided exercise three. Add the `OldLinksController`, with its two permanent redirects, and test them with curl `-i`. Check the status, 301 and the Location header. Then create the crawler: dotnet new console, `-n` `LinkCrawler`, and type in the program, reading each part as you go. Run it against your own TaskFlow. If you’ve typed any links by hand in your views, it may find something. Fix every broken link with a tag helper, and run it again, until it reports zero broken.

And a final experiment: open the developer tools in your browser, on the Network tab, and visit an old address. You’ll see the 301 and then the request for the new address.

### Your test plan for this chapter’s TaskFlow

{{picture 18-101-0 | Your test plan for this chapter’s TaskFlow. GET /tasks, /Tasks 200, the list GET /tasks/1 200, the details page GET /tasks/0O, /tasks/abc, /tasks/99 404, the friendly page GET /tasks?show=open&sort=priority 200, unfinished tasks, High first GET /Tasks/Details/1, /Tasks/Create 301 to /tasks/1, /tasks/new GET /tasks/1/done 404 (POST only) LinkCrawler O broken}}

Here’s a complete test plan for your TaskFlow at the end of this chapter. Every expected result here is what the real app produced. The list, with either capitalisation, and a details page: 200. Zero, abc, and 99: 404, with the friendly page. The filtered and sorted list. The two old addresses: 301 to the new ones. A GET to the Done address: 404. And the crawler: zero broken. If all seven pass, you’ve completed this chapter’s TaskFlow.

## Independent practice {: data-t="4915" }

### Independent practice (in your practice materials)

{{picture 18-102-0 | Independent practice (in your practice materials). B— Search A — Tasks by priority GET /tasks/priority/(level): only high, GET /tasks/search?q-=...: tasks whose title medium or low (a regex constraint); contains q (any case). An empty q redirects anything else is 404. Reuse the Index view. to /tasks. A small GET form on the list.}}

Two independent exercises. The solution is the Task Flow Practice project, under Solutions, and I ran it. Practice A: `/tasks/priority/high`, medium, or low, which shows only those tasks. Use a regex constraint so that any other word gives 404. Reuse the Index view, with a heading that says how many tasks there are. Practice B: a search. `/tasks` `/search`, question mark, q equals some text, shows the tasks whose titles contain that text, ignoring capital letters.

If q is empty, redirect to the list. Add a small search form to the list page. It should use method GET, because searching doesn’t change anything, and so that search results can be bookmarked.

### Hints, if you get stuck

{{picture 18-103-0 | Hints, if you get stuck. | A: the constraint is regex(*(high|medium|low)$): * means start, $ means end | A: compare with StringComparison.OrdinalIgnoreCase: 'High' vs 'high' | A and B: return View('Index', tasks), with a heading in ViewData | B: a <form method='get' asp-action='Search'> with an input named q B: string.IsNullOrWhiteSpace(q) > RedirectToAction(nameof(Index)) | Both: set ViewData['Show'] and ['Sort'], w…}}

Try both exercises yourself first. If you’re stuck, here are some hints. For A, the regex is: a caret, then high, medium, or low in brackets, separated by vertical bars, then a dollar sign. The caret means start, and the dollar means end, so the whole segment must be one of the three words. The tasks store High with a capital H, but the address uses small letters, so compare with ordinal ignore case. Both actions reuse the Index view, with return View, Index, and the list, and put a heading in `ViewData`, as in Chapter 17’s practice B.

For B, the search form uses method get, and `asp-action` Search, with one input named q. Because it’s a GET form, the browser puts q in the query string for you. If q is empty or just spaces, redirect to Index. And remember that the Index view now reads `ViewData` show and sort, for the filter links. Any action that reuses the view should set them too, so the links and the bold current option make sense. The solution sets show to all, and sort to due.

### The solution’s two actions

{{code 18/Solutions/TaskFlowPractice/Controllers/TasksController.cs 47-62}}

Here are the solution’s two actions. Practice A: the route uses a regex constraint, with high, medium, or low, between a caret and a dollar sign, which mean the start and the end, so the whole value must match. The action filters with LINQ, comparing without caring about capital letters, and reuses the Index view.

{{code 18/Solutions/TaskFlowPractice/Controllers/TasksController.cs 60-75}}

Practice B: Search, with q from the query string. If it’s empty, redirect to Index. Otherwise, filter with Contains, again ignoring case.

### The solutions, running

{{picture 18-106-0 | The solutions, running. TaskFlow TaskFlow Home My tasks About Home My tasks About 2 high priority tasks Tasks containing 'report' Search titles Search titles 2 of 2 tasks still to do. 1 of 1 tasks still to do. Show: all-stiltodo | Sort by: due date - priority ttle Show: all-stiltodo | Sort by: due date - priority ttle Task Priority Due Task Priority Due Write report High Thu 5 Nov @IEI) Write report High Thu 5 Nov @E…}}

And the real results. `/tasks/priority/high`: two high priority tasks, write report and call supplier. With capital letters, HIGH, it also worked: regex constraints in routes ignore case. And `/tasks/priority/urgent` gave the friendly 404. And the search: I typed report, and clicked Search. The address became `/tasks` `/search`, question mark, `q=report`, and the page shows tasks containing report: just one. An empty search redirected to `/tasks`, with a 302.

### The solutions, tested with curl

{{picture 18-107-0 | The solutions, tested with curl. Real output - .NET SDK 10.0.114 - answered by TaskFlowPractice $ GET /tasks/priority/high 200 OK $ GET /tasks/priority/HIGH 200 OK $ GET /tasks/priority/urgent 404 Not Found $ GET /tasks/search?q=report 200 OK $ GET /tasks/search?q= 302 Found Location: /tasks $ GET /tasks/search 302 Found Location: /tasks}}

And here’s every test from the solution, with curl. Priority high, and HIGH in capitals: both 200. Urgent: 404 refused by the regex constraint. Search for report: 200. An empty q, and no q at all: both 302 Location `/tasks`. If your solution behaves the same way for all six, it’s correct, even if your code looks a little different from mine.

## Common mistakes {: data-t="5177" }

### Common mistakes, and how to spot them

{{picture 18-108-0 | Common mistakes, and how to spot them. Mistake What happens Fix Hand-typed addresses in views 404 after the routes change tag helpers; run a crawler 404: attribute routes replace conventional use the attribute route Expecting /Tasks/Index to still work ones Two actions, same route and method AmbiguousMatchException, at request time make each address unique Constraints used as validation a 404 instead of a helpful mes…}}

Here are this chapter’s common mistakes. Hand-typed addresses in views, which break when routes change. Use tag helpers, and run a crawler. Expecting a conventional address to keep working after adding an attribute route. Two actions with the same route and method: an ambiguous match, which only appears when someone requests it. Using constraints as validation: visitors get a 404 instead of a helpful message. Changing addresses without redirects, which breaks every bookmark. Expecting a helpful status for the wrong method.

In TaskFlow, a GET to `/tasks/1/done`, which only accepts POST, answered 404. I tested it. So when an address that should exist says not found, check which method it accepts. And trusting the query string. Anyone can type anything there, so unknown values must be handled safely.

### An unexpected 404? Investigate in this order

{{picture 18-109-0 | An unexpected 404? Investigate in this order. Open /debug/routes: is the address you expect in the list? Check the method: does the action accept GET, or only POST? Check the constraints: does every value pass, like id:int:min(1)? Attribute route on the action? Then conventional addresses don't reach it Still unsure? Set Microsoft.AspNetCore.Routing to Debug, and read why Did your own code return NotFound()? Check th…}}

And a checklist for the most common routing problem: an unexpected 404. Work through it in order. One: open `/debug/routes`, and check that the address you expect is in the list, spelled the way you think. Two: check the method. A GET to a POST-only action gives 404 in MVC. Three: check the constraints. Does every value pass? Zero fails min one. Four: does the action have an attribute route? Then the conventional addresses don’t reach it. Five: still unsure? Switch the routing category to debug, with an environment variable, and read routing’s own explanation.

And six: remember that your own code can return `NotFound` too, like Details for a missing task. If routing says the request matched an endpoint, the 404 came from your action.
