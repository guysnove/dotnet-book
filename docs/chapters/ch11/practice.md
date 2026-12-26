---
chapter: 11
---

# Practice for chapter 11

Write your page in the box and select “Check my answer”. You see your page while you type, and the check tells you what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The course’s own answers are at the end of the page, and each one opens only when you select it.

Every exercise has a solution in `code/` (named below). Open any `.html` file in a browser by double-clicking it. Type your pages yourself, and check each one with a validator, either https://validator.w3.org/ or `html-validate` (see resources.md).

## Guided exercise 1 — an About me page (solution: `AboutMe`)
1. Write the full skeleton from memory: `<!DOCTYPE html>`, `<html lang="en">`, a `<head>` with `charset`, `viewport` and `<title>`, then `<body>`.
2. An `h1` with your name (real or invented), and a paragraph using `<strong>` for two important words.
3. An `h2` "Things I like" with a `ul`, and an `h2` "My goals this year" with an `ol`.
4. A paragraph with a link to a useful website, with link text that makes sense on its own.

{{exercise about-me}}

## Guided exercise 2 — a recipe page (solution: `Recipe`)
An `h1`, an `img` with good `alt` text (you can use `Images/images/cake.png`), a summary paragraph, an "Ingredients" `ul` and a "Method" `ol`. Put the image in an `images` folder next to the page and use a relative path.

{{exercise recipe-page}}

## Guided exercise 3 — TaskFlow's task list as a page (solution: `TaskListPage`)
A `header` with "TaskFlow" as the `h1` and a `nav` (My tasks, Projects, Sign out). A `main` with an `h2` and a `table`: a caption, then columns Done, Title, Priority and Due as `th scope="col"`. Add one row for each of the four open tasks from Chapter 10's TaskQueries output, and mark the overdue dates with `<mark>`. Finish with a `footer`.

{{exercise task-page}}

## Challenge — a Specials page (solution: `SunnyCafePlus`)
Add `specials.html` to the Sunny Café site. It needs the same header and footer, a meta description, and a Specials link in the nav of **all four** pages. Write one `article` per special, each with an `id` and an `h3`. Add jump links (`#monday`) at the top, and a link back to the top. Then check it with the validator, LinkChecker and HeadingOutline.

{{exercise specials-page}}

## Independent practice A — a study timetable (solution: `Timetable`)
A table with days across the top (`th scope="col"`) and times down the side (`th scope="row"`). One activity must stretch across two time slots using `rowspan="2"`.

{{exercise study-timetable}}

## Independent practice B — a three-page club site (solution: `MiniSite`)
Home, Events and Contact pages for an invented club. They share a header, nav and footer. Use lowercase file names with no spaces. Validate all three, and run `dotnet run -- <folder>` in `LinkChecker` on the folder.

## Debugging hunt — FixMe (solution: `FixMeFixed`; halfway step: `FixMeStep2`)
`FixMe/index.html` has three mistakes. Find them by reading the page first, then validate it. Fix the first error, and validate again.

{{exercise fix-page}}

## Explore — describe a picture of code
Some lessons in this book show a picture of a program running. Choose one, and cover it with your hand. Read only its text description: right-click the picture, choose Inspect, and look at the `alt` attribute. Would you understand the lesson without seeing the picture? Then write a better description in one or two sentences. Say what the reader should learn from the picture, and don’t copy every character.

## Answers

All solution pages are in `code/`. Every screenshot in the lessons was taken by opening these files in Chromium (headless Playwright). Every validator result came from html-validate 9.7.1 with its `recommended` rules, and every C# tool output from actually running the tool (.NET SDK 10.0.114).

| Exercise | Solution | Checks (real results) |
|---|---|---|
| Guided 1 | `AboutMe/index.html` | Validator: no problems |
| Guided 2 | `Recipe/index.html` | Validator: no problems |
| Guided 3 | `TaskListPage/index.html` | Validator: no problems |
| Challenge | `SunnyCafePlus/` (4 pages) | Validator: no problems · LinkChecker: "No broken links." · HeadingOutline: h1 → h2 → h3, h3 |
| Practice A | `Timetable/index.html` | Validator: no problems |
| Practice B | `MiniSite/` (3 pages) | Validator: no problems · LinkChecker: "No broken links." |

<details class="answer" markdown="1"><summary>Key points</summary>

- **Exercise 3**: the links that don't go anywhere yet use `href="#"`, a common placeholder. In Chapter 17, ASP.NET Core generates this table from `TaskItem` objects.
- **Challenge**: the jump links need matching ids: `<a href="#monday">` goes to `<article id="monday">`. The link back to the top goes to `id="top-of-specials"` on the `h2`. LinkChecker skips `#` links, so it does not check ids. Extending it to do that is a good extra exercise.
- **Practice A**: the cell with `rowspan="2"` appears only in the first of the two rows. The second row has one fewer `td`.

</details>

<details class="answer" markdown="1"><summary>FixMe — the three mistakes</summary>

1. Line 14: `href="contact.html>` is missing its closing quote. The validator reports only this one error at first (`parser-error`), because the missing quote stops it reading the rest of the page.
2. Line 11: `<p>Sunday: closed</p>` is directly inside a `ul`. It must be an `li`. (`element-permitted-content`)
3. Line 13: the `img` has no `alt`. (`wcag/h37`)

`FixMeStep2` has only mistake 1 fixed. Validating it shows mistakes 2 and 3. `FixMeFixed` passes. There is no `sign.png` in that folder, so the browser shows the alt text instead.

</details>

<details class="answer" markdown="1"><summary>Case study — SunnyCafeBug's three mistakes</summary>

1. `menu.html` links to `Contact.html`, but the file is `contact.html`.
2. `menu.html` uses `images/Cake.png`, but the file is `cake.png`.
3. `index.html`'s image has no `alt`.

LinkChecker finds 1 and 2. The validator finds 3. On Windows, and on a Mac with default settings, file names ignore case, so 1 and 2 seem to work locally. On Linux, which most web servers run, they break. Chromium on Linux really reported `net::ERR_FILE_NOT_FOUND` for `Contact.html`.

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/11).
