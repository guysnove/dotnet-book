---
chapter: 13
lesson: 6
---

# Variables, forms and tables

## Custom properties {: data-t="3721" }

### Custom properties: define a value once

{{code 13/Variables/style.css 1-16}}

Imagine the café changes its brand colour. In a big stylesheet, the old red might appear 40 times. Custom properties, often called CSS variables, solve that. Here’s a stylesheet called Variables. The colon root selector matches the html element, the root of the page. Inside, custom properties: names that start with two dashes, like `--brand`, with a value. Because they’re on the root, every element inherits them.

{{code 13/Variables/style.css 10-30}}

And wherever the value is needed, you write var, and the name in brackets. The body’s text colour, the banner’s background and border, the heading, and the button all use the variables.

### Custom properties, in the browser

{{picture 13-096-0 | Custom properties, in the browser. e e file:///.../Variables/index.html Sunny Café Our colours are defined once, at the top of the stylesheet}}

The real screenshot. A pale banner with a red border, a red heading, and a red button. The browser computed the button’s background as RGB 181, 70, 43, which is the value of `--brand`, and its corner radius as eight pixels, from `--radius`. Now changing the brand colour means changing one line. And as you saw at the start of the chapter, changing the eight colour lines in the case study’s root rule created a whole night-time theme. Variables also give names to your design decisions: brand is much easier to understand than hash b 5462 b.

### The case study’s colour variables

{{picture 13-097-0 | The case study’s colour variables. Variable Day Night Used for --brand #b5462b #e0a43a header, headings, links, buttons --on-brand HffTTT #1d1b26 text on the brand colour --cream #fff8ee #1d1b26 page background --paper HFT #2a2836 the main content card --text #2b2b2b #ece8e1 normal text --muted #6d6458 #b3acOf captions, small print}}

Here’s a preview of the variables you’ll see in the case study, with their day and night values. Brand, the main colour: red by day, gold by night. On brand: the colour of text placed on the brand colour. White on red, but dark on gold. Cream and paper: the page background, and the content card. And text and muted: normal text, and quieter text for captions. Notice the names describe each colour’s job, not the colour itself. That’s what makes a theme possible: by night, cream isn’t cream at all, but the name still says where it’s used. Some teams prefer names like page background for exactly that reason.

## Styling forms {: data-t="3877" }

### StyledForm: making forms friendlier

{{code 13/StyledForm/style.css 1-16}}

Now let’s style a form, like the ones from Chapter 12. The HTML is a normal form with three labelled inputs and a button. The form itself becomes a white card, at most 360 pixels wide. Max width means it can shrink on a small screen, but never grows wider than that.

{{code 13/StyledForm/style.css 27-42}}

Labels become blocks, so each one sits on its own line above its input, the layout recommended in Chapter 12. Inputs fill the width, with border box so the padding doesn’t make them overflow, a larger font, and rounded corners.

{{code 13/StyledForm/style.css 35-50}}

`input:focus` styles the box that has the keyboard focus: a thick orange outline. Never remove focus outlines without replacing them: keyboard users need to see where they are.

### StyledForm, with the focus in Email

{{picture 13-101-0 | StyledForm, with the focus in Email. e e file:///.../StyledForm/index.html Book a table Name [ Email Guests [2}}

And the button: brand colour, no border, rounded, with a darker colour on hover. Cursor pointer shows the hand pointer over it.

The real screenshot, with the keyboard focus in the email box. Bold labels above full-width boxes, and the focused box clearly outlined in orange. Compare that with the plain forms of Chapter 12: the HTML is the same kind, but the form is much easier to use.

## Styling tables {: data-t="3977" }

### StyledTable: readable data

{{code 13/StyledTable/style.css 1-16}}

And a table. Here’s a stylesheet for a menu table, with no border attribute in the HTML. Border collapse collapse merges the borders of neighbouring cells into single lines. Without it, every cell has its own separate border, with gaps between them.

{{code 13/StyledTable/style.css 21-36}}

Cells get padding, and a light line underneath. Header cells get the brand colour. Tbody `tr:nth` child even selects every even row: the second, fourth, and so on. It gives them a faint background, called zebra stripes, which helps the eye follow a row across.

### StyledTable, in the browser

{{picture 13-105-0 | StyledTable, in the browser. eo e file:///.../StyledTable/index.html Sunny Café menu Item Size Price Coffee 250 ml €2.20 Tea 300 ml €1.80 Hot chocolate 300 ml €2.60 Cake one slice €3.75}}

And dot num aligns prices to the right, so the decimal points line up.

The real screenshot: a clear caption, a red header row, comfortable padding, zebra stripes, and prices lined up on the right. Compare it with the plain tables of Chapter 11. TaskFlow’s task list will be styled in exactly this way.

### Organising a stylesheet

{{picture 13-107-0 | Organising a stylesheet. Variables first, then general rules, then parts General rules are easy to override later Comment each section /* 5. Tables */ makes things easy to find Mostly classes, few ids Keeps specificity low and predictable Name classes by meaning .price, not .green-bold One property per line Easier to read, and to compare changes Run stylelint Catches typos and invalid values}}

Before the exercises, some habits for organising a stylesheet. You’ll see all of them in the case study. Put variables first, then general rules, like body and links, then the rules for specific parts of the page. Comment each section, so you can find things. Use mostly classes, and few ids, to keep specificity low and predictable. Name classes by what they mean, not how they look. `.price` still makes sense when the price turns blue. Dot green bold doesn’t. Write one property per line. And run stylelint before you call anything finished.

## Guided exercise 1 {: data-t="4101" }

### Exercise 1: style your About me page

{{picture 13-108-0 | Exercise 1: style your About me page. Link it copy Chapter 11's About me page, and link a new style.css body: max-width 640px, centred with margin auto, A readable column line-height 1.6 Fonts a serif font for text, a sans-serif font for headings Colour one accent colour for headings and links; a different one for strong Focus a:hover and a:focus with a light background}}

Guided exercise one: style your About me page from Chapter 11. Copy it into a new folder, and add a link to a new `style.css` file. Make the text a readable column: a max width of 640 pixels on the body, centred with margin auto, and a line height of 1.6. Very long lines are tiring to read. Use a serif font for the text, and a sans-serif font for the headings. Pick one accent colour for the headings and links, and a different one for strong text. And give links a light background on hover and on focus, so keyboard users see it too.

<details class="answer" markdown="1"><summary>Show the answer</summary>

Here’s one answer. The body: a centred column with max width 640 margin 40 pixels top and bottom and auto left and right, a little padding for small screens, a serif font, and a line height of 1.6.

{{code 13/Ex_AboutMe/style.css 1-15}}

The headings share a sans-serif font and a blue, and the h1 gets a line underneath, made with border bottom.

{{code 13/Ex_AboutMe/style.css 19-34}}

And strong is red, links are blue, with a light background on hover and focus. A grouped selector covers both states in one rule.

</details>

### Exercise 1: before

{{picture 13-112-0 | Exercise 1: before. e e file:///.../Ex_AboutMe/index.html Hi, I'm Sam I'm learning to build web applications with C# and ASP.NET Core. Things I like + Hiking « Board games * Good coffee My goals this year 1. Finish this course 2. Build TaskFlow 3. Publish my first website Find out more about the web at MDN Web Docs}}

Here’s the page before: the same HTML, with the stylesheet blocked, really in the browser.

### Exercise 1: after

{{picture 13-113-0 | Exercise 1: after. e e file:///.../Ex_AboutMe/index.html Hi, I'm Sam I'm learning to build web applications with C# and ASP.NET Core. Things I like + Hiking « Board games * Good coffee My goals this year}}

And after. A calm centred column, blue sans-serif headings with a line under the main one, and the two strong words in red. The same content, much more inviting. A max width and a line height alone make a huge difference to any page of text.

## Guided exercise 2 {: data-t="4242" }

### Exercise 2: style the recipe as a card

{{picture 13-114-0 | Exercise 2: style the recipe as a card. a centred column, 720px at most, on a warm @ Page background float it to the right, with rounded corners, a white border @ Picture and a shadow a coloured bar on the left of each h2 (border-left) ® Headings 4) Lists white rounded panels, with more line spacing}}

Guided exercise two: style the recipe page from Chapter 11. A centred column, at most 720 pixels, on a warm background. Float the picture to the right, so the text flows around it, with rounded corners, a white border, and a soft shadow. Float is an older layout tool, but it’s still the right one for letting text wrap around a picture. Give each h2 a coloured bar on its left, with border left. And make both lists white, rounded panels.

<details class="answer" markdown="1"><summary>Show the answer</summary>

Here’s one answer. The image floats right. Its margin is zero on top and right, and 16 pixels below and on the left, which keeps the text away from it. The h2 bar is a six pixel left border, with padding so the text doesn’t touch it.

{{code 13/Ex_Recipe/style.css 12-27}}

And the lists: white, rounded, with 36 pixels of left padding to leave room for the bullets and numbers.

{{code 13/Ex_Recipe/style.css 18-33}}

{{picture 13-117-1 | Exercise 2, in the browser. e e file:///.../Ex_Recipe/index.html Simple sponge cake Serves 8 - Takes about 45 minutes. | Ingredients . 200 g flour . 200 g sugar al . 200 g butter 4 eggs | Method}}

The real screenshot. The cake picture floats on the right, in a white frame with a shadow, and the ingredients flow beside it. Each heading has its red bar. And the ingredients sit in a white panel.

</details>

### Images that fit their space

{{code 13/ImagesFit/style.css 3-18}}

Images need special care in CSS. Here’s a page with a picture I generated for this test, 1,600 by 900 pixels: much wider than the space it’s in. The frame is 420 pixels wide. The image has max width a hundred percent, and height auto. That means: never be wider than your container, and keep your proportions. This one rule stops big images from breaking layouts, especially on phones. Display block removes a small gap that inline images leave underneath.

{{code 13/ImagesFit/style.css 11-26}}

And three square thumbnails, 140 by 140 with three values of object fit. Fill stretches the picture. Cover fills the square and crops the edges. Contain fits the whole picture inside, leaving empty space.

### Images that fit, in the browser

{{picture 13-120-0 | Images that fit, in the browser. e e file:///.../ImagesFit/index.html SS Ss — Sea eee ee ee ee ee eee #6 @] «|}}

The real screenshot. The big picture shrank to fit the dashed frame: the browser measured it at 420 by 236 pixels, the same 16 by nine shape as the original, which is 1600 by 900. And below, the three thumbnails. Fill has squashed the round cup into an oval. Cover shows a perfect circle, with the sides cropped off. Contain shows the whole picture, small, with grey bars above and below. For photos in cards and galleries, cover is almost always what you want.

## Guided exercise 3 {: data-t="4457" }

### Exercise 3: style TaskFlow’s task list

{{picture 13-121-0 | Exercise 3: style TaskFlow’s task list. flexbox: TaskFlow on the left, the nav on the right, on a @ Header bar dark blue collapsed borders, padding, a line under each row, a @ Table light header row (@) Overdue style mark as a red badge instead of yellow highlighter 4) Footer small and grey}}

Guided exercise three: style TaskFlow’s task list page from Chapter 11. A dark blue header bar, with flexbox: TaskFlow on the left, the nav on the right. A clean table: collapsed borders, padding, a line under each row, and a light header row. The overdue dates use the mark element. Restyle it as a red badge, instead of the yellow highlighter. And a small, grey footer.

<details class="answer" markdown="1"><summary>Show the answer</summary>

Here’s one answer. The header: flexbox with space between, centred vertically, on dark blue. The h1 loses its margin, and the links turn white.

{{code 13/Ex_TaskListPage/style.css 7-23}}

The table: the full width up to 720 pixels, collapsed borders, padded cells, and lines between rows.

{{code 13/Ex_TaskListPage/style.css 48-63}}

And mark becomes a pale red badge with dark red bold text and rounded corners. That’s the beauty of styling an element by its meaning: every overdue date in the app gets the same look automatically.

</details>

### Exercise 3: before

{{picture 13-125-0 | Exercise 3: before. e e file:///.../Ex_TaskListPage/index.html TaskFlow M My tasks | Projects | Sign out y tasks | Frojects | 91gn out My tasks 4 open tasks, 2 overdue Title Due [Done [Priority ] ‘Write report 02 Nov (overdue) High C] ‘Call supplier |High 05 Nov C] [Renew licence |Medium|03 Nov (overdue) U] (Plan team lunch |Low no due date TaskFlow - a static preview, built in Chapter 11}}

Before, with the stylesheet blocked: Chapter 11’s plain page.

### Exercise 3: after

{{picture 13-126-0 | Exercise 3: after. e e file:///.../Ex_TaskListPage/index.html TaskFlow My tasks | Projects | Sign My tasks 4 open tasks, 2 overdue | Done | Title Priority | Due Write report High | | | 02 Nov (overdue) | | Call supplier High | 05 Nov Renew licence Medium | | | 03 Nov (overdue) | | Plan team lunch Low I no due date TaskFlow - a static preview, built in Chapter 11}}

And after. A proper application header, a clean table, and red overdue badges. It’s starting to look like a real web application, and it’s still the same HTML. When TaskFlow’s pages are generated by C# from Chapter 17, they’ll link a stylesheet just like this one.
