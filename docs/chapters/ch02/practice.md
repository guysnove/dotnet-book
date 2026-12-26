---
chapter: 2
---

# Practice for chapter 2

Try each exercise in your own editor first. The answers are at the end of the page, and every one opens only when you select it.
{ .lead }

Try each one before opening `solutions.md`.

## Guided exercises (talked through in the lessons)

### Exercise 1 — Take apart a URL
`https://tickets.example.org:8443/events/2026?city=Boston#seats`
Name the scheme, host, port, path, query string and fragment. Which part is never sent to the server?

### Exercise 2 — Which status code?
1. You visit a page that doesn't exist.
2. You create a new task and it's saved.
3. The server's code crashes with a bug.
4. You open your account page without logging in.
5. An ordinary user tries to open the admin page.

### Exercise 3 — Put the journey in order
Put these shuffled steps back into the right order: *draw the page · send `GET /` · connect (TCP, then TLS) · DNS lookup · server sends `200 OK` with HTML*.

### Exercise 4 — Read this request
```
POST /api/tasks HTTP/1.1
Host: taskflow.example.com
Content-Type: application/json
Cookie: session=7f3a9c

{"title": "Buy milk", "dueDate": "2026-11-20"}
```
What does the client want to do? Which website is it talking to? How will the server know who is asking?

## More practice (easy → harder)

### Exercise 5 — Internet or web?
Say whether each uses **the web** or **the internet but not the web**:
1. Reading a news article in Chrome 2. Sending an email from a phone's mail app 3. A lesson call in a dedicated app 4. Using online banking in a browser 5. A multiplayer game on a console

### Exercise 6 — Restaurant to web
Match each restaurant word to its web meaning: *customer, order, waiter, kitchen, meal* → *response, client, request, server/backend, HTTP communication*.

### Exercise 7 — Pick the method
Which HTTP method (GET, POST, PUT, DELETE) fits each TaskFlow action?
1. Show the list of projects 2. Create a project 3. Rename a project 4. Remove a task 5. Show one task's details

### Exercise 8 — Read an HTTP response
```
HTTP/1.1 302 Found
Location: /dashboard
Set-Cookie: session=7f3a9c
Content-Length: 0
```
1. Was the request successful, an error, or a redirect? 2. Where will the browser go next? 3. What will the browser send automatically on its next request to this site, and why?

### Exercise 9 — Which step failed?
For each message, name the step of the journey that failed and one thing to check:
1. "Server IP address could not be found" 2. "Connection refused" while developing on `localhost:5050` 3. "Your connection is not private" (certificate error) 4. `404 Not Found` 5. `500 Internal Server Error`

## Independent practice

### Practice A — Watch real requests
1. Open Chrome, Edge or Firefox. Press **F12** (Windows/Linux) or **Cmd + Option + I** (Mac).
2. Click the **Network** tab, then visit a news website (or reload one).
3. Write down: how many requests were made; one request with status 200; one with a 3xx status (often 301 or 304); the content type of the first request.
4. Click the first request and find its `Host` request header and its `Content-Type` response header.

### Practice B — Do a DNS lookup yourself
Open a terminal (Windows: PowerShell; macOS: Terminal; Linux: Terminal) and run:
```
nslookup example.com
```
Write down the address(es) returned. Then try a site you use often. Do any return more than one address? Why might a big website have several?

### Practice C — URL hunt
Copy five URLs from websites you use. For each, label the scheme, host, path, query string and fragment (write "none" if a part is missing). Try to include a search results page.

## Real-world case study
Describe, in 8–10 numbered steps, what happens when you log in to a website you use (email, a school portal, banking). Include: DNS, the HTTPS connection, the method used to send your password, the server's check, the redirect, and the cookie.

## Answers



<details class="answer" markdown="1"><summary>Exercise 1</summary>

Scheme `https` · host `tickets.example.org` · port `8443` (shown because it isn't the HTTPS default, 443) · path `/events/2026` · query `city=Boston` · fragment `seats`. The **fragment** is never sent to the server; the browser uses it to scroll to that part of the page.



</details>

<details class="answer" markdown="1"><summary>Exercise 2</summary>

1. 404 Not Found 2. 201 Created (200 OK is also understood, but 201 is more precise) 3. 500 Internal Server Error 4. 401 Unauthorized (log in first) 5. 403 Forbidden (logged in, not allowed)



</details>

<details class="answer" markdown="1"><summary>Exercise 3</summary>

DNS lookup → connect (TCP, then TLS) → send `GET /` → server sends `200 OK` with HTML → draw the page (and request images, CSS, scripts).
**Why this order:** you can't connect without an IP address, can't send a request without a connection, and can't draw a page you haven't received.



</details>

<details class="answer" markdown="1"><summary>Exercise 4</summary>

Create a new task (`POST /api/tasks`); `taskflow.example.com` (Host header); the session cookie identifies the logged-in user. The body says the task is "Buy milk", due 20 November 2026.



</details>

<details class="answer" markdown="1"><summary>Exercise 5</summary>

1. Web 2. Internet, not the web (email) 3. Internet, not the web 4. Web 5. Internet, not the web



</details>

<details class="answer" markdown="1"><summary>Exercise 6</summary>

customer → client · order → request · waiter → HTTP communication · kitchen → server/backend · meal → response



</details>

<details class="answer" markdown="1"><summary>Exercise 7</summary>

1. GET 2. POST 3. PUT 4. DELETE 5. GET



</details>

<details class="answer" markdown="1"><summary>Exercise 8</summary>

1. A redirect (3xx). 2. To `/dashboard` (the `Location` header). 3. The cookie `session=7f3a9c`, because HTTP is stateless; the cookie lets the server recognise that this is the same logged-in user.



</details>

<details class="answer" markdown="1"><summary>Exercise 9</summary>

1. DNS lookup — check the spelling of the domain and your internet connection.
2. Connecting — is your app actually running? Is it using port 5050?
3. TLS handshake — the certificate is wrong or untrusted; don't continue on a real site.
4. The request reached the server, but nothing exists at that path — check the path's spelling.
5. The server's code failed — read the server's logs.



</details>

<details class="answer" markdown="1"><summary>Practice A–C</summary>

Answers vary. Check that: your 3xx example is a redirect or "not modified"; the first request's content type is usually `text/html`; your URL labels follow the order scheme → host → (port) → path → query → fragment.
**Practice B hint:** big websites often return several addresses so traffic can be spread across many servers, and if one fails, others still answer.



</details>

<details class="answer" markdown="1"><summary>Case study — model answer (logging in)</summary>

1. You type the site's address. 2. DNS returns its IP address. 3. A TCP connection is opened. 4. A TLS handshake checks the certificate and sets up encryption. 5. The login page is fetched with `GET /login`. 6. You submit the form: `POST /login` with username and password in the encrypted body. 7. The server compares the password with what it stored (a hash, not the real password). 8. It replies `302 Found` with `Location: /home` and `Set-Cookie: session=…`. 9. The browser follows the redirect with `GET /home`, sending the cookie. 10. The server recognises the session and replies `200 OK` with your page.



</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/02).
