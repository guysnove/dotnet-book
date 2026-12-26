---
chapter: 13
lesson: 2
---

# Selectors, colours and text

## Selectors {: data-t="723" }

### Selectors: choosing the elements

{{code 13/Selectors/style.css 1-15}}

The selector is the most important part of a rule: it decides which elements are affected. Here’s a stylesheet with six kinds. Notice the comments: in CSS, they start with `/*` and end with `*/`. There’s no double `/comment` in CSS. An element selector, just a tag name, like p: every paragraph. A class selector: a dot and a class name. `.special` matches every element with `class="special"`, whatever its tag. This is the one you’ll use most. An id selector: a hash and an id. It matches the one element with that id.

{{code 13/Selectors/style.css 15-30}}

A descendant selector: two selectors with a space. `.drinks` space li means: li elements that are somewhere inside an element with the class drinks. Other li elements aren’t affected. Grouping, with a comma: h1 comma a means the rule applies to both. And a pseudo-class, with a colon: `a:hover` means a link while the mouse is over it.

### Selectors, in the browser

{{picture 13-016-0 | Selectors, in the browser. Screenshot. Today's menu; Everything is baked here. Special: lemon tart closed on Sunday; Coffee Hot chocolate; Ask about gluten-free cake. Chromium}}

The real screenshot. The heading and the link are blue, from the grouped rule. Ordinary paragraphs are dark grey. Both specials are red and bold, even though one is a paragraph and one is a list item: the class selector doesn’t care about the tag. The notice has a yellow background, from its id. And both drinks are italic, because they’re inside `.drinks`. Interestingly, the computed colour of coffee is pure black, not dark grey: the p rule doesn’t apply to list items. It inherited black from the page. Inheritance has its own section later.

### a:hover, with the mouse over the link

{{picture 13-017-0 | a:hover, with the mouse over the link. Screenshot. Today's menu; Everything is baked here. Special: lemon tart closed on Sunday; Coffee Hot chocolate; Ask about gluten-free cake. Chromium (mouse over the link)}}

And here’s the same page with the mouse really over the link. It changed from blue to red: the `a:hover` rule only applies while the pointer is there. The browser confirmed the colour: RGB 181, 70, 43. Hover effects like this tell people that something can be clicked.

### More selectors: position, generated content and state

{{code 13/Pseudo/style.css 4-19}}

A few more selectors you’ll meet. This page has a list of four steps, a tip, and a checkbox. Pseudo-classes can select by position. First child: the first li. Nth child odd: the first, third, fifth, and so on. Last child: the last one.

{{code 13/Pseudo/style.css 12-27}}

Line 18 uses a pseudo-element, with two colons: before. It inserts generated content, here the word Tip, before the paragraph’s own text. It’s decoration: it isn’t part of the HTML. And line 24: `input:checked`, plus, label. Colon checked matches a ticked checkbox. The plus sign is the next-sibling combinator: the label that comes right after it. So the label goes bold and green only while the box is ticked.

### More selectors, in the browser

{{picture 13-020-0 | More selectors, in the browser. Screenshot. Grind the beans Heat the water Pour slowly; Wait four minutes; Tip: Use fresh beans. Oat milk; Chromium}}

The real screenshot. The first step is bold. Steps one and three have a light background. The last step is red. Tip, in green, appears before use fresh beans, though the HTML only says use fresh beans. And oat milk is bold and green, because its box is ticked. None of this needed a single class on the list items.

### Practice: which elements match?

{{picture 13-021-0 | Practice: which elements match? Selector (on the Selectors page) Matches all four paragraphs the special paragraph and Hot chocolate; li Coffee and Hot chocolate; .drinks .special only Hot chocolate; p.special only the special paragraph; #notice, a the notice and the link}}

A quick practice, using the Selectors page from earlier: a heading, four paragraphs, one with class special and one with id notice, a list with class drinks containing coffee and hot chocolate, which also has class special, and a link. For each selector, say which elements it matches.

<details class="answer" markdown="1"><summary>Show the answer</summary>

P: all four paragraphs. `.special`: the special paragraph, and hot chocolate. Li: both list items. `.drinks`, space, `.special`: an element with class special inside an element with class drinks. Only hot chocolate. `p.special`, with no space: a p that itself has class special. Only the special paragraph. That missing space changes everything: with a space, it means inside. Without, it means the same element. And `#notice`, comma, a: the notice, and the link. The comma means or.

</details>

### Selectors at a glance

{{picture 13-022-0 | Selectors at a glance. Selector; .special; #notice; .drinks li; .page > div input:checked + label input[type="text"]; a:hover, a:focus; Matches; every; elements with class="special"; the element with id="notice"; li anywhere inside .drinks (descendant) div directly inside .page (child); the label right after a ticked input inputs whose type attribute is text; links being pointed at, or focused; every element}}

Here are the selectors from this chapter, in one place. They’re also in your materials. Type, class, and id selectors. Combinators: a space for anywhere inside, greater-than for directly inside, and plus for the very next sibling. Attribute selectors, in square brackets, and state pseudo-classes like hover and focus. And the universal selector, star, which matches everything. With these, you can select almost anything without adding classes. But when in doubt, a well-named class is the clearest choice.

## Colours {: data-t="1072" }

### Colours: five ways to write them

{{code 13/Colours/style.css 1-9}}

Colours appear everywhere in CSS. There are several ways to write them. Here’s a stylesheet with each one. A name. There are about 140 named colours, like tomato. Easy to read, but limited. A hex code: a hash and six hexadecimal digits, two each for red, green, and blue, from 0 to f f. Hash one f five fa eight means a little red, some green, and a lot of blue. This is the most common way, and design tools give you colours in this format. RGB, with three numbers from zero to 255, for red, green, and blue.

And HSL: hue, saturation, and lightness. Hue is a position on the colour wheel, from zero to 360. HSL is handy for making lighter or darker versions of the same colour. And with transparency: a /and a percentage after the numbers. 50% means half see-through. The last rule sets light grey text on a slightly lighter grey background. On purpose.

### Colours, in the browser

{{picture 13-024-0 | Colours, in the browser. Screenshot. Chromium; A colour name: tomato Hex: RGB: rgb(46, 139, 87) HSL: 60%, 45%); With transparency: rgb(0 0 0 50%)}}

The real screenshot. Tomato red, blue, green, purple, and a half-transparent black that looks grey. And the last line, which is hard to read. Readability depends on contrast: how different the text colour is from the background. It’s measured as a ratio, from one, no difference, to 21, black on white. I calculated the real ratios with the standard formula. Light grey on lighter grey: 1.38 to one. The dark grey on cream from the first page: 11.98.

The accessibility guidelines ask for at least 4.5 to one for normal text. So check your colour pairs, for example with a free online contrast checker. Good contrast helps everyone, especially on a phone in sunshine.

### Choosing colours for a site

{{picture 13-025-0 | Choosing colours for a site. Tip Why; One brand colour, plus neutrals Greys and creams let the brand colour stand out A darker and a lighter version For hover states and soft backgrounds; Text: very dark grey, not pure black Softer on the eyes, still high contrast; Meaning colours used consistently Green for success, red for errors and warnings; Add text or an icon: some people can't tell red from green; Never colour alone}}

Some tips for choosing colours. Use one brand colour, plus neutral colours like greys and creams. The brand colour stands out because everything else is calm. Make a darker and a lighter version of it, for hover states and soft backgrounds. The case study has brand and brand dark. Use very dark grey for text rather than pure black. It’s softer, and still has excellent contrast. Use meaning colours consistently: green for success, red for errors and warnings, everywhere in the application.

And never use colour alone to carry meaning. About one in 12 men has some form of colour blindness, and many can’t easily tell red from green. TaskFlow’s overdue badge says overdue in words, as well as being red.

## Units {: data-t="1272" }

### Units: px, rem, em, % and vw

{{picture 13-026-0 | Units: px, rem, em, % and vw. Unit; rem; em; vw; Means; pixels: a fixed size (1/96 of an on screen); times the root font size (usually 16px); times the current element's font size; a percentage of the parent's size; 1% of the browser window's width height; Good for; borders, small fixed details; font sizes, spacing; spacing that grows with its text; widths; full-screen sections}}

Sizes in CSS always need a unit. Here are the ones you’ll use. Pixels: a fixed size. Good for borders and small details. Rem: a multiple of the root font size, which is 16 pixels by default. So 2.5 rem is 40 pixels. Rem is the best choice for font sizes, because if someone has set a bigger default text size in their browser, to read more easily, rem sizes grow with it. Pixel sizes don’t. Em: a multiple of the current element’s own font size. Useful for padding that should grow with a button’s text. Percent: a fraction of the parent’s size. Good for widths.

And vw and vh: 1% of the browser window’s width or height. And remember: no space between the number and the unit. 24 space px doesn’t work, as you’ll see in the common mistakes.

## Text and fonts {: data-t="1341" }

{{code 13/TextFonts/style.css 1-16}}

Now text. Here’s a stylesheet called TextFonts. Font family is a list of fonts, in order of preference. The browser uses the first one that’s installed. Georgia; if not, Times New Roman; if not, any serif font. Names with spaces need quotes. Always end with a generic family, serif or sans-serif, as a safety net. Line height of 1.5 puts more space between lines, which makes paragraphs much easier to read. The heading uses a sans-serif font, 2.5 rem, a little letter spacing, and text transform uppercase, which shows the text in capitals without changing the HTML.

{{code 13/TextFonts/style.css 8-22}}

The lead paragraph is larger and bold. And the small print is smaller, grey, and aligned to the right.

### Text and fonts, in the browser

{{picture 13-029-0 | Text and fonts, in the browser. Screenshot. Chromium; OUR STORY; Sunny Café opened in 2019 with one coffee machine and three tables. Today we serve over two hundred customers a day. Every cake is baked here, every morning, from simple ingredients. Prices include VAT.}}

The real screenshot. OUR STORY in capitals, though the HTML says Our story. A bold lead paragraph, a normal paragraph, and the small print on the right. The browser’s computed sizes confirm the rem arithmetic: the heading is 40 pixels, which is 2.5 times 16. The lead is 22.4 pixels, and the small print, 12.8. One more note: the fonts you can rely on are the ones installed on people’s devices, like Arial and Georgia. Websites can also download fonts, which you can explore later with the web font resources in the materials.

### Fonts you can rely on

{{picture 13-030-0 | Fonts you can rely on. Font stack Looks like; Arial, Helvetica, sans-serif; Verdana, Geneva, sans-serif; Georgia, "Times New Roman", serif; "Courier New", Courier, monospace; system-ui, sans-serif; clean, plain sans-serif; wide and very readable; classic serif for long text; typewriter-style, for code; the device's own interface font}}

Which fonts can you safely use? Here are some reliable font stacks. Each one lists fonts that are installed on most computers, with a generic family at the end. Arial and Helvetica: clean and plain. Verdana: wide, and very readable on screens. The garden club solution uses it. Georgia: a classic serif, good for long text. Courier New: a monospace font, where every letter has the same width, for code. And system ui: the font the device itself uses, like Segoe UI on Windows, or San Francisco on Apple devices. Many modern web applications use it, because it looks at home on every device. Two fonts per site is usually plenty: one for headings, one for text.
