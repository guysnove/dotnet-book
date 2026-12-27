---
chapter: 2
lesson: 5
---

# Fixing problems and practice

## Guided exercises {: data-t="3313" }

### Exercise 1: take apart this URL

```text
https://tickets.example.org:8443/events/2026?city=Boston#seats
```

Time for guided exercises. Exercise one: take apart this URL. Find the scheme, host, port, path, query string, and fragment.

{{ask ch2-url}}

<details class="answer" markdown="1"><summary>Show the answer</summary>

| Part | Answer |
| --- | --- |
| Scheme | `https` |
| Host | `tickets.example.org` |
| Port | `8443` (not the default, so it’s shown) |
| Path | `/events/2026` |
| Query string | `city=Boston` |
| Fragment | `seats` (not sent to the server) |

The scheme is HTTPS. The host is `tickets.example.org`. The port is 8443. Because it isn’t the default for HTTPS, it has to be written out after a colon. The path is `/events/2026`. The query string is `city=Boston`. And the fragment is seats. Remember, the browser keeps that part to itself. It’s never sent to the server.

</details>

### Exercise 2: which status code?

Exercise two. Which status code fits each situation?

{{ask ch2-status}}

<details class="answer" markdown="1"><summary>Show the answer</summary>

| Situation | Code |
| --- | --- |
| You visit a page that doesn’t exist | 404 Not Found |
| You create a new task and it’s saved | 201 Created |
| The server’s code crashes with a bug | 500 Internal Server Error |
| You open your account page without logging in | 401 Unauthorized |
| An ordinary user tries to open the admin page | 403 Forbidden |

You visit a page that doesn’t exist: 404 not found. You create a new task and it’s saved: 201 created. 200 OK would also be understood, but 201 is more precise. The server’s code crashes with a bug: 500 internal server error. A five, so it’s the server’s fault. You open your account page without logging in: 401. You need to log in first. And an ordinary user tries to open the administrator’s page: 403 forbidden. They’re logged in, but not allowed. Many beginners mix up 401 and 403, so remember: 401 asks “who are you?”, and 403 says “I know who you are, and the answer is no.”

</details>

### Exercise 3: put the journey in order

Exercise three. These five steps have been shuffled: drawing the page, sending `GET /`, connecting, the DNS lookup, and the server sending its response. Put them in the right order.

{{ask ch2-order}}

<details class="answer" markdown="1"><summary>Show the answer</summary>

1. The browser looks up the domain name with DNS.
2. The browser connects (TCP, then TLS).
3. The browser sends `GET /`.
4. The server runs its code and sends `200 OK` with HTML.
5. The browser draws the page and requests images and CSS.

First, the DNS lookup. You can’t connect to a server until you know its address. Second, connect, using TCP, and then TLS for HTTPS. Third, send the request. Fourth, the server runs its code and sends back 200 OK with the HTML. And fifth, the browser draws the page and requests the extra files it needs. If you got these in order, you understand how the web works better than most people who use it every day.

</details>

### Exercise 4: read this request

```text
POST /api/tasks HTTP/1.1
Host: taskflow.example.com
Content-Type: application/json
Cookie: session=7f3a9c

{"title": "Buy milk", "dueDate": "2026-11-20"}
```

Exercise four. Read this request, and answer three questions. What does the client want to do? Which website is it talking to? And how will the server know who is asking?

{{ask ch2-request}}

<details class="answer" markdown="1"><summary>Show the answer</summary>

First, the method is POST, and the path is `/api/tasks`. So the client wants to create a new task. Second, the host header says the request is for `taskflow.example.com`. Third, the cookie header carries a session token, so the server can look up which logged-in user sent this. And the body, in JSON, says the new task is called buy milk, and is due on the twentieth of November. This is almost exactly the kind of request your own TaskFlow API will receive in Chapter 26.

</details>

## Troubleshooting {: data-t="3583" }

### When something goes wrong: which step failed?

| What you see | Which step failed | What to check |
| --- | --- | --- |
| “Server IP address could not be found” | the DNS lookup | the spelling of the domain; your connection |
| “This site can’t be reached”, or it timed out | connecting | is the server running? Is the port right? |
| A certificate warning | the TLS handshake | don’t continue on real sites |
| 404 Not Found | the request | the spelling of the path |
| 500 Internal Server Error | the server’s code | the server’s logs |

Understanding the journey isn’t just theory. It’s the key to fixing problems. When something goes wrong, ask yourself: which step of the journey failed? Here’s a troubleshooting guide you’ll use for the rest of your career. If the browser says the server’s IP address could not be found, the DNS lookup failed. Check the spelling of the domain name, and check that you’re connected to the internet. If it says this site can’t be reached, or the connection timed out, DNS worked but the connection failed. Is the server running? Are you using the right port? While building TaskFlow, the most common cause is simply forgetting to start your app.

