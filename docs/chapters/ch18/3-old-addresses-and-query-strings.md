---
chapter: 18
lesson: 3
---

# Old addresses and query strings

## Keeping old addresses alive {: data-t="2098" }

### What about Chapter 17’s addresses?

{{picture 18-043-0 | What about Chapter 17’s addresses? Bookmarks, shared links and search engines still know /Tasks/Details/1; Changing an address breaks every copy of the old one, unless the server sends visitors on.}}

TaskFlow’s own pages are fine, thanks to tag helpers. But what about the old addresses outside the app? Someone may have bookmarked `/Tasks/Details/1`. Someone may have pasted it into an email, or a chat. And on a public website, search engines remember addresses too. Changing an address breaks every copy of the old one. On a real site, that’s a serious problem: broken links annoy visitors, and search engines lower your ranking. The professional answer is a redirect: the server keeps answering the old address, and tells the browser where the page has moved.

### OldLinksController

{{code 18/TaskFlow/Controllers/OldLinksController.cs 5-20}}

So TaskFlow gets a small new controller, `OldLinksController`. Its only job is to answer Chapter 17’s addresses. Line 9: HTTP Get, `Tasks/Details/{id}`. An attribute route doesn’t need a Route on the class: an action can have the whole address on its own. Line 12: `RedirectToRoutePermanent`, with the route name task details, and the id. This uses the name we gave the Details route. Permanent means status 301 moved permanently, instead of 302. And lines 15 to 19 do the same for the old form address, `Tasks/Create`, with `RedirectToActionPermanent`. Either way, no address is typed: the routing system writes the new one.

### The old addresses, answered

{{picture 18-045-0 | The old addresses, answered. Text in a terminal window. The text of the lesson describes it.}}

Here are the real answers. `/Tasks/Details/1`: 301 moved permanently. Location: `/tasks/1`. `/Tasks/Create`: 301 Location: `/tasks/new`. And in Chromium, opening the old address `/Tasks/Details/1` ended on  `/tasks/1`. The visitor just sees the task. They probably never notice the redirect at all.

### What the browser does with a 301

