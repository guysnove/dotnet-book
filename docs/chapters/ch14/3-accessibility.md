---
chapter: 14
lesson: 3
---

# Accessibility

### How people really use the web

{{picture 14-030-0 | How people really use the web. Screen readers read the page aloud, or show it on a braille display (NVDA, JAWS, VoiceOver, TalkBack) Keyboard only Tab to move, Enter or Space to press, arrow keys inside controls Zoom and big text pages enlarged to 200% or more, or a larger default font Colour and contrast colour blindness, low vision, a phone in bright sunlight Voice and switches speaking commands, or pressing one la…}}

Now accessibility. To build accessible pages, it helps to know how people actually use them. Many blind people use a screen reader: software that reads the page out loud, or shows it on a braille display. Windows has free screen readers like NVDA, and paid ones like JAWS. Apple devices include VoiceOver, and Android includes TalkBack. A screen reader doesn’t see your layout or colours. It reads the HTML: the headings, links, labels, buttons, and alternative text.

So everything you learned about meaningful HTML in Chapter 11 matters enormously here. Many people use only a keyboard: because of a disability that affects their hands, or simply because they prefer it. They press Tab to move from one link or control to the next, Shift and Tab to go back, Enter or Space to press things, and the arrow keys inside controls like radio buttons. People with low vision zoom in, often to 200% or more, or set a larger default font.

Your layout must survive that, and responsive design helps a lot, because a zoomed-in page behaves like a narrower screen. Some people can’t tell certain colours apart, or need strong contrast to read. So never use colour alone to give information, like red for overdue, without words. TaskFlow’s overdue dates say overdue, in words. And some people control their device by voice, or with a single switch. All of these work through the same thing: the meaning in your HTML.

### A page that looks fine...

