---
chapter: 14
lesson: 1
---

# Phones, the viewport and media queries

## Why this matters {: data-t="134" }

### A page without one line of HTML, on a phone

{{picture 14-002-0 | A page without one line of HTML, on a phone. Today's cakes Lemon tart Carrot cake Sponge Wi wats, Today's cakes Ugh and snp. ‘Sharp and sweet. Sponge Lemon Carrot tart cake Light and simple. Sharp and With sweet. walnuts. No viewport line: drawn 980px wide With the viewport line: 390px wide}}

Let’s start with a surprise. Here’s a simple page: a heading, and three cake cards side by side. On the left, it’s open on a phone screen, 390 pixels wide, which is the size of a typical modern phone. Look how tiny everything is. You’d have to zoom in with two fingers to read it. The page has no mistakes in its HTML or its CSS. It’s missing just one line in the head. When I asked the browser how wide it thought the page was, it said 980 pixels.

The phone pretended to be a small desktop screen, drew the page at that width, and then shrank the whole picture to fit. On the right is the same page, with that one line added. Now the browser uses the phone’s real width: 390 pixels. The text is a normal, readable size. You’ll see this line, the viewport line, in a moment. But notice that the right-hand version isn’t perfect either. The three cards are squeezed: the narrowest is only 104 pixels wide, so lemon tart and carrot cake each break onto two lines. A layout made for a wide screen doesn’t automatically suit a narrow one. Fixing that is what media queries are for.

### Two ideas, one goal: a page that works for everyone

{{picture 14-003-0 | Two ideas, one goal: a page that works for everyone. Responsive design Accessibility One page that adapts to any screen: phone, A page that everyone can use: with a tablet, laptop or a large monitor. No keyboard, a screen reader, zoom, high separate mobile site. contrast or less motion.}}

So this chapter has two big ideas. Responsive design: one page, with one set of HTML, that adapts its layout to the screen it’s on. Years ago, some companies built a separate mobile website. Today, almost everyone builds one responsive site instead, and that’s what you’ll learn. And accessibility, often written as a 11 y, because there are 11 letters between the a and the y. An accessible page works for people with different abilities: people who are blind and use a screen reader, people who can’t use a mouse and use only a keyboard, people with low vision who zoom in a long way, and people who feel unwell when things move on the screen.

These two ideas belong together, because they share one goal: your page shouldn’t assume anything about the person using it. Not the size of their screen, not whether they use a mouse, and not whether they can see colours clearly.

### Why accessibility is part of the job

{{picture 14-004-0 | Why accessibility is part of the job. Many people the World Health Organization estimates about 1.3 billion people (16%) live with a significant disability a broken arm, bright sunlight on a phone, a noisy Everyone, sometimes train, getting older The law many countries require accessible websites for public services and, more and more, for businesses clear labels, good contrast and a working keyboard help Better for …}}

Why should you, as a web developer, care about accessibility from the very beginning? First, because it affects a lot of people. The World Health Organization estimates that about 1.3 billion people, around one in six people in the world, live with a significant disability. Second, because everyone needs it sometimes. If you break your arm, you might use only a keyboard. Bright sunlight on a phone makes low contrast text impossible to read. And as people get older, their eyesight and hands change.

Third, the law. Many countries require websites to be accessible, especially public services, and more and more, businesses too. The rules usually point to one international standard, called WCAG, which you’ll meet later in this chapter. Exactly which law applies depends on where you are, so in a real job, your company will tell you which rules you must follow. And finally, accessible pages are simply better for everyone. Clear labels, readable text, and a page that works with the keyboard make life easier for every visitor.

The good news: most of it is just using HTML the way it was designed, which you’ve been doing since Chapter 11.

### The plan for this chapter

{{picture 14-005-0 | The plan for this chapter. The viewport Media queries Flexible content one line every page needs layouts for each screen size images, tables and forms that fit User preferences Accessibility checks Sunny Café, for everyone dark mode, reduced motion axe, the keyboard, the accessibility tree the whole site, on every screen}}

Here’s the plan. First, the viewport line. Then media queries, which change the layout at different screen widths. Then making content flexible: images, tables, and forms that never stick out of a small screen. Then two settings people choose on their own device: dark mode, and reduced motion. Then accessibility: finding problems with a free checking tool, testing with the keyboard, and looking at the page the way a screen reader sees it. And finally, you’ll put it all together on Sunny Café’s website, so it works on every screen, and for every person. Along the way, I found a real bug in the café’s order form on a phone, and you’ll see exactly how I found it, and fixed it.

## The viewport {: data-t="447" }

### WithViewport: index.html

{{code 14/WithViewport/index.html 1-17}}

Here’s the line that made the difference. This is the page that looked right on the phone. Line 5: a meta element, in the head, with `name="viewport"`. The viewport is the area of the screen where the page is drawn. The content attribute gives two settings, separated by a comma. `width=device` width means: make the page as wide as the device’s screen, in CSS pixels. On our phone, that’s 390. And initial scale equals one means: start at normal size, with no zooming in or out. Without this line, phone browsers assume the page was designed for a desktop screen. They draw it about 980 pixels wide, which is what Chromium did here, and shrink it down.