{{picture 18-046-0 | What the browser does with a 301. GET /Tasks/Details/1 301 Moved Permanently an old bookmark Location: /tasks/1 200 OK GET /tasks/1 the task's page; the address bar shows /tasks/1 asked automatically}}

Here’s what happens, step by step, when someone opens an old bookmark. The browser asks for `/Tasks/Details/1`. The `OldLinksController` answers 301 with Location `/tasks/1`. No page, just the new address. The browser immediately asks for the new address, without the visitor doing anything. And the details action answers with the page. The address bar now shows the new address, so if the visitor bookmarks it again, they’ll save the new one.

### 301 or 302?

{{picture 18-047-0 | 301 or 302? 301 Moved Permanently 302 Found; Means; Browsers; Search engines; In ASP.NET Core; In TaskFlow; this page has a new address, for good; may remember it, and skip the old address; update to the new address; RedirectToActionPermanent, old Chapter 17 addresses; go here for now; ask the old address every time; keep the old address; RedirectToAction, RedirectToRoute; after a form (Post-Redirect-Get)}}

You’ve now used two kinds of redirect. Here’s how to choose. 301 means: this page has moved for good. 302 means: go here for now. Browsers may remember a 301 and go straight to the new address next time, without asking the old one. That’s efficient, but it means you should be sure before you use it: a mistaken 301 can stay in browsers for a long time. Search engines replace the old address with the new one, after a 301.

In ASP.NET Core, the methods ending in Permanent send 301. The others send 302. So TaskFlow uses 301 for its old addresses, which really have moved for good, and 302 after forms, where the redirect is just the next step of a process.

### Every status code in this chapter

{{picture 18-048-0 | Every status code in this chapter. Code Meaning Where you saw it; 200 OK every working page; 301 Moved Permanently Chapter 17's old addresses; 302 Found (go here for now) after adding a task; an empty search; 304 Not Modified (use your copy) stylesheets and scripts, on the second visit 400 Bad Request a POST without the anti-forgery token; 404 Not Found /tasks/abc, /tasks/99, a GET to /tasks/1/done; 500 Internal Server Error /lab/crash, /lab/same}}

By the end of this chapter, you’ll have met seven status codes, all for real. Here they are in one table, for reference. 200 OK. The three hundreds are redirects and caching: 301 and 302 you’ve just compared, and 304 not modified, appears in the request log, when the browser already has a file. The four hundreds are problems with the request: 400 for the missing token, and 404 for anything that isn’t found. And the five hundreds are problems on the server: exceptions, like the crash, and the ambiguous route.

### Redirect rules of thumb

{{picture 18-049-0 | Redirect rules of thumb. Point straight at the final address; Never redirect to itself Keep them for a long time; bookmarks live for years; a tiny controller costs nothing. old > new, never old > a loop makes the browser older > new. give up with an error.}}

Three rules of thumb for redirects. Point straight at the final address. If an address moves twice, update the first redirect too, so visitors don’t bounce through a chain. Never redirect an address to itself, or in a circle. Browsers detect redirect loops, and stop with an error page. And keep redirects for a long time. Bookmarks and links can live for years, and a small controller like old links costs almost nothing to keep.

## Query strings {: data-t="2429" }

### Index: filtering and sorting from the query string

{{code 18/TaskFlow/Controllers/TasksController.cs 17-32}}

Now let’s add a feature that uses the other part of an address: the query string. TaskFlow’s list gets two options: show only the tasks still to do, and sort by due date, priority, or title. Line 21: Index now has two parameters, show and sort, both nullable strings. They aren’t in the route, so model binding looks for them in the query string: question mark, `show=open`, and `sort=priority`. If they’re missing, they’re null. Lines 25 to 28: if show is open, keep only the tasks that aren’t done.

{{code 18/TaskFlow/Controllers/TasksController.cs 29-44}}

Lines 30 to 39: sort by priority, using a small helper method at the bottom of the class that turns High, Medium, and Low into zero, one, and two. Or sort by title. Finished tasks always go last. Line 40: anything else, including a value someone typed by hand, like `sort=banana`, just keeps the normal order. Never trust a query string: anyone can type anything into it. Here, an unknown value is simply ignored, which is safe. And lines 42 and 43 tell the view which options are active, again replacing anything unexpected with a safe default.

### The filter and sort links

{{code 18/TaskFlow/Views/Tasks/Index.cshtml 22-36}}

And in the Index view, a small navigation area with five links. It’s a nav element, with an `aria-label`, so screen reader users can find it, as you learned in Chapter 14. Each link is a tag helper. Asp route dash show, and asp route dash sort: because show and sort aren’t part of the route, the tag helper adds them as a query string. Each link keeps the other option as it is: the still to do link keeps the current sort, and the sort links keep the current filter.

And `aria-current="true"` marks the active option. The value is either the text true, or null. When an attribute’s value is null, Razor leaves the attribute out completely. That’s a handy trick. A small rule in `site.css` shows the current option in bold.

### /tasks, with its new options

{{picture 18-053-0 | /tasks, with its new options. Screenshot. localhost:5135/tasks Chromium - TaskFlow /tasks; TaskFlow Home My tasks About; My tasks 4 of 4 tasks still to do. Show: all Sort by: due date - priority -; Task Priority Due; Write report High Thu 5 Nov Call supplier High Sun 8 Nov Renew licence Medium Thu 12 Nov Plan team lunch Low; 2026 - TaskFlow - Privacy - Chapter 18}}

Here’s the list in Chromium, with the new line of options under the count: show all, or still to do, then sort by due date, priority, or title. The current choices, all and due date, are bold, and aren’t underlined, so they don’t look like links you need to click. The rest of the page is unchanged. Everything still works without JavaScript: each option is an ordinary link to an ordinary address.

### The links, as the browser received them

{{picture 18-054-0 | The links, as the browser received them. Real output - .NET SDK 10.0.114 the <nav> on /tasks; # the filter and sort Links on /tasks; <nav aria-label="Filter and sort" class="small mb-2">; Show: <a aria-current="true" href="/tasks?sort=due">all</a>; <a href="/tasks?show=open&amp;sort=due">still to do</a>; <span class="mx-2"></span>; Sort by: <a aria-current="true" href="/tasks?show=all&amp;sort=due">due date</a>; <a href="/tasks?show=all&amp; sort=priority">priority</a>; <a href="/tasks?show=all&amp; sort=title">title</a>; </nav>}}

Here’s the real HTML. On `/tasks`, the all link and the due date link have `aria-current="true"`. The others have no `aria-current` attribute at all, thanks to the null trick. Look at the addresses: `/tasks`, question mark, `show=open`, then ampersand amp semicolon, `sort=due`. The ampersand separates the two values in the query string, and Razor wrote it as ampersand amp semicolon, which is the correct way to write an ampersand inside HTML. The browser turns it back into a plain ampersand when you click.

One small imperfection, which you might spot: the all link has no show value, while the sort links say `show=all`. Both mean the same thing to the controller, so it’s harmless, but it means the same page has two addresses. Tidying that is one of the stretch goals.

### /tasks?show=open&sort=priority

{{picture 18-055-0 | /tasks?show=open&sort=priority. Screenshot. local; Chromium after clicking 'still to then 'priority'; TaskFlow Home My tasks About; My tasks 4 of 4 tasks still to do. Show: stilltodo Sort by: due date - priority - title; Task Priority Due; Write report High Thu 5 Nov Call supplier High Sun 8 Nov Renew licence Medium Thu 12 Nov Plan team lunch Low; 2026 - TaskFlow - Privacy - Chapter 18}}

And here it is in Chromium. I clicked still to do, and then priority. The address bar shows `/tasks`, question mark, `show=open`, ampersand, `sort=priority`. Still to do and priority are bold. The high priority tasks come first. Because the choices are in the address, this exact view of the list can be bookmarked, shared, or opened in a new tab. That’s a good reason to use the query string for filters and sorting, rather than hiding them in a form post. And a GET is right here, because filtering doesn’t change any data.
