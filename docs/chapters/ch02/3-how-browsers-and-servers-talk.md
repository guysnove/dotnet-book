---
chapter: 2
lesson: 3
---

# How browsers and servers talk

## HTTP {: data-t="1849" }

### HTTP: the language of the web

> **HTTP is the set of rules browsers and servers use to talk.**
>
> HyperText Transfer Protocol. Every message is plain, readable text with a fixed shape.

We’ve seen the word HTTP many times. Now let’s understand it properly, because as a web developer, you will work with HTTP every single day. HTTP is the set of rules that browsers and servers use to talk to each other. It’s a protocol, an agreed way of communicating. Because every browser and every server follows the same rules, any browser can talk to any server in the world. HTTP stands for hypertext transfer protocol. Hypertext just means text with links in it, which is what web pages were in the beginning.

And an important, friendly fact: HTTP messages are, at heart, readable text with a fixed shape. You saw that in our curl demonstration. That makes them much easier to learn than you might expect.

### Anatomy of an HTTP request

```text
GET /products/42?color=blue HTTP/1.1
Host: shop.example.com
User-Agent: Mozilla/5.0 (Windows NT 10.0) ...
Accept: text/html
Accept-Language: en-US
Cookie: session=abc123

(no body for a GET request)
```

Here’s a typical HTTP request, the message a browser sends. It has three parts. The first line is the request line. It has three pieces: the method, get, which says what kind of action we want; the path, which says what we want; and the version of HTTP being used. Next come the headers. Each header is a name, a colon, and a value. They add details about the request. Host says which website we want, because one server can host many websites. User agent describes the browser. Accept says what kinds of answer the browser can handle. Accept language says the user prefers English.

The cookie header carries a small piece of information the server gave the browser earlier, such as a session identifier. This is how a website remembers that you are logged in. You’ll implement exactly this in Chapter 25. Then there’s a blank line, and after it, an optional body. A get request has no body, because it’s only asking for something. But when you submit a form, for example to create a new task in TaskFlow, the form’s data travels in the body.

### HTTP methods: what do you want to do?

| Method | Meaning | TaskFlow example |
| --- | --- | --- |
| `GET` | read something, and don’t change anything | show me my list of tasks |
| `POST` | create something new, or submit a form | create a new task |
| `PUT` | replace or update something | change a task’s due date |
| `DELETE` | remove something | delete a finished task |

GET should never change data. You’ll see why this matters in the security chapter.

The first word of the request, the method, says what kind of action the client wants. There are several methods, but four of them cover almost everything. Get means: please give me something. Read only. Don’t change anything. Clicking a link or typing an address always sends a get request. In TaskFlow: show me my list of tasks. Post means: here is some new information, please create something, or process this form. In TaskFlow: create a new task. Put means: replace or update something that already exists.

In TaskFlow: change a task’s due date. And delete means: please remove something. In TaskFlow: delete a finished task. An important rule: a get request should never change data. Browsers, search engines, and other tools assume that get requests are safe to repeat, and they sometimes send them automatically. If visiting a link could delete something, you’d have a serious problem. We’ll come back to this in Chapter 27, on security.

Which method fits each action in TaskFlow?

{{ask ch2-method}}

### Anatomy of an HTTP response

```text
HTTP/1.1 200 OK
Content-Type: text/html; charset=utf-8
Content-Length: 5120
Date: Wed, 04 Nov 2026 15:16:23 GMT
Server: Kestrel

<!DOCTYPE html>
<html> ... the web page ... </html>
```

And here’s the server’s reply, the response. It has the same three-part shape. The first line is the status line: the HTTP version, then a status code, 200 and a short description, OK. The status code is the server’s quick summary of how things went. We’ll look at status codes in detail next. Then the response headers. Content type tells the browser what kind of content is coming, here a web page, written using the UTF-8 text encoding. Content length says how many bytes to expect. Date is when the response was created.

And Server names the server software. After a blank line comes the body: the actual content. Here it’s the HTML of the web page, which the browser will now draw on your screen. For a picture, the body would be the picture’s bytes instead.

### HTTP is stateless. Cookies give it a memory.

{{picture 02-031-0 | Request 1: POST /login, with the correct password. Response 1: Set-Cookie, session=abc123. The browser stores the cookie. Request 2: GET /tasks, with the cookie session=abc123. Response 2: “Ah, it’s you”, with your tasks.}}