That made sense for old websites, before phones existed. For a page you write today, it’s always wrong. So here’s a simple rule: put this exact line in the head of every page you write, right after the meta charset line. You’ll find it in every page of this chapter. And when you create ASP.NET Core projects later in the course, you’ll find this same line already in the shared layout that all their pages use.

### CSS pixels are not screen dots

{{picture 14-007-0 | CSS pixels are not screen dots. CSS pixel the unit you write in CSS: about the size of a pixel on an ordinary desktop screen the real dots on the screen; a phone often has 2 or 3 per Device pixels CSS pixel Device pixel ratio device pixels per CSS pixel; the phone in these screenshots uses 2 a phone 390 CSS pixels wide shows 780 real dots across, Why it matters so text stays sharp}}

You might wonder: 390 pixels sounds small for a modern phone, which has a very sharp screen. Here’s why. The pixels you write in CSS aren’t the real dots on the screen. A CSS pixel is a unit of size: roughly the size of one pixel on an ordinary desktop monitor. A phone screen packs its real dots, called device pixels, much more closely together. It often uses two, or three, of them for every CSS pixel.

The number of device pixels per CSS pixel is called the device pixel ratio. The phone I set up for these screenshots uses a ratio of two. So a phone that’s 390 CSS pixels wide shows 780 real dots across. Your text is the same comfortable size as on a desktop, but much sharper. That’s also why the phone screenshots in this chapter look so crisp. Remember the device pixel ratio: it comes back when we talk about images.

## Media queries {: data-t="618" }

### MediaQuery: style.css

{{code 14/MediaQuery/style.css 2-17}}

Now, the squeezed cards. The fix is a media query: a block of CSS rules that only apply when a condition is true. Here’s a stylesheet for the same cake page. Lines 8 to 12 are the normal rules, with no condition. The cards container uses flexbox, from Chapter 13, but with flex direction column: the cards are stacked, one above the other. This is the layout for small screens.

{{code 14/MediaQuery/style.css 17-32}}

Line 21 starts a media query: `@media`, then a condition in brackets: min width 600 pixels. That means: only when the viewport is at least 600 pixels wide. Inside its curly braces are ordinary rules. They change the direction to row, so the cards sit side by side, and give each card flex one, so they share the space equally.

{{code 14/MediaQuery/style.css 23-38}}

And line 32 adds a second media query, from a thousand pixels wide. On big screens, the body gets a maximum width of 960 pixels, centred with margin zero auto, and more padding. Without a maximum width, lines of text on a very wide monitor become too long to read comfortably. Notice how the rules inside a media query work with the cascade, from Chapter 13. When the condition is true, its rules are simply added. They come later in the file, so when they set the same property with the same specificity, they win. When the condition is false, the browser ignores them completely.

### On a phone: one column

