---
chapter: 2
lesson: 2
---

# Addresses: IP, domain names and URLs

## IP addresses {: data-t="1035" }

### How does a request find the right computer?

{{picture 02-016-0 | How does a request find the right computer?. Every device on the internet has an address, called an IP address. Like a phone number: it lets one device reach exactly one other device.}}

We said the client sends a request to the server. But the internet connects billions of devices. How does a request find exactly the right one? The answer is that every device connected to the internet has an address, called an IP address. IP stands for internet protocol. A protocol is simply an agreed set of rules for communicating. An IP address works like a phone number. If you know someone’s number, you can reach exactly that one phone, out of billions. If a computer knows a server’s IP address, it can send requests to exactly that server.

### What IP addresses look like

{{picture 02-017-0 | What IP addresses look like. Kind Example Notes Four numbers from 0 to 255, separated IPv4 203.0.113.10 by dots IPv6 2001:db8:85a3::8a2e:370:7334 Newer and much longer, because IPv4 ran out of addresses localhost 127.0.0.1 Always means 'this same computer' Humans almost n r type IP addresses. That's what domain names are}}

Here’s what IP addresses look like. The older and still very common kind is called IP version four. It’s four numbers, each from zero to 255, separated by dots. That gives roughly 4 billion possible addresses. 4 billion sounded like plenty when it was designed, but the world ran out. So a newer kind was created, IP version six. Its addresses are much longer, written with letters and numbers separated by colons, and there are enough of them for every grain of sand on Earth many times over. Both kinds are used today, side by side.

And one very special address: 127.0.0.1, which has the name localhost. It always means this same computer. Remember the server we just ran? It listened on localhost, which is why the request never left the laptop. You’ll use localhost constantly while developing TaskFlow. But be honest: would you like to type 203 dot 0.1 hundred 13.10 every time you wanted to visit a website? Of course not. Humans are bad at remembering numbers like that. That’s the problem domain names solve.

### Ports: which program on that computer?

{{picture 02-018-0 | Ports: which program on that computer?. A port number picks out one program ona computer. IP address = the building. Port = the apartment number. Web: 80 for HTTP, 443 for HTTPS.}}

One more detail before we move on. A single server can run several programs that all talk to the network: a web server, a database, an email server. So how does a request reach the right program? With a port number. The IP address picks the computer, and the port number picks one program on that computer. If the IP address is the address of an apartment building, the port is the apartment number. Web servers normally use port 80 for HTTP and port 443 for HTTPS, the secure version. Because those are standard, browsers fill them in automatically, and you never have to type them. Our tiny server used port 5050 instead, which is why we typed `localhost:5050`.

### Public and private IP addresses

{{picture 02-019-0 | Public and private IP addresses. Private Public Inside your home or office network Seen by the rest of the internet e@ 192.168.1.23 (your Laptop) e One address for your whole home e 192.168.1.40 (your phone) e Given to your router by your ISP @ Only meaningful inside that network e Servers have public addresses Your router shares one public address among all your devices, and remembers who asked for what}}

Here’s a detail that explains something you may have noticed. Your laptop, phone, and smart TV all have IP addresses. But there aren’t enough IP version four addresses for every device on Earth. So how does this work? Inside your home, your devices get private IP addresses, often starting with 192.168. These addresses only mean something inside your own network. Millions of homes use exactly the same private addresses, and that’s fine, because they never appear on the public internet.

Your router, the Wi-Fi box, gets one public IP address from your internet provider. That’s the address the rest of the internet sees. Servers that host websites have public addresses too, so anyone can reach them. When your laptop sends a request, the router swaps the private address for the public one, sends it out, and remembers which device asked. When the response comes back, the router passes it to the right device. This trick is called network address translation. It’s also why someone on the internet can’t simply connect to your laptop: it has no public address of its own.

### How your device gets onto the internet

{{picture 02-020-0 | How your device gets onto the internet. Wi-Fi Ethernet cable Mobile data A wired link to the router: Radio signal to your home Radio signal to a cell tower router steady and fast (4G, 5G) However you connect, the first step leads to your provider's network, and from there to the wider internet.}}

Let’s take a moment to look at the very first step of every journey: how does your device get onto the internet at all? There are three common ways. Wi-Fi. Your device talks by radio to your home router, which is connected to your provider by a cable or a fibre line. An ethernet cable, plugged straight into the router. It’s usually steadier and faster than Wi-Fi, which is why servers in data centers are always connected by cables. Or mobile data.

Your phone talks by radio to a nearby cell tower, using four G or five G, and the mobile company’s network carries your packets onward. However you connect, the first hop leads into your provider’s network, and from there to the wider internet. Your requests don’t care which way they started.

## Domain names and DNS {: data-t="1384" }

### Domain names: names for humans

{{picture 02-021-0 | Domain names: names for humans. Domain name IP address Easy for people to remember What computers actually use @ 203.0.113.10 @ example.com @ learn.microsoft.com e (changes over time) @ taskflow-demo.net e (set by whoever owns it) Like the contacts on your phone: you tap a name, the phone dials the number}}

A domain name is a human-friendly name for a computer on the internet, like `example.com`, or `learn.microsoft.com`. Domain names are easy for people to remember and type. But computers still need the IP address to actually send anything. And the IP address behind a name can change over time, for example when a company moves its website to new servers. The name stays the same, so users never notice. It’s just like the contacts on your phone.

You tap a name, Mum, and the phone looks up the number and dials it. You don’t need to remember the number at all. On the internet, the system that looks up the number is called DNS.

### DNS: the internet’s phone book

{{picture 02-022-0 | DNS: the internet’s phone book. Your browser DNS resolver Root servers 'Where is usually run by your internet 'ask the .com servers' shop.example.com?' provider ! ™ example.com's DNS .com servers 'ask example.com's 'it's 203.0.113.10' servers' Answers are remembered (cached) for a while, so most lookups take only milliseconds}}

DNS stands for Domain Name System. It’s the internet’s phone book: you give it a domain name, and it gives you back the IP address. Let’s follow a lookup, step by step, in a simplified form. Your browser needs to visit `shop.example.com`. It first checks whether it already knows the answer from a recent visit. If not, it asks a DNS resolver: where is `shop.example.com`? The resolver is a helper server, usually run by your internet provider, whose job is to find answers for you.

If the resolver doesn’t know the answer either, it starts at the top: the root servers. They don’t know the exact address, but they know who’s in charge of `.com` names, and say: go and ask the `.com` servers. The `.com` servers don’t know the exact address either, but they know which servers are responsible for `example.com`, and point the resolver there. Finally, `example.com`’s own DNS servers give the real answer: the IP address. The resolver passes it back to your browser, and now your browser knows exactly where to send its request.

This sounds like a lot of work, but each answer is remembered, or cached, for a while, by your browser, your operating system, and the resolver. So most lookups take only a few milliseconds, or don’t need to happen at all.

## URLs {: data-t="1545" }

### URLs: the full address of a resource

{{picture 02-023-0 | URLs: the full address of a resource. https://shop.example.com/products/42?color=blue#reviews A URL (Uniform Resource Locator) says how to ask, which computer to ask, and exactly what to ask for.}}

We’ve talked about addresses for computers. But a website has many pages and pictures. To point at one exact thing, we use a URL, which stands for uniform resource locator. It’s what most people call a web address or a link. Here’s a complete URL for an imaginary shop. It might look like a jumble at first. But every part has a specific job, and once you know them, you can read any URL. In short, a URL says how to ask, which computer to ask, and exactly what to ask for. Let’s take it apart.

### The parts of a URL

{{picture 02-024-0 | The parts of a URL. Part In our example What it means Scheme https:// How to talk: the secure version of HTTP Domain (host) shop.example.com Which computer (looked up with DNS) Port (:443, hidden) Which program; HTTPS uses 443 by default Path /products/42 Which page or resource on that server Query string ?color=blue Extra details, as name=value pairs Fragment #reviews A spot within the page. Never sent to the server}}

Here are the parts, from left to right. The scheme, https://. It tells the browser how to communicate: here, using the secure version of HTTP. The domain, also called the host: `shop.example.com`. That’s which computer to talk to. The browser looks it up with DNS to get the IP address. Notice that shop is a sub domain, a part of `example.com` that its owner chose to create. The port. It’s hidden here, because HTTPS uses 443 by default.

If it were different, it would appear after a colon, like `localhost:5050`. The path: `/products/42`. It says which page or resource you want on that server. Here, probably product number 42. In Chapter 18, you’ll write code that reads paths like this one and decides what to show. The query string, starting with a question mark: `color=blue`. It carries extra details as `name=value` pairs. Search pages use it a lot, for example question mark q equals running shoes.

If there’s more than one pair, they’re joined with an ampersand symbol. And the fragment, starting with a hash sign: reviews. It points to a spot within the page, so the browser can scroll straight to the reviews section. Interestingly, the fragment is never sent to the server. It’s used only by the browser.

### Practice: read these URLs

{{picture 02-025-0 | Practice: read these URLs. URL Host Path Query}}

Let’s practise. For each URL, find the host, the path, and the query string.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 02-025-2 | Practice: read these URLs. URL Host Path Query https://www.example.org/about www.example.org /about (none) https://search.example.com/?q=cats search.example.com / q=cats localhost (port http://localhost:5050/time 5050) /time (none)}}

The first one. The host is `www.example.org`, the path is `/about`, and there’s no query string. The second. The host is `search.example.com`. The path is just slash, the home page. And the query string is `q=cats`, meaning: search for cats. And the third is our own little server. The host is localhost, on port 5050 the path is `/time`, and there’s no query string. Notice this one uses plain HTTP, not HTTPS. That’s acceptable on your own computer while developing, but never for a real website, as we’ll see shortly.

</details>

{{sim url}}

## Domain names and DNS {: data-t="1771" }

### Getting your own domain name

{{picture 02-026-0 | Getting your own domain name. Pick a name and an ending: .com, .org, .dev, a country G) Choose ending like .ca... Rent it yearly from a registrar (a company accredited to @ Register sell domains) Add DNS records saying which IP address (or service) the © Point it name should lead to Changes spread through DNS caches, often within 0 Wait a little minutes, sometimes hours Optional for this course: a free cloud address …}}

You might be wondering: how does someone get a domain name of their own? Here are the steps, in plain terms. First, choose a name, and an ending, such as `.com`, `.org`, `.dev`, or a country ending like `.ca` for Canada. The ending is called a top-level domain. Second, register it. You don’t buy a domain forever. You rent it, usually by the year, from a company called a registrar, which is approved to sell domain names. Popular names are often already taken.

Third, point it at your server, by adding DNS records. A record simply says: this name leads to that IP address, or to that cloud service. And fourth, wait a little. Because DNS answers are cached all over the world, a change can take anything from a few minutes to a few hours to be seen everywhere. For this course, you don’t need your own domain at all. When you deploy TaskFlow, the cloud provider will give you a free address of its own, and that works perfectly well.
