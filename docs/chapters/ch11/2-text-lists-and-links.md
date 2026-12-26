---
chapter: 11
lesson: 2
---

# Text, lists and links

## Headings and paragraphs {: data-t="834" }

### Headings: h1 to h6

{{code 11/Headings/index.html 6-21}}

Now, the elements you’ll use most. First, headings. HTML has six levels, h1 to h6. Here’s a page called Headings. H1 is the main heading of the page: usually just one per page, saying what the page is about. Here, Sunny Café. H2 is a section heading, and h3 is a sub-section inside it. Like the chapters, sections, and sub-sections of a book. Each heading is followed by a paragraph. And lines 17 to 19 show h4, h5, and h6, which you’ll rarely need.

### Headings, in the browser

{{picture 11-013-0 | Headings, in the browser. e e file:///.../Headings/index.html Sunny Café Fresh coffee and cake in the heart of town. Our story We opened in 2019 with one coffee machine and three tables Today We now serve over two hundred customers a day. Heading level 4 Heading level 5 Heading level 6}}

The real screenshot. Each level is smaller than the one before. H5 and h6 are actually smaller than the normal text. Here’s the most important rule about headings: choose them for their meaning, never for their size. Don’t use h3 because you like how big it looks. Search engines use headings to understand your page. Screen reader users jump from heading to heading to find their way around, like a table of contents. So go in order, h1, then h2, then h3, without skipping levels. You’ll change sizes with CSS later.

### Whitespace: the browser squashes it

{{code 11/Whitespace/index.html 1-16}}

Here’s something that surprises beginners. This page has a paragraph with lots of extra spaces, and a paragraph split over three lines. What do you think the browser shows?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 11/Whitespace/index.html 1-16}}

Line 12 uses br, a line break: a void element, with no closing tag. And line 13 uses hr, a thematic break, which draws a line between two topics.

{{code 11/Whitespace/index.html 1-16}}

