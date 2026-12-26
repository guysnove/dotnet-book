---
chapter: 13
lesson: 4
---

# Display, decoration and position

## display {: data-t="2317" }

### display: block, inline, inline-block and none

{{code 13/Display/style.css 1-15}}

In Chapter 11, you learned that some elements are blocks and others are inline. With the display property, CSS can change that. This page has seven spans with the class tag, which gives them a yellow background, a border, and padding. Display block makes an element behave like a block: on its own line, full width. Inline block is a mix: it sits in the line like inline, but accepts a width and height like a block.

{{code 13/Display/style.css 5-20}}

And display none removes an element completely: it isn’t shown, and takes up no space.

### display, in the browser

{{picture 13-049-0 | display, in the browser. e e file:///.../Display/index.html These spans are I inline by default . These spans are display: block each on its own line inline-block with a width These spans are This one is hidden: .}}

The real screenshot, with real measurements. The normal inline spans are as wide as their text. The block spans each take a full line: the browser measured 984 pixels, the whole width. The inline blocks sit side by side at exactly 178 pixels: the hundred 60 I set, plus padding and border. And the hidden span measured zero by zero: it’s gone. Display none is useful, for example to hide a menu until a button is pressed with JavaScript.

But remember that hiding something with CSS doesn’t make it secret: it’s still in the HTML, and anyone can see it with View source.

### Overflow: when content doesn’t fit

{{code 13/Overflow/style.css 5-20}}

What happens when content is too big for its box? Here are three boxes, each 260 pixels wide. The first two contain a very long password with no spaces. The third has a fixed height, and too much text. The second box has overflow wrap break word: break a long word if it doesn’t fit. The third has a height of 60 pixels, and overflow auto: add a scroll bar when the content is taller than the box.

### Overflow, in the browser

{{picture 13-051-0 | Overflow, in the browser. e e file:///.../0verflow/index.html Guest Wi-Fi password: SunnyCafeGuestNetworkWelcomeE veryone2026 A box with a fixed height and more text than fits. Coffee, tea, hot chocolate, sponge, lemon tart, carrot cake, scones, cookies, muffins, and}}

The real screenshot. In the first box, the password sticks out past the border: the browser measured its content at 358 pixels wide, inside a box with room for 276. Overflowing content doesn’t push the box wider. It just spills out, over whatever is next to it. The second box broke the word and kept it inside. And the third box is cut off at 60 pixels, but you can scroll inside it. Headless screenshots don’t draw the scroll bar, but it’s there. Long words, like web addresses and email addresses, are a common cause of layouts breaking on phones, so overflow wrap is worth knowing.

## Decoration {: data-t="2499" }

### Backgrounds, borders, corners and shadows

{{code 13/Decorate/style.css 7-22}}

Now some decoration. This stylesheet turns a div into a card, like the ones you see on shopping sites. A white background, a thin border, and border radius 12 pixels, which rounds the corners. Box shadow draws a soft shadow. The four values are: zero sideways, four pixels down, 12 pixels of blur, and a black at 15%. A light, blurred shadow looks more natural than a dark one. `.card` space h2 removes the heading’s default top margin, and colours it.

{{code 13/Decorate/style.css 13-28}}

And the price is an inline block with a green background, and a huge border radius, which makes a pill shape, because the corners can’t be rounder than half the height.

### Decoration, in the browser

{{picture 13-054-0 | Decoration, in the browser. e e file:///.../Decorate/index.html Lemon tart Fresh lemons, every morning. GED}}

The real screenshot. A white card with rounded corners and a soft shadow, a red heading, and a green price pill. Look closely at the shadow: it’s slightly stronger below the card, because of the four pixel offset, as if lit from above. Small touches like these, used consistently, are most of what makes a design look professional. But less is more: one shadow style, one corner radius, and two or three colours, used everywhere, look far better than many different ones.

## Step by step {: data-t="2595" }

### How professionals build a design: one small step at a time

{{picture 13-055-0 | How professionals build a design: one small step at a time. Start with the HTML, and only the page's basic look Add one rule, or a few declarations Save, refresh, and look Keep what works; undo what doesn't Repeat until it's right}}

Before more properties, let’s see how styling is done in practice. Nobody writes a whole stylesheet and then looks. You build it up in small steps, checking the browser after each one. Let’s build a product card that way, in five steps. Each step is a real file, and each screenshot is real. Start with the HTML, and only the page’s basic look. Add one rule, or a few declarations. Save, refresh, and look. Keep what works, undo what doesn’t, and repeat.

### Building a card, step 1: the page

{{code 13/StepByStep/step1.css 1-5}}

Step one: just the body. A sans-serif font, a warm background, and some padding. The card itself is an article element, with a heading and two paragraphs, and no rule of its own yet.

### Step 1, in the browser

{{picture 13-057-0 | Step 1, in the browser. e e file:///.../StepByStep/step1.html Carrot cake Moist, spiced, with walnuts and a cream cheese topping. €3.95}}

The result: plain text on the warm background. You can’t even see where the card is.

### Building a card, step 2: a white box

{{code 13/StepByStep/step2.css 1-9}}

Step two: a rule for `.card`, with a width of 300 pixels and a white background.

### Step 2, in the browser

{{picture 13-059-0 | Step 2, in the browser. e e file:///.../StepByStep/step2.html Carrot cake Moist, spiced, with walnuts and a cream cheese topping. €3.95}}

Now there’s a white box, and the text wraps inside it. But the text touches the edges, and the heading is squeezed against the top. It needs space inside.

### Building a card, step 3: space inside

{{code 13/StepByStep/step3.css 1-10}}

Step three: padding. Four pixels top and bottom, because the heading and paragraphs already have their own margins, and 20 pixels left and right.

### Step 3, in the browser

{{picture 13-061-0 | Step 3, in the browser. e e file:///.../StepByStep/step3.html Carrot cake Moist, spiced, with walnuts and a cream cheese topping. €3.95}}

Better: the text has room to breathe. Padding is almost always the step that makes a box start to look designed.

### Building a card, step 4: corners and shadow

{{code 13/StepByStep/step4.css 1-13}}

Step four: rounded corners, and a soft shadow, which lifts the card off the page.

### Step 4, in the browser

{{picture 13-063-0 | Step 4, in the browser. e e file:///.../StepByStep/step4.html Carrot cake Moist, spiced, with walnuts and a cream cheese topping. €3.95}}

Now it looks like a card. Notice how little each step added, and how much the combination changed.

### Building a card, step 5: colour and the price

{{code 13/StepByStep/step5.css 11-26}}

Step five: a brand colour for the heading, and the price as a green pill, using inline block, padding, and a large border radius.

### Step 5, in the browser

{{picture 13-065-0 | Step 5, in the browser. e e file:///.../StepByStep/step5.html Carrot cake Moist, spiced, with walnuts and a cream cheese topping. (GED}}

And the finished card. Five small steps, each checked in the browser. When something looks wrong, you know it was the last thing you changed. Use the developer tools the same way: try a value live, then copy it into your file.

## Position {: data-t="2754" }

### position: relative and absolute

{{code 13/Position/style.css 4-19}}

Sometimes you need to place something exactly, like a New badge in the corner of a card. That’s what the position property does. Here’s a page with a card, a badge inside it, and a paragraph. The badge has position absolute. That takes it out of the normal flow, and places it using top, right, bottom, and left. Minus ten pixels from the top and right puts it just outside the corner. But outside the corner of what? Of the nearest parent that has a position set. That’s why the card has position relative, on line 7, with no offsets: it just makes the card the reference box for the badge. Forgetting it is a classic mistake: the badge would fly to the corner of the whole page.

{{code 13/Position/style.css 15-30}}

And position relative with offsets, on the paragraph, moves the element from where it would normally be, without moving anything else.

### position, in the browser

{{picture 13-068-0 | position, in the browser. e e file:///.../Position/index.html Ce Lemon tart Acard with a badge in its corner. This paragraph is moved 20px right and 10px down, relative to where it would be.}}

The real screenshot. The red New badge sits on the card’s top-right corner, half outside it. The browser measured the card’s right edge at 326 pixels, and the badge’s right edge at 335: ten pixels further out, as set. And the yellow paragraph starts at 52 pixels from the left instead of 32: moved 20 pixels to the right. Use position sparingly. For laying out a page, flexbox and grid are almost always better. Position is for small things on top of other things: badges, close buttons, and drop-down menus.

### position: sticky

{{code 13/Sticky/style.css 1-17}}

One more value, which is very useful for headers: sticky. This page has a red bar and 12 paragraphs. Position sticky, with top zero, means: scroll normally, until the bar reaches the top of the window, then stick there.

### position: sticky, after scrolling

{{picture 13-070-0 | position: sticky, after scrolling. e e file:///.../Sticky/index.html Paragraph 3 Paragraph 4 Paragraph 5 Paragraph 6 Paragraph 7 Paragraph 8 Paragraph 9 Paragraph 10. Paragraph 11. Paragraph 12.}}

The real screenshot, after scrolling down 300 pixels. Paragraphs one and two have scrolled away, but the bar is still at the top: the browser measured it at zero pixels from the top of the window. A sticky header keeps the navigation within reach on long pages. There’s also position fixed, which pins an element to the window permanently, but sticky is usually the friendlier choice.

## Decoration {: data-t="2920" }

### Gradients and transitions

{{code 13/Gradient/style.css 1-16}}

Two more decorations: gradients and transitions. Here’s an autumn banner and a button. Background image, with linear gradient, paints a smooth blend between colours. 135 degrees means from the top left to the bottom right, from orange to the brand red.

{{code 13/Gradient/style.css 14-29}}

And transition, on the button, says: when the background colour changes, change it smoothly over 0.3 seconds, instead of instantly. The hover rule changes it to dark blue.

### Gradient, and the button on hover

{{picture 13-073-0 | Gradient, and the button on hover. eee file:///.../Gradient/index.html Autumn at Sunny Café Pumpkin soup is back.}}

The real screenshot, with the mouse over the button. The banner fades from orange to red, and the button has turned dark blue. A screenshot can’t show the movement, but the browser confirmed the transition setting, background color 0.3 s, and the final colour, RGB 47, 58, 86. A word of caution about the banner: white on the light orange end has a contrast of only 2.08 to one, which I calculated. The heading is large and bold, which helps, but a darker gradient would be safer. Pretty and readable must go together. And keep transitions short and subtle: they should help people notice a change, not slow them down.
