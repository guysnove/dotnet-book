---
chapter: 2
lesson: 1
---

# The internet and the web

## A real-world example {: data-t="100" }

### You type an address and press Enter...

{{picture 02-002-0 | You type an address and press Enter. Your laptop The internet A server; cables, routers, maybe an; in your home ocean; in a data center, far away; Under a second, across thousands of miles, through many machines. Let's find out how.}}

Let’s start with a familiar moment. You open your browser, type the address of an online shop, and press enter. A moment later, the shop’s home page appears, with pictures, prices, and a search box. Your laptop is sitting in your home. The shop’s page, however, is not on your laptop. It lives on a computer that belongs to the shop, called a server, sitting in a building full of computers called a data center.

That building might be in another state, or another country. Between them is the internet: cables in the ground, equipment in buildings, and sometimes cables running along the bottom of the ocean. Your request travels across all of that, the server prepares the page, and the page travels all the way back, usually in less than a second. How does your laptop find that one server among millions? How do they understand each other? That’s what this chapter is about.

## Internet vs. the web {: data-t="170" }

### The internet

{{picture 02-003-0 | The internet. The internet is a giant network that connects billions of devices. It's the roads. It carries information between computers, but doesn't care what that information is.}}

Let’s clear up the most common confusion first. What is the internet? The internet is a giant network that connects billions of devices all over the world: computers, phones, servers, even fridges and doorbells. A network simply means devices connected so they can send information to each other. Think of the internet as a road system. Roads connect every town and every house. Roads don’t care what’s being carried on them, whether it’s a pizza delivery, a letter, or a moving truck. In the same way, the internet carries information between computers, without caring what that information is.

### Many services travel on the internet

{{picture 02-004-0 | Many services travel on the internet. The web Email Video calls; Web pages and web apps, Messages sent between Live sound and video viewed in a browser mail servers between people; Online games Streaming App updates; Players' moves sent back Music and films sent in New versions downloaded and forth small pieces to your phone; The web is just one of many services that use the internet.}}

Now, many different services travel along these roads. The World Wide Web, usually just called the web. That’s the web pages and web applications that you look at in a browser. Email travels on the internet, but it is not the web. Email has its own rules. Video calls use the internet too. So do online games,  music and film streaming,  and the updates your phone downloads overnight. So here is the key idea. The internet is the network, the roads.

The web is one particular service that travels along those roads. It’s like saying the roads carry many kinds of vehicles, and buses are just one of them. When you build a web application, you are building something that runs on the web, which in turn runs on the internet.

### Internet vs. web, side by side

{{picture 02-005-0 | Internet vs. web, side by side. The internet The web; The network (since the late 1960s) A service on the network (since 1989-1991); Cables, routers, wireless links Web pages, links, web apps; Connects devices to each other Viewed in a browser; Carries any kind of information Uses the HTTP language; Like the road system Like the bus routes; The web was invented by Tim Berners-Lee at CERN, decades after the internet's beginnings.}}

Here they are side by side. The internet is the network itself: cables, routers, and wireless links connecting devices. Its beginnings go back to research networks in the late 19 sixties. The web is a service that runs on top of that network. It’s made of pages that link to each other and of applications you use through a browser. And it uses a language called HTTP, which we’ll study later in this chapter. A little history: the web was proposed in 1989 by a scientist called Tim Berners-Lee, working at CERN, a physics laboratory in Switzerland. He wanted scientists to be able to share documents and link between them easily.

The internet had already existed for about 20 years by then. So the web is much younger than the internet that carries it.

### A very short history

{{picture 02-006-0 | A very short history. Year What happened; ARPANET, a US research network, sends its first message between two research; 1969 sites 1983 Networks switch to TCP/IP, the rules the internet still uses today Tim Berners-Lee invents the web at CERN: HTML, URLs, HTTP, the first browser 1989-1991 and server 1990s Web browsers spread; online shops and search engines appear 2007; Smartphones put the web in everyone's pocket}}

Here’s a very short history, so you can see how the pieces arrived. In 1969 a United States research network called ARPANET sent its first message between two research sites in California. That network grew into the internet. In 1983 the network switched to a set of rules called TCP/IP. You’ll meet both of those protocols later in this chapter. The internet still runs on them today. Between 1989 and 1991 Tim Berners-Lee invented the web.

In that short time he created the first versions of HTML, URLs, HTTP, a web browser, and a web server. Every one of those is something you’ll work with in this course. In the 19 nineties, browsers spread to homes and offices, and the first online shops and search engines appeared. And from 2007 onwards, smartphones put the web into everyone’s pocket. That’s why the pages you build must work well on small screens, which you’ll learn in Chapter 14.

## Websites vs. web applications {: data-t="427" }

### Website or web application?

{{picture 02-007-0 | Website or web application? Website Web application; Mostly for reading For doing things; Shows information You login, create, change, save; Same page for everyone Different for each person Example: a restaurant's menu page Example: online banking; Example: a news article Example: TaskFlow; It's a spectrum, not two boxes. Many sites are a bit of both.}}

Next, two terms you’ll hear a lot: website, and web application. What’s the difference? A website is mostly for reading. It shows information, and everyone who visits sees roughly the same page. A restaurant’s page with its menu and opening hours is a website. So is a news article. A web application is for doing things. You log in, you create things, change them, and save them. What you see depends on who you are. Online banking is a web application: your page shows your accounts, not anyone else’s. Email in a browser, online shopping carts, and TaskFlow, the app you’ll build, are all web applications.

In reality, it’s a spectrum rather than two separate boxes. A news site is mostly a website, but if it lets you log in and save articles, it has a bit of a web application inside it. What matters for you is this: web applications need a backend, the hidden part that remembers each user’s information. That’s the part we’ll spend most of this course building.

### Sort these: website or web app?

{{picture 02-008-0 | Sort these: website or web app? Example Mostly... A museum's opening hours Website; page; Online banking Web app A recipe blog Website; A hospital booking system Web app; A to-do list you log into Web app; Why; Everyone sees the same information; Shows your accounts; you can move money; Mainly for reading; You choose a slot, and it's saved for you; Your tasks are stored and changed by you}}

Let’s practise quickly. For each example, decide: mostly a website, or mostly a web application?

<details class="answer" markdown="1"><summary>Show the answer</summary>

A museum’s opening hours page is a website. Everyone sees the same information. Online banking is a web application. It shows your own accounts, and you can move money. A recipe blog is a website. It’s mainly for reading. A hospital booking system is a web application. You choose a time slot, and it’s saved, just for you. And a to-do list that you log into is a web application. Your tasks are stored, and you change them. That is exactly what TaskFlow will be.

</details>

## clients and servers {: data-t="563" }

### The restaurant analogy

{{picture 02-009-0 | The restaurant analogy. The customer The client (your browser); The order An HTTP request; The waiter The communication between them (HTTP over the internet) The kitchen The server and its backend code; The prepared meal The response (for example, a web page); The client asks. The server answers. That's the whole relationship.}}

Now let’s meet the two main characters of the web: the client and the server. We’ll use a restaurant, because it maps onto the web remarkably well. The customer is the client. On the web, the client is usually your browser. The client is the one who wants something. The customer places an order. On the web, that’s called an HTTP request: a message that says what the client wants. For example, please give me the home page.

The waiter carries the order to the kitchen and brings the food back. On the web, that’s the communication between the two, the HTTP language travelling over the internet. The kitchen is where the real work happens. On the web, that’s the server, and the backend code running on it. It reads the request and decides what to send back. And the prepared meal is the response: what the server sends back. Often it’s a web page, but it can also be a picture, a file, or some data.

So the whole relationship is simple. The client asks. The server answers. The client always speaks first, and the server waits for requests. Keep this picture in your mind for the rest of the course, because every web application works this way.

### Request and response

{{picture 02-010-0 | Request and response. CLIENT SERVER; request; your browser the shop's computer; One request, one response. A single page can involve dozens of these.}}

Let’s draw it. On the left, the client, your browser. On the right, the server. The client sends a request across the internet to the server. The server processes it, and sends back a response. Watch it happen. One request, one response. That’s the basic unit of conversation on the web. And here’s something surprising: loading a single web page usually takes many of these conversations. One request for the page itself, then more requests for each picture, each style file, and each script. A busy page can easily involve dozens of requests.

### What a browser does for you

{{picture 02-011-0 | What a browser does for you. 1. Sends requests; Turns the address you type, or the link you click, into an HTTP request; 3. Draws the page; Reads HTML, CSS and JavaScript and turns them into what you see; 2. Receives responses; Collects the page and every picture, style and script it needs; 4. Runs the page's code; Responds to your clicks and typing, without reloading}}

Let’s look more closely at both sides, starting with the client. The browser, Chrome, Edge, Firefox, or Safari, is the program that acts as the client. It does four big jobs for you. One. It sends requests. When you type an address or click a link, the browser turns that into an HTTP request. Two. It receives the responses: the page itself, and every picture, style file, and script that page needs. Three. It draws the page.

It reads the HTML, CSS, and JavaScript that came back, and turns them into the colourful page you see. This is called rendering. And four. It runs the page’s own code, written in JavaScript, so the page can respond to your clicks and typing without loading a whole new page each time. You’ll write this kind of code in Chapter 15.

### What is a web server?

{{picture 02-012-0 | What is a web server? The machine The software; A computer that's always on A program that answers requests; Usually in a data center Listens for HTTP requests or keyboard needed Runs the backend code Fast network connection Sends back responses; Often rented from a cloud company In .NET it's called Kestrel; "Server" can mean the machine or the program. Context tells you which.}}

Now the other side. The word server is used for two related things, so let’s separate them. First, the machine. A server is a computer that is always switched on and connected to the internet, waiting for requests. Servers usually live in data centers: large, cooled buildings full of racks of computers. They don’t need a screen or keyboard. And today, many companies don’t own their servers at all. They rent them from cloud companies. In Chapter 29, you’ll learn how to get TaskFlow ready for a server like that.

Second, the software. A web server is also the program running on that machine that listens for HTTP requests, runs the backend code, and sends back responses. In the .NET world, the built-in web server program is called Kestrel. You’ll see its name in a moment. So when someone says the server, they might mean the machine, or the program. Usually the context makes it clear, and most of the time the difference doesn’t matter.

### clients and servers are roles, not special machines

{{picture 02-013-0 | clients and servers are roles, not special machines. Any computer can be a client, a server, or both. When you build TaskFlow, your own laptop will be the server, and your browser will be the client.}}

Here’s an idea that surprises many beginners. Client and server are roles, not special kinds of machines. Any computer can act as a client, a server, or even both at the same time. A server is just a computer running a program that answers requests. In fact, while you build TaskFlow, your own laptop will play both roles. A server program will run on your laptop, and your browser, on the same laptop, will be the client sending it requests. Let me show you that right now.

## Demonstration: a real server {: data-t="885" }

### A tiny web server, written in C#

{{code 02/HelloServer/Program.cs 1-8}}

Here is a complete, working web server, written in C# with ASP.NET Core. It’s only a few lines long. You don’t need to understand the code yet. You’ll write servers like this yourself from Chapter 16. Just follow the idea. These two lines create the web application. This line says: when a request arrives for the home page, the path called slash, answer with a small piece of HTML that says Hello from a web server.

This line says: when a request arrives for `/time`, answer with the server’s current time. And this last line starts the server, and tells it to listen for requests on this computer, at an address called localhost, using the number 5050. We’ll explain both of those very soon.

### Sending it a real request

{{picture 02-015-0 | Sending it a real request. Terminal - real request and response; $ curl -v; > GET / HTTP/1.1; > Host: Localhost:5050; > User-Agent: curl/8.5.0; > Accept: < HTTP/1.1 200 OK; Content-Length: 0; < Content-Type: text/html; < Date: Wed, 04 Nov 2026 15:16:23 GMT; < Server: Kestrel; <hi>Hello from a web server!</h1>}}

With that server running, I sent it a request using a terminal program called curl, which is like a browser without any pictures. It sends a request and shows us exactly what comes back. Everything you are about to see is real output. The lines starting with an arrow pointing right are the request that curl sent. The first line says get slash, HTTP 1.1. In plain English: please give me the home page. The next lines add details: which host we’re talking to, which program is asking, and what kinds of answer it accepts.

The lines with an arrow pointing left are the server’s response. 200 OK means: success, here you go. Content type `text/html` says the answer is a web page. Server Kestrel is the .NET web server introducing itself. And the last line is the actual content: Hello from a web server. That’s it. That’s the whole web, in miniature. A client sent a request, and a server sent back a response. Every website you have ever visited worked like this. In the second half of this chapter, we’ll study these messages piece by piece.
