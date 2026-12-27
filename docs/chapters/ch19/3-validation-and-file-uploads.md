---
chapter: 19
lesson: 3
---

# Validation and file uploads

## Validation in the browser {: data-t="2028" }

### Clicking “Place order” with an empty form

{{picture 19-043-0 | Two screenshots with JavaScript on. Left, an empty form was sent: “Please tell us your name”, “Please choose a drink” and “Please choose a size” appear in red. Right, some fields are wrong: “That doesn’t look like an email address” and “You can order between 1 and 10”.}}

Now, validation in the browser. On the left: I opened the form, and clicked place order without filling anything in. The messages appeared instantly, in red, under the fields for the name, the drink, and the size. And the cursor jumped to the first wrong field. And here’s the important part: I recorded the browser’s requests, and no POST was sent at all. These messages came from JavaScript, in the browser. Those are the validation scripts from the scripts section, reading the `data-val` attributes. On the right: I typed Ana, an email without an at sign, chose tea, large, and a quantity of 20.

The name message disappeared, and new ones appeared, about the email address and the quantity. Still no POST. Instant feedback, with the same messages as the server.

### How the browser knows the rules

1. **The model:** `[Required(ErrorMessage = "Please tell us your name.")]`
2. **The HTML:** `asp-for` writes `data-val-required="Please tell us your name."`
3. **The scripts:** jquery.validate and its “unobtrusive” helper read `data-val-*`, and check before sending.

How does the browser know the rules, when they’re written in C#? In three steps. One: you write the rule once, as an attribute on the model. Two: `asp-for` writes it into the HTML, as `data-val` attributes, as you saw. Three: two JavaScript libraries, included in the template, read those attributes, and check the fields before the form is sent. They’re called jQuery Validation, and jQuery Validation Unobtrusive. Unobtrusive means: you don’t write any JavaScript yourself.

The partial view in the scripts section loads them. Not every rule has a browser version, though. `AllowedValues`, for example, wrote no `data-val` attribute at all, so only the server checks it.

### Which rules can the browser check?

| Rule | In the browser? | Seen in this chapter |
| --- | --- | --- |
| `[Required]`, `[StringLength]`, `[Range]`, `[EmailAddress]` | yes | data-val-required, -length, -range, -email |
| `[AllowedValues]` | no | no data-val attribute was written |
| `IValidatableObject.Validate` | no | chocolate + extra shot: server only |
| `AddModelError` in the action | no | TaskFlow’s past-date rule |
| your own attribute, like `[NoShouting]` | no (unless you add a script) | practice B: server only |
| `[Range(typeof(bool), …)]` | yes, but wrongly | lesson 2: blocked the form |

Here’s which rules the browser can check, based on what you’ll see for real in this chapter. The common attributes, `Required`, `StringLength`, `Range`, and `EmailAddress`, all get `data-val` attributes, and are checked in the browser. `AllowedValues` got no browser version. Neither did the cross-field `Validate` method, nor rules added in the action, nor custom attributes, unless you write extra JavaScript for them. All of these are checked only by the server, which is fine: the server always checks.

And one rule was checked by the browser, but wrongly, which you’ll meet in the practice section. Browser checks are a convenience, and conveniences need testing.

## Validation on the server {: data-t="2202" }

### The same form, with JavaScript switched off

{{picture 19-046-0 | Two screenshots with JavaScript off. The empty form comes back from the server with the same messages. In the second, the name Ben is still there, and the quantity 0 gets “You can order between 1 and 10”.}}

Now the same tests with JavaScript switched off in Chromium. On the left: the empty form, sent. This time, a POST really went to the server: I recorded it. The server’s validation found the problems, and the action returned the view, with the same messages, in the same places. On the right: I typed the name Ben, and a quantity of zero. The server answered that you can order between 1 and 10. And the name box still says Ben: the form refilled itself, because the action returned `View` with the same order. No retyping.

So the visitor gets the same messages either way. With JavaScript, instantly. Without it, after one round trip. That’s what happens when rules live on the model.

### Browser checks and server checks

| In the browser | On the server |
| --- | --- |
| Instant: no round trip | Always runs, for every request |
| Friendlier for visitors | The only check you can trust |
| Easy to switch off or skip | Also catches rules the browser can’t know |
| curl, scripts and attackers never run it | Required, always |

So which matters more? Both, for different reasons. Browser checks are about comfort: instant messages, no waiting. But they’re optional. A visitor can switch JavaScript off, as I just did. And curl, other programs, and attackers never run your JavaScript at all: test two sent `Drink=beer` straight to the server. Server checks are about safety. They run for every request, whatever sent it, and they’re the only checks you can trust. Chapter 12 made this point with plain HTML rules. It’s just as true here. Never skip `ModelState.IsValid`, even when the browser checks the same rules.

