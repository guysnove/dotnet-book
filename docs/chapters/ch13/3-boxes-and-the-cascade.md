---
chapter: 13
lesson: 3
---

# Boxes and the cascade

## The box model {: data-t="1509" }

### Every element is a box

{{picture 13-031-0 | Every element is a box. content then padding then border then margin; the text or image itself (width, height); space outside, between; the line around it boxes; space inside the border}}

Here’s the most important idea for layout in CSS: every element is a rectangular box, made of four layers, from the inside out. The content: the text or image itself. Width and height set its size. The padding: space inside the border, around the content. It has the element’s background colour. The border: a line around the padding. And the margin: transparent space outside the border, which pushes other boxes away. Padding is inside, margin is outside. In the browser’s developer tools, the Elements panel shows this exact box diagram, with real numbers, for whichever element you select.

### BoxModel: width, padding, border and margin

{{code 13/BoxModel/style.css 1-7}}

Here’s a box with all four layers. A width of 300 pixels, 20 pixels of padding, a five pixel blue border, and 30 pixels of margin. Padding, border, and margin with one value apply to all four sides. And the border property is a shorthand for three things at once: the width, the style, and the colour. Solid is the style. Others include dashed and dotted.

### BoxModel, in the browser

{{picture 13-033-0 | BoxModel, in the browser. A box: content, padding, border and margin; A second box}}

The real screenshot: two light blue boxes, each with a blue border, and space between them. Now a puzzle. I set the width to 300 pixels. But the browser measured each box as 350 pixels wide. Why? Because by default, width means the content only. Then the padding is added on both sides, 20 plus 20, and the border, five plus five. 350. This surprises everyone, and it makes layouts hard to calculate. And the gap: the first box starts 30 pixels from the top, and the second box starts 30 pixels after the first ends, not 60.

When a bottom margin meets a top margin, they overlap, and only the larger one counts. That’s called margin collapsing. It only happens to vertical margins.

### box-sizing: border-box

{{code 13/BorderBox/style.css 1-15}}

There’s a simple fix. This page has two boxes with the same width, padding, and border, but different box sizing. Content box is the default: width means the content only. Border box means: width includes the padding and the border. So 300 means 300.

### box-sizing, measured

{{picture 13-035-0 | box-sizing, measured. content-box: 300 + 2x20 + 2x5 = 350px wide; border-box: exactly 300px wide}}

The real screenshot, and the browser’s real measurements: the content box is 350 pixels wide, and the border box exactly 300. The padding was squeezed inside. Border box is so much easier that most professional stylesheets start with a rule like star, open brace, box sizing border box. The star is the universal selector: it matches every element. The case study’s stylesheet starts exactly like that, and so will TaskFlow’s.

### Writing padding and margin

| You write | Means |
| --- | --- |
| `padding: 20px;` | 20px on all four sides |
| `padding: 10px 20px;` | 10px top and bottom, 20px left and right |
| `margin: 0 0 8px;` | 0 top, 0 left and right, 8px bottom |
| `margin: 4px 8px 12px 16px;` | top, right, bottom, left: clockwise from the top |
| `margin-top: 0;` | just one side |
| `margin: 24px auto;` | auto left and right: centres a box that has a width |

Padding and margin can take one to four values. Here’s how to read them. One value: all four sides. Two values: top and bottom, then left and right. Three values: top, then left and right, then bottom. Four values: top, right, bottom, left. Clockwise, starting at the top, like a clock. Some people remember it as TRouBLe: top, right, bottom, left. You can also set one side, like margin top. And a very useful trick: margin auto on the left and right centres a box that has a width or a max width. The case study centres its main content exactly like this.

Before you try it, predict: a box is 200 pixels wide, with 20 pixels of padding and a border of 5 pixels on each side. How wide is it on the screen? Write down your answer, then check it here.

{{sim boxmodel}}

## Checkpoint {: data-t="1770" }

### Halfway checkpoint

- A rule: selector { property: value; }, in an external file.
- Classes are the everyday selector; hover and focus for states.
- Colours as hex or rgb; check the contrast.
- rem for font sizes; no space before the unit.
- Box: content, padding, border, margin.
- `box-sizing: border-box` makes width mean the whole box.

We’re about halfway through, so let’s check in. If any of these feel shaky, rewatch that part before going on. A rule is a selector and declarations, in an external file. Classes are the everyday selector, and hover and focus style states. Colours are written as hex or RGB, and need enough contrast. Rem is best for font sizes, and there’s never a space before a unit. Every element is a box: content, padding, border, and margin. And border box makes width mean the whole box. Next: what happens when rules disagree.

## The cascade {: data-t="1817" }

### Cascade: when rules disagree

{{code 13/Cascade/style.css 1-15}}

What happens when two rules set the same property on the same element, with different values? That’s where the word cascading comes from. Here’s a page with three paragraphs, and four rules that all set a colour. Two rules select p: one says blue, and a later one says green. Both have exactly the same selector. `.note` says purple, and `#warning` says red. The second paragraph has class note. The third has class note and id warning. Before the next screen, predict each paragraph’s colour.

{{code 13/Cascade/style.css 1-15}}

{{picture 13-039-1 | Cascade, in the browser. Screenshot. Chromium; A plain paragraph. A paragraph with class="note". A paragraph with class="note" and id="warning".}}

