---
chapter: 11
lesson: 6
---

# Case study: Sunny Café’s website

## Case study {: data-t="3701" }

### Case study: Sunny Café’s website

{{picture 11-079-0 | Case study: Sunny Café’s website. Three pages index.html (home), menu.html, contact.html, plus an images folder Same frame every page has the same header, nav and footer Home sections, a picture with alt text, and a list Menu a table of items, and a figure Contact an address, phone and email links, and opening hours}}

Now for this chapter’s case study: a small, complete website for Sunny Café, using everything you’ve learned. Three pages: `index.html` for the home page, `menu.html`, and `contact.html`, with the pictures in an images folder. All file names are lowercase, with no spaces. Every page has the same header, nav, and footer, so visitors always know where they are, and can always get anywhere. The home page has two sections, a picture, and a list. The menu page has a table and a figure. And the contact page has the address, a phone link, an email link, and the opening hours.

### index.html: the home page

{{code 11/SunnyCafe/index.html 9-24}}

Here’s the home page. The header, with the café’s name and the nav. These lines are identical on all three pages. Copying them is fine for a small site. In ASP.NET Core, you’ll write them once, in a layout, and every page will share them. The first section: a heading, the picture with alt text, a paragraph, and a link to the menu.

{{code 11/SunnyCafe/index.html 19-40}}

The second section: why people come back, as a list. And the footer with the copyright sign.

### menu.html: the menu page

{{code 11/SunnyCafe/menu.html 5-20}}

The menu page, with the same header and footer.

{{code 11/SunnyCafe/menu.html 42-57}}

The table: a caption that says prices include VAT, three header cells, and a row for each item.

### contact.html: the contact page

{{code 11/SunnyCafe/contact.html 20-35}}

A note explaining what V means, and a figure with today’s cake.

{{code 11/SunnyCafe/contact.html 20-35}}

And the contact page. The address element is for contact information. Inside it, line breaks are part of the content, so br is the right choice here. The phone link uses tel colon: on a phone, tapping it starts a call. The number is made up. And the opening hours, as a description list: each day is a term, and its hours are the description. Notice it’s an h3, because opening hours is a sub-section of contact and opening hours.

### The menu page, in the browser

