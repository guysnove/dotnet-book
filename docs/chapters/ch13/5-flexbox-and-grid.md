---
chapter: 13
lesson: 5
---

# Flexbox and Grid

## Layout {: data-t="3012" }

### Two layout tools: flexbox and grid

| Flexbox: `display: flex` | Grid: `display: grid` |
| --- | --- |
| Lays items out in one direction: a row or a column | Lays items out in rows and columns at once |
| Great for nav bars, toolbars, rows of cards | Great for whole-page layouts and galleries |
| Spaces and aligns items for you | You design the grid; items fill it |
| The content decides the sizes | The grid decides the sizes |

Now layout: placing boxes next to each other. Before 2017, this was genuinely hard in CSS. Today there are two excellent tools, and every modern browser supports both. Flexbox lays items out in one direction: a row, or a column. It’s perfect for a navigation bar, a toolbar, or a row of cards. It spreads the items out and lines them up for you. Grid lays items out in rows and columns at the same time. It’s perfect for a whole page layout, with a header, a sidebar, and main content, or for a gallery. Professionals use both, often on the same page: grid for the big structure, flexbox inside the pieces.

## Flexbox {: data-t="3067" }

### FlexNav: a navigation bar

{{code 13/FlexNav/style.css 1-16}}

Here’s a navigation bar with flexbox. The HTML is a header containing a paragraph with the café’s name, and a nav with a list of three links. `display: flex`, on the header, turns it into a flex container. Its children, the logo and the nav, become flex items, and sit side by side in a row. `justify-content: space-between` pushes the first item to the left and the last to the right, with all the free space between them. `align-items: center` lines them up vertically, through the middle.

{{code 13/FlexNav/style.css 21-36}}

The list is a flex container too, so its three links sit in a row. `gap` puts 20 pixels between them. And `list-style: none` removes the bullets, with the list’s default margin and padding. And the links are white, with no underline, until the mouse is over them.

### FlexNav, in the browser

{{picture 13-077-0 | FlexNav, in the browser. Screenshot. Chromium; Sunny Café Home Menu Contact}}

The real screenshot: a red bar, with the café’s name on the left and three links on the right, all lined up. The browser’s measurements: the logo starts 24 pixels from the left, the padding. The last link ends at 976, exactly 24 pixels from the right edge of the thousand-pixel window. Notice that this is still a list of links in the HTML. A screen reader still announces a navigation region with a list of three links. Flexbox changed only how it looks. Most navigation bars on the web are built exactly like this.

### FlexCards: a row of equal cards

{{code 13/FlexCards/style.css 3-17}}

A second flexbox example: three cards in a row, from a div with class cards, containing three articles. The container has `display: flex`, with a gap of 16 pixels. And each card has `flex: 1`. That means: grow to share the available space equally. Without it, each card would only be as wide as its own text.

### FlexCards, in the browser

