---
chapter: 12
---

# Quiz and summary for chapter 12

## Quiz

{{quiz}}

## What to remember

### What you learned in this chapter

{{picture 12-106-0 | What you learned in this chapter. A form sends name=value pairs to its action, using its method; Every control needs a name (to be sent) and a label (for people); Input types: text, email, password, number, date, time, tel, search, range; Choices: radio (one), checkbox (any), select, textarea, fieldset with legend; GET for reading (query string); POST for changing and for private data; Browser validation is a convenience; the server must check again}}

Let’s sum up. A form sends name and value pairs to the address in its action, using its method. Every control needs a name, so that it’s sent, and a label, so that people know what it is. The input’s type changes the control: text, email, password, number, date, time, and more. And values always arrive as text, in standard formats. For choices: radio buttons for exactly one, checkboxes for any number, drop-downs, text areas, and fieldsets with legends to group them. GET puts data in the address, for searching and reading. POST puts it in the request body, for changing things and for anything private. And the browser’s validation is friendly, but it’s not protection. The server must always check everything again.

### Questions beginners often ask

{{picture 12-107-0 | Questions beginners often ask. Question; Can a form work without a server? Why does my form reload the page? Can style the controls? How do! show my own error messages? Is the password safe once it's sent? Short answer; It can be shown, but submitting needs something to receive it; That's normal: submitting loads the response page; Yes, with CSS, in Chapter 13; With JavaScript (Ch. 15) or from the server (Ch. 17); Only over HTTPS, and if the server stores it properly}}

Here are some questions beginners often ask about forms. Can a form work without a server? It can be shown in a browser, but submitting it needs something to receive the data. That’s why this chapter used FormEcho. Why does my form reload the page? That’s normal: submitting loads the server’s response as a new page. JavaScript can send forms without reloading, which you’ll see later. Can I make the controls look nicer? Yes, with CSS, in the next chapter.

How do I show my own error messages? With JavaScript in Chapter 15 or from the server, which TaskFlow will do from Chapter 17. And is the password safe once it’s sent? Only if the connection uses HTTPS, and the server stores it properly. The security chapters cover both.

### This chapter’s words

{{picture 12-108-0 | This chapter’s words. Word Meaning; Form A group of controls that are sent together: <form action method> Control Anything a user can fill in or choose: input, select, textarea name=value pair What's sent for each control; Query string The ?name=value part of an address (GET); Request body Where POST puts the data; client-side validation Checks done by the browser before sending; Server-side validation Checks done by your server code: the real protection; URL encoding Writing special characters as %XX, and spaces as +}}

And this chapter’s key words, in one place. They’re also in your materials. A form: a group of controls that are sent together. A control: anything a user can fill in or choose. A name and value pair: what’s sent for each control. The query string: the question mark part of an address, used by GET. The request body: where POST puts the data. Client-side validation: checks done by the browser. Server-side validation: checks done by your server code, which is the real protection. And URL encoding: writing special characters as percent codes, and spaces as plus signs.

### A peek inside FormEcho

{{code 12/FormEcho/Program.cs 2-17}}

Finally, a quick peek inside FormEcho, to connect this chapter with the C# you know. You don’t need to understand every line yet: Chapter 16 explains how ASP.NET Core programs are built. But you’ll recognise a lot. Lines 6 to 10 create a web application, and tell it to serve the files in wwwroot. `index.html` is the default page. Line 12 says: when a GET or POST request arrives at `/echo`, run this code. The request parameter holds everything the browser sent.

{{code 12/FormEcho/Program.cs 13-27}}

Then a list of tuples, from Chapter 9. Loops add each query string value, then each form field, then each uploaded file. Exactly the name and value pairs you’ve been looking at all chapter. Lines 26 and 27 print them to the console, which is what you saw in the terminal.

{{code 12/FormEcho/Program.cs 26-41}}

And the rest builds an HTML page with a StringBuilder, from Chapter 10, encoding every value with HtmlEncode, which is why the tags you typed appeared as text. So a web server is just a C# program that receives requests and returns HTML. That’s what you’ll build for the rest of this course.

