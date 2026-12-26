---
chapter: 11
lesson: 3
---

# Images and tables

## Images {: data-t="1646" }

### Images: img and alt

{{code 11/Images/index.html 4-19}}

Next, images. Here’s a page called Images. The two pictures are simple drawings I created with code for this course, saved as PNG files in a folder called images. Line 9 is an img element. It’s a void element: no closing tag. Src, for source, is the path to the image file, a relative path like a link. Width and height give its size in pixels. Including them lets the browser reserve the right space before the image has loaded, so the page doesn’t jump around.

And alt is the alternative text: a description of the image in words. It’s read aloud by screen readers, shown if the image can’t load, and used by search engines. It’s not optional. Describe what matters about the picture, as you would to a friend on the phone. Lines 11 to 14 wrap an image in a figure, with a figcaption: a caption that belongs to the image. And line 17 points to `muffin.png`, which doesn’t exist. I’ve done that on purpose, so you can see what happens.

### Images, in the browser

{{picture 11-033-0 | Images, in the browser. e e file:///.../Images/index.html Today's specials II] ) I == Our birthday cake, made fresh every morning. A hraken image hecance the file name ic wrana-}}

The real screenshot. The coffee cup, at 200 by 150 pixels. And the cake, inside its figure, with the caption underneath. The browser indents figures by default.

### A broken image shows its alt text

{{picture 11-034-0 | A broken image shows its alt text. e e ilesiif.- iimagesiindex:in uv . [I] ) ES Our birthday cake, made fresh every morning. A broken image, because the file name is wrong: (2A blueberry muffin}}

And scrolled down to the bottom, the broken image. The browser couldn’t find `muffin.png`, so it shows a small broken-image icon and the alt text: a blueberry muffin. That’s exactly what a blind user would hear for every image. So for every image, ask: if this picture disappeared, what would someone need to know? A decorative picture that adds no information can have an empty alt, alt equals two quote marks, so screen readers skip it.

But never leave alt out completely. And images for the web are usually PNG, JPEG, WebP, or SVG files. Keep them small, because big images make pages slow, especially on phones.

### Writing good alt text

{{picture 11-035-0 | Writing good alt text. Image Weak alt Better alt A photo of today's cake image A slice of lemon tart with whipped cream The café's logo, as a logo.png Sunny Café home page link home Sales rose from 120 to 200 cups a day in A chart of sales chart 2026 A decorative swirl swirl (empty: alt='')}}

Writing good alt text is a skill. Here are some examples. A photo of today’s cake. Image tells nobody anything. Describe what matters: a slice of lemon tart with whipped cream. A logo that’s also a link to the home page. The file name is useless. Describe what the link does: Sunny Café home page. A chart. Describe what it shows, not just that it’s a chart. In the example, sales rose from 120 to 200 cups a day. Those numbers are invented for this example.

And a purely decorative swirl, that adds nothing: an empty alt, so screen readers skip it. You don’t need to start alt text with image of: screen readers already announce that it’s an image.

### Image file types on the web

{{picture 11-036-0 | Image file types on the web. Type Good for Note JPEG (.jpg) Photos Small files; loses a little detail PNG (.png) Drawings, screenshots, logos Sharp edges; can be transparent Usually smaller than both; supported WebP (.webp) Photos and drawings by modern browsers SVG (.svg) Icons and logos Drawn from shapes, so sharp at any size GIF (.gif) Simple animations Old format; few colours}}

Which kind of image file should you use? Here are the common ones. JPEG, for photos. Files are small, because it throws away a little detail you usually can’t see. PNG, for drawings, screenshots, and logos, with sharp edges. It can also have transparent areas. This chapter’s pictures are PNGs. WebP, a newer format, which is usually smaller than both, and works in all modern browsers. SVG, for icons and logos. It’s not made of pixels, but of shapes, described in text, so it stays sharp at any size.

And GIF, an old format, mostly used today for small animations. Whatever you choose, keep files small. A photo straight from a phone can be several megabytes, which is far too big for one picture on a web page.

### Video and audio

{{code 11/Media/index.html 1-16}}

Video and audio work much like images. Here’s a page called Media, with a six-second test video and a three-second tone that I generated for this course. The video element has a src, a size, and the controls attribute, which tells the browser to show play, pause, and volume buttons. Controls is a boolean attribute: it has no value. Being there means yes. The text inside the lesson element is a fallback, only shown by browsers that can’t play video at all.

It offers a download link instead. And audio works the same way. The video is a WebM file, a free video format that every modern browser can play.

### Video and audio, in the browser

{{picture 11-038-0 | Video and audio, in the browser. e e file:///.../Media/index.html Ashort video > 0:00 / 0:06 ra ta 4) Asound b> 0:00/ 0:03 >)}}

The real screenshot. The browser drew its own player for each one, with a play button, the length, zero colon 6 and zero colon 3, a volume button, and a menu. You didn’t write any of that: the controls attribute asked for it. Real videos are large, so websites usually host them on a video service, or a special file server, and embed them. And never make a video play automatically with sound: it’s one of the things people hate most on the web.

## Tables {: data-t="2012" }

### Tables: rows and cells

{{code 11/Tables/index.html 5-20}}

When data has rows and columns, like a menu with items, sizes, and prices, use a table. Tables have the most tags of anything in this chapter, but each one is simple. Here’s a page called Tables. Table wraps everything. The `border="1"` attribute draws simple lines between cells, so you can see the structure. It’s an old-fashioned attribute: in Chapter 13, you’ll draw borders with CSS instead. Caption is the table’s title. Thead is the header part. Tr is a table row.

And th is a header cell: a column heading. `scope="coL"` says it’s the heading for its column, which helps screen readers announce, for example, price, 2.20.

{{code 11/Tables/index.html 17-33}}

Tbody holds the data rows. Each tr has one td, a table data cell, for each column, in the same order as the headings.

{{code 11/Tables/index.html 27-42}}

And tfoot is the footer. `colspan="2"` makes one cell stretch across two columns. There’s also rowspan, which makes a cell stretch down several rows. You’ll use it in a practice exercise.

### Tables, in the browser

{{picture 11-042-0 | Tables, in the browser. e e file:///.../Tables/index.html Sunny Café menu Item Size Price Coffee |250 ml €2.20. ‘Tea 300 ml €1.80 Cake one slice |€3.75 Prices include VAT |23%}}

The real screenshot. It’s small and plain, because tables are only as wide as their content by default. The caption sits on top. The header cells are bold and centred. And the footer’s first cell stretches across two columns. One important rule: use tables for data, never for page layout. 20 years ago, people built whole page designs out of invisible tables. It made pages hard to change, and very confusing for screen readers. Today, layout is done with CSS. If your content would make sense in a spreadsheet, it’s a table. Otherwise, it isn’t.

## Checkpoint {: data-t="2144" }

### Halfway checkpoint

{{picture 11-043-0 | Halfway checkpoint. A page is a tree of elements: tags, content and attributes Every page: doctype, html lang, head, body Headings h1to h6, in order, chosen for meaning Whitespace collapses; use p for paragraphs, br only inside content ul, ol and dl; a for links; img always with alt table, tr, th and td, only for data}}

We’re about halfway, so let’s check in. If any of these feel shaky, rewatch that part, because the rest of the chapter builds on them. A page is a tree of elements, each made of tags, content, and attributes. Every page has the doctype, html with lang, a head, and a body. Headings go from h1 to h6, in order, chosen for their meaning. Whitespace collapses, so use p for paragraphs, and br only where a line break is part of the content. Three kinds of list, a for links, and img, always with alt text. And tables, only for data. Next: how to give a whole page its structure.