Here’s an important property of HTTP that will matter a lot when you build TaskFlow. HTTP is stateless. That means each request stands completely alone. The server does not automatically remember anything about your previous requests. Every request is like meeting a stranger. So how does a website remember that you logged in? With cookies. Suppose your first request logs you in with a correct password. The server’s response includes a header called set cookie, with a value like `session=abc123`. That’s a random token that the server associates with your account.

The browser stores that cookie. And from then on, it automatically attaches it to every request it sends to that website. So when you next ask for your tasks, the server sees the cookie, looks up the session, and says: ah, it’s you. Here are your tasks. The cookie is like a wristband at a festival: you show your ticket once at the gate, and after that the wristband proves you belong. This also explains why cookies must be protected. Anyone who steals your session cookie could pretend to be you. That’s one reason HTTPS is so important, and we’ll cover the other protections in the security chapter.

### Content types: what kind of thing is in the body?

| Content-Type | What it is | Where you’ll meet it |
| --- | --- | --- |
| `text/html` | A web page | ASP.NET Core pages, in Chapter 17 |
| `text/css` | Styling rules | Chapter 13 |
| `text/javascript` | Browser code | Chapter 15 |
| `image/png`, `image/jpeg` | Pictures | Every page with images |
| `application/json` | Structured data | Web APIs, in Chapter 26 |

We saw the content type header earlier. It tells the receiver what kind of thing is in the body, so it knows how to handle it. Here are the ones you’ll meet in this course. `text/html`, a web page. Your ASP.NET Core pages in Chapter 17 will send this. `text/css`, styling rules, which you’ll write in Chapter 13. `text/javascript`, code that runs in the browser, from Chapter 15. `image/png` and `image/jpeg`, pictures. And `application/json`, structured data. JSON is a simple text format for data, like a list of tasks with their titles and due dates. It’s how browsers and servers exchange data in modern web applications, and you’ll use it heavily when you build TaskFlow’s API in Chapter 26.

## HTTP status codes {: data-t="2303" }

### Status codes: five families

| Range | Family | In plain words |
| --- | --- | --- |
| 1xx | Information | “Hold on, still working” (rarely seen) |
| 2xx | Success | “Done. Here you go.” |
| 3xx | Redirection | “It’s somewhere else. Go there instead.” |
| 4xx | Client error | “Your request has a problem.” |
| 5xx | Server error | “I (the server) had a problem.” |

The first digit tells you where the problem is: 4 is the request, 5 is the server.

Every response starts with a three-digit status code. There are dozens of them, but you don’t need to memorise them all. The first digit tells you the family, and that’s what matters most. Codes in the one hundreds are informational. You’ll rarely see them. Codes in the two hundreds mean success. Done. Here you go. Codes in the three hundreds are redirections. They mean: what you want is somewhere else, go there instead. The browser follows them automatically. Codes in the four hundreds are client errors. They mean: there’s a problem with your request. Perhaps you asked for a page that doesn’t exist, or you’re not allowed to see it. Codes in the five hundreds are server errors.

They mean: your request was fine, but the server ran into a problem, perhaps a bug in its code. So here’s a handy trick for debugging. The first digit tells you who to look at. A four means look at the request. A five means look at the server’s code. When you’re building TaskFlow and something goes wrong, this will save you a lot of time.

### The status codes you’ll meet most

| Code | Name | When you’ll see it |
| --- | --- | --- |
| 200 | OK | everything worked |
| 201 | Created | a new item (like a task) was created |
| 301, 302 | Moved, Found | a redirect: go to a different URL |
| 400 | Bad Request | the request was malformed, for example invalid form data |
| 401 | Unauthorized | you need to log in first |
| 403 | Forbidden | you’re logged in, but not allowed to do this |
| 404 | Not Found | nothing exists at that path |
| 500 | Internal Server Error | the server’s code crashed or failed |

Here are the specific codes you’ll meet most often as a web developer. 200 OK. Everything worked. This is the code for the vast majority of responses. 201 created. A new item was successfully created, for example a new task. You’ll return this from TaskFlow’s API in Chapter 26. 301 and 302 redirects. They tell the browser to go to a different URL. For example, after you log in, the server often redirects you to your dashboard. 400 bad request.

The request didn’t make sense, for example a form was submitted with invalid data. 401 unauthorized. Despite its name, it really means: you need to log in first. 403 forbidden. You are logged in, but you’re not allowed to do this. For example, an ordinary user trying to open an administrator’s page. 404 not found. Probably the most famous error on the web. Nothing exists at that path. And 500 internal server error. Something went wrong inside the server’s code. When you see this while developing, it’s time to look for a bug in your backend.

