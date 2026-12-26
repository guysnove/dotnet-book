---
chapter: 19
lesson: 3
---

# Validation and file uploads

## Validation in the browser {: data-t="2028" }

### clicking ’Place order’ with an empty form

{{picture 19-043-0 | clicking ’Place order’ with an empty form. Screenshot. FormsLab Home Privacy; Order a drink; Your name; Please tell us your name. Email (optional); Drink; Choose... Please choose a drink. Size small medium large Please choose a size. Quantity; Extras; Empty form; Real screenshots - Chromium - FormsLab, JavaScript on; FormsLab Home Privacy; Order a drink; Your name; Ana; Email (optional); ana-at-example; That doesn't look like an email address. Drink tea Size small medium large; Quantity; You can order between 1 and 10. Extras; oat milk extra shot cinnamon … The picture shows more.}}

Now, validation in the browser. On the left: I opened the form, and clicked place order without filling anything in. The messages appeared instantly, in red, under the fields: please tell us your name, please choose a drink, please choose a size. And the cursor jumped to the first wrong field. And here’s the important part: I recorded the browser’s requests, and no POST was sent at all. These messages came from JavaScript, in the browser. Those are the validation scripts from the scripts section, reading the data val attributes. On the right: I typed Ana, an email without an at sign, chose tea, large, and a quantity of 20.

The name message disappeared, and new ones appeared: that doesn’t look like an email address, and you can order between one and ten. Still no POST. Instant feedback, with the same messages as the server.

### How the browser knows the rules

{{picture 19-044-0 | How the browser knows the rules. 1. The model; [Required(ErrorMessage = "Please tell us your name.")]; 2. The HTML 3. The scripts; jquery.validate + unobtrusive read data-val-* and check before sending; asp-for writes data-val-required="Please tell us your name."}}

How does the browser know the rules, when they’re written in C#? In three steps. One: you write the rule once, as an attribute on the model. Two: `asp-for` writes it into the HTML, as data val attributes, as you saw. Three: two JavaScript libraries, included in the template, read those attributes, and check the fields before the form is sent. They’re called jQuery Validation, and jQuery Validation Unobtrusive. Unobtrusive means: you don’t write any JavaScript yourself.

The partial view in the scripts section loads them. Not every rule has a browser version, though. Allowed values, for example, wrote no data val attribute at all, so only the server checks it.

### Which rules can the browser check?

{{picture 19-045-0 | Which rules can the browser check? Rule; [Required], [StringLength], [Range], [EmailAddress]; [AllowedValues] Validate; AddModelError in the action; your own attribute, like [NoShouting]; [Range(typeof(bool), In the browser? yes; no; no; no; no (unless you add a script); yes, but wrongly; Seen in this chapter; data-val-required, -length, -range, -email; no data-val attribute was written; chocolate + extra shot: server only; TaskFlow's past-date rule; practice B: server only; lesson 2: blocked the form}}

Here’s which rules the browser can check, based on what you’ll see for real in this chapter. The common attributes, required, `StringLength`, range, and email address, all get data val attributes, and are checked in the browser. Allowed values got no browser version. Neither did the cross-field Validate method, nor rules added in the action, nor custom attributes, unless you write extra JavaScript for them. All of these are checked only by the server, which is fine: the server always checks.

And one rule was checked by the browser, but wrongly, which you’ll meet in the practice section. Browser checks are a convenience, and conveniences need testing.

## Validation on the server {: data-t="2202" }

### The same form, with JavaScript switched off

{{picture 19-046-0 | The same form, with JavaScript switched off. Screenshot. FormsLab Home Privacy; Order a drink; Your name; Please tell us your name. Email (optional); Drink; Choose... Please choose a drink. Size small medium large Please choose a size. Quantity; Extras; Empty form, sent; Real screenshots Chromium FormsLab, JavaScript off; FormsLab Home Privacy; Order a drink; Your name; Ben; Email (optional); Drink; Choose... Please choose a drink. Size; small medium large Please choose a size. Quantity; You can order between 1 and 10; Extras; Ben, quantity 0}}

Now the same tests with JavaScript switched off in Chromium. On the left: the empty form, sent. This time, a POST really went to the server: I recorded it. The server’s validation found the problems, and the action returned the view, with the same messages, in the same places. On the right: I typed the name Ben, and a quantity of zero. The server answered: you can order between one and ten. And the name box still says Ben: the form refilled itself, because the action returned View with the same order. No retyping.

So the visitor gets the same messages either way. With JavaScript, instantly. Without it, after one round trip. That’s what happens when rules live on the model.

### Browser checks and server checks

{{picture 19-047-0 | Browser checks and server checks. In the browser; Instant: no round trip Friendlier for visitors Easy to switch off or skip; curl, scripts and attackers never run it; On the server; Always runs, for every request; The only check you can trust; Also catches rules the browser can't know; Required, always}}

So which matters more? Both, for different reasons. Browser checks are about comfort: instant messages, no waiting. But they’re optional. A visitor can switch JavaScript off, as I just did. And curl, other programs, and attackers never run your JavaScript at all: test two sent `Drink=beer` straight to the server. Server checks are about safety. They run for every request, whatever sent it, and they’re the only checks you can trust. Chapter 12 made this point with plain HTML rules. It’s just as true here. Never skip `ModelState.IsValid`, even when the browser checks the same rules.

### And the anti-forgery check still applies

{{picture 19-048-0 | And the anti-forgery check still applies. Real output - .NET SDK 10.0.114 - answered by FormsLab; $ curl -i -X POST ../order --data; 400 Bad Request; Content-Length: 0}}

A reminder from Chapter 17. The real order form, `/order`, has validate anti-forgery token. A POST from curl, without the hidden token, got 400 bad request, before model binding or validation even ran. That’s why the binding tests used a separate tool, the bind controller, without that attribute. Every real form you build should keep it: forms built with the form tag helper include the token automatically.

### Two summary modes: ModelOnly and All

{{picture 19-049-0 | Two summary modes: ModelOnly and All. asp-validation-summary="ModelOnly"; only errors not tied to one property FormsLab's order form with JS off: no summary appeared; messages only next to the fields; asp-validation-summary="All"; every error, including field errors TaskFlow's forms the red box at the top listed them; good for long forms and screen readers}}

You might have noticed that FormsLab showed no summary at the top, while TaskFlow’s forms do. That’s the summary’s mode. `ModelOnly` shows only errors that don’t belong to a property, like an add model error with an empty name. FormsLab uses it, so with JavaScript off, its messages appeared only next to the fields. All shows every error, including the field errors. TaskFlow uses it, inside a red box, which my `site.css` hides while it’s empty. Choose All for long forms, where a problem could be off the screen, and `ModelOnly` for short forms where every field is visible.

### A good order, and Post-Redirect-Get

{{picture 19-050-0 | A good order, and Post-Redirect-Get. Screenshot. Chromium after a valid order; FormsLab Home Privacy; Thank you! We received your order: 2 x large tea (oat milk, cinnamon), to take away, for Ana. Order something else; 2026 - FormsLab - Privacy}}

And finally a good order: Ana, a proper email, tea, large, two, with oat milk and cinnamon, to take away. The browser checks passed, the form was posted, model state was valid, and the action redirected to `/order/thanks`. The summary came through Temp Data: We received your order: 2 times large tea (oat milk, cinnamon), to take away, for Ana. Every value made it from the form, through model binding, into the Order object, and back into a sentence.

### What the browser really sent

{{picture 19-051-0 | What the browser really sent. Screenshot. Real request body - recorded in Chromium POST /order; $ # the body of the valid order's POST; Name=Ana; &Email=ana%40example.com; Drink = [tea]; Size = [large]; Quantity = [2]; &__Invariant=Quantity; &Extras=oat+milk; &Extras=cinnamon; &Takeaway=true; &Notes=; &Takeaway=false}}

And here’s exactly what Chromium sent for that good order, recorded from the browser, one field per line. Name, Ana. Email, with the at sign written `as % 4` oh, because some characters must be encoded. Drink, Size, Quantity, then `__Invariant`. Extras, twice. Take away, true. Notes, empty. The anti-forgery token, shortened. And at the very end, Take away, false, from the hidden input. Every single thing you’ve learned about this form is visible in this one line of text.

When a form misbehaves, looking at what was really sent is often the fastest way to the answer: the Network tab in your browser’s developer tools shows it, under payload.

## Forms that use GET {: data-t="2491" }

### A search form, bound to a model

{{code 19/FormsLab/Controllers/MenuController.cs 10-25}}

Model binding and validation aren’t only for POST forms. A search or filter form uses GET, as you learned in Chapter 18, and its values arrive in the query string. FormsLab’s menu page has a filter: a maximum price, and vegetarian only, in a small model called `MenuFilter`, with a range rule on the price. Line 14: `FromQuery`, `MenuFilter`. Model binding fills it from the query string, and validation checks it, exactly as for a form post.

Lines 17 to 21: the filter is only applied when model state is valid. Otherwise, the whole menu is shown, with the message. And line 23 returns the view with the filter, so the form shows the current choices.

### The menu filter, tested

{{picture 19-053-0 | The menu filter, tested. Real output - .NET SDK 10.0.114 - answered by FormsLab /menu (the list, and any message); $ GET /menu?MaxPrice=3&VegetarianOnly=true; coffee €2.20, tea €1.80; $ GET /menu?maxprice=abc; all four items, and: The value 'abc' is not valid for MaxPrice. $ GET /menu?MaxPrice=50; all four items, and: Choose a price between €0.50 and €20.}}

The real results. Max price three, `VegetarianOnly`: coffee and tea. The cake is too expensive, and the ham sandwich isn’t vegetarian. Max price abc, written in small letters: the whole menu, and the conversion message. The key matched, despite the different capitals. And 50: the whole menu, and the range message. Exactly the same binding and validation as for a POST.

### The filter, from the browser

{{picture 19-054-0 | The filter, from the browser. Screenshot. Chromium: FormsLab /menu; FormsLab Home Privacy; Menu Up to Vegetarian only; Coffee: €2.20 Tea: €1.80; 2026 - FormsLab - Privacy}}

And from the browser: I typed three, ticked vegetarian only, and clicked filter. Coffee and tea. Look at the address bar, though: `VegetarianOnly=true`, and then `VegetarianOnly=false`. That’s the checkbox trick again: the hidden false input that `asp-for` added. In a GET form, it ends up in the address. Model binding takes the first value, true, so it works correctly. It just makes the address a little longer. If you’d prefer a tidy address for a filter, write that checkbox by hand, without `asp-for`, and accept that an unticked box sends nothing.

## Uploading files {: data-t="2626" }

### Uploading a file: IFormFile

{{code 19/FormsLab/Controllers/UploadController.cs 9-24}}

One more kind of field: a file. Sunny Café lets customers upload a photo of their cake. FormsLab’s upload controller shows the basics. Line 17: the POST action has a parameter of type `IFormFile`. Model binding fills it from the uploaded file, if the field’s name matches: photo.

{{code 19/FormsLab/Controllers/UploadController.cs 9-29}}

Lines 19 to 30: three checks, each adding a model error. Was a file sent at all? Is it at most one megabyte, the limit on line 9? And does its name end in `.jpg`, or `.png`, from the list on line 10?

{{code 19/FormsLab/Controllers/UploadController.cs 25-40}}

And line 36, a comment, not code: a real app would now save the file somewhere safe, under a name it chooses itself. Never use the visitor’s file name to save a file: it could contain dots and slashes that point outside your folder. This lab only reports what it received, and saves nothing.

### The upload form

{{code 19/FormsLab/Views/Upload/Create.cshtml 12-19}}

The form needs two things. Line 12: `enctype="multipart/form-data"`. Without it, the browser sends only the file’s name, not its contents. That’s one of the most common upload mistakes. And line 15: an input of type file, with name photo, and accept, listing the allowed types. Accept only tells the browser which files to offer in its file picker. It isn’t a check: anyone can send any file. That’s why the controller checks again.

### Four uploads, tested

{{picture 19-059-0 | Four uploads, tested. nothing Please choose a photo. recipe.txt (a text file) Please choose a .jpg or .png file. huge-cake.png (1,200,282 bytes) Photos can be at most 1 MB. lemon-tart.png (282 bytes) Received lemon-tart.png: 282 bytes, image/png.}}

I tested four uploads, with Playwright choosing the files, as you would with the browse button. Nothing at all: please choose a photo. A text file called `recipe.txt`. The accept attribute would hide it in a normal file picker, but a program can send it anyway, and so can a determined visitor: please choose a `.jpg` or `.png` file. The server’s check caught it. A file of 1.2 megabytes: photos can be at most one megabyte.

And a small PNG: received lemon tart `.png`, 282 bytes, `image/png`. A file name’s extension can be faked too, so a real app would also check the contents. Chapter 27 returns to upload security.

### The upload form, in the browser

{{picture 19-060-0 | The upload form, in the browser. Screenshot. Real screenshots Chromium - FormsLab /upload; FormsLab Home Privacy FormsLab Home Privacy; Upload a photo of your cake Upload a photo of your cake; Photo (.jpg or .png, up to 1 MB) Received lemon-tart.png: 282 bytes, image/png. Choose File file chosen Please choose a .jpg or .png file. Photo (.jpg or .png, up to 1; Upload Choose File file chosen; 2026 - FormsLab - Privacy 2026 - FormsLab Privacy; recipe.txt: refused lemon-tart.png: received}}

And the upload form in Chromium. On the left, after sending the text file: please choose a `.jpg` or `.png` file, under the file box. On the right, after the small PNG: the green message with its name, size, and type. Notice that the file box is empty again after each post. Browsers never let a page fill in a file input by itself, for security, so a visitor must choose the file again after a mistake. That’s one more reason to check uploads in a separate, simple form, before asking for anything else.

### Size limits you should know about

{{picture 19-061-0 | Size limits you should know about. Limit Default Where; 30,000,000 bytes; (about 28.6 MB) the web server; Kestrel's maximum request body; Multipart form body 128 MB form options; whatever you choose: 1; Your own rule MB here; your action}}

Uploads raise a question that ordinary forms don’t: how big can a request be? There are limits at several levels, and these defaults come from Microsoft’s documentation. Kestrel, the web server, refuses request bodies bigger than 30 million bytes, about 28.6 megabytes, by default. Multipart forms, which carry files, have their own limit, 128 megabytes, but Kestrel’s smaller limit is reached first. And then your own rule, which should be as small as your feature allows: one megabyte for a cake photo. Small limits protect your server’s disk and memory. You can raise the server limits in settings, but only do it for the actions that really need it.

### Where should uploaded files go?

{{picture 19-062-0 | Where should uploaded files go? Not in wwwroot, as uploaded; A private folder Storage services; outside wwwroot, with a name your app generates; served through an action that checks permissions. anything there can be downloaded by anyone, at once, by its name. cloud storage for real apps: covered when you deploy, in Chapter 29.}}

And where should uploaded files be saved? FormsLab saves nothing, but here are the options a real app has. Not straight into wwwroot. Everything there can be downloaded by anyone, and some files, like HTML pages or scripts, could even run in other visitors’ browsers. A private folder, outside wwwroot, with file names your app generates, like a random ID. Files are then sent back through an action, which can check who’s asking. Or a storage service, which is what most real apps use. You’ll see options like that when you deploy TaskFlow, in Chapter 29.
