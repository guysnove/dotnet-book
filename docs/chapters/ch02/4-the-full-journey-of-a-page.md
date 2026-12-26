---
chapter: 2
lesson: 4
---

# The full journey of a page

## How information travels {: data-t="2777" }

### Information travels in small packets

{{picture 02-039-0 | Information travels in small packets. Big messages are cut into small pieces called packets. Each packet is labelled with where it's going and its place in the message, then sent on its own.}}

So far, we’ve drawn the internet as a single cloud between the client and the server. Let’s look inside the cloud. When your computer sends a message, even a request or a web page, it doesn’t send it in one piece. It cuts it into many small pieces, called packets. Each packet is labelled with the destination IP address, and with a number saying where it belongs in the whole message. Then each packet travels on its own. Imagine mailing a thousand-page book by tearing out each page, putting it in a numbered envelope, and posting them all separately. Different envelopes might even take different routes.

### Routers pass packets along, hop by hop

{{picture 02-040-2 | Routers pass packets along, hop by hop. Home router Provider Router Server; Wi-Fi your ISP backbone data center; Router; another route; No single machine knows the whole route. Each router only knows the best next step.}}

How do packets find their way? Through devices called routers. Your packet leaves your laptop,  and goes first to your home router, the Wi-Fi box. From there, it goes to your internet service provider, or ISP, the company you pay for internet access. Then it’s passed between powerful routers on the internet’s backbone, the high-speed links between cities and countries, including cables on the ocean floor. Until it reaches the data center and the server.

Remember the cash machine from Chapter 1: input, processing, output. A web server works in the same way. The request is the input, your code does the processing, and the response is the output.

Here’s the clever part. No single machine knows the whole route. Each router just looks at the destination address and passes the packet one step closer, like a post office sending a letter to the next sorting office. If one route is broken or busy, packets simply take another. That’s what makes the internet so resilient.

{{picture 02-041-1 | TCP: making sure nothing gets lost. Connect Number check Resend reorder; Every packet is numbered, Lost packets are sent and its safe arrival is again; all are put back in confirmed order; client and server agree to talk before sending data; Layers again: HTTP rides on TLS (for HTTPS), which rides on TCP, which rides on IP.}}

But wait. If packets travel separately, some might arrive out of order, and some might get lost entirely. How does a web page arrive complete? That’s the job of another protocol called TCP, the transmission control protocol. First, TCP sets up a connection. The client and server exchange a few short messages to agree that they’re ready to talk. Then every packet is numbered, and the receiver confirms which ones arrived safely. If a packet goes missing, it’s sent again.

And on arrival, all the packets are put back in the correct order, so the message is exactly what was sent. Remember the idea of layers from Chapter 1? It appears again here. HTTP messages travel inside TLS encryption, when using HTTPS. That travels using TCP for reliability. And TCP relies on IP to address and route each packet. Each layer does one job well, and trusts the layer below it. As a web developer, you’ll mostly work at the top, with HTTP. But knowing the layers below helps you understand errors and delays.

### Bandwidth and latency: two kinds of “fast”

{{picture 02-042-0 | Bandwidth and latency: two kinds of “fast”. Bandwidth Latency; How much data per second How long one trip takes; Like the width of a pipe Like the length of the pipe; Measured in megabits per second Measured in milliseconds; Matters for big downloads and video Matters for many small requests; Even light needs about 70 ms to go from New York to London and back through fibre. Distance matters.}}

When people say an internet connection is fast, they can mean two different things. Bandwidth is how much data can flow per second. Think of the width of a water pipe. A wide pipe moves lots of water at once. Bandwidth is measured in megabits per second, and it matters for big downloads and video streaming. Latency is how long a single trip takes, from sending a request to the first bit of the answer coming back. Think of the length of the pipe. Even a wide pipe takes time if it’s very long. Latency is measured in milliseconds, and it matters a lot for web pages, which make many small requests.

And distance really matters. Signals in fibre optic cable travel at about two thirds of the speed of light, but even so, a round trip between New York and London takes roughly 70 milliseconds or more. That’s why large websites keep copies of their files on servers around the world, close to their users.

### Caches: avoiding the trip altogether

{{picture 02-043-0 | Caches: avoiding the trip altogether. Browser cache; Your browser keeps recent; files, so a revisit can skip the download (304 Not Modified); DNS cache; Recent name-to-IP answers are remembered}}

The fastest request is the one you never have to make. That’s the idea behind caching: keeping a copy of something so you don’t have to fetch it again. Your browser has a cache. It keeps recently downloaded files, like logos and style files. When you revisit a page, it can ask the server: has this changed? And the server can answer 304 not modified, with no body, meaning: use the copy you already have. We’ve already met the DNS cache, which remembers name lookups.

And many websites use a content delivery network, or CDN: a company with servers all over the world that keep copies of the website’s pictures and files. Your browser fetches them from a server near you, cutting latency. As a beginner you won’t need to set one up, but you’ll hear the term often.

## The full journey {: data-t="3116" }

### Putting it all together: typing an address

{{picture 02-044-0 | Putting it all together: typing an address. 1. Read the URL; https - shop.example.com; 6. Response 200 OK + HTML; 7. Render draw the page; 2. DNS lookup; name IP address; 5. Server works; runs code, reads database; 8. More requests; images, CSS, scripts; 3. Connect TCP, then TLS for HTTPS; 4. Send request GET}}

Now you know enough to follow the whole journey. Let’s walk through what happens when you type `shop.example.com` into your browser and press enter. This is a classic question in job interviews for web developers, so it’s worth knowing well. Step one. The browser reads the URL. It sees the scheme, HTTPS, the host, `shop.example.com`, and the path, slash. Since you typed no port, it uses 443, the default for HTTPS. Step two. The browser needs the server’s IP address, so it does a DNS lookup, using cached answers if it can, and asking a resolver if it can’t. Step three.

The browser connects to that IP address. First a TCP connection is set up. Then, because this is HTTPS, a TLS handshake happens: the server shows its certificate, the browser checks it, and they agree on how to encrypt everything that follows. Step four. The browser sends the HTTP request through that secure connection: get slash, with its headers. Step five. The server receives the request, and its backend code gets to work. It might check who you are, read products from a database, and build the page. This is the part you will be writing in this course. Step six.

The server sends back a response: 200 OK, with the HTML of the page in the body. Step seven. The browser reads the HTML and starts drawing the page on your screen. And step eight. While reading the HTML, the browser discovers it needs more things: pictures, style files, and scripts. It sends more requests for each of them, often reusing the same connection, and fills them in as they arrive. Then the page is complete. All of this, typically in well under a second.

### See it yourself: the browser’s developer tools

{{picture 02-045-0 | See it yourself: the browser’s developer tools. Open; Network tab; Look; click a row; Press F12 (Windows/Linux) or Cmd + Option + (Mac) in Chrome, Edge or Firefox; click Network, then reload the page; Every row is one request: its URL, method, status code, type and time; See the real request and response headers}}

You don’t have to take this on trust. Every major browser has built-in developer tools that show every request and response. In Chrome, Edge, or Firefox, press F 12 on Windows or Linux, or Command, Option, and I on a Mac. Click the tab called Network, and then reload the page. Each row in the list is one request: you’ll see its URL, its method, its status code, its type, and how long it took.

You’ll probably be amazed how many requests a single page makes. Click any row to see the actual request and response headers, exactly like the ones we studied. Professional web developers keep this tool open all day, and so will you.
