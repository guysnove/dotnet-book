---
chapter: 13
---

# Quiz and summary for chapter 13

## Quiz

{{quiz}}

## What to remember

### What you learned in this chapter

- CSS rules: selector { property: value; }, usually in an external file.
- Selectors: element, .class, #id, descendants, groups, :hover, :focus, [type].
- Colours, units (prefer rem), fonts, line-height and contrast.
- The box model: content, padding, border, margin; `box-sizing: border-box`.
- The cascade: specificity first, then order; text properties inherit.
- Flexbox for rows, grid for rows and columns; custom properties for a theme.

Let’s sum up. A CSS rule is a selector, and declarations of properties and values. Put them in an external file, linked from every page. Selectors choose elements by type, class, id, position, group, state, and attribute. Colours, units, fonts, and line height control how text looks, and contrast keeps it readable. Every element is a box of content, padding, border, and margin, and border box makes widths behave. When rules disagree, the more specific selector wins, then the later one.

And text properties are inherited by children. Flexbox lays items out in a row or column, grid in rows and columns. And custom properties let you change a whole theme from one place. Plus: browsers ignore CSS mistakes silently, so use stylelint and the developer tools.

### Where CSS lives in ASP.NET Core

{{picture 13-177-0 | Where CSS lives in ASP.NET Core. wwwroot/css/site.css The shared layout Every TaskFlow page; your stylesheet, a static file; one <link> for every page styled the same way}}

Here’s a preview of where CSS will live in TaskFlow. In an ASP.NET Core project, stylesheets go in a folder called wwwroot, usually `wwwroot/css`. wwwroot holds the static files the server sends as they are: CSS, images, and JavaScript. You saw this with FormEcho in Chapter 12. The link element is written once, in a shared layout: the template that wraps every page. So every page is styled the same way, exactly like Sunny Café’s four pages, but without repeating the link in each one. Everything you learned in this chapter applies directly.

### Questions beginners often ask

| Question | Short answer |
| --- | --- |
| Should I use a CSS framework? | Learn plain CSS first; frameworks are built on it |
| Why does my change not show? | Save, hard-refresh, then check the Styles pane |
| px or rem? | rem for font sizes and spacing; px for borders |
| Flexbox or grid? | Flexbox for a row or column; grid for rows and columns |
| How do I make it look good? | Few colours, one or two fonts, lots of space |

Here are some questions beginners often ask about CSS. Should I use a CSS framework, like Bootstrap? Frameworks are collections of ready-made CSS. ASP.NET Core’s templates include Bootstrap, and it’s useful. But learn plain CSS first: frameworks are built on it, and you’ll need it to change anything they do. Why doesn’t my change show? Save, hard-refresh, and check the Styles pane to see whether your rule applies, or is crossed out. Pixels or rem? Rem for font sizes and spacing, pixels for borders. Flexbox or grid? Flexbox for one row or column, grid for rows and columns together.

And how do I make things look good? Use few colours, one or two fonts, plenty of space, and be consistent. Copying the spacing and colour habits of sites you like is a great way to learn.

### This chapter’s words

| Word | Meaning |
| --- | --- |
| Selector | Chooses which elements a rule applies to |
| Declaration | `property: value;` |
| Cascade | How the browser picks a winner when rules disagree |
| Specificity | How strong a selector is: id > class > element |
| Inheritance | Children taking text properties from their parent |
| Box model | content, padding, border, margin |
| Flexbox / Grid | Layout in one direction / in rows and columns |
| Custom property | A named value: `--brand`, used with `var(--brand)` |

And this chapter’s key words, in one place. They’re also in your materials. A selector chooses elements. A declaration is a property and a value. The cascade is how the browser picks a winner when rules disagree. Specificity is how strong a selector is. Inheritance is children taking text properties from their parent. The box model: content, padding, border, and margin. Flexbox and grid are the two layout tools. And a custom property is a named value, used with var.