{{picture 11-086-0 | The menu page, in the browser. e e file:///.../SunnyCafe/menu.html Sunny Café Home | Menu | Contact Menu Drinks and food (prices include VAT) Item Details Price Coffee |250 ml €2.20 Tea 300 ml €1.80 Cake one slice (V) |€3.75 (V) means vegetarian.}}

Here’s the real menu page in the browser. The same header and nav as the home page, the table with its caption, and the start of the figure below.

### The contact page, in the browser

{{picture 11-087-0 | The contact page, in the browser. e e file:///.../SunnyCafe/contact.html Sunny Café Home | Menu | Contact Contact and opening hours Sunny Café 12 Market Street Phone - hello@example.com Opening hours Monday to Friday 8:00 to 18:00 Saturday 9:00 to 17:00 Sunday closed © 2026 Sunny Café - 12 Market Street}}

And the contact page. Browsers show address in italics by default. The phone and email links are underlined. And the opening hours are neatly laid out by the description list. Click through the nav links in your own copy: every page should lead to every other page.

### LinkChecker: a tool in C#

{{code 11/LinkChecker/Program.cs 1-16}}

How do you know every link in a site works? Clicking them all by hand gets tedious. So here’s a small C# program, called LinkChecker, that checks a folder of HTML pages for you. It’s a nice reminder that the C# you’ve learned is useful for all kinds of jobs. It loops over every HTML file in the folder, in name order, and reads each one into a string. Line 10 uses a regular expression: a pattern for searching text, from the `System.Text.RegularExpressions` namespace.

This one finds every href and src value, but skips values containing a colon or a hash, like https links, mailto links, and links within a page. You don’t need to learn regular expressions now. Just know that they’re a powerful tool for finding patterns in text.

{{code 11/LinkChecker/Program.cs 15-30}}

For each target, it builds the path relative to the page’s folder, and checks whether the file exists, printing a message if it doesn’t.

### Checking the site

{{picture 11-090-0 | Checking the site. Terminal - real output $ dotnet run -- ../SunnyCafe No broken Links. $ dotnet run -- ../SunnyCafeBug menu.html: broken Link to 'Contact.html' menu.html: broken Link to 'images/Cake.png' 2 broken link(s).}}

And ExistsExactly checks the file name’s exact spelling, including upper and lower case. That matters, as you’re about to see.

The two dashes after dotnet run mean: pass the rest to my program, as args. On the finished site, the real output is: no broken links. Now, a copy called SunnyCafeBug, where I’ve introduced three mistakes that are very common in real projects. The link checker finds two of them: the menu page links to `Contact.html` with a capital C, and to `cake.png` with a capital C. But the files are called `Contact.html` and `cake.png`.

Here’s the dangerous part. On Windows, and on a Mac with its normal settings, file names ignore upper and lower case, so these links work when you test on your own computer. But most web servers run Linux, where Contact and contact are two different names. So the links break the moment the site goes live. That’s why the golden rule is: lowercase file names, always, and why the checker compares the exact spelling.

### The validator finds the third mistake

{{picture 11-092-0 | The validator finds the third mistake. Real output - html-validate 9.7.1 (help link omitted) $ html-validate index.html menu.html contact.html SunnyCafeBug/index. html 21:8 error <img> is missing required “alt' attribute wcag/h37 Z 1 problem (1 error, 0 warnings)}}

The third mistake, the link checker can’t see. The validator can. Its real output on the buggy site: `index.html`, line 21: the img is missing the required alt attribute. WCAG is the set of accessibility guidelines that this rule comes from. You’ll hear more about it in Chapter 14. Fix all three, and both tools report a clean site, which is the SunnyCafe version. Notice that the two tools catch different kinds of mistakes. Professional teams run several automatic checks like these every time they change their code, because each one finds problems the others miss.

### The site’s test plan, run for real

{{picture 11-093-0 | The site’s test plan, run for real. Check How SunnyCafe SunnyCafeBug Every link and image exists LinkChecker No broken links 2 broken Valid HTML, alt on images html-validate No problems 1 error Headings in order HeadingOutline h1 > h2 > h3 h1 > h2 > h3 Contact breaks ona Every nav link on every clicking through Works page server}}

Here’s the case study’s test plan, with real results for both versions. LinkChecker: no broken links on the finished site, two on the buggy one. The validator: no problems, and one error. HeadingOutline: both have a tidy outline on the contact page. Not every check finds a problem, and that’s fine: it tells you something is right. And clicking through by hand. On my Linux machine, the buggy Contact link fails. On Windows, it would seem to work, which is exactly why automatic checks with exact spelling are useful. A test plan like this, run every time you change a site, catches mistakes before your visitors do.

## Challenge {: data-t="4151" }

### Challenge: a Specials page

{{picture 11-094-0 | Challenge: a Specials page. specials.html, with the same header and footer, and a meta New page description Nav everywhere add a Specials link to the nav on all four pages Articles one article per special, each with an id and an h3 Jump links links at the top to each special, and a link back to the top Check validator, LinkChecker and HeadingOutline must all be happy}}

This chapter’s challenge: add a fourth page to Sunny Café’s site. Create `specials.html`, with the same header and footer as the other pages, and a meta description. Add a Specials link to the nav on all four pages. Forgetting one page is the classic mistake here, which is exactly why ASP.NET Core’s shared layouts will be so welcome. Write one article per special, each with an id and its own h3. Add jump links at the top of the page to each special, using hash links, and a link back to the top. Then run all three checks.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 11/SunnyCafePlus/specials.html 20-34}}

Here’s the heart of one answer, in a project called SunnyCafePlus: lines 20 to 34 of `specials.html`. The h2 has an id, top of specials, so the back-to-the-top link has somewhere to go. And the jump links point to `#monday` and `#friday`. Each special is an article with a matching id, and its own h3. And the back to the top link, at the end of the last article.

</details>

### Challenge, in the browser

{{picture 11-096-0 | Challenge, in the browser. e e file:///.../SunnyCafePlus/specials.html Sunny Café Home | Menu | Specials | Contact This week's specials Jump to: Monday - Friday Monday: soup and bread Tomato soup with fresh bread, €4.50. Friday: fish cake Fish cake with salad, €6.90. Back to the top © 2026 Sunny Café - 12 Market Street}}

The real screenshot: four links in the nav now, the jump links, and the two specials. On a page this short, clicking a jump link barely moves anything. On a long page, it jumps straight to the section.

### Challenge: all three checks

{{picture 11-097-0 | Challenge: all three checks. Terminal - real output $ html-validate *.html (no output: no problems found) $ dotnet run -- ../SunnyCafePlus No broken Links. $ dotnet run -- ../SunnyCafePlus/specials. html h1 Sunny Café h2 This week's specials h3 Monday: soup and bread h3 Friday: fish cake}}

And the real results of all three checks. The validator is silent, which means no problems. LinkChecker finds no broken links. Be aware that it deliberately skips hash links, so it doesn’t check that the ids exist. You could extend it to do that, as an extra challenge. And the heading outline is tidy: h1, h2, then an h3 for each special.

## Independent practice {: data-t="4301" }

### Independent practice (in your practice materials)

{{picture 11-098-0 | Independent practice (in your practice materials). A—A study timetable B— A three-page club site A table with times down the side (th Home, Events and Contact pages for an invented club, sharing a header, nav and scope='row') and days across the top. One activity spans two hours with rowspan. footer. Validate it, and run LinkChecker on it.}}

And two independent exercises, described in full in the practice materials, with solutions. Practice A: a study timetable. Put times down the left side, as header cells with `scope="row"`, and days across the top. Make one activity stretch across two time slots, with rowspan. Practice B: a three-page website for an invented club, with home, events, and contact pages, all sharing the same header, nav, and footer. Then validate it, and run this chapter’s LinkChecker on its folder.

### Practice A: what a solution looks like

{{picture 11-099-0 | Practice A: what a solution looks like. e e file:///.../Timetable/index.html My study timetable Week of 9 November Time Monday [Wednesday | _ Saturday 19:00 |Chapter 11 video |Exercises Build my mini site 20:00|Quiz Review}}

Here’s a real screenshot of the timetable solution, so you know what you’re aiming for. The times down the side are bold, because they’re header cells. And on Saturday, build my mini site stretches down across both time slots.

### Practice B: what a solution looks like

{{picture 11-100-0 | Practice B: what a solution looks like. e e file:///.../MiniSite/events.html Green Thumb Garden club Home | Events | Contact Events + 14 November: seed swap + 21 November: planting bulbs © 2026 Green Thumb Garden club}}

And Practice B’s solution: the events page of an invented garden club. The same header and nav as the other two pages, and the events as a list.

### Practice B: checking the solution

{{picture 11-101-0 | Practice B: checking the solution. Terminal - real output $ dotnet run -- ../MiniSite No broken Links. $ html-validate MiniSite/*.html Timetable/x. html (no output: no problems found)}}

Run the LinkChecker on your club site, as I did here for the solution: no broken links. And the validator finds no problems in either solution. When it has nothing to report, it prints nothing at all. Do the same checks on your own versions: it’s the habit that matters.

## Common mistakes {: data-t="4401" }

### Mistakes, found for real

{{picture 11-102-0 | Mistakes, found for real. Real output - html-validate 9.7.1 - # shows the HTML checked (help links omitted) $ # <img src='cake.png'> error <img> is missing required 'alt' attribute wcag/h37 $ # <p>Coffee is <strong>hot.</p> error Unclosed element '<strong>' close-order $ # <ulL><p>Coffee</p></uL> error <p> element is not permitted as content under <ul> eLement-permitted-content $ # two elements with id='price' error …}}

Now the common mistakes. I checked each of these small snippets with the validator, for real. The first four lines show its actual messages, shortened to the important part. An image without alt text. Always describe the image, or use an empty alt for pure decoration. An element that’s never closed. Every element you open, you close. An element in a place it isn’t allowed, like a paragraph directly inside a ul. Only li elements can go directly inside a list.

The same id used twice on one page. Ids must be unique. Use a class for things that repeat. And click here as link text. The validator says nothing: it’s valid HTML. But it’s still a mistake, because the link text means nothing out of context. Tools catch a lot, but not everything. That’s why you also need to read your own pages critically.

### Common mistakes, and how to spot them

{{picture 11-103-0 | Common mistakes, and how to spot them. Mistake What you see Fix The browser shows your tags as text Rename to .html Saved as .txt, not .html Forgot to save or refresh Your change doesn't appear Save, then F5 Wrong upper/lower case ina path Works on your PC, breaks online Lowercase names, always Spaces in file names Links need %20 and often break Use dashes: team-page.html Headings chosen for size Confusing outline fo…}}

And the mistakes that tools often won’t catch. Saving a file as `.txt`. The browser shows your tags as plain text. Turn on file name extensions, and rename it. Forgetting to save, or to refresh. Your change seems not to work. Save, then refresh with F5. Upper and lower case that doesn’t match in a path. It works on your computer, and breaks on a server. Spaces in file names. In a link, a space must be written as `%20`, and things go wrong easily. Use dashes instead. Choosing headings for their size, rather than their level. Using tables to lay out a page, rather than to show data. And using br elements to make space. Use separate paragraphs, and CSS for spacing.

### A quick accessibility checklist

{{picture 11-104-0 | A quick accessibility checklist. lang <html lang='en'> (or your page's language) on every page Title a unique, descriptive <title> on every page Headings one h1, then levels in order, chosen for meaning Images alt on every img; empty alt only for decoration Links link text that makes sense on its own Structure header, nav, main and footer; tables only for data, with th}}

Many of this chapter’s rules exist to make pages accessible: usable by everyone, including people who are blind, have low vision, or can’t use a mouse. Chapter 14 covers accessibility in depth. For now, here’s a quick checklist for every page you write. A lang attribute on the html element, so screen readers use the right voice. A unique, descriptive title, because it’s the first thing a screen reader announces. One h1, and heading levels in order. Alt text on every image. Link text that makes sense on its own.

And semantic structure: header, nav, main, and footer, with tables only for data, using th for headings. Notice that none of this is extra work. It’s simply writing HTML properly. Accessible HTML is good HTML.

## Debugging exercise {: data-t="4599" }

### Your turn: fix this page

{{code 11/FixMe/index.html 1-16}}

Your turn to find mistakes. This page, called FixMe, has three of them. Find them by reading first, then check with a validator.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 11/FixMe/index.html 1-16}}

{{picture 11-106-1 | FixMe: what the validator says. Real output - html-validate 9.7.1 (paths shortened, help links omitted) $ html-validate FixMe/index.html 14:24 error failed to tokenize '=\'contact....', expected attribute, '>' or '/>' parser-error 2 1 problem (1 error, 0 warnings) $ # after fixing line 14 only: html-validate FixMeStep2/index.html 11:6 error <p> element is not permitted as content under <ul> element-permitted-content …}}

Here’s what really happened when I validated it. Only one error: on line 14 the validator failed to read the attribute. Look closely: the href value is missing its closing quote, after `contact.html`. A missing quote confuses everything after it, so the validator stopped there. So I fixed only that line, and ran it again, in a copy called FixMeStep2. Now two more errors appear. Line 11: a p isn’t allowed directly inside a ul. Sunday should be an li.

And line 13: the image has no alt. This is an important lesson, and it’s the same with the C# compiler: fix the first error first, then check again. One mistake can hide others, or cause a flood of confusing ones. The fully fixed page, FixMeFixed, passes the validator. One note: there’s no `sign.png` in that folder, so if you open it, you’ll see the alt text instead. Add your own picture to try it.

</details>