{{picture 13-079-0 | FlexCards, in the browser. Screenshot. Today's cakes; Sponge Light and simple. €3.75; Lemon tart; Sharp and sweet, with a crisp base. €3.50; Chromium; Carrot cake; With walnuts. €3.95}}

The real screenshot. Three cards of equal width, measured at 301 pixels each, and equal height, 148 pixels, even though the lemon tart’s text is longer. By default, flex items in a row stretch to the height of the tallest one. Before flexbox, getting equal-height columns needed clever tricks.

### Flexbox properties you’ll use most

| Property | On | Does |
| --- | --- | --- |
| `display: flex` | container | Makes the children flex items, in a row |
| `flex-direction: column` | container | Stacks them vertically instead |
| `justify-content` | container | Spreads items along the row: start, center, space-between… |
| `align-items` | container | Lines items up across: stretch, center, start… |
| `gap` | container | Space between items |
| `flex-wrap: wrap` | container | Lets items move onto a new line |
| `flex: 1` | item | Grow to share the free space |

Here are the flexbox properties you’ll use most. Notice that most of them go on the container, not on the items. `display: flex`, to start. `flex-direction: column`, to stack items vertically, for example on a phone. `justify-content`, along the row. `align-items`, across the row. `gap`, for spacing. `flex-wrap`, which lets items wrap onto a new line when there isn’t room. The case study’s header uses it, so the navigation moves below the name on a narrow screen. And `flex: 1`, on an item, to make it grow.

### justify-content, side by side

{{picture 13-081-0 | justify-content, side by side. A screenshot of the page in the browser. The text of the lesson describes it.}}

The property `justify-content` is easiest to understand by seeing it. This page, FlexJustify, has five flex rows, each with three items, and a different value of `justify-content`. In the real screenshot, `flex-start` packs the items at the start. `center` packs them in the middle. `flex-end` packs them at the end. `space-between` puts the first and last items at the edges, with equal space between. And `space-around` gives every item equal space on both sides. Try changing the values yourself in the developer tools’ Styles pane: you can edit CSS live, and see the result immediately.

### How do I centre something?

| You want to centre… | Use |
| --- | --- |
| Text inside its box | `text-align: center` |
| A box with a width, horizontally | `margin: 0 auto` (or `margin-inline: auto`) |
| Items in a row, horizontally | `display: flex; justify-content: center` |
| Items vertically, inside a taller box | `display: flex; align-items: center` |
| One thing in the exact middle | `display: grid; place-items: center` |

“How do I centre something?” is probably the most searched CSS question ever. Here’s the answer, depending on what you’re centring. Text inside its box: `text-align: center`. A box that has a width, horizontally: `margin: auto` on the left and right, as the case study’s main card does. Items in a flex row, horizontally: `justify-content: center`. Items vertically, inside a taller box: `align-items: center`, as the nav bar did. And one thing in the exact middle of a box: `display: grid`, with `place-items: center`. Two lines that used to take a dozen.

{{sim flex}}

## Grid {: data-t="3374" }

### GridLayout: a whole page

{{code 13/GridLayout/style.css 1-16}}

Now grid. Here’s a page layout with a header, a sidebar, main content, and a footer, which are four children of a div with the class page. `display: grid` makes the page a grid container. `grid-template-columns` sets two columns: `200px` and `1fr`. The unit `fr` means a fraction of the remaining space. So the second column takes everything that’s left. `grid-template-rows` sets three rows: 60, 180, and 50 pixels high. And `gap` puts ten pixels between them.

{{code 13/GridLayout/style.css 19-34}}

The children fill the grid in order: one item per cell. But the header and footer should stretch across both columns. `grid-column: 1 / 3` means: from grid line 1 to grid line 3, which is both columns.

{{code 13/GridLayout/style.css 6-21}}

And the selector on line 13, `.page > *`, means: every direct child of `.page`. The greater-than sign is the child combinator: unlike a space, it only matches direct children.

### GridLayout, in the browser

{{picture 13-086-0 | GridLayout, in the browser. A picture. The text of the lesson describes it.}}

The real screenshot: a header across the top, a sidebar, the main content, and a footer across the bottom. The browser measured the sidebar at exactly 200 pixels, and the main content at 758: everything else, after the ten-pixel gap. This is the classic shape of a web application, and TaskFlow will have a similar one. In the HTML, the elements are simply in order. Grid does all the placing.

### GridCards: cards that wrap by themselves

{{code 13/GridCards/style.css 1-16}}

And a grid that adapts to the screen by itself. Seven menu items, in a div with class grid. Line 8 is a famous one: `repeat(auto-fill, minmax(180px, 1fr))`. In plain words: make as many columns as fit, each at least 180 pixels wide, and share any extra space equally. No phone-specific rules needed.

### GridCards, in a wide window

{{picture 13-088-0 | GridCards, in a wide window. Screenshot. Chromium (window 1000px wide); Menu; Coffee Tea Hot chocolate Sponge; Lemon tart Carrot cake Scone}}

In a window a thousand pixels wide, the real result: four columns, so the seven items need two rows.

### GridCards, in a narrow window

{{picture 13-089-0 | GridCards, in a narrow window. Screenshot. Chromium (window 520px wide, shown larger); Menu Coffee Tea Hot chocolate Sponge Lemon tart Carrot cake; Scone}}

And the same page in a window 520 pixels wide, like a large phone. Now only two columns fit, so the browser made four rows. Same CSS, no changes. Designing pages that adapt to every screen size is called responsive design, and it’s the main topic of the next chapter.

### Grid template areas: a layout you can read

{{code 13/GridAreas/style.css 3-18}}

Grid has one more beautiful feature: you can draw the layout with words. Here’s a page with header, nav, main, aside, and footer elements. `grid-template-areas` lists the rows as strings, with a name for each cell. The header spans all three columns. Then nav, main, and aside. Then the footer across all three. You can almost see the page in the CSS.

{{code 13/GridAreas/style.css 12-27}}

And each element says which area it goes in, with `grid-area`. Lines 23 and 25 also try to give the header a pink background, and the main a green one.

### Grid areas, and a specificity surprise

{{picture 13-092-0 | Grid areas, and a specificity surprise. Header; Nav Main Aside; Footer}}

The real screenshot. The layout is exactly as drawn: the header across the top, nav, main, and aside in a row, and the footer. The browser measured the nav and aside at 160 pixels each, and the main at 632. But look at the colours: everything is pale grey. The header isn’t pink and the main isn’t green. I didn’t plan this, and it’s a perfect real example of specificity. `.layout > *` contains a class, so it beats header and main, which are just element names.

Its grey background wins, wherever the rules are in the file. The fix is to make the colour rules at least as specific, for example `.layout > header`. Or, better, to give each area a class. When a style mysteriously doesn’t apply, specificity is the first thing to suspect, and the Styles pane will show your rule crossed out.

### Common layouts, and the tool for each

| Layout | Tool | Key lines |
| --- | --- | --- |
| Logo left, links right | flexbox | `justify-content: space-between` |
| A row of equal cards | flexbox | the items get `flex: 1` |
| Header, sidebar, main, footer | grid | `grid-template-areas` |
| A gallery that wraps | grid | `repeat(auto-fill, minmax(180px, 1fr))` |
| A centred reading column | max-width | `max-width: 720px; margin: 0 auto` |
| A badge on a corner | position | relative parent, absolute badge |

Here’s a summary of the layouts you’ve built, and the tool for each. Most web pages are made of these few patterns. Logo on the left and links on the right: flexbox with `space-between`. A row of equal cards: flexbox, with `flex: 1` on the items. A page with a header, sidebar, main, and footer: grid, ideally with template areas. A gallery that wraps by itself: grid with `auto-fill` and `minmax`. A centred reading column: just a `max-width` and `margin: auto`. And a badge on a corner: `position: relative` on the parent, `absolute` on the badge.