### Real responses from our tiny server

```text
$ curl -i http://localhost:5050/time
HTTP/1.1 200 OK
Content-Type: text/plain; charset=utf-8
Server: Kestrel

The server's clock says 15:16 UTC
$ curl -i http://localhost:5050/nothing-here
HTTP/1.1 404 Not Found
Content-Length: 0
Server: Kestrel
```

Let’s see two of these for real. I sent two more requests to the tiny C# server from earlier. The `-i` option tells curl to show the status line and headers as well as the body. A couple of headers, like the date, are left out here to save space. First, a request for `/time`. The server has a rule for that path, so it answers 200 OK, with a body that says what time its clock shows. Content type `text/plain` tells us this is plain text, not a web page.

Then a request for /nothing here, a path the server has no rule for. It answers 404 not found, with an empty body. We didn’t write any code for that. The ASP.NET Core framework produced the correct status code for us automatically. Frameworks handle lots of details like this, which is one reason we use them.

## HTTPS {: data-t="2544" }

### HTTP vs. HTTPS

| HTTP: like a postcard | HTTPS: like a sealed, signed envelope |
| --- | --- |
| Anyone along the way can read it | Encrypted: only the two ends can read it |
| Anyone could change it | Changes on the way are detected |
| No proof of who sent it | A certificate proves the server’s identity |
| Never use it for real websites | The standard for every website today |

The S stands for Secure. It’s HTTP inside an encrypted connection (TLS).

Now let’s talk about the S in HTTPS. It’s one of the most important letters on the internet. Plain HTTP is like sending a postcard. On its journey, your message passes through many machines: your Wi-Fi router, your internet provider, and many more. With plain HTTP, any of them could read it, including your password if you typed one. They could even change it. And you’d have no proof that the reply really came from the website you meant to visit. HTTPS is like a sealed, signed envelope.

The message is encrypted, which means scrambled, so that only your browser and the real server can read it. If anyone tampers with it on the way, it’s detected. And the server proves its identity with a digital certificate, a bit like a passport, issued by an organisation that browsers trust. The S stands for secure. Technically, HTTPS is the very same HTTP language we’ve been studying, sent inside an encrypted connection created by a protocol called TLS. Today, HTTPS is the standard for every website, and browsers warn users about sites that don’t use it. ASP.NET Core applications use HTTPS by default, and you’ll make sure TaskFlow does too.

### How to tell if a connection is secure

- **Check the URL:** it should start with `https://`.
- **Check the icon:** browsers show a lock or settings icon next to the address. Click it to see the certificate.
- **Heed warnings:** “Not secure” or a certificate warning means stop. Don’t type passwords there.
- **Remember:** HTTPS means the connection is private. It doesn’t prove that the site itself is honest.

How can you tell whether a connection is secure? Check the URL. It should start with HTTPS. Check the icon next to the address bar. Browsers show a small lock, or a settings icon, for secure connections. You can click it to see details about the site’s certificate. Take warnings seriously. If the browser says not secure, or shows a certificate warning, stop. Never type a password or card number on such a page. And remember one subtle point. HTTPS means your connection is private and that you’re talking to the server that owns that domain name.

It does not prove the website itself is honest. A scam website can have HTTPS too. So always check that the domain name is the one you expect.

{{ask ch2-secure}}

### HTTP versions: same language, faster delivery

| Version | Year | What changed |
| --- | --- | --- |
| HTTP/1.1 | 1997 | connections can be reused for many requests; still everywhere, including our curl demos |
| HTTP/2 | 2015 | many requests travel at the same time over one connection; much faster pages |
| HTTP/3 | 2022 | runs over a newer transport called QUIC; copes better with slow or patchy networks |

Methods, headers and status codes mean the same in every version. What you learn works everywhere.

You may have noticed that our requests said `HTTP/1` point one. HTTP has had several versions over the years. The good news is that they all speak the same language. HTTP 1.1, from 1997 lets one connection be reused for many requests. It’s still everywhere, including in our curl demonstrations. HTTP two, from 2015 lets many requests travel at the same time over a single connection, which makes busy pages load much faster. And HTTP three, from 2022 runs over a newer transport called QUIC, and copes better with slow or patchy networks, like a phone on a train.

Here’s what matters for you. Methods, headers, and status codes mean exactly the same thing in every version. Browsers and servers agree on the version automatically. So everything you learn in this chapter works everywhere.