{{picture 11-015-1 | Whitespace, in the browser. e e file:///.../Whitespace/index.html This sentence has lots of spaces. This sentence is split over three lines. A line break goes exactly here. The line above is a thematic break, made with hr.}}

The real screenshot. The extra spaces are gone: the browser squashes any run of spaces into one. And the paragraph that was split over three lines is one line. A new line in your file is treated like a space. Only the br forced a line break, after goes. And the hr drew a line. This is why indentation doesn’t change your page: whitespace is for you, the human reading the file. To make separate paragraphs, use separate p elements. Use br only where a line break is part of the content, like in an address or a poem, not for spacing. Spacing is CSS’s job.

</details>

### Block and inline elements

{{code 11/BlockInline/index.html 1-17}}

Elements come in two basic kinds, and knowing which is which explains a lot about how pages look. Here’s a page called BlockInline. Block elements, like headings, paragraphs, divs, and lists, start on a new line and take up the full width available. They stack on top of each other, like boxes. Inline elements, like strong, em, a, span, and code, sit inside a line of text, one after another, and only take up as much space as their content.

### Block and inline, in the browser

{{picture 11-017-0 | Block and inline, in the browser. e e file:///.../BlockInline/index.html Block elements stack A paragraph is a block. So is a div. + Anda list. Inline elements flow Inline elements like strong, em, a link, a span and code sit inside the line, one after another.}}

The real screenshot. The paragraph, the div, and the list each start on their own line. The inline elements all sit inside the same sentence: bold, italic, a link, a span that looks like nothing, and code. A rule follows from this: block elements can contain inline elements, but inline elements shouldn’t contain blocks. A paragraph can hold a link. A link shouldn’t hold a paragraph, apart from a few special cases you don’t need yet.

And a paragraph can’t contain another paragraph, or a list. In Chapter 13, CSS can change whether an element behaves as a block or inline, which is the basis of all page layout.

## Text {: data-t="1095" }

### Tags for meaning inside text

{{code 11/TextTags/index.html 1-17}}

Inside a paragraph, some words need extra meaning. HTML has small tags for that, which sit inside the text. They’re called inline elements. Here’s a page called TextTags. Strong means: this is important. Em, short for emphasis, means: say this word with stress. Really popular. Mark highlights something relevant, like a highlighter pen. Code marks computer code, like a command. Sub and sup make subscript and superscript, for chemistry and maths. Small is for side comments, like small print.

And blockquote is for a quotation. Notice that every one of these tags describes what the text is, not how it should look.

### Text tags, in the browser

{{picture 11-019-0 | Text tags, in the browser. e e file:///.../TextTags/index.html Today's notes Please switch off the oven before you leave. The new cake is really popular. Remember: staff meeting at 9:00 on Monday. Run dotnet run to start the till program. Water is HO, and 10? is 100. Prices include VAT. The best coffee in town. — a happy customer}}

The real screenshot. Strong is bold. Em is italic. Mark has a yellow highlight. Code uses a fixed-width font, like your terminal. The two and the other two are lowered and raised. Small is smaller. And the quote is indented. You’ll also see old tags called b and i, for bold and italic. They still work, but they only describe looks. Prefer strong and em, because they carry meaning: a screen reader can say strong words with emphasis, and search engines notice them. A good habit from today: always ask, what is this content? Not, how should it look?

## Lists {: data-t="1193" }

### Lists: unordered, ordered and description

{{code 11/Lists/index.html 4-19}}

Lists are everywhere on the web: menus, steps, search results, even the links in a navigation bar. HTML has three kinds. Here’s a page called Lists. Ul is an unordered list, for items where the order doesn’t matter, like a shopping list. Each item is an li element: list item.

{{code 11/Lists/index.html 20-35}}

Ol is an ordered list, for steps that must happen in order. The browser numbers them for you, so if you add a step in the middle, the numbers update. Lists can be nested. Lines 20 to 23 put a whole ul inside the third list item, before its closing li. That’s important: the inner list belongs inside an li, not directly inside the ol.

### Lists, in the browser

{{picture 11-022-0 | Lists, in the browser. e e file:///.../Lists/index.html Shopping list + Coffee beans + Milk + Flour Opening up 1. Unlock the door 2. Switch on the coffee machine 3. Put out the cakes © Carrot cake o Lemon tart Words Espresso Asmall, strong coffee. Latte Espresso with lots of steamed milk.}}

And dl is a description list, for terms and their descriptions, like a glossary. Dt is the term. Dd is its description.

### Practice: predict the page

{{code 11/Predict/index.html 7-22}}

The real screenshot. The shopping list has bullet points. The opening-up steps are numbered one, two, three. And the nested list under put out the cakes is indented, with a different bullet, an empty circle. The description list shows each term, with its description indented underneath. Remember the TaskFlow tasks from Chapter 10? On a web page, a list of tasks could be a ul, with one li per task. Or, because each task has several columns of data, a table, which you’ll see shortly.

{{code 11/Predict/index.html 7-22}}

A quick prediction, to check what you’ve learned. How will this page look? Think about the numbering, the nesting, and the spaces in the last paragraph.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 11/Predict/index.html 7-22}}

The outer list is ordered, so Coffee, Cake, and Tea are numbered one, two, and three. The inner list is inside the Cake item, so it’s indented, and numbered separately, starting again at one. And the paragraph’s extra spaces, and its line break, collapse into single spaces.

</details>

### Practice: the real result

{{picture 11-025-0 | Practice: the real result. e e file:///.../Predict/index.html Order of the day 1. Coffee 2. Cake 1. Lemon 2. Carrot 3. Tea Total: three items.}}

The real screenshot. One, two, three on the outside, and one, two for Lemon and Carrot, indented under Cake. And Total: three items, on one line, with single spaces. If you predicted that, you understand nesting and whitespace.

## Links {: data-t="1372" }

### Links: the a element

{{code 11/Links/index.html 5-20}}

Links are what make the web a web. Here’s a page called Links, with five different kinds. Line 10 is a relative link. Its href is a path from this page’s folder: into a folder called about pages, then a file called `team.html`. Relative links are how pages in your own site link to each other. Line 11 is an absolute link: a full address, starting with `https://`. Use these for other websites. This one goes to MDN, Mozilla’s excellent HTML reference.

Line 12 adds `target="_blank"`, which opens the link in a new tab. Use it sparingly: people usually prefer to decide that themselves. Line 13 starts with mailto colon: clicking it opens the user’s email program, addressed to that email address. And line 14 starts with a hash: a link to a place on the same page. It jumps to the element whose id is hours, which is the heading on line 17. Ids must be unique on a page.

### Links, in the browser

{{picture 11-027-0 | Links, in the browser. e e file:///.../Links/index.html Links Meet the team (a relative link, to a file in a folder) MDN's HTML guide (an absolute link) MDN in a new tab Email us Jump to opening hours Opening hours Monday to Saturday, 8:00 to 18:00.}}

The real screenshot. Links are blue and underlined by default. Once you’ve visited a link, it turns purple. That’s the browser’s way of helping people find their way around. The link text matters. Meet the team tells you where it goes. Avoid link text like click here: people using screen readers often list all the links on a page, and a list of ten click heres is useless. The link text should make sense on its own.

### team.html: linking back up

{{code 11/Links/about-pages/team.html 1-12}}

Here’s the team page, inside the about pages folder. Its link back has href `../index.html`. Dot dot means: go up one folder. So from about pages, go up to the Links folder, and find `index.html` there. That’s the same idea as cd .. in the terminal.

### Following the relative link

{{picture 11-029-0 | Following the relative link. e e file:///.../Links/about-pages/team.html Our team Ana runs the kitchen, and Ben makes the coffee. Back to the links page}}

And here’s the team page, really open in the browser, after following the link. Look at the address bar text: the file is in the about pages folder. Clicking back to the links page takes you up a folder again.

### Reading relative paths

{{picture 11-030-0 | Reading relative paths. href From Links/index.html, it means... team.html team.html in the same folder about-pages/team.html into the about-pages folder, then team.html ../index.html up one folder, then index.html /index.html from the root of the website (on a server) #hours the element with id='hours' on this page}}

Relative paths confuse everyone at first. Here’s how to read them. A file name on its own means: in the same folder as this page. A folder name, a slash, and a file: go into that folder first. Dot dot `/`: go up one folder first. You can repeat it: dot dot `/dot` dot `/` goes up two. A path starting with a single /means: from the root, the top folder of the website. That’s very useful on a real web server, as you’ll see with ASP.NET Core.

But on your own disk it means the top of the whole drive, which is why our pages use relative paths. And a hash and an id: a place on this page. Always use forward slashes in web paths, even on Windows.

### Good link text, and not-so-good

{{picture 11-031-0 | Good link text, and not-so-good. click here for our menu See our menu Read more Read more about our lemon tart https://developer.mozilla.org/en-US/docs/Web/HTML MDN's HTML guide Download (PDF) Download the menu (PDF, 120 KB)}}

Here are a few examples of link text, and how to improve them. Click here, for our menu. The link is the words click here, which say nothing. Better: put the link on the words see our menu. Read more. More about what? Five read more links on one page all sound the same. Say what you’ll read about. A long raw web address as the link text is hard to read, and a screen reader will spell out all of it. Use a name instead.

And for a file, say what it is, its type, and its size, so people know what they’re getting before they click. Good link text helps everyone, not only screen reader users.