The real result, confirmed by the browser’s computed colours. The plain paragraph is green: when two rules have equally specific selectors, the later one wins. That’s the first rule of the cascade: last one wins. The paragraph with class note is purple, even though the green p rule says green. A class selector is more specific than an element selector, so it wins, wherever it is in the file. And the paragraph with an id is red: an id is more specific still. So the order only matters between rules that are equally specific. This idea is called specificity, and here’s how it’s counted.

### Specificity: which selector is stronger?

| Selector contains | Strength | Example |
| --- | --- | --- |
| `style="…"` on the element | beats all stylesheet rules | `<h1 style="color: green">` |
| an id | very strong | `#warning` |
| classes, pseudo-classes | medium | `.note`, `a:hover`, `.drinks` |
| element names | weak | `p`, `li`, `h1` |
| several parts | add them up | `.drinks li` = 1 class + 1 element |
| equal strength | the later rule wins | p blue, then p green |

Here’s specificity, simplified. When rules disagree, the stronger selector wins. An inline style attribute beats rules in style sheets. A selector with an id is very strong. Classes and pseudo-classes, like hover, are medium. Element names are weak. A selector made of several parts adds them up: `.drinks` space li has one class and one element, so it beats a single class. But no number of classes ever beats one id. And if the strength is equal, the later rule wins.

The practical advice: style mostly with classes. They’re strong enough to beat element rules, but not so strong that they’re hard to override later. Avoid ids in CSS, and avoid a keyword called important, which overrides almost everything and leads to stylesheets that fight themselves.

### Practice: predict the colours

{{code 13/PredictCascade/style.css 6-19}}

Let’s practise. The HTML has a div with class menu, containing four paragraphs. One has no class. Two has class special. Three has class special and id today. Four has class special, and an inline style that says orange. And four rules. `.menu` space p: blue. `.special`: green. `p.special`: purple. `#today`: red. Predict the colour of all four paragraphs. Careful: one of these rules never wins at all.

{{ask ch13-colours}}

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 13/PredictCascade/style.css 6-19}}

{{picture 13-042-1 | Practice: the real colours. Screenshot. One Two Three; Four; Chromium}}

The real result, confirmed by the browser’s computed colours. One is blue: only `.menu` space p matches it. Two is purple, not green. `.menu` space p is a class plus an element, which beats `.special`, a class alone. And `p.special` is also a class plus an element: equally strong, but later, so purple wins. `.special`, green, never wins for any paragraph here. Three is red: the id beats everything in the stylesheet. And four is orange: the inline style attribute beats every rule in the stylesheet. If you got all four, you understand specificity better than many working developers.

</details>

### Counting specificity

| Selector | ids | classes | elements |
| --- | --- | --- | --- |
| `p` | 0 | 0 | 1 |
| `.special` | 0 | 1 | 0 |
| `.menu p` | 0 | 1 | 1 |
| `p.special` | 0 | 1 | 1 |
| `#today` | 1 | 0 | 0 |
| `nav a:hover` | 0 | 1 | 2 |

If you’d like a precise method, here’s how specificity is really counted. For each selector, count three things: ids, classes, and elements. Pseudo-classes count as classes. Then compare from left to right, like comparing version numbers. P is zero, zero, one. `.special` is zero, one, zero, which beats any number of elements. `.menu` space p and `p.special` are both zero, one, one: equal, so the later one won. That’s exactly what you saw. `#today` is one, zero, zero, which beats any number of classes.

And nav `a:hover` is zero, one, two: the hover counts as a class. You don’t need to calculate this often. But when a style surprises you, counting like this always explains it.

## Inheritance {: data-t="2158" }

### Inheritance: some values pass down

{{code 13/Inheritance/style.css 1-6}}

There’s one more way an element gets its styles. This stylesheet has only one rule, for a div with class card, which contains a heading, a paragraph, and a link. It sets a brown colour, a font, a border, and padding. The rule only selects the card. So what will the heading inside it look like?

### Inheritance, in the browser

{{picture 13-045-0 | Inheritance, in the browser. Screenshot. Chromium; Coffee; Strong and smooth. See the menu}}

The real screenshot. The heading and the paragraph are brown, in Arial, even though no rule selects them. They inherited the colour and font from their parent, the card. Text properties, like color, font family, font size, and line height, pass down to children. That’s why setting a font on the body changes the whole page. But the heading and the paragraph don’t have their own borders: the browser reports a border width of 0 pixels for both. Box properties, like border, padding, margin, and background, don’t inherit. Imagine if every element inside a card drew its own border!

And look at the link: it’s still blue. The browser’s measurement: RGB zero, zero, 238, the browser’s default link blue. Links have their own colour from the browser’s default stylesheet, and any rule that targets an element directly beats a value inherited from a parent. That’s why the case study has a separate rule for links.

### Which properties inherit?

| Usually inherited | Not inherited |
| --- | --- |
| color | background-color |
| font-family, font-size, font-weight | border |
| line-height | padding and margin |
| text-align | width and height |
| list-style | display |
| custom properties (`--brand`) | box-shadow |

Here’s a guide to which properties inherit. A simple way to remember it: properties about text inherit. Properties about the box don’t. Colour inherits. Background colour doesn’t, although a child with no background is see-through, so the parent’s background shows through it. All the font properties inherit. Borders don’t. Line height inherits. Padding and margin don’t. Text alignment inherits. Sizes don’t. List style inherits. Display doesn’t. And custom properties inherit, which is exactly why defining them on the root makes them available everywhere.

If you ever need a box property to inherit, the value inherit forces it, as the case study does with font inherit on form controls.
