---
chapter: 14
lesson: 4
---

# Landmarks and keyboard focus

## Landmarks and focus {: data-t="2776" }

### Landmarks: a map of the page

{{picture 14-046-0 | Landmarks: a map of the page. A picture. The text of the lesson describes it.}}

Two ideas from the fixes deserve a closer look: landmarks, and focus. Here’s Sunny Café’s home page again, with this chapter’s changes. Landmarks are the big regions of a page: the header, the navigation, the main content, and the footer. When you use the elements header, nav, main, and footer, from Chapter 11, the browser turns them into landmarks automatically. Screen reader users can jump straight from one landmark to the next, just as you glance at the top of a page and then skip to the content. A page without landmarks is like a book without chapters: you can only read it from the beginning.

### Sunny Café’s landmarks, in the accessibility tree

{{picture 14-047-0 | Sunny Café’s landmarks, in the accessibility tree. Screenshot. Real output: Chromium's accessibility tree (top two levels); $ # index.html: the Landmarks, with their first lines; - Link "Skip to main content": - banner: - heading "Sunny Café"; - navigation "Main": - main: - heading "Fresh coffee, homemade cake" [level=2]; - img "A white cup of coffee with steam rising"; <p>Sunny Café has served the town since 2019. Every cake is baked here, every morning.</p>; - paragraph: - heading "Why people come back" [level=2] … The picture shows more.}}

Here’s the real accessibility tree of the café’s home page, showing just its top two levels. First, a link: skip to main content. You’ll see that in a moment. Then the landmarks. The header became a banner. The nav became a navigation landmark, with the name Main: that name comes from a new attribute, `aria-label="Main"`. Then main, and at the end, the footer, which became content info. Those are the official role names that screen readers use.

Why name the navigation? Many sites have more than one nav: a main menu at the top, and maybe a smaller one in the footer. Names let a screen reader user tell them apart. `aria-label` gives an element a name, for assistive technology only: it doesn’t appear on the screen.

### ARIA: use it carefully

{{picture 14-048-0 | ARIA: use it carefully. ARIA extra attributes, like aria-label, that add names and roles for assistive technology if real HTML element does the job (button, nav, label), use Rule 1 it instead role="button" on a div doesn't make it focusable or Changes nothing else clickable with a key naming things that have no visible text, like two navs or an; Good uses icon button}}

`aria-label` belongs to a family of attributes called ARIA: Accessible Rich Internet Applications. They let you add names, roles, and states for assistive technology. ARIA attributes start with aria dash, or use the role attribute. The W3C’s own first rule of ARIA is: if a native HTML element already does the job, use it, instead of adding ARIA. A real button, a real nav, a real label. Because ARIA only changes what assistive technology is told.

It doesn’t change behaviour. Putting `role="button"` on a div makes a screen reader announce button, but the div still can’t be reached with Tab, and still ignores Enter and Space. You’d have to add all of that yourself, with more attributes and JavaScript. The button element gives it to you for free. So use ARIA for the few things HTML can’t express, like naming two different navs, or naming a button that only shows an icon. Most pages need very little of it.

### Touch targets: big enough for a finger

{{picture 14-049-0 | Touch targets: big enough for a finger. targets at least 24 x 24 CSS pixels, or with enough; WCAG 2.2, level AA space around them; Café buttons Place order and Start again: 123x44 and pixels; Nav links 64x29, 62x29 and 80x29 pixels, thanks to their padding; only 13x13, but tapping the label ticks the box too}}

On a phone, people tap with a finger, which is much less precise than a mouse pointer. So small targets are hard to hit, especially for people with tremors. WCAG 2.2, at level double A, asks for targets of at least 24 by 24 CSS pixels, or enough empty space around smaller ones. Bigger is better: many design guides suggest about 44. I measured Sunny Café’s order page on the phone. The buttons are 123 by 44 and 121 by 46 pixels, thanks to their padding. Comfortable.

The navigation links are 64 by 29, 62 by 29 and 80 by 29 pixels. Big enough, because the stylesheet gives them padding. A link with no padding is only as tall as its text. The checkboxes and radio buttons are only 13 by 13 pixels: the browser’s default size. But they have labels, connected with for and id, and tapping a label ticks its box. I tested it: after tapping the words oat milk, the oat milk box was ticked.

So the real target is the box and its label together. That’s one more reason why every control needs a proper label.

### Visible focus

{{code 14/SunnyCafe/css/style.css 16-24}}

Next, focus. The element that receives key presses has the focus, and keyboard users need to see where it is, just as mouse users need to see the pointer. Browsers draw a focus outline by default, but some designs remove it, which is a serious problem. Sunny Café’s stylesheet now makes it stronger. Line 21 uses the pseudo class colon focus visible. It matches the focused element when the browser decides the focus should be visible: always for keyboard users, and usually not when you click with a mouse.

It draws a thick orange outline, two pixels away from the element. Never write outline none, unless you replace it with something just as clear.

### A skip link

{{code 14/SunnyCafe/css/style.css 196-210}}

And this is a skip link. It’s the very first link on each page, with the class skip link. Its position is absolute, with top minus 48 pixels: just above the top of the window, so it’s out of sight. And when it has the focus, top becomes eight pixels: it slides into view. Why? A keyboard user would otherwise have to press Tab through every navigation link, on every page, before reaching the content. The skip link lets them jump over it, with one key.

### Press Tab once: the skip link appears

{{picture 14-052-0 | Press Tab once: the skip link appears. Screenshot. Chromium after pressing Tab; Home Menu Contact; Fresh coffee, homemade cake}}

Here’s the real result. I opened the home page, and pressed Tab once. The focused element was the link named Skip to main content, and there it is, in the top left corner, with the orange focus outline. Then I pressed Enter. The address changed to index.html hash main, because the link’s href is hash main, which is the id of the main element. And the next Tab went straight to the first link inside the content: See today’s menu. Home, Menu, and Contact were skipped. On a site with a big menu, that saves a keyboard user dozens of key presses, on every page.
