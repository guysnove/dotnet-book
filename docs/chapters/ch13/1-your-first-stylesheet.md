---
chapter: 13
lesson: 1
---

# Your first stylesheet

## Why CSS? {: data-t="128" }

### Where we’re heading: the same HTML, styled

{{picture 13-002-0 | Where we’re heading: the same HTML, styled. e e file:///.../SunnyCafe/menu.html Home Menu Contact Sunny Café | Menu Drinks and food (prices include VAT) Item Details Price Coffee 250 ml €2.20 Tea 300 ml €1.80 Cake one slice (V) €3.75}}

Here’s where we’re heading. This is Sunny Café’s menu page, from Chapter 11, really open in the browser, with this chapter’s stylesheet. A coloured header, with the navigation on the right. The content on a white card. A clean table. And here’s the surprising part. Apart from adding one line to link the stylesheet, and removing the old border attribute from the table, the HTML is exactly the same as in Chapter 11. Every visual change you see comes from one CSS file. That’s the power of keeping content and looks separate: HTML says what things are, and CSS says how they look.

### And the same site, at night

{{picture 13-003-0 | And the same site, at night. file:///.../SunnyCafeNight/menu.html Sunny Café Home | Menu | Contact Menu Drinks and food (prices include VAT) Item Details Price Coffee 250 ml €2.20 Tea 300 ml €1.80 Cake one slice (V) €3.75}}

And here’s the same page with a night-time colour scheme. Same HTML. The stylesheet is identical too, except for eight lines at the top, which define the colours. You’ll see exactly how this works with custom properties, later in the chapter. TaskFlow will use this too. Every page of an ASP.NET Core application links to shared stylesheets, so the whole application looks consistent, and changing the design means changing a few files, not hundreds of pages.

### How the browser uses your CSS

{{picture 13-004-0 | How the browser uses your CSS. Read the HTMLink fo Read the CSS Match the rules Lay out and paint build the DOM tree its defaults, then your files one winning value per boxes, positions, colours property}}

Before writing any CSS, here’s what the browser does with it. It reads the HTML and builds the DOM tree, as you saw in Chapter 11. When it finds a link to a stylesheet, it downloads and reads it, on top of its own default styles. Then, for every element and every property, it works out which rule wins, and the final value. That’s the computed style: the values I’ll read back from the browser throughout this chapter, to prove what really happened.

And finally, it lays out the boxes, working out every size and position, and paints them on the screen. Whenever the page changes, or the window is resized, it does the layout again, which is how layouts can adapt to any screen.

## Your first stylesheet {: data-t="276" }

### FirstStyle: index.html

{{code 13/FirstStyle/index.html 1-14}}

Let’s write your first stylesheet. Here’s a tiny page, called FirstStyle, with a heading and two paragraphs. There’s one new line, line 7: a link element, in the head. `rel="stylesheet"` says what kind of file it is. And href is the path to the CSS file: `style.css`, in the same folder, using a relative path, just like links and images in Chapter 11. You met link in Chapter 11 too, for the favicon.

### FirstStyle: style.css

{{code 13/FirstStyle/style.css 1-13}}

And here’s `style.css`: a plain text file, like HTML, that you can write in VS Code. It contains three rules. The first rule starts with body: that’s the selector, saying which elements the rule applies to. Then curly braces. Inside are two declarations. Background color, colon, a colour, semicolon. Font family, colon, a list of fonts, semicolon. Each declaration is a property, a colon, a value, and a semicolon. The second rule selects every h1, and sets its color, with the American spelling, color. CSS always uses American spelling.

The value is a hex colour, which you’ll learn to read in a moment: this one is a warm red. And the third selects every p, and sets a dark grey colour, and a font size of 20 pixels.

### Before: no stylesheet

{{picture 13-007-0 | Before: no stylesheet. e e file:///.../FirstStyle/index.html Sunny Café Fresh coffee and cake in the heart of town. Open every day from 8:00.}}

To see the difference, I opened the page with the stylesheet blocked. This is the browser’s default look: a serif font, black text, white background.

### The browser’s own default styles

{{picture 13-008-0 | The browser’s own default styles. body margin 8px, font 'Times New Roman', 16px h1 font-size 32px, bold (700), margins 21.44px margins 16px above and below blue, underlined; purple once visited}}

Where does the plain look come from? Every browser has its own built-in stylesheet, called the user agent stylesheet. I asked Chromium for the computed values on the unstyled page. Here they are. The body has an eight pixel margin all round, which is why text never touches the window’s edge. The font is Times New Roman, at 16 pixels. An h1 is 32 pixels, bold, with about 21 pixels of margin above and below. Paragraphs have 16 pixel margins, which makes the gaps between them.

And links are blue and underlined. Your stylesheet doesn’t replace these defaults: it overrides them, one property at a time. That’s why the case study sets the body’s margin to zero: to remove that eight pixel gap. Other browsers have very similar defaults, but not always identical ones.

### After: with style.css

{{picture 13-009-0 | After: with style.css. e e file:///.../FirstStyle/index.html Sunny Café Fresh coffee and cake in the heart of town Open every day from 8:00.}}

And with the stylesheet. A cream background, Arial, a red heading, and larger, dark grey paragraphs. Notice that both paragraphs changed, with one rule, because the selector p matches every paragraph. To be sure the rules were applied, I asked the browser for the final, computed values. The h1’s color: RGB 181, 70, 43, which is the hex colour hash b 5462 b. The paragraphs: 20 pixels. The browser converts every colour to RGB numbers when it reports them. If your stylesheet seems to do nothing, check the link’s href first: a wrong path is the most common reason.

### The anatomy of a CSS rule

{{picture 13-010-0 | The anatomy of a CSS rule. pplie h1 (...) selector: which elements the declaration block color #b5462b ' property: what to change value: change it to what ends each declaration}}

Here’s a CSS rule, taken apart. The selector says which elements the rule applies to. Here, every h1. Then the declaration block, in curly braces, just like a block in C#. Inside, each declaration has a property, like color: what you want to change. A colon, and a value: what to change it to. And a semicolon at the end. Forget the semicolon, and the next declaration usually breaks too, silently. Every property name and value comes from a fixed list: you can’t invent them, and misspelling one makes the browser ignore it, without any message. You’ll see that happen later.

### Writing CSS in VS Code

{{picture 13-011-0 | Writing CSS in VS Code. New file style.css in the same folder as the page (or a css folder) Suggestions type a few letters of a property: VS Code lists matching ones Colour squares a small square shows each colour; click it for a colour picker Wavy lines VS Code underlines unknown properties as you type Save, thenrefresh the browser only reads the file again when you refresh}}

VS Code is very helpful with CSS, with no extensions needed. Here’s what to expect. Create a new file called `style.css`, next to your page, or in a css folder. Type a few letters of a property, and VS Code suggests matching names. After the colon, it suggests valid values. This is the easiest way to learn what exists. Next to every colour, VS Code shows a small coloured square. Click it to open a colour picker.

If you misspell a property, VS Code underlines it with a wavy line, and hovering explains the problem. Read those warnings. And after saving, refresh the browser to see the change. If nothing changes, try a hard refresh, with Control and F5, or Command, Shift, and R on a Mac, because browsers sometimes keep an old copy of a stylesheet.

## Three ways to add CSS {: data-t="630" }

### ThreeWays: inline, internal and external

{{code 13/ThreeWays/index.html 4-19}}

There are three ways to add CSS to a page. This page, ThreeWays, uses all three. Inline: a style attribute on the element itself, on line 15. It only affects that one element. Internal: a style element in the head, on lines 8 to 12, with rules inside. They only affect this one page. And external: a link to a separate CSS file, on line 7. This is the best way, because one file can style every page of a site. Change it once, and every page changes. The browser also downloads it once and remembers it, so other pages load faster.

### ThreeWays, in the browser

{{picture 13-013-0 | ThreeWays, in the browser. e e file:///.../ThreeWays/index.html Inline: on the element itself Internal: in a style element in the head External: in a separate .css file (the best way)}}

The real screenshot: green from the inline style, orange from the internal style element, and purple from the external file. All three work. But inline styles mix looks back into the HTML, and they’re hard to change across a whole site. So in this course, you’ll put nearly all CSS in external files. You’ll still see inline styles sometimes, for example when a program sets a style for one element. And one thing to know for later: if rules disagree, an inline style beats rules from style sheets. You’ll see why when we reach specificity.
