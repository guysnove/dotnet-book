---
chapter: 12
lesson: 3
---

# GET and POST

### get-post.html: two ways to send

{{code 12/FormEcho/wwwroot/get-post.html 7-22}}

You’ve seen both methods now. Let’s compare them directly. This page has two small forms that send to the same address. The first uses method get: a search box. The second uses method post: a message box.

### GET and POST, side by side

{{picture 12-035-0 | GET and POST, side by side. Real output: the browser's address after each submit, and FormEcho's console $ # searching for 'Lemon tart' (GET): the address became http://Localhost :5080/echo?q=Lemon+tart GET /echo?q=Lemon+tart q = 'Lemon tart' $ # sending 'Hello & thanks!' (POST): the address became http://Localhost :5080/echo POST /echo msg = 'Hello & thanks!'}}

Here’s what really happened. Searching for lemon tart with GET: the address became `/echo`, question mark, `q=Lemon` plus tart. The space became a plus sign, because addresses can’t contain spaces. That’s called URL encoding. The server decoded it back to lemon tart. Sending Hello and thanks with POST: the address is just `/echo`. The message traveled inside the request instead, in a part called the body. The ampersand and the exclamation mark arrived safely. So when should you use which?

### What a POST request really looks like

{{picture 12-036-0 | What a POST request really looks like. Real output: curl --trace-ascii (proxy and connection details omitted) $ curl --trace-ascii - -X POST http://localhost:5080/echo -d 'who=Ana+Silva&guests=4&code=ABC12' => Send header POST /echo HTTP/1.1 Host: Localhost:5080 User-Agent: curl/8.5.0 Accept: */* Content-Length: 33 Content-Type: application/x-www-form-urlencoded => Send data who=Ana+Silvaé&guests=4&code=ABC12}}

Where exactly does POST put the data? Let’s look at a real request, byte for byte. I asked curl to send the booking form’s fields with POST, and to print everything it sent. The first line says POST, `/echo`, using HTTP 1.1, like the requests you saw in Chapter 2. Then the headers: the host, the program sending it, and two important ones. Content-Length: the body is 33 bytes long. And Content-Type: `application/x-www-form-urlencoded`. That long name just means: name and value pairs, encoded like a query string.

Then, after an empty line, the body: `who=Ana` plus Silva, ampersand, `guests=4`, and so on. It’s exactly the same format as a GET query string. It’s just in a different place. That’s all POST is. Browsers send forms in exactly this way.

### Seeing requests in the browser: the Network panel

{{picture 12-037-0 | Seeing requests in the browser: the Network panel. Open the tools F12, or right-click > Inspect, then the Network tab Submit the form anew row appears for the request, e.g. echo Headers click the row: the method, the address and the status code Payload the form data that was sent, as names and values the HTML the server sent back Response}}

You don’t need curl or FormEcho to see what a form sends. Every desktop browser can show you, in the developer tools from Chapter 11. This screen describes Chrome and Edge. Firefox is very similar. Open the developer tools with F12, and choose the Network tab. Submit a form. A new row appears in the list for the request, named after the address, like echo. Click the row. The Headers section shows the method, the full address, and the status code, like 200 for OK.

The Payload section shows the form data that was sent, as names and values: the same list FormEcho prints. And the Response section shows the HTML that came back. If the page reloads and the list clears, tick the option called Preserve log. The Network panel works on every website, so it’s how professionals debug forms, and later, the JavaScript requests you’ll write in Chapter 15.

### When to use GET, and when to use POST

{{picture 12-038-0 | When to use GET, and when to use POST. Data goes In the address (query string) In the request body Can be bookmarked Yes No or shared Shows in history and Yes: never for passwords Not in the address server logs Use for Searching, filtering, reading Creating, changing, deleting, logging in The browser warns: resend the Pressing refresh Harmless: it just asks again data?}}

Here’s the rule of thumb. GET puts the data in the address. POST puts it in the request body. Because GET data is in the address, a search page can be bookmarked, or shared as a link. A POST can’t. But the address is also saved in the browser’s history, and often in server logs. So never use GET for passwords or private information. You’ll see why in the common mistakes. Use GET for reading: searching and filtering. Use POST for anything that changes something: creating a task, placing an order, deleting, or logging in.

And if someone presses refresh after a POST, the browser warns that it will send the data again. That’s protection against ordering the same coffee twice. TaskFlow will use GET to show your tasks, and POST to add, change, or delete them.

## Checkpoint {: data-t="1783" }

### Halfway checkpoint

{{picture 12-039-0 | Halfway checkpoint. A form has an action (where) and a method (how) Only controls with a name are sent, as name=value text Every control needs a label, connected with for and id Radio: one per group (shared name); checkbox: any number The value attribute is sent, not the visible text GET: data in the address; POST: data in the body}}

We’re halfway, so let’s check in. If any of these feel shaky, rewatch that part before going on. A form has an action, saying where to send, and a method, saying how. Only controls with a name are sent, as name and value text. Every control needs a label, connected with for and id. Radio buttons allow one choice per group, by sharing a name. Checkboxes allow any number. The value attribute is what’s sent, not the text people see. And GET puts the data in the address, while POST puts it in the body. Next: checking what people type.

## GET and POST {: data-t="1831" }

### Practice: GET or POST?

{{picture 12-040-0 | Practice: GET or POST?. The form... Method Because Reads; the results page can be Searches the menu GET bookmarked Places an order POST Changes something Filters tasks by priority GET Reads; a shareable link is useful Logs in POST Private data must stay out of the address Deletes a task POST Changes something; never a GET link}}

A quick practice. For each form, decide: GET or POST?

<details class="answer" markdown="1"><summary>Show the answer</summary>

Searching the menu: GET. It only reads, and a bookmarkable results page is useful. Placing an order: POST. It changes something. Filtering TaskFlow’s tasks by priority: GET. It only reads, and you could share a link to your high-priority tasks. Logging in: POST. Private data must stay out of the address. And deleting a task: POST. Never use a plain GET link to delete things. Programs that visit links automatically, like search engines, or browsers loading pages ahead of time, could follow it and delete your data by accident.

</details>

{{sim getpost}}

