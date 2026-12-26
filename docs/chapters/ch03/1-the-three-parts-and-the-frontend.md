---
chapter: 3
lesson: 1
---

# The three parts and the frontend

## A real-world example {: data-t="92" }

### What happens when you click “Place order”?

> **One click. Three parts of an application. Dozens of small jobs.**
>
> Checking the stock, calculating the total, taking the payment, saving the order, updating the page…

Let’s start with a familiar moment. You’re on an online shop. You’ve put a pair of sunglasses in your cart, and you click Place order. A moment later, you see a page that says: thank you, your order number is 10:01. That one click sets off work in three different parts of the application, each with its own job. Someone has to check that the sunglasses are in stock. Someone has to calculate the total, including tax and delivery.

Someone has to take the payment, save the order so the warehouse can find it, and update the page you’re looking at. In this chapter, you’ll find out which part does each of these jobs, and why the work is divided this way.

## The three parts {: data-t="142" }

### Every web application has three main parts

{{picture 03-003-0 | Three boxes. The frontend is what you see and touch, in the browser. It talks to the backend with HTTP. The backend is the hidden logic, on a server. It talks to the database with SQL. The database is where information is kept. In a restaurant, these are the dining room, the kitchen and the pantry.}}

You met these three parts briefly in Chapter 1. Now let’s get to know them properly. The frontend is everything you see and touch: the pages, the buttons, the forms, the pictures. It runs inside your browser, on your own device. The backend is the hidden logic. It runs on a server, far away. It makes decisions, enforces the rules, and keeps everything secure. The frontend talks to it using HTTP, exactly as you learned in Chapter 2.

And the database is where information is kept, permanently and in an organised way: the products, the customers, the orders. Only the backend talks to the database, using a language called SQL. Remember our restaurant. The frontend is the dining room. The backend is the kitchen. And the database is the pantry, where all the ingredients are stored. Customers never walk into the pantry. They don’t even go into the kitchen. Everything passes through the waiter. Keep that picture in mind as we look at each part in detail. Three parts are a pattern, not a law: a small app that runs only in the browser, such as a calculator, needs no database at all.

### Who does what, when you place an order

| Job | Done by | Why there? |
| --- | --- | --- |
| Show the cart and the Place order button | Frontend | it’s what the user sees |
| Check that the form is filled in | Frontend and backend | quick feedback in the browser; the real check on the server |
| Check the stock and calculate the total | Backend | users must not be able to change the rules |
| Take the payment | Backend | secrets like payment keys must never reach the browser |
| Save the order | Database | it must still exist tomorrow |
| Show “Thank you, order 1001” | Frontend | it displays the backend’s answer |

Let’s divide up the jobs from our order. Showing the cart and the Place order button is the frontend’s job. It’s what the user sees. Checking that the form is filled in properly is done in both places. The frontend checks quickly, so the user gets instant feedback. But the backend checks again, because anything coming from a browser could have been tampered with. You’ll implement both kinds of checking in Chapter 19. Checking stock and calculating the total is the backend’s job. These rules must be trusted.

If the price were calculated in the browser, a clever user could change it to one cent. Taking the payment is also the backend’s job, because it needs secret keys to talk to the payment company, and secrets must never be sent to the browser, where anyone could read them. Saving the order is the database’s job. It must still be there tomorrow, and next year. And finally, showing thank you, order 10:01, is the frontend’s job again. It displays the answer the backend sent back. Notice the pattern: the frontend presents, the backend decides, and the database remembers.

## The frontend {: data-t="310" }

> **The frontend is the part of the application that runs in the browser.**
>
> It’s built from three languages, each with one job: HTML, CSS and JavaScript.

Let’s look at the frontend first. The frontend is the part of the application that runs in the user’s browser. It’s downloaded from the server, as you saw in Chapter 2, and then the browser brings it to life. Every frontend on the web is built from the same three languages: HTML, CSS, and JavaScript. Each one has a single, clear job. The easiest way to understand them is with a house.

### Three languages, three jobs: building a house

| Language | In a house | On a page |
| --- | --- | --- |
| HTML | the structure: walls, rooms, doors | what is on the page |
| CSS | the decoration: paint, furniture, layout | how it looks |
| JavaScript | the electricity: lights, doorbell | how it behaves when you use it |

Imagine building a house. HTML is the structure: the walls, the rooms, the doors. It says what is on the page: a heading here, a paragraph there, a list of products, a button. HTML stands for hypertext markup language. CSS is the decoration: the paint, the furniture, the way the rooms are arranged. It says how things look: colours, fonts, sizes, spacing, and layout. CSS stands for cascading style sheets. And JavaScript is the electricity: the lights that switch on, the doorbell that rings.

It says how the page behaves when you interact with it: what happens when you click a button, type in a box, or scroll. Despite its name, JavaScript has nothing to do with the Java programming language. The similar name was a marketing decision in the 1990s.

### Why keep HTML, CSS and JavaScript in separate files?

| Mixed together in one file | Separated: one job per file |
| --- | --- |
| Hard to read and change | Each file is easier to understand |
| One change can break everything | Change the look without touching the content |
| The same style is repeated on every page | One CSS file styles the whole site |

This idea, separation of concerns, appears again and again in software. You’ll meet it in the backend too.

You might wonder why these three languages usually live in separate files. Technically, you can mix them all into one HTML file. So why don’t we? When everything is mixed together, the file becomes long and hard to read. A small change to the colours might accidentally break the page’s behaviour. And if your site has 50 pages, you’d repeat the same styling 50 times. When they’re separated, each file has one job, so it’s easier to understand.

