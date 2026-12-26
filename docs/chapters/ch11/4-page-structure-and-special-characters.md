---
chapter: 11
lesson: 4
---

# Page structure and special characters

## Page structure {: data-t="2196" }

### Semantic elements: header, nav, main, footer

{{code 11/Semantic/index.html 4-19}}

Real pages have regions: a header at the top, navigation links, the main content, maybe a sidebar, and a footer. HTML has elements that say exactly what each region is. They’re called semantic elements, because semantic means: to do with meaning. Here’s a page called Semantic. Header is the top of the page: here, the café’s name. Nav holds the main navigation links.

{{code 11/Semantic/index.html 17-32}}

Main is the page’s main content. There must be only one main per page, and it shouldn’t include the header or footer that repeat on every page. Inside main, a section groups related content with its own heading. An article is a self-contained piece, which would make sense on its own, like a news item or a blog post. And aside is content that’s related but secondary, like a tip in a box at the side.

And footer is the bottom of the page: copyright, address, small print. The ampersand copy semicolon makes the copyright symbol. You’ll see why that’s needed in a moment.

### Semantic elements, in the browser

{{picture 11-046-0 | Semantic elements, in the browser. Sunny Café; Home Menu Contact This week; New: lemon tart; Made with fresh lemons, every morning. Tip: show your loyalty card for every tenth coffee free. 2026 Sunny Café - 12 Market Street}}

The real screenshot. And here’s the surprise: it looks exactly like a page made of plain paragraphs. Header, main, and footer don’t change the look at all. So why use them? Because they describe the page for people and programs that can’t see it. A screen reader user can jump straight to the main content, skipping the navigation, or straight to the nav. Search engines know which part is the real content. And when you write CSS, these regions are natural things to style. They also make your own HTML much easier to read, compared with a page made only of identical boxes.

### The elements you’ll use most

| Purpose | Elements |
| --- | --- |
| Page skeleton | `<!DOCTYPE html>`, html, head, meta, title, body |
| Structure | header, nav, main, section, article, aside, footer |
| Text | h1–h6, p, br, hr, strong, em, mark, code, small, blockquote |
| Lists | ul, ol, li, dl, dt, dd |
| Links and media | a, img, figure, figcaption, video, audio |
| Tables | table, caption, thead, tbody, tfoot, tr, th, td |
| General containers | div (block), span (inline) |

There are over a hundred HTML elements, but a small set covers nearly everything. Here’s the set you’ll use most, grouped by purpose. It’s also in your materials, as a reference. The page skeleton, which every page has. The structure elements, which you’ve just met. Text elements: headings, paragraphs, breaks, and the inline tags for meaning. Lists. Links and media. Tables. And the two general containers, div and span, for when nothing else fits. Next chapter adds one more important group: forms.

### A typical page layout

