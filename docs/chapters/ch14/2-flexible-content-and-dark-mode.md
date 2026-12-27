---
chapter: 14
lesson: 2
---

# Flexible content and dark mode

## Flexible content {: data-t="1172" }

### Flexible sizes: let things shrink

| Tool | What it does |
| --- | --- |
| `max-width: 100%` | An image or box can shrink, but never grows past its container |
| %, fr and flex | Sizes that are shares of the space, not fixed numbers |
| rem for text | Sizes that follow the user’s chosen font size |
| Avoid fixed widths | `width: 900px` on a 390px screen means sideways scrolling |

Media queries change the layout at breakpoints. But between breakpoints, the content itself must be flexible. Here are the tools, most of which you met in Chapter 13. First, `max-width: 100%`. An image with this rule can shrink to fit its container, but never grows bigger than its natural size. Sunny Café’s stylesheet already has this rule for images. Percentages, grid’s `fr` unit, and `flex`: sizes that are a share of the available space, not a fixed number of pixels. Rem for font sizes.

One rem is the root font size, which is 16 pixels by default. But people with low vision can set a bigger default font size in their browser settings. Text sized in rem grows with that setting, so prefer rem for font sizes. And avoid fixed widths for big boxes. A box that’s 900 pixels wide, on a 390 pixel screen, sticks out, and the visitor has to scroll sideways. Sideways scrolling on a phone is one of the clearest signs that a page isn’t responsive. You’ll see it happen for real, on the café’s order form, later.

### ResponsiveImages: index.html

{{code 14/ResponsiveImages/index.html 4-19}}

Images need one more idea. A photo that’s sharp on a big, high-resolution monitor might be 1600 pixels wide. Sending that to a phone wastes the visitor’s data and makes the page slower. Sending a small one to a big screen looks blurry. The solution is the `srcset` attribute. Line 11 is the usual `src`. It’s the fallback, used by browsers that don’t understand `srcset`. Lines 12 to 14: `srcset` lists the same photo in three sizes. After each file is its real width, with a w: `400w` means this file is 400 pixels wide. I made the three files myself, so the numbers are true.

If they were wrong, the browser would make bad choices. Line 15: `sizes` tells the browser how wide the image will be shown, before the CSS has even loaded. It reads like this: on a viewport at least 832 pixels wide, the image is shown 800 pixels wide. Otherwise, it’s shown at `100vw`, which means a hundred percent of the viewport’s width. Line 16 gives the image’s width and height, 1600 by 900.

The CSS resizes it, but these numbers tell the browser the shape, so it can save the right space before the image arrives, and the page doesn’t jump. And line 17, as always, the alt text.

### Which file did the browser choose?

{{picture 14-021-0 | Which file did the browser choose? Screenshot. Chromium each image shows its own file name; Our coffee Our coffee; coffee-400.jpg coffee-800.jpg; Phone, ratio 1: coffee-400.jpg Phone, ratio 2: coffee-800.jpg}}

To make the choice visible, I printed each file’s name on the image itself. Then I opened the page on two phone setups, both 390 pixels wide, and asked the browser which file it had loaded, using the image’s current src property. With a device pixel ratio of one, the image is shown about 390 pixels wide, so the browser needs about 390 real dots: it chose coffee-400.jpg. The smallest one that’s big enough. With a ratio of two, the same space has twice as many dots: about 780. So the browser chose coffee-800.jpg. The page and the CSS are identical. The browser did the maths.

### ...and on the desktop

{{picture 14-022-0 | ...and on the desktop. Screenshot. Chromium desktop, 1000px; Our coffee; coffee-1600.jpg}}

And on the desktop viewport, a thousand pixels wide, with a device pixel ratio of 1.64. The image is shown 800 pixels wide, which, times 1.64, needs about 1,300 dots. So the browser chose coffee-1600.jpg. You don’t control the exact choice: the browser may also consider things like a slow connection, or an image it already has in its cache. Your job is to describe the files and the sizes honestly, and the browser picks well. For small icons and logos, you don’t need any of this. It’s for big photos.

## User preferences {: data-t="1482" }

### Media queries can ask about the person, not just the screen

| Setting | What it tells you |
| --- | --- |
| `prefers-color-scheme` | Light or dark: the person chose dark mode in their device’s settings |
| `prefers-reduced-motion` | reduce: the person asked for less animation, often because movement makes them feel unwell |
| And more | hover (is there a mouse?), orientation, print, `prefers-contrast` |

So far, every media query asked about the width of the screen. But media queries can also ask about settings that the person chose on their own device. These are called user preference media features. The first is `prefers-color-scheme`. Phones, tablets, and computers all have a dark mode setting. Many people switch it on, because it’s easier on the eyes at night, or because bright screens are painful for them. This feature tells your page which one they chose: light, or dark. The second is `prefers-reduced-motion`.

