---
chapter: 11
lesson: 1
---

# Your first page

## Why HTML? {: data-t="119" }

### Where we’re heading: Sunny Café’s website

{{picture 11-002-0 | Where we’re heading: Sunny Café’s website. e e file:///.../SunnyCafe/index.html Sunny Café Home | Menu | Contact Fresh coffee, homemade cake Sunny Café has served the town since 2019. Every cake is baked here, every morning. See today's menu Walhe: maanls sawn hoal,}}

Here’s where we’re heading: the home page of Sunny Café’s website, which you’ll build in this chapter’s case study. This is a real screenshot of the page, open in the browser. It has a heading, a menu of links to the other pages, a picture, and paragraphs. It looks plain, with black text on white and the browser’s default font. That’s on purpose. HTML describes what the content is: this is a heading, this is a link, this is a list.

How it looks, the colours, fonts, and layout, is the job of CSS, which you’ll learn in Chapter 13. Think of a house. HTML is the walls, rooms, and doors. CSS is the paint and furniture. And JavaScript, in Chapter 15, is the electricity that makes things happen. You always build the walls first. And when TaskFlow becomes a web application, every page it shows will be HTML, created by your C# code.

### What happens when you open a page

{{picture 11-003-0 | What happens when you open a page. index.html qpen The browser huild) A tree of elements draw) The screen a text file reads the tags called the DOM headings, lists, links}}

First, what actually happens when you open a web page? An HTML file is just a text file, like a C# file. You can write it in VS Code, or even Notepad. Its name usually ends in `.html`. The browser opens the file and reads it, from top to bottom. In Chapter 2, you saw the browser download pages from a server. In this chapter, it opens them straight from a folder on your computer, which works exactly the same way for HTML. From the tags, the browser builds a tree of elements in memory, called the DOM, short for Document Object Model.

A heading inside the body, a list item inside a list. You’ll use the DOM with JavaScript later in the course. And finally, it draws that tree on the screen. Unlike C#, there’s no compiling and no dotnet run: you save the file, refresh the browser, and see the change.

### HTML compared with C#

