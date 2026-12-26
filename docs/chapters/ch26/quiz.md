---
chapter: 26
---

# Quiz and summary for chapter 26

## Quiz

{{quiz}}

## What to remember

### An API checklist for your own projects

{{picture 26-146-0 | An API checklist for your own projects. Addresses: nouns, plural, ids in the path; the method is the verb Answers: DTOs; status codes that mean exactly what happened Input: input models with validation; the server sets owner, id, dates Errors: ProblemDetails, JSON, never an HTML page; Security: sign-in, ownership filter, anti-forgery for cookie APIs Description: OpenAPI that tells the truth; Tests: the eight-row test plan, with two accounts}}

Before the summary, a checklist you can use for any API you build. Addresses: nouns, in the plural, with ids in the path, and the HTTP method as the verb. Answers: DTOs, never entities, and status codes that say exactly what happened. Input: input models, with validation attributes. The server sets the owner, the id, and the dates. Errors: `ProblemDetails`, as JSON. Never an HTML page. Security: sign-in, the ownership filter, and anti-forgery tokens when cookies are used. Description: an OpenAPI document that tells the truth. And tests: the eight-row test plan, with two accounts, every time you add an endpoint.

### What you learned in this chapter

{{picture 26-147-0 | What you learned in this chapter. A web API answers programs with JSON; same HTTP, same rules, different format Methods say what to do (GET, POST, PUT, DELETE); status codes say what happened (200, 201, 204, 400, 401, 404, 409) [ApiController] + ControllerBase: automatic 400s, JSON bodies, ProblemDetails; DTOs out, input models in: the case study showed four failures without them; With cookie sign-in: 401 for APIs (.NET 10), [SkipStatusCodePages], anti-forgery token in a header fetch() + textContent: a page that uses the API … The picture shows more.}}

Let’s summarise. A web API answers programs, with JSON. Same HTTP you already knew, same rules, a different format. Methods say what to do, and status codes say what happened. `ApiController`, with `ControllerBase`, gives you automatic validation answers, JSON bodies, and `ProblemDetails`. DTOs out, input models in. The case study showed four real failures without them: a crash, an orphan task, a planted task, and a server error. With cookie sign-in: .NET 10 answers 401 for APIs, `SkipStatusCodePages` keeps errors as JSON, and the anti-forgery token travels in a header. Fetch, with `textContent`, gives you a page that uses the API safely.

And OpenAPI describes what your code declares, so declare the truth. Minimal APIs are a lighter style, with `TypedResults` and `AddValidation`, which you now know to test.

### Key terms from this chapter

{{picture 26-148-0 | Key terms from this chapter. Term In one sentence; API addresses a program can call, with agreed rules; JSON data as text: objects, arrays, strings, numbers, true/false, null; DTO a class that carries exactly the data an API sends; Input model a class with exactly the fields a client may set; ProblemDetails the standard JSON shape for errors; CSRF another site making your browser send a request; stopped by tokens OpenAPI a JSON description of an API, for tools and people; Over-posting a client setting fields it shouldn't, through extra JSON}}

And the key terms, one sentence each. API: addresses a program can call, with agreed rules. JSON: data as text, with six kinds of value. DTO: a class that carries exactly the data an API sends. Input model: a class with exactly the fields a client may set. `ProblemDetails`: the standard JSON shape for errors. CSRF: another site making your browser send a request; stopped by anti-forgery tokens. OpenAPI: a JSON description of an API, for tools and people.

And over-posting: a client setting fields it shouldn’t, by adding them to the JSON. If you can explain each of these to a friend, you’ve understood this chapter.

### Four real surprises from this chapter

{{picture 26-149-0 | Four real surprises from this chapter. .NET 10: API endpoints get 401, not a redirect; Status code pages turned the API's 401 into HTML OpenAPI first described Create as 200, not 201; An internal record silently disabled minimal API validation}}

Before the quiz, let’s remember the four real surprises from this chapter. None of them came with an error message. Each one was found by looking carefully at a real answer. Dot NET ten answers 401, not a redirect, for API endpoints: a recent change that older tutorials won’t mention. The friendly status code pages from [Chapter 18](../ch18/5-friendly-error-pages.md) turned the API’s 401 into an HTML page, until Skip Status Code Pages. The OpenAPI document first described Create as 200, until the code declared the truth. And one missing word, public, silently switched off validation in the minimal API.

### This chapter’s materials

{{picture 26-150-0 | This chapter’s materials. File or folder; code/TaskFlow; code/CaseEntityApi; code/MinimalApiLab; code/Solutions/TaskFlowPractice; exercises.md, quiz.md, solutions.md; resources.md; What's inside; the API, the Quick list, OpenAPI; the case study's shortcut API; the café menu; solutions A and B; everything from the course, to work through at your own pace; Microsoft's documentation pages used in this chapter}}

Everything from this chapter is in the materials. TaskFlow, with the API and the Quick list. Case Entity API, so you can reproduce the case study yourself, with curl. Minimal API Lab, the café menu. The solutions to the independent exercises. The exercises, the quiz, and worked solutions, as text files. And the resources: links to Microsoft’s documentation, including the page about the .NET 10 change to cookie redirects.