### And the anti-forgery check still applies

```text
$ curl -i -X POST …/order --data "Name=Ana&Drink=tea&Size=small"
400 Bad Request
Content-Length: 0
```

A reminder from Chapter 17. The real order form, `/order`, has `ValidateAntiForgeryToken`. A POST from curl, without the hidden token, got 400 bad request, before model binding or validation even ran. That’s why the binding tests used a separate tool, the bind controller, without that attribute. Every real form you build should keep it: forms built with the form tag helper include the token automatically.

### Two summary modes: ModelOnly and All

| `asp-validation-summary="ModelOnly"` | `asp-validation-summary="All"` |
| --- | --- |
| only errors not tied to one property | every error, including field errors |
| FormsLab’s order form | TaskFlow’s forms |
| with JavaScript off: no summary appeared | the red box at the top listed them |
| messages only next to the fields | good for long forms and screen readers |

You might have noticed that FormsLab showed no summary at the top, while TaskFlow’s forms do. That’s the summary’s mode. `ModelOnly` shows only errors that don’t belong to a property, like one added by `AddModelError` with an empty name. FormsLab uses it, so with JavaScript off, its messages appeared only next to the fields. `All` shows every error, including the field errors. TaskFlow uses it, inside a red box, which my `site.css` hides while it’s empty. Choose `All` for long forms, where a problem could be off the screen, and `ModelOnly` for short forms where every field is visible.

### A good order, and Post-Redirect-Get

{{picture 19-050-0 | Screenshot after a valid order: “Thank you! We received your order: 2 × large tea (oat milk, cinnamon), to take away, for Ana.” and the link “Order something else”.}}

And finally a good order: Ana, a proper email, tea, large, two, with oat milk and cinnamon, to take away. The browser checks passed, the form was posted, `ModelState` was valid, and the action redirected to `/order/thanks`. The summary came through `TempData`: We received your order: 2 times large tea (oat milk, cinnamon), to take away, for Ana. Every value made it from the form, through model binding, into the `Order` object, and back into a sentence.

### What the browser really sent

```text
# the body of the valid order's POST
Name=Ana
&Email=ana%40example.com
&Drink=tea
&Size=large
&Quantity=2
&__Invariant=Quantity
&Extras=oat+milk
&Extras=cinnamon
&Takeaway=true
&Notes=
&__RequestVerificationToken=CfDJ8…
&Takeaway=false
```

And here’s exactly what Chromium sent for that good order, recorded from the browser, one field per line. Name, Ana. Email, with the at sign written as `%40`, because some characters must be encoded. Drink, Size, Quantity, then `__Invariant`. Extras, twice. Takeaway, true. Notes, empty. The anti-forgery token, shortened. And at the very end, Takeaway, false, from the hidden input. Every single thing you’ve learned about this form is visible in this one line of text.

When a form misbehaves, looking at what was really sent is often the fastest way to the answer: the Network tab in your browser’s developer tools shows it, under Payload.

{{ask ch19-where}}

## Forms that use GET {: data-t="2491" }

### A search form, bound to a model

{{code 19/FormsLab/Controllers/MenuController.cs 10-25}}

Model binding and validation aren’t only for POST forms. A search or filter form uses GET, as you learned in Chapter 18, and its values arrive in the query string. FormsLab’s menu page has a filter: a maximum price, and vegetarian only, in a small model called `MenuFilter`, with a range rule on the price. Line 14: a `MenuFilter`, marked with `[FromQuery]`. Model binding fills it from the query string, and validation checks it, exactly as for a form post.

Lines 17 to 21: the filter is only applied when `ModelState` is valid. Otherwise, the whole menu is shown, with the message. And line 23 returns the view with the filter, so the form shows the current choices.

### The menu filter, tested

```text
$ GET /menu?MaxPrice=3&VegetarianOnly=true
coffee €2.20, tea €1.80
$ GET /menu?maxprice=abc
all four items, and: The value 'abc' is not valid for MaxPrice.
$ GET /menu?MaxPrice=50
all four items, and: Choose a price between €0.50 and €20.
```

The real results. With a maximum price of 3, and vegetarian only: coffee and tea. The cake is too expensive, and the ham sandwich isn’t vegetarian. With abc as the maximum price, and the key written in small letters: the whole menu, and the conversion message. The key matched, despite the different capitals. And 50: the whole menu, and the range message. Exactly the same binding and validation as for a POST.

### The filter, from the browser

{{picture 19-054-0 | Screenshot: the page Menu, with “Up to (€)” 3 and “Vegetarian only” ticked. After Filter, the list shows Coffee €2.20 and Tea €1.80.}}