{{picture 11-004-0 | HTML compared with C#. C# HTML a programming language a markup language e Describes content and its structure @ Gives step-by-step instructions e@ Built with dotnet build, then run @ Opened directly by a browser e Mistakes stop the build e Mistakes are silently repaired e@ Loops, decisions, variables e@ No loops, no variables: just content}}

If you’ve followed the course so far, you know C#. HTML is a very different kind of language, and it helps to see how. C# is a programming language. It gives the computer instructions, step by step, with variables, decisions, and loops. It’s compiled with dotnet build, and mistakes stop the build with an error. HTML is a markup language: the ML in its name. It doesn’t give instructions. It marks up content, labelling each piece: this is a heading, this is a list.

The browser opens it directly, with no build step, and it quietly repairs mistakes instead of stopping. HTML stands for HyperText Markup Language. Hypertext means text with links to other text, which is the whole idea of the web.

### A very short history of HTML

{{picture 11-005-0 | A very short history of HTML. 1991 Tim Berners-Lee publishes the first description of HTML tags 1990s Browsers compete, adding their own tags; pages break between browsers 2000s Web standards bodies push for one shared set of rules 2014 HTML5 becomes an official W3C Recommendation HTML is a 'living standard', maintained by WHATWG and updated Today continuously}}

A tiny bit of history, so the names you’ll hear make sense. In 1991 Tim Berners-Lee, who invented the web at CERN, published the first description of HTML’s tags. In the nineties, browsers competed by inventing their own tags, so a page could look completely different, or not work at all, in another browser. In the two thousands, standards organisations pushed for one shared set of rules that every browser follows. In 2014 HTML five became an official recommendation of the W3C, the World Wide Web Consortium. That’s why you’ll often hear modern HTML called HTML five.

And today, HTML is a living standard, maintained by a group called WHATWG, and updated continuously, rather than in big numbered versions. The doctype html line on every page simply means: modern HTML.

## Elements, tags and attributes {: data-t="394" }

### The anatomy of an element

{{picture 11-006-0 | The anatomy of an element. <a href='menu.html'> Our menu </a> content opening tag closing tag (note the /) contains href 'menu.html' attribute name attribute value, in quotes}}

Now the three words at the heart of HTML. Here’s a link to a menu page, taken apart. The opening tag: a less-than sign, the tag’s name, here a, for anchor, which is a link, and a greater-than sign. Tags are the angle-bracket parts. Then the content: the words the user sees and clicks, Our menu. And the closing tag: the same name, with a forward /in front. The opening tag, the content, and the closing tag together make one element. An element is one piece of the page. Inside the opening tag, there can be attributes: extra information about the element.

This one is called href, for hypertext reference: where the link goes. An attribute has a name, an equals sign, and a value in double quotes. So this whole element means: a link, to `menu.html`, that says Our menu. Some elements have no content and no closing tag, like an image or a line break. Those are called void elements.

## Your first page {: data-t="471" }

### Set up a folder for this chapter

{{picture 11-007-0 | Set up a folder for this chapter. Make a folder for example html-practice in your Documents Openitin VS Code _ File, then Open Folder... New file index.html (lowercase, no spaces: you'll see why later) Write the page the code on the next screen Openitinabrowser double-click the file, or drag it onto a browser window}}

Let’s write your first page. Here’s how to set up. Make a folder for this chapter’s practice, for example html practice in your Documents. Open it in VS Code, with File, then Open Folder. Create a new file called `index.html`. Use lowercase letters, and no spaces. Index is the traditional name for a website’s home page: web servers send it automatically when someone visits a folder. Later, you’ll see why lowercase matters. Type the page you’ll see on the next screen. Type it, rather than copying it, because typing is how the tags become familiar.

Then save, and open it in a browser, by double-clicking the file, or dragging it onto a browser window. The address bar will start with `file://`, because the page is coming from your own disk, not from a server.

### index.html: a complete page

{{code 11/FirstPage/index.html 1-12}}

Here’s a complete HTML page. 12 lines. Every page you ever write will have this same skeleton, so let’s go through each line. Line 1: doctype html. It tells the browser: this is a modern HTML page. Without it, browsers fall back to an old compatibility mode. It’s always the very first line. Line 2 opens the html element, which contains everything else. Its lang attribute says the page is in English. Screen readers, which read pages aloud for blind users, use it to choose the right pronunciation.

The closing html tag is on the very last line. Lines 3 to 7 are the head: information about the page, which isn’t shown in the page itself. Meta charset equals utf eight says which character encoding the file uses, so that letters like é and symbols like the euro sign display correctly. The viewport line makes the page fit phone screens. You’ll learn more about it in Chapter 14. And the title, on line 6, is the text shown on the browser tab, in bookmarks, and in search results. Every page needs a title.

Lines 8 to 11 are the body: everything the user actually sees. Here, a top-level heading, h1, and a paragraph, p. Notice the indentation. The browser ignores it, but it shows which elements are inside which, just like indentation in C#.

### Your first page, in the browser

{{picture 11-009-0 | Your first page, in the browser. e e file:///.../FirstPage/index.html Hello, web! This is my very first web page.}}

And here it is, really open in the browser. A big, bold heading: Hello, web! And a paragraph of normal text underneath. The browser decides the default sizes: headings are big and bold, paragraphs are normal, and there’s a gap between them. If you open your page and see the tags themselves, like angle-bracket h1, the file was probably saved as `.txt` instead of `.html`. In File Explorer on Windows, turn on file name extensions to check.

And if you change the file, save it, then refresh the browser, with F5, to see the change. Try it now: change the heading text, save, and refresh.

### VS Code shortcuts for HTML

{{picture 11-010-0 | VS Code shortcuts for HTML. in an empty .html file: Emmet writes the whole skeleton for you @ then Tab Auto-close 2 I type <p> and VS Code adds </p> for you Alt+Shift+F Format Document: fixes the indentation (Shift+Alt+F on °o Windows) Ctrl+/ 4 turn the selected lines into a comment, or back a popular extension that refreshes the browser every Live Server (optional) time you save}}

Once you’ve typed the skeleton by hand a few times, VS Code can save you a lot of typing. Here are some shortcuts. On a Mac, use Command instead of Control, and Option instead of Alt. In an empty `.html` file, type an exclamation mark, and press Tab. A built-in tool called Emmet writes the whole skeleton for you. Check its lang attribute, and change the title. When you type an opening tag, VS Code usually adds the closing tag for you, which helps prevent unclosed elements.

Format Document fixes your indentation. It’s Shift, Alt, and F on Windows, or Shift, Option, and F on a Mac. Messy indentation makes nesting mistakes much harder to see. Control and `/turns` the selected lines into a comment, or back again. And an extension called Live Server, which many people use, refreshes the browser automatically every time you save. It’s optional: everything in this chapter works by just opening the file and refreshing.

### Elements inside elements: the page as a tree

{{picture 11-011-0 | Elements inside elements: the page as a tree. — ™ a , first...}}

Here’s the same page drawn as the tree the browser builds. Every element sits inside another one, called its parent. At the top, html, the root. Inside it, two children: head and body. The title is inside the head. The heading and the paragraph are inside the body. They’re siblings: children of the same parent. This tree is why closing tags matter. A closing tag says where an element ends, so the browser knows what’s inside what.

And elements must close in the reverse order they opened, like brackets in C#: the last one opened is the first one closed. You’ll see later what happens when that rule is broken.