You can change the whole look of a site by editing a single CSS file, without touching the content at all. That’s exactly what happens when a company refreshes its brand colours. This idea has a name: separation of concerns. Give each part one job, and keep the parts apart. It’s one of the most important ideas in software engineering, and you’ll see it again very soon, in the backend.

### HTML: the structure of Sunny Shop

{{code 03/ShopServer/wwwroot/index.html 1-21}}

Let’s see these three languages in a real, working example: a tiny online shop called Sunny Shop. Here’s its HTML file, `index.html`. You’ll learn HTML properly in Chapter 11, so for now, just notice the shape. HTML is made of tags, words inside angle brackets. Most come in pairs: an opening tag and a closing tag with a slash. Everything between them is an element. The head section contains information about the page, like its title, and a link to the CSS file that will style it.

The body contains what you actually see: a header with the shop’s name and a cart counter, then a list of products. Right now, the list just says loading products, because the real products will come from the backend. And near the bottom, a script tag loads the JavaScript file. Three files, three languages, working together.

### Step 1: HTML only

{{picture 03-009-0 | Screenshot: Sunny Shop with HTML only. Black text on white: the heading Sunny Shop, “Cart: 0 items”, the heading Products, and a list with “Loading products…”.}}

Here’s what Chrome drew when I loaded the page with only the HTML, blocking the CSS and JavaScript files. This is a real screenshot. All the content is there: the heading, the cart counter, and the products list. But it looks very plain, with the browser’s default black text on white. And the products never load, because loading them is JavaScript’s job. This is the house with walls, but no paint and no electricity.

### CSS: how Sunny Shop looks (part 1)

{{code 03/ShopServer/wwwroot/styles.css 1-15}}

Now the CSS file. CSS is a list of rules. Each rule starts with a selector, which picks some elements on the page, followed by curly brackets containing properties: a name, a colon, a value, and a semicolon. The first rule selects the whole body of the page, and gives it a font, no outer margin, a warm cream background, and dark grey text. The next rule selects the header, and gives it an orange background, white text, and some padding, which is space inside its edges.

The lines display flex, justify content, and align items arrange the header’s contents in a row, pushing the shop’s name to the left and the cart counter to the right, both centred vertically. And the main area gets some padding too, so the content doesn’t touch the edges of the window.

### CSS: how Sunny Shop looks (part 2)

{{code 03/ShopServer/wwwroot/styles.css 16-35}}

The rest of the file styles the products. The product list loses its bullet points, and arranges its items in a row with a 16 pixel gap between them. Each product becomes a white card, with rounded corners, some padding, a fixed width, and a soft shadow underneath. And every button becomes blue, with white text, no border, and rounded corners. You’ll write rules like these yourself in Chapter 13.

### Step 2: HTML + CSS

{{picture 03-012-0 | Screenshot: Sunny Shop with HTML and CSS. An orange bar with the shop’s name on the left and “Cart: 0 items” on the right. Below it, on a cream background, Products and a white card with “Loading products…”.}}

And here’s the same page with the CSS added. Again, a real screenshot. Not one word of the HTML changed. But now there’s an orange header, a cream background, and the loading message sits on a neat white card. The house has been painted and furnished. But the products still haven’t loaded, because we’re still blocking the JavaScript.

### JavaScript: how Sunny Shop behaves (part 1)

{{code 03/ShopServer/wwwroot/app.js 1-8}}

Now the JavaScript, the electricity. This file does two things: it fetches the products from the backend, and it makes the Add to cart buttons work. Again, don’t worry about every symbol. You’ll learn JavaScript properly in Chapter 15. The first real line creates a counter for the cart, starting at zero. Then comes a function, a named set of steps, called `loadProducts`. Its first two lines send an HTTP request to the backend, at the path `/api/products`, and wait for the answer.

That answer is data in a format called JSON, which we’ll look at in a few minutes. So the frontend is asking the backend: what products do you have? Then it finds the product list on the page, and empties it, removing the loading message.

### JavaScript: how Sunny Shop behaves (part 2)

{{code 03/ShopServer/wwwroot/app.js 9-26}}

Here’s the rest of the function. For each product in the answer, the code creates a new list item, a heading with the product’s name, a paragraph with its price, and an Add to cart button. It builds the page, piece by piece. These lines say: when the button is clicked, add one to the cart count, and update the text at the top of the page. That happens instantly, in the browser, without asking the server.

Then the new pieces are added to the page. And the very last line runs the whole function as soon as the page loads.

### Step 3: HTML + CSS + JavaScript

{{picture 03-015-0 | Screenshot: Sunny Shop with JavaScript too. Three white cards: Umbrella $18.50, Sunglasses $24.00 and Water bottle $9.99. Each one has a blue button, “Add to cart”.}}

And here is the complete page, with all three languages working together. This is a real screenshot, taken while the Sunny Shop server was running. Now the products appear: an umbrella, sunglasses, and a water bottle, each with its price and an Add to cart button. Those products were not written in the HTML file. JavaScript asked the backend for them, and then built the cards on the page. The house now has electricity.

### After clicking “Add to cart” three times

{{picture 03-016-0 | Screenshot: the same shop after three clicks on “Add to cart”. The orange bar now says “Cart: 3 items”.}}

And here’s the page after an automated test clicked the Add to cart buttons three times. Look at the top right corner. The cart now says three items. The page didn’t reload, and the server wasn’t contacted. JavaScript simply changed one piece of text on the page. That instant response is what makes modern web pages feel like apps.

{{ask ch3-files}}