And from the browser: I typed three, ticked vegetarian only, and clicked filter. Coffee and tea. Look at the address bar, though: `VegetarianOnly=true`, and then `VegetarianOnly=false`. That’s the checkbox trick again: the hidden false input that `asp-for` added. In a GET form, it ends up in the address. Model binding takes the first value, true, so it works correctly. It just makes the address a little longer. If you’d prefer a tidy address for a filter, write that checkbox by hand, without `asp-for`, and accept that an unticked box sends nothing.

## Uploading files {: data-t="2626" }

### Uploading a file: IFormFile

{{code 19/FormsLab/Controllers/UploadController.cs 9-24}}

One more kind of field: a file. Sunny Café lets customers upload a photo of their cake. FormsLab’s upload controller shows the basics. Line 17: the POST action has a parameter of type `IFormFile`. Model binding fills it from the uploaded file, if the field’s name matches: `photo`.

{{code 19/FormsLab/Controllers/UploadController.cs 9-29}}

Lines 19 to 30: three checks, each adding a model error. Was a file sent at all? Is it at most one megabyte, the limit on line 9? And does its name end in `.jpg`, or `.png`, from the list on line 10?

{{code 19/FormsLab/Controllers/UploadController.cs 25-40}}

And line 36, a comment, not code: a real app would now save the file somewhere safe, under a name it chooses itself. Never use the visitor’s file name to save a file: it could contain dots and slashes that point outside your folder. This lab only reports what it received, and saves nothing.

### The upload form

{{code 19/FormsLab/Views/Upload/Create.cshtml 12-19}}

The form needs two things. Line 12: `enctype="multipart/form-data"`. Without it, the browser sends only the file’s name, not its contents. That’s one of the most common upload mistakes. And line 15: an input with `type="file"`, `name="photo"`, and `accept`, listing the allowed types. `accept` only tells the browser which files to offer in its file picker. It isn’t a check: anyone can send any file. That’s why the controller checks again.

### Four uploads, tested

| What I chose | The real answer |
| --- | --- |
| nothing | Please choose a photo. |
| recipe.txt (a text file) | Please choose a .jpg or .png file. |
| huge-cake.png (1,200,282 bytes) | Photos can be at most 1 MB. |
| lemon-tart.png (282 bytes) | Received lemon-tart.png: 282 bytes, image/png. |

I tested four uploads, with Playwright choosing the files, as you would with the browse button. With nothing at all, the server asked for a photo. Next, a text file called `recipe.txt`. The `accept` attribute would hide it in a normal file picker, but a program can send it anyway, and so can a determined visitor. The server’s check caught it, and asked for a `.jpg` or `.png` file. A file of 1.2 megabytes was refused too, because it was over the limit.

And a small PNG was received, with its name, its size of 282 bytes, and its type, `image/png`. A file name’s extension can be faked too, so a real app would also check the contents.

### The upload form, in the browser

{{picture 19-060-0 | Two screenshots of “Upload a photo of your cake”. Left, recipe.txt was refused: “Please choose a .jpg or .png file.” Right, a green message: “Received lemon-tart.png: 282 bytes, image/png.”}}

And the upload form in Chromium. On the left, after sending the text file: the red message under the file box. On the right, after the small PNG: the green message with its name, size, and type. Notice that the file box is empty again after each post. Browsers never let a page fill in a file input by itself, for security, so a visitor must choose the file again after a mistake. That’s one more reason to check uploads in a separate, simple form, before asking for anything else.

### Size limits you should know about

| Limit | Default | Where |
| --- | --- | --- |
| Kestrel’s maximum request body | 30,000,000 bytes (about 28.6 MB) | the web server |
| Multipart form body | 128 MB | form options |
| Your own rule | whatever you choose: 1 MB here | your action |

Uploads raise a question that ordinary forms don’t: how big can a request be? There are limits at several levels, and these defaults come from Microsoft’s documentation. Kestrel, the web server, refuses request bodies bigger than 30 million bytes, about 28.6 megabytes, by default. Multipart forms, which carry files, have their own limit, 128 megabytes, but Kestrel’s smaller limit is reached first. And then your own rule, which should be as small as your feature allows: one megabyte for a cake photo. Small limits protect your server’s disk and memory. You can raise the server limits in settings, but only do it for the actions that really need it.

### Where should uploaded files go?

| Where | Why |
| --- | --- |
| **Not in wwwroot, as uploaded** | Anything there can be downloaded by anyone, at once, by its name. |
| **A private folder** | Outside wwwroot, with a name your app generates. An action that checks permissions sends the file. |
| **Storage services** | Cloud storage, which most real apps use. |

And where should uploaded files be saved? FormsLab saves nothing, but here are the options a real app has. Not straight into wwwroot. Everything there can be downloaded by anyone, and some files, like HTML pages or scripts, could even run in other visitors’ browsers. A private folder, outside wwwroot, with file names your app generates, like a random ID. Files are then sent back through an action, which can check who’s asking. Or a storage service, which is what most real apps use.