A certificate warning means the TLS handshake found a problem with the server’s identity. On a real website, don’t continue. A 404 means the connection worked and the server answered, but nothing exists at that path. Check the spelling of the path. And a 500 means the request reached the server’s code, and the code failed. That’s when you look at the server’s logs, the messages your application writes about what it’s doing. You’ll learn to read logs in Chapters 21 and 28. Notice how knowing the journey turns a scary error into a clear next step.

## Independent practice {: data-t="3679" }

### Practise on your own

1. **Network tab:** open a news site with the developer tools open. Count the requests. Find one 200, and one 3xx, such as 304.
2. **DNS lookup:** in a terminal, run `nslookup example.com`. It works on Windows, macOS and Linux.
3. **URL hunt:** copy five URLs from sites you use. Label the scheme, host, path and query string of each.

Now some practice to do on your own. One. Open a news website with the developer tools open on the Network tab. Count how many requests it makes. Find at least one 200 response, and one in the three hundreds, such as 304, which means not modified: your browser already has a fresh copy. Two. Do a DNS lookup yourself. Open a terminal and type `nslookup example.com`. This works on Windows, macOS, and Linux, and shows the IP addresses behind the name. Three. Collect five URLs from websites you use, and label the scheme, host, path, and query string of each.

Look for search pages, which usually have interesting query strings. You’ll find step-by-step instructions and model answers on the [practice page](practice.md) for this chapter.

## Case study {: data-t="3745" }

### Case study: logging in to online banking

{{picture 02-052-0 | Six steps. 1: DNS and HTTPS: bank.example.com becomes an IP address, and the certificate is checked. 2: POST /login, with the user name and password in the encrypted body. 3: the server checks the password against the database. 4: a 302 redirect, with a session cookie. 5: GET /accounts, where the cookie proves who you are. 6: 200 OK, with your balances.}}

Let’s finish with a real-world case study that uses almost everything from this chapter: logging in to online banking. You type the bank’s address. DNS finds its IP address, a secure connection is made, and your browser checks the bank’s certificate. The lock icon appears. You type your username and password and press log in. The browser sends a POST request to `/login`, with your details in the body. Because it’s HTTPS, they’re encrypted on the way.

The bank’s server checks your password against what’s stored in its database. In Chapter 25 you’ll learn that a good system never stores the actual password, only a scrambled fingerprint of it. If it’s correct, the server responds with a 302 redirect, telling the browser to go to your accounts page. It also sets a cookie, a small token that identifies your logged-in session. The browser follows the redirect and sends GET `/accounts`, automatically including the cookie, so the server knows it’s you.

And the server responds 200 OK with a page showing your balances. Domain names, DNS, HTTPS, methods, status codes, headers, and cookies, all in a few seconds. In Chapter 25, you’ll build this exact flow for TaskFlow.

## Common mistakes {: data-t="3847" }

### Common mistakes and misunderstandings

| What people think | What is true |
| --- | --- |
| The internet is the web | The internet is the network. The web is one service on it. |
| HTTPS means a safe site | It means a private connection, not an honest website. |
| 401 and 403 are the same | 401: log in first. 403: logged in, but not allowed. |
| localhost is online | localhost means your own computer. Others can’t reach it. |
| GET may change data | Never. GET should only read. Use POST, PUT or DELETE to change things. |

Let’s review some common mistakes. Thinking the internet and the web are the same. The internet is the network. The web is one service that runs on it. Thinking that HTTPS means a website is safe. It means your connection is private, and that you reached the real owner of that domain. A scam site can use HTTPS too. Mixing up 401 and 403. 401: log in first. 403: you’re logged in, but not allowed. Thinking that localhost is on the internet.

When you send a friend a link to localhost, it points at their computer, not yours. To share your app, you need to deploy it to a real server. Chapter 29 shows how. And designing a GET request that changes data. GET should only read. Use POST, PUT, or DELETE to change things.

## New words {: data-t="3914" }

### New words from this chapter

| Word | Meaning |
| --- | --- |
| Client, server | the one who asks, the one who answers |
| IP address, port | which computer, which program on it |
| DNS | turns domain names into IP addresses |
| URL | scheme, host, port, path, query string, fragment |
| HTTP request, response | method, path, headers and body; status, headers and body |
| Status code | three digits: 2xx success, 4xx request problem, 5xx server problem |
| HTTPS, TLS | HTTP inside an encrypted, verified connection |
| Cookie | a small token the browser sends back to the same site |

Here are this chapter’s new words in one place. You may want to copy them into your notes. Client and server: the one who asks, and the one who answers. IP address and port: which computer, and which program on it. DNS: the system that turns domain names into IP addresses. URL: scheme, host, port, path, query string, and fragment. HTTP request and response. A request has a method, path, headers, and body. A response has a status, headers, and body. Status code: three digits. Two hundreds mean success, four hundreds mean a problem with the request, and five hundreds mean a problem on the server. HTTPS and TLS: HTTP inside an encrypted, verified connection.

And a cookie: a small token that the browser sends back to the same website with every request. That’s a lot of new vocabulary, and you’ll use every word of it repeatedly in this book.