{{picture 11-048-0 | A typical page layout. <header> logo, site name, <nav>; <section> <article> with their own headings; <footer> copyright, contact; <main> the page's own content; <aside> related extras}}

Here’s the typical layout of a web page, as semantic elements. Almost every site you visit follows this pattern. A header, with the site’s name or logo, and usually the nav. The main content, made of sections and articles, each with its own heading. Perhaps an aside, for related extras. And a footer. In the HTML, these come one after another, from top to bottom. Putting the aside next to the main content, as a sidebar, is a layout decision, made with CSS in Chapter 13. TaskFlow’s pages will use exactly this structure, with a header and nav that are the same on every page.

### div and span, id and class

{{code 11/DivSpan/index.html 1-16}}

Sometimes no semantic element fits, and you just need a container. HTML has two general-purpose ones: div and span. Here’s a page called DivSpan. Div is a block container. It starts on a new line, and groups other elements together, like a box. Here, one div holds the special offer, and another holds the Wi-Fi note. Span is an inline container. It wraps a few words inside a line of text, without breaking the line.

Here, the price and the time. Both have no meaning and no look of their own. They become useful with two attributes. Id gives an element a unique name, like special offer. Only one element per page can have that id. Class gives it a group name, which many elements can share, like box. And an element can have several classes, separated by spaces: box and highlight.

### div and span, in the browser

{{picture 11-050-0 | div and span, in the browser. Special offer; Coffee and cake for €5.00 until 11:00. Free Wi-Fi: ask at the counter.}}

The real screenshot: just a heading and two paragraphs. The divs and spans are invisible. That’s expected. In Chapter 13, you’ll write CSS rules like: every element with the class box gets a border, and every price is green. And in Chapter 15, JavaScript will use ids to find elements. So ids and classes are how HTML, CSS, and JavaScript connect. A rule of thumb: first look for a semantic element that fits, like header, nav, section, or article. Use a div only when none does. Pages made entirely of divs are sometimes called div soup, and they’re much harder for screen readers to understand.

### Headings chosen for their size

{{code 11/BadOutline/index.html 1-14}}

Remember the rule: headings in order, chosen for meaning. Here’s a page called BadOutline that breaks it, the way beginners often do. The café’s name is an h3, because someone liked the size. Today only is an h1, because it should look big. And opening hours is an h5, because it should look small.

### What a screen reader user would find

{{picture 11-052-0 | What a screen reader user would find. Terminal real output (HeadingOutline); $ dotnet run -- ../SunnyCafe/contact.html; h1 Sunny Café; h2 Contact and opening hours; h3 Opening hours; $ dotnet run -- ../BadOutline/index. html; h3 Sunny Café <- a page should start with; h1 Today only! Opening hours <- skipped from h1}}

Screen readers can list a page’s headings as an outline, so users can jump around. To show you what that outline looks like, I wrote a small C# tool called HeadingOutline, which is in this chapter’s code. It finds the headings, indents them by level, and warns about skipped levels. Here’s its real output for Sunny Café’s contact page: a tidy outline, like a table of contents. And for BadOutline: the page starts with an h3, then jumps to h1, then skips down to h5. As an outline, it makes no sense: today only looks like the main topic of the page. Interestingly, the validator reports no problems for this page at all, because each element is valid on its own.

So, again: tools help, but they don’t think for you. Choose headings for their meaning, and you’ll fix sizes with CSS.

## Special characters {: data-t="2630" }

### Entities and comments

{{code 11/Entities/index.html 1-14}}

How do you write a less-than sign in a page, when less-than starts a tag? With an entity: an ampersand, a name, and a semicolon. Here’s a page called Entities. Line 8 is a comment. It starts with less-than, exclamation mark, two dashes, and ends with two dashes and greater-than. The browser doesn’t show it. It’s for notes to other developers, like //in C#. But remember that anyone can see comments by viewing the page’s source, so never put passwords or secrets in them. Ampersand lt semicolon makes a less-than sign.

And gt makes greater-than. Ampersand amp makes an ampersand itself. Copy makes the copyright sign. NBSP is a non-breaking space: a space where the line is never allowed to break, so five and km always stay together. And euro makes the euro sign. And line 12 types special characters directly. That works because of the meta charset utf eight line in the head, and because VS Code saves files as UTF eight. So you only really need entities for the less-than sign, the ampersand, and sometimes the non-breaking space.

### Entities, in the browser

{{picture 11-054-0 | Entities, in the browser. Screenshot. Chromium; Special characters; In HTML, a tag starts with < and ends with Fish chips 2026 - 5 km away 20€; Or type them directly, because the page uses UTF-8:}}

The real screenshot. The comment is invisible. The less-than and greater-than signs appear as normal characters. Fish and chips, the copyright sign, five kilometres, and 20 euros. And the directly typed characters, including a coffee cup emoji, all display correctly.

### A page without meta charset

{{picture 11-055-0 | A page without meta charset. A picture. The text of the lesson describes it.}}

What does meta charset actually do? I made a page called NoCharset, without that line, containing an é, a euro sign, an ï, and a coffee emoji. Here’s the real screenshot. Honestly, it displays correctly. Chromium looked at the file and guessed, correctly, that it was UTF eight. But that’s a guess. The HTML standard requires you to declare the encoding, and a different browser, a different computer’s settings, or a web server sending its own encoding information can lead to garbled characters, like a capital A with a squiggle in place of an é.

The validator doesn’t flag it either. So never rely on the guess: always put `<meta charset="utf-8">` as the first thing in your head.

### More in the head: description and icon

{{code 11/HeadExtras/index.html 1-14}}

The head can hold more than the charset, viewport, and title. Here’s a page called HeadExtras, with two more common lines. Meta `name="description"` holds a one-sentence summary of the page. Search engines often show it under your title in search results. Write one for every important page. Notice the title is more descriptive too: the café’s name, and what it offers. Titles are the first thing people see in search results and on tabs, so make them useful.

And the link element with `rel="icon"` points to the small picture shown on the browser tab, called a favicon. Here it’s a simple yellow circle. The link element is also how you’ll attach CSS files in Chapter 13.

### HeadExtras, in the browser

{{picture 11-057-0 | HeadExtras, in the browser. Sunny Café; The description and the icon don't appear in the page itself.}}

The real screenshot shows only the page area, and as the text says, neither the description nor the icon appears in the page. The icon appears on the browser’s tab, which isn’t part of this screenshot. Everything in the head is information about the page, not part of what it shows.
