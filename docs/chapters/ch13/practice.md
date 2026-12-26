---
chapter: 13
---

# Practice for chapter 13

Write your page in the box and select “Check my answer”. You see your page while you type, and the check tells you what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The course’s own answers are at the end of the page, and each one opens only when you select it.

Open any `.html` file in `code/` by double-clicking it. After each change, save your `.css` file and refresh the browser (Ctrl+F5 or Cmd+Shift+R forces a fresh copy). Check every stylesheet with stylelint (see resources.md).

## Guided exercise 1 — style your About me page (solution: `Ex_AboutMe`)
Copy Chapter 11's About me page and add `<link rel="stylesheet" href="style.css">`. Then:
- Make the body a readable column: `max-width: 640px; margin: 40px auto;`, plus a little side padding and `line-height: 1.6`.
- Use a serif font for text and a sans-serif font for headings.
- Pick one accent colour for headings and links, and a different one for `strong`.
- Style `a:hover, a:focus` with a light background.

{{exercise style-about}}

## Guided exercise 2 — the recipe as a card (solution: `Ex_Recipe`)
- A centred column, 720px at most, on a warm background.
- The picture floats right, with rounded corners, a white border and a soft shadow.
- Each `h2` gets a coloured bar (`border-left`).
- The lists become white rounded panels.

{{exercise style-recipe}}

## Guided exercise 3 — TaskFlow's task list (solution: `Ex_TaskListPage`)
- A dark header bar using flexbox: TaskFlow on the left, the nav on the right.
- A clean table: `border-collapse: collapse`, padding, and a line under each row.
- Restyle `mark` (the overdue dates) as a red badge.
- A small grey footer.

{{exercise style-tasks}}

## Challenge — a night theme (solution: `SunnyCafeNight`)
Copy `SunnyCafe` and change **only** the custom properties in `:root`. Check contrast: at least 4.5:1 for text. When the brand colour becomes light, `--on-brand` must become dark.

The box below has a small version of the café, with the same variables.

{{exercise night-theme}}

## Independent practice A — style the timetable (solution: `Timetable`)
Use collapsed borders, a dark header row, and light row headings (`tbody th`). Highlight the `rowspan` cell with the attribute selector `td[rowspan]`. The solution also removes the old `border="1"` attribute.

{{exercise style-timetable}}

## Independent practice B — a theme for the club site (solution: `MiniSite`)
Write one shared stylesheet for Chapter 11's three club pages. Build it on three custom properties. Give the site a coloured header and a centred white `main` card (`max-width` plus `margin: 24px auto`).

## Predict, then check
- `PredictCascade`: predict the colour of all four paragraphs before you open it.
- `Cascade`: predict the colours of its three paragraphs.

{{ask ch13-colours}}

## Debugging hunt (`FixMeCss`; fixed: `FixMeCssFixed`)
The card should have a green border, and the title should be large and green. Find the two mistakes. Use stylelint, and use Inspect → Styles in your browser.

{{exercise fix-css}}

## Step by step (`StepByStep/step1.html` … `step5.html`)
Rebuild the card yourself, one step at a time. Refresh after every step.

## Answers

Every solution is in `code/`. The screenshots in the lessons are real Chromium screenshots of these files. The measurements came from the browser's computed styles (`getComputedStyle`) and element sizes (`getBoundingClientRect`), read back by `../shoot.py`. Contrast ratios were calculated with the standard WCAG formula.

<details class="answer" markdown="1"><summary>Key results (real values)</summary>

| Demo | Result |
|---|---|
| FirstStyle | h1 colour `rgb(181, 70, 43)` (= #b5462b); p font-size 20px |
| Cascade | plain p: green (the later of two equal rules); `.note`: purple; `#warning`: red |
| PredictCascade | One: blue · Two: **purple** · Three: red · Four: orange. `.special` (green) never wins: `.menu p` and `p.special` are both 0-1-1, so the later `p.special` wins |
| BoxModel | width 300 + padding 2×20 + border 2×5 = **350px**; vertical margins collapse (30px gap, not 60) |
| BorderBox | content-box 350px, border-box 300px |
| Inheritance | h2 and p inherit the brown colour and the font; borders are not inherited (0px); the link keeps the browser's blue `rgb(0, 0, 238)` |
| TextFonts | 2.5rem = 40px; 1.4rem = 22.4px; 0.8rem = 12.8px |
| FlexCards | three cards, 301px wide each, with equal heights |
| GridCards | 1000px window: 4 columns; 520px window: 2 columns. Same CSS |
| GridAreas | the layout is correct, but the header and main stay grey: `.layout > *` (a class) beats `header` / `main` (elements) |
| Typo | `colour` is ignored (h1 black); `24 px` is ignored (16px) |
| Default styles | body margin 8px, Times New Roman, 16px; h1 32px; p margins 16px |

</details>

<details class="answer" markdown="1"><summary>Exercises</summary>

- **Ex_AboutMe**: the centred column (`max-width` + `margin: 40px auto`) and `line-height: 1.6` make the biggest difference.
- **Ex_Recipe**: `float: right` on the image, with `margin: 0 0 16px 16px` so the text keeps clear of it.
- **Ex_TaskListPage**: `header { display: flex; justify-content: space-between; align-items: center; }`, and `mark` restyled as a badge.

</details>

<details class="answer" markdown="1"><summary>Challenge — night theme</summary>

Only lines 5–12 of `css/style.css` change (`diff` shows nothing else). Contrast: light text on the dark card is 11.82:1; dark text on the gold header is 7.71:1.

</details>

<details class="answer" markdown="1"><summary>Debugging hunt — FixMeCss</summary>

1. `.Card` doesn't match `class="card"`, because class names are case-sensitive. The card's computed border is 0px. Stylelint can't find this one, because it doesn't read the HTML.
2. A missing `;` after `color: #2e8b57` makes the colour and the font-size one invalid value, so both are dropped. Stylelint reports `Missed semicolon  CssSyntaxError`.

Fixed version: border 2px, title `rgb(46, 139, 87)` at 32px.

</details>

<details class="answer" markdown="1"><summary>Case study — SunnyCafeBug</summary>

1. `menu.html` links `CSS/style.css`, but the folder is `css`. The page is unstyled on Linux. Chapter 11's LinkChecker reports `menu.html: broken link to "CSS/style.css"`.
2. `h2 { colour: … }`: stylelint reports `76:3 Unexpected unknown property "colour"`. The h2 is computed as `rgb(43, 43, 43)` instead of `rgb(181, 70, 43)`.

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/13).