{{picture 14-031-0 | A page that looks fine.... e e file:///.../ANlyBad/index.html O Sunny Café ee Order ahead Your name}}

Here’s a small order page. A logo, a basket icon at the top right, a heading, a note, a name box, and a Send button. If you can see it and use a mouse, it looks fine. Apart from the very faint note. But this page has seven different accessibility problems. Some you could guess. Others are invisible on the screen. Let’s find them the way a professional would: with an automatic checker, with the keyboard, and by looking at what a screen reader receives.

### A11yBad: index.html

{{code 14/A11yBad/index.html 1-16}}

Here’s its HTML. The browser shows it without a single complaint. Look closely. Line 2: the html element has no lang attribute. A screen reader uses lang to choose the voice and pronunciation. Without it, a French screen reader might read English words with French pronunciation. Lines 10 and 11: the header and logo are just divs. They look like a header, but say nothing. Line 12: a link containing only an image, with no alt attribute.

A screen reader can only announce: link, with no idea where it goes. Line 14: the main heading is an h3, so the page has no h1, and the heading levels skip. That’s the heading outline problem from Chapter 11.

{{code 14/A11yBad/index.html 6-21}}

Line 17: the input has a placeholder, but no label. And line 18: the Send button is a div with a class. It looks like a button, but it isn’t one. You’ll see in a moment what that means for a keyboard user.

## Checking with axe {: data-t="2121" }

### axe finds 7 problems

{{picture 14-034-0 | axe finds 7 problems. Real output: axe-core 4.14, run on the page in Chromium $ # axe.run() on A11yBad/index.html: impact, rule, and what it means serious color-contrast Elements must meet minimum color contrast ratio thresholds serious html-has-Lang <html> element must have a lang attribute critical image-alt Images must have alternative text moderate landmark-one-main Document should have one main Landmark serious …}}

I ran axe on this page. Axe is a free, open source accessibility checker, made by a company called Deque. It’s the same engine that’s inside the Lighthouse report in Chrome’s developer tools, and you can also install it as a free browser extension, called axe DevTools. Here’s its real output: seven violations, each with an impact. Critical: images must have alternative text. That’s the basket image. Serious: three of them. The faint note doesn’t have enough colour contrast.

The html element has no lang. And the link has no discernible text: nothing a screen reader can announce. Moderate: three more. The document should have one main landmark. The page should contain a level one heading. And all page content should be contained by landmarks. You’ll learn what landmarks are in a moment. But notice what’s missing from this list. Axe didn’t report the Send div, or the input that has a placeholder but no label. Axe accepts a placeholder as a name, as you’ll see in the next scene. No tool can know for certain that a div was meant to be a button.

The HTML validator from Chapter 11, html validate, came closest: it reported four problems on this page, including that the form has no submit button. So use both tools. Automatic checkers find a useful part of the problems, quickly. They never find all of them. So professionals always test with the keyboard, and with a screen reader, too.

### What a screen reader receives: the accessibility tree

{{picture 14-035-0 | What a screen reader receives: the accessibility tree. Real output: Chromium's accessibility tree (Playwright aria snapshot) $ # A11yBad/index.html, the whole body - text: Sunny Café - Link: - furl: cart.html - img - heading 'Order ahead' [Level=3] - paragraph: Orders are ready in 10 minutes. - textbox 'Your name' - text: Send}}

Next, the view that screen readers get. The browser turns your HTML into a second structure, called the accessibility tree. It lists each meaningful thing on the page, with its role, like link or heading, and its name. Screen readers read this tree, not the screen. Here’s the real tree for the bad page, from Chromium. Sunny Café is just text. The link has no name: just an image, also with no name. The heading is level three.

The text box got the name Your name, but only from its placeholder. That’s why axe didn’t complain. But placeholders disappear when people start typing, and some screen readers don’t read them reliably. A real label is always better. And look at the last line. Send is just text. Not a button. A screen reader user would hear the word send, but nothing tells them it can be pressed. You can see the accessibility tree in your own browser, too: in Chrome’s developer tools, the Elements panel has an Accessibility tab, which shows the role and name of whatever element you select.

## Checking with the keyboard {: data-t="2316" }

### The keyboard test: press Tab, again and again

{{picture 14-036-0 | The keyboard test: press Tab, again and again. Real output: the focused element after each Tab key press $ # A11yBad: Tab, Tab, Tab, Tab, Tab, Tab a cart.html input[text] (page) a cart.html input[text] (page)}}

And the keyboard test, which you can do yourself on any page, in a few seconds. Click in the address bar, then press Tab, again and again, and watch where the focus goes. I did this with the browser, and after each press, I asked which element had the focus. First Tab: the basket link. Second Tab: the text box. Third Tab: page, meaning the focus left the page completely, and went back to the browser itself.

Then it starts again: link, text box, page. The Send button is never reached. A keyboard user can type their name, but can never send the order. Because a div is not a button: the browser doesn’t make it focusable, and pressing Enter on it does nothing. You could add JavaScript and extra attributes to fake a button, but it’s far simpler, and far more reliable, to use the real thing: a button element.

## Fixing the problems {: data-t="2380" }

### Seven problems, seven small fixes

{{picture 14-037-0 | Seven problems, seven small fixes. No lang on <html> <html lang='en'> Image link with no text alt='Your basket' on the image No main landmark; content outside landmarks <header> for the top, <main> around the content No h1 Make the page's main heading an <h1> Faint text: contrast 1.98 : 1 #666666 instead of #b8b8b8: 5.74 : 1 Placeholder instead of a label <label for='name'> plus id='name' A div pretending to be a but…}}

Each of these problems has a small fix, and almost all of them are plain HTML you already know. Add `lang="en"` to the html element. Give the image an alt that says what the link does: your basket. When an image is the only thing inside a link, its alt text becomes the link’s name. Use a header element for the top bar, and a main element around the content. These create landmarks, which you’ll see in a moment. Make the main heading an h1. Make the faint text darker. Axe measured the old colour, hash b eight b eight b eight, on white: a contrast ratio of 1.98 to one.

The rule asks for at least 4.5 to one. Hash 666666 measures 5.74 to one. Still grey, but readable. Give the input a real label, connected with for and id, as in Chapter 12. And replace the div with a real button. Buttons are focusable, respond to Enter and Space, submit the form, and are announced as buttons, all for free.

### Writing good alt text

{{picture 14-038-0 | Writing good alt text. The image Good alt Why 'A white cup of coffee with describe what matters in it A photo in an article steam rising' An icon inside a link or 'Your basket' say what it does, not what it button looks like wn A purely decorative swirl alt= (empty) screen readers skip it A logo 'Sunny Café' the name, not 'logo' A chart a short summary, with the data the numbers must be available in a table as text}}

Alt text was in two of those fixes, so here’s how to write it well. The question to ask is: if I couldn’t see this image, what would I need to know? For a photo in an article, describe what matters in it, briefly. Don’t start with image of, or picture of: the screen reader already says image. For an icon inside a link or a button, say what it does: your basket, not a shopping trolley drawing.

For a purely decorative image, like a swirl that adds nothing, use an empty alt: alt equals two quote marks with nothing between. That tells screen readers to skip it. Leaving alt out completely is different, and worse: some screen readers then read the file name. For a logo, the name of the organisation. And for a chart, a short summary in the alt, like sales rose every month, with the real numbers in a table nearby, so they’re available as text.

### A11yFixed: index.html

{{code 14/A11yFixed/index.html 1-16}}

Here’s the fixed page. Line 2: `Lang="en"`. Line 6: a more useful title, too, since the title is the first thing a screen reader announces when the page opens. Lines 10 to 13: a header element, a paragraph for the logo, and the image with alt equals your basket.

{{code 14/A11yFixed/index.html 9-24}}

Lines 14 to 22: main, containing an h1, the note, and the form. The form has a label, connected to the input’s id. The input also has autocomplete equals given name, which lets the browser offer to fill in the person’s first name: helpful for everyone, and especially for people who find typing difficult. And line 20: a real button, with type submit.

### The fixed page looks almost the same

{{picture 14-041-0 | The fixed page looks almost the same. e e file:///.../ANlyFixed/index.html Sunny Café ee Order ahead Orders are ready in 10 minutes. Your name}}

And here it is. To most visitors, it looks almost exactly the same: a slightly bigger heading, a visible label, and a readable note. Accessibility rarely means making a page look different. It’s mostly about what’s underneath.

### Checking again: axe, the tree, and the keyboard

{{picture 14-042-0 | Checking again: axe, the tree, and the keyboard. Real output: axe-core, the accessibility tree, and the Tab test $ # axe.run() on A11yFixed/index.html 0 violations}}

Then I ran all three checks again. Axe: zero violations.

{{picture 14-043-0 | Checking again: axe, the tree, and the keyboard. Real output: axe-core, the accessibility tree, and the Tab test $ # the accessibility tree - banner: - paragraph: Sunny Café - Link 'Your basket': - /url: cart.html - img 'Your basket' - main: - heading 'Order ahead' [level=1] - paragraph: Orders are ready in 10 minutes. - text: Your name - textbox 'Your name' - button 'Send'}}

The accessibility tree now has a banner, which is what the header becomes, containing a link with the name Your basket. Then main, with a level one heading, and the text box named Your name, this time from its label. And at the end: button, Send.

{{picture 14-044-0 | Checking again: axe, the tree, and the keyboard. Real output: axe-core, the accessibility tree, and the Tab test $ # Tab, Tab, Tab, Tab a cart.html input#name[text] button[submit] (page)}}

And the keyboard: the basket link, the text box, and now the button. A keyboard user can finish the order. Three checks, three passes. But remember: zero violations from axe means axe found nothing. It doesn’t prove the page is perfect. For example, axe can check that an image has alt text, but not that the alt text is true.

## The rules: WCAG {: data-t="2668" }

### WCAG: the international accessibility guidelines

{{picture 14-045-0 | WCAG: the international accessibility guidelines. Perceivable Operable people can see or hear the content: alt text, people can use it: everything works with a captions, enough contrast keyboard, nothing flashes, enough time Understandable Robust clear language, labels and error messages; valid, meaningful HTML that browsers and pages behave predictably assistive tools can read}}

When people talk about accessibility rules, they almost always mean WCAG: the Web Content Accessibility Guidelines, published by the W3C, the same organisation behind HTML and CSS. The current version is WCAG 2.2. Its guidelines are grouped under four principles, which spell POUR. Perceivable: people must be able to see or hear the content, in some way. That’s alt text for images, captions for videos, and enough contrast for text. Operable: people must be able to use it. Everything must work with a keyboard, nothing should flash quickly, and people should have enough time to read and act. Understandable: clear language, clear labels, helpful error messages, and pages that behave the way people expect.

And robust: meaningful, valid HTML that browsers and assistive tools, like screen readers, can read reliably. Each guideline has success criteria at three levels: A, double A, and triple A. Level double A is the usual target, and the one most laws point to. For example, double A asks for a contrast ratio of at least 4.5 to one for normal text, and three to one for large text. That’s the 4.5 you saw axe use.

You don’t need to memorise WCAG. You’ll learn most of it by building pages the way this chapter shows, and by testing them.