For some people, especially those with a condition affecting the inner ear and balance, movement on a screen, like sliding and zooming, can cause dizziness or nausea. Every major operating system has a setting to reduce motion. This feature tells your page when it’s switched on. And there are more. `hover` asks whether the main pointer can hover, like a mouse, or not, like a finger. `orientation` asks whether the screen is in portrait or landscape. `print` applies when the page is printed. `prefers-contrast` asks whether the person wants more contrast. You won’t need these as often, but they all work the same way.

### DarkMode: style.css

{{code 14/DarkMode/style.css 1-16}}

Here’s dark mode, using a trick from Chapter 13: custom properties. Remember how Sunny Café’s night theme only changed the variables at the top? This is the same idea, but automatic. Lines 1 to 5 define three colours, in `:root`: the light theme. A cream background, dark text, and a red link colour. Line 7: a media query, `prefers-color-scheme: dark`. When the device is in dark mode, it gives the same three variables new values: a very dark background, light text, and a golden link colour.

{{code 14/DarkMode/style.css 9-24}}

And the rest of the stylesheet just uses the variables, with `var()`. The body and link rules never mention light or dark at all. This is why custom properties are so useful: one media query changes the whole page. When you choose dark colours, check the contrast again. Pale text on a dark background needs just as much contrast as dark text on a light one. And watch out for colours you didn’t set, like the browser’s default blue for links, which is very hard to read on a dark background. Sunny Café’s dark theme also needed one more change, which you’ll see later: when the brand colour becomes light, the text on top of it must become dark.

### Light mode

{{picture 14-026-0 | Light mode. Screenshot. Chromium light setting; Sunny Café; This page follows the device's light or dark setting. See the menu}}

Here’s the page with the device in light mode. I asked the browser for the body’s final colours: a background of `rgb(255, 248, 238)`, which is the cream, and dark grey text.

### Dark mode: the same page, the same HTML

{{picture 14-027-0 | Dark mode: the same page, the same HTML. Screenshot. Chromium dark setting; Sunny Café; <p>This page follows the device's light or dark setting.</p>; See the menu}}

And the identical page, with the browser told that the device is in dark mode. The browser confirmed that `prefers-color-scheme: dark` was true, and the body’s background became `rgb(29, 27, 38)`, with light text, and a golden link. Nobody had to click anything: the page simply followed the device. To test this yourself, you don’t need to change your whole computer’s setting. In Chrome’s developer tools, open the menu with three dots, choose More tools, then Rendering. Scroll down to “Emulate CSS media feature prefers-color-scheme”, and choose dark. The same panel can emulate `prefers-reduced-motion`. Close the developer tools, and the page goes back to your real setting.

### ReducedMotion: style.css

{{code 14/ReducedMotion/style.css 3-18}}

Now reduced motion. Here’s a button, really a link styled as a button, that grows when you point at it. Line 7: a `transition` on `transform`, lasting 0.3 seconds. When the `transform` property changes, the browser animates the change over a third of a second, instead of jumping. Lines 10 to 12: on hover, `transform: scale(1.1)` makes the button 10% bigger. With the transition, it grows smoothly. And lines 14 to 18: when the person prefers reduced motion, `transition: none`.

The button still changes size on hover, so it still responds, but instantly, with no animation. I checked this in the browser, twice. With the normal setting, the button’s transition duration was 0.3s, for the `transform` property. With reduced motion switched on, the duration was 0s, and the property was none. Reduced motion doesn’t mean no change at all. It means no unnecessary movement: fades and small colour changes are usually fine, but sliding, zooming, and spinning should stop.

### User preferences at a glance

| Media query | True when… | Typical change |
| --- | --- | --- |
| `(prefers-color-scheme: dark)` | the device is in dark mode | dark background, light text |
| `(prefers-reduced-motion: reduce)` | the person asked for less motion | remove transitions and animations |
| `(hover: none)` | the main pointer can’t hover (a finger) | don’t hide things until hover |
| `(orientation: landscape)` | the screen is wider than it is tall | rarely needed: prefer widths |
| `print` | the page is being printed | hide the navigation, black text |

Here’s a summary of the user preference media queries. You’ll use the first two in almost every site. `hover: none` is useful when something only appears when you hover with a mouse. On a phone, there’s no hover, so that content would be impossible to reach. The safest design never hides important things behind hover in the first place. `orientation` exists, but width-based media queries usually handle it for you, because turning a phone sideways makes the viewport wider.

And `print` is a media type, written without brackets: `@media print`. Its rules only apply when the page is printed, or saved as a PDF. A common use is hiding the navigation, which is useless on paper.
