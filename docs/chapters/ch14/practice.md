---
chapter: 14
---

# Practice for chapter 14

Write your page in the box and select “Check my answer”. You see your page while you type, and the check tells you what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The course’s own answers are at the end of the page, and each one opens only when you select it.

Open any `.html` file in `code/` by double-clicking it. To test phone widths, open the developer tools (F12) and turn on the **device toolbar** (Ctrl+Shift+M, or Cmd+Shift+M on a Mac). To test dark mode or reduced motion without changing your whole computer, open the DevTools menu (⋮) → **More tools** → **Rendering**, and use *Emulate CSS media feature*.

For every exercise, finish with the same three checks:

1. **axe** (the free *axe DevTools* browser extension, or the Accessibility section of Chrome's *Lighthouse* report, which uses axe): aim for 0 violations, in light **and** dark mode.
2. **The keyboard**: click the address bar, then press Tab again and again. Can you reach and use everything? Can you always see where the focus is?
3. **Widths**: drag the device toolbar from 320px to 1200px. Nothing should stick out, and there should be no sideways scrolling, except inside a table wrapper.

## Guided exercise 1 — Sunny Café on a phone (solution: `SunnyCafe`)
Start from your Sunny Café from Chapter 13.

- Check that every page has `<meta name="viewport" content="width=device-width, initial-scale=1">` in its head.
- At the **end** of `css/style.css`, add `@media (max-width: 600px) { … }` with: smaller header padding (`10px 16px`), a smaller café name (`1.4rem`), `main` with no margin, no rounded corners and `padding: 4px 16px 16px`, and smaller table cell padding.
- Compare the home page at 390px before and after. In the solution, the header goes from 91px to 54px tall, and the text gets wider (326px → 358px).

The box below has a small version of the café.

{{exercise phone-layout}}

## Guided exercise 2 — the order form that was too wide (solution: `SunnyCafe`; the broken version is `SunnyCafeTooWide`)
- Open `SunnyCafeTooWide/order.html` at 390px. The page is 437px wide, so the phone zooms out and everything looks small.
- Find the widest element (in DevTools, hover over elements in the Elements panel and read their sizes).
- Fix it with two declarations: `min-width: 0` on `fieldset`, and `textarea { max-width: 100%; }`. Test each one alone first. You need both.

The box below has a short version of the form.

{{exercise too-wide}}

## Guided exercise 3 — Sunny Café for everyone (solution: `SunnyCafe`)
On every page:

- Add `<a class="skip-link" href="#main">Skip to main content</a>` as the first thing in the body.
- Add `aria-label="Main"` to the `nav`, and `id="main"` to `main`.

In the stylesheet:

- A `:focus-visible` rule with a thick, clear outline.
- The `.skip-link` rules: hidden above the window (`top: -48px`), and visible on focus (`top: 8px`).
- A `prefers-color-scheme: dark` media query that changes only the custom properties. When `--brand` becomes light, `--on-brand` must become dark.
- A `prefers-reduced-motion: reduce` media query that turns off transitions and animations.

Then run all three checks. Tab through `order.html` and note that a group of radio buttons gets only **one** Tab stop. The arrow keys choose inside the group.

The box below has a small version of the café.

{{exercise for-everyone}}

## Case study — TaskFlow's task list on a phone (solution: `Ex_TaskList`; first version: `Ex_TaskListBefore`)
- Wrap the table in `<section class="table-wrap" tabindex="0" aria-label="My tasks table">`, and add `.table-wrap { overflow-x: auto; }`.
- Run axe on `Ex_TaskListBefore` **at phone width**. Why does the scrollable-region problem only appear on a narrow screen?
- Fix the footer's contrast (`#777777` measures 4.47:1 on white, which is just below 4.5:1).

{{exercise scroll-table}}

## Independent practice A — About me, day and night (solution: `Ex_AboutMeDark`)
Give your About me page from Chapter 13 a dark mode:

- Move every colour into custom properties in `:root`.
- Add `@media (prefers-color-scheme: dark)` that redefines only those properties.
- Check the contrast of every text colour against its background in **both** modes (at least 4.5:1).
- Run axe. If it reports `landmark-one-main` and `region`, wrap your content in `<main>`.

{{exercise dark-about}}

## Independent practice B — the timetable and the club site (solutions: `Timetable`, `MiniSite`)
- Make the study timetable usable on a 320px phone. Use a scrolling wrapper, smaller padding in a `max-width: 600px` media query, and a `<main>` element.
- Give the garden club site a dark mode. Don't forget link colours: the browser's default blue is almost unreadable on a dark background.
- Test every page with only the keyboard, in both modes.

## Challenge — debug the accessibility of a page (start: `A11yBad`, solution: `A11yFixed`)
Before you look at the solution, find all **seven** problems that axe reports, and the **two** that it doesn't report. Fix them with HTML first, and add ARIA only where HTML can't do the job.

{{exercise fix-access}}

## Your own test, by hand
An automatic tool finds only some of the problems. Test one of your pages yourself, and write down the results next to the tool’s report:

| What to do | What you write down |
|---|---|
| Put the mouse away, and use only the Tab and Enter keys | Can you reach and use everything? Can you always see where you are? |
| Zoom to 200% | Is any text cut off or covered? |
| Read only the headings | Do they tell you what is on the page? |

Did you find something that the tool did not?

And a few questions to finish:

{{ask ch14-check}}

## Answers

Every solution is in `code/`. The screenshots in the lessons are real Chromium screenshots of these files, taken by `../shoot.py` with Playwright. The phone setup is 390×400 CSS pixels at device pixel ratio 2, with mobile emulation. The tablet is 768px wide, and the desktop is 1000px. The measurements were read back from the browser (`getBoundingClientRect`, `getComputedStyle`, `matchMedia`, `currentSrc`). The accessibility results come from **axe-core 4.14.0**, run inside the page, and the accessibility trees from Playwright's `aria_snapshot()`. All of these values are stored in `../shots/info.json`.

<details class="answer" markdown="1"><summary>Key results (real values)</summary>

| Demo | Result |
|---|---|
| NoViewport (phone) | `innerWidth` 980: the page is drawn 980px wide and shrunk; cards 305px wide |
| WithViewport (phone) | `innerWidth` 390; the three cards are squeezed to 120, 111 and 104px |
| MediaQuery | phone: one column, cards 358px · tablet (768px): a row, 237px each · desktop (1000px): body max 960px, cards 304px |
| ResponsiveImages | phone at DPR 1 → `coffee-400.jpg`; phone at DPR 2 → `coffee-800.jpg`; desktop at DPR 1.64, shown 800px wide → `coffee-1600.jpg` |
| DarkMode | light: body `rgb(255, 248, 238)`; dark: `rgb(29, 27, 38)` with text `rgb(236, 232, 225)` |
| ReducedMotion | normal: `transition-duration` 0.3s on `transform`; reduce: 0s, `none` |
| A11yBad | axe: 7 violations (image-alt critical; color-contrast 1.98:1, html-has-lang, link-name serious; landmark-one-main, page-has-heading-one, region moderate). Tab reaches only the link and the text box, never "Send" |
| A11yFixed | axe: 0. The note `#666666` measures 5.74:1. The tree shows banner, main, h1, a textbox named by its label, and button "Send". Tab: link → textbox → button |
| SunnyCafe | axe: 0 on all 4 pages, in light and dark mode. The first Tab focuses "Skip to main content"; Enter → `#main`; the next Tab → "See today's menu" |
| SunnyCafe on a phone | Chapter 13 version: header 91px tall, text 326px wide. This chapter: header 54px, text 358px |
| SunnyCafeTooWide | `order.html` made the page 437px wide (textarea 393px, fieldset 419px). Only the textarea rule: still 437. Only the fieldset rule: 425. Both: 390 |
| Touch targets (order page) | buttons 123×44 and 121×46; nav links 64×29, 62×29 and 80×29; checkboxes 13×13, but tapping the label ticks the box (tested) |
| Ex_TaskList (phone) | table needs 401px, 366px available. First version, axe: color-contrast (footer `#777777`, 4.47:1) and scrollable-region-focusable. Fixed: 0. Tab reaches the wrapper; 3× Right arrow scrolled it 35px (to its end) |

</details>

<details class="answer" markdown="1"><summary>Exercises</summary>

- **Guided 1**: the `max-width: 600px` block is section 10 of `SunnyCafe/css/style.css`. It works only because it comes after the rules it overrides.
- **Guided 2**: `fieldset { min-width: 0; }` and `textarea { max-width: 100%; }`. Both are needed.
- **Guided 3**: sections 2 (`:focus-visible`), 9 (skip link), 11 (dark mode: only variables) and 12 (reduced motion) of the stylesheet, plus the skip link, `aria-label="Main"` and `id="main"` in every page.
- **Case study**: `Ex_TaskList`. A named `<section>` was used instead of `<div role="region">`, because html-validate's `prefer-native-element` rule recommends the native element.
- **Practice A** (`Ex_AboutMeDark`): the first version had no `<main>`, so axe reported `landmark-one-main` and `region`. Wrapping the content in `<main>` fixed both.
- **Practice B** (`Timetable`, `MiniSite`): the timetable needed `<main>` too. The club site's first dark mode left links in the browser's default blue `#0000ee`, which axe measured at **1.58:1** on the dark card. A `--link` variable fixed it (email link: 8.91:1 light, 10.95:1 dark).

</details>

<details class="answer" markdown="1"><summary>Challenge — A11yBad</summary>

The seven axe findings are listed above. The two problems axe does **not** report:

1. `<div class="button">Send</div>`: it is not focusable, does nothing on Enter, and the tree shows only text "Send".
2. The input is named only by its placeholder ("Your name"). axe accepts that as a name, but placeholders disappear while typing. Use a real `<label>`.

</details>

<details class="answer" markdown="1"><summary>Checks run on this chapter's code</summary>

- html-validate 9.7.1 on every page: no errors, except `A11yBad`, which is broken on purpose. There it reports 4 errors: missing `lang`, a link with no text, an `<img>` with no `alt`, and a form without a submit button.
- stylelint 16.26.1 (recommended rules plus `declaration-property-value-no-unknown`) on every stylesheet: no errors.
- axe-core 4.14.0: as listed above. A zero result means axe found nothing, not that a page is perfect.
- Not done: testing with a real screen reader or on a physical phone. The phone results come from Chromium's mobile emulation.

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/14).