{{picture 14-011-0 | On a phone: one column. Today's cakes Sponge Light and simple. Lemon tart Sharp and sweet. 390px wide: min-width: 600px is false}}

Here’s the real result on the phone. The viewport is 390 pixels wide, so the media query’s condition is false. I asked the browser directly, using a JavaScript function called match media, and it answered false. So only the normal rules apply. The cards are stacked, and each one is 358 pixels wide: the full width, minus the body’s padding. The names fit on one line, and the page scrolls down, which is exactly how people expect to use a phone.

### On a tablet: three side by side

{{picture 14-012-0 | On a tablet: three side by side. e oO file:///.../MediaQuery/index.html Today's cakes Sponge Lemon tart Carrot cake With walnuts. Light and simple. Sharp and sweet.}}

The same page, on a tablet-sized viewport, 768 pixels wide. Now min width 600 is true, so the cards are in a row, each 237 pixels wide.

### On a desktop: a centred column

{{picture 14-013-0 | On a desktop: a centred column. e e file:///.../MediaQuery/index.html Today's cakes Lemon tart Carrot cake Sponge Light and simple. Sharp and sweet. With walnuts.}}

And on a desktop viewport, a thousand pixels wide. Both media queries are true. The body is now limited to 960 pixels and centred, with 32 pixels of padding, so each card is 304 pixels wide. On a much wider monitor, the cards would stay the same size, with empty space either side. One HTML file, one stylesheet, three layouts. That’s responsive design. And you don’t need a phone to test it: every desktop browser can pretend to be one, as you’ll see in a moment.

### Mobile first, or desktop first?

{{picture 14-014-0 | Mobile first, or desktop first?. Mobile first: min-width Desktop first: max-width e Normal rules: the small-screen layout e Normal rules: the wide layout ® @media (min-width: ...) adds space-using rules ® @media (max-width: ...) squeezes it down e@ Small screens get the simplest CSS e Useful for fixing an existing desktop site @ Recommended for new sites e@ Sunny Café, built in Chapter 13, does this}}

There are two ways to organise media queries. The MediaQuery page is mobile first. The normal rules describe the small-screen layout, and media queries with min width add rules as the screen gets bigger. Small screens get the simplest CSS, and the design starts from the most limited case. Most guides recommend this for new sites. The opposite is desktop first: the normal rules describe the wide layout, and media queries with max width change things for smaller screens. This is common when you add phone support to a site that was designed for desktops.

And that’s exactly Sunny Café’s situation: it was styled in Chapter 13, on a laptop. So for the café, I’ll add a max width media query, and you’ll see it soon. Both work. What matters is that you test the result at many widths.

### Choosing breakpoints

{{picture 14-015-0 | Choosing breakpoints. a width where a media query starts or stops applying, @ A breakpoint like GOOpx make the window narrower until the design @ Let the content decide looks wrong: that's a breakpoint there are thousands of screen sizes; design for ® Don't chase devices ranges, not models 4) Keepitfew two or three breakpoints are enough for most pages}}

How do you choose the numbers, like 600, and a thousand? A width where a media query starts or stops applying is called a breakpoint. The best way to choose one: open your page, and make the window slowly narrower. When something starts to look wrong, a squeezed card, a line that’s too long, a menu that wraps badly, that’s where you need a breakpoint. Don’t try to target particular phones or tablets. There are thousands of different screen sizes, and new ones every year.

A layout that works for a range of widths works on all of them. And keep the number small. Two or three breakpoints are enough for most pages. Every extra one is more to test.

### Layouts that adapt by themselves

{{picture 14-016-0 | Layouts that adapt by themselves. flex-wrap: wrap flex items move onto a new line when they no longer fit repeat(auto-fill, grid makes as many columns as fit, each at least minmax(200px, Tfr)) 200px wide Chapter 13 did this GridCards had 4 columns at 1000px and 2 at 520px, with no media query flexible layouts between breakpoints; media queries for Use both bigger changes}}

Before writing a media query, it’s worth asking: can the layout adapt by itself? Often it can. With flexbox, flex wrap equals wrap lets items move onto a new line when they no longer fit side by side. Sunny Café’s header uses it. With grid, repeat, auto fill, min max 200 pixels, one fr, means: make as many columns as will fit, each at least 200 pixels wide, sharing any extra space. You did this in Chapter 13.

The GridCards page had four columns at a thousand pixels wide, and two at 520 without a single media query. So use both. Let flexible layouts handle the gradual changes, and add media queries for the bigger decisions, like stacking a layout, or changing the spacing.

### Testing on any width, in your own browser

{{picture 14-017-0 | Testing on any width, in your own browser. @ Open DevTools_ F12, or right-click the page and choose Inspect click the phone-and-tablet icon (Ctrl+Shift+M, or @ Device toolbar Cmd+Shift+M on a Mac) choose a device from the list, or type a width and drag ® Pick a size the edges emulation is good, but check important pages ona 4) Then a real phone real device too}}

You can test any width in Chrome or Edge, using the developer tools you’ve already met. Firefox and Safari have similar tools. Open the developer tools: press F 12, or right-click the page and choose Inspect. Click the toggle device toolbar button, which looks like a phone and a tablet, at the top left of the tools. Or press Control, Shift, and M. On a Mac, Command, Shift, and M. Now the page is drawn in a resizable area. Choose a device from the list at the top, or type a width, or drag the edges and watch your media queries switch on and off.

In this mode, the browser also pretends to be a phone: it follows the viewport line, just like the screenshots you saw. This is how you’ll test nearly everything. But it’s still an imitation. For pages that really matter, also open them on a real phone, because real fingers, real sunlight, and a real on-screen keyboard can reveal problems that a desktop never shows.

### Testing zoom and larger text

{{picture 14-018-0 | Testing zoom and larger text. Zoom to 200% press Ctrl and + (Cmd and + ona Mac) a few times Zoom acts like a narrow at 200%, a 1000px window has room for screen only 500 CSS pixels no text cut off, no overlapping, no sideways Nothing should be lost scrolling for reading in the browser's settings, set a bigger font size; Larger default text rem sizes should follow}}

Two more quick tests, for people with low vision. Zoom the page to 200%: press Control and plus a few times, or Command and plus on a Mac. Control and zero goes back to normal. Here’s something useful to know: zooming makes CSS pixels bigger, so the page has fewer of them. At 200%, a window a thousand pixels wide only has room for 500 CSS pixels. So your media queries switch on, just as they would on a narrow screen.

A good responsive design is also a good zoom design. When zoomed, nothing should be lost: no text cut off, nothing overlapping, and no need to scroll sideways to read a paragraph. WCAG asks for this too. And try a larger default font size, in the browser’s settings, under appearance. Text sized in rem follows that setting. Text sized in pixels doesn’t, which is why rem is the better choice for font sizes.
