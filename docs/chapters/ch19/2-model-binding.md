---
chapter: 19
lesson: 2
---

# Model binding

## What model binding does {: data-t="1214" }

### A tool to watch model binding

{{code 19/FormsLab/Controllers/BindController.cs 13-28}}

To see exactly what model binding does, FormsLab has a small test tool: the bind controller. It accepts a posted form, binds it to an Order, and writes out three things. It has no anti-forgery check, so that we can send it forms with curl. It’s a tool for learning, not something for a real site. Lines 13 to 17: first, every field the form really sent, from `Request.Form`. Lines 18 to 20: then what model binding made of it: the Order’s properties.

And lines 21 to 28: whether model state is valid, and every error, with the name of the property it belongs to.

### Test 1: a good order

{{picture 19-029-0 | Test 1: a good order. Real output - .NET SDK 10.0.114 - answered by FormsLab /bind; $ curl -X POST ../bind --data "Name=Ana&Drink=tea&Size=Large&Quantity=2; What the form sent: Name = [Ana]; Drink = [tea]; Size = [large]; Quantity = [2]; Extras = [oat milk, cinnamon]; Takeaway = [true, false]; What model binding made of it: Name=Ana, Drink=tea, Size=large, Quantity=2, Extras=[oat milk, cinnamon], Takeaway=True; ModelState.IsValid: True}}

Test one: a good order, sent with curl, exactly as a browser would send it, including two extras, and the take away checkbox ticked: true, then the hidden false. Here’s the real answer. What the form sent: every field, with its values. Extras has two values, oat milk and cinnamon. Take away has two: true and false. The plus sign in oat plus milk was decoded into a space. What model binding made of it: Name Ana, Drink tea, Size large. Quantity two: the text two became the int two. Extras: a list with both values.

And Take away: true. When a field arrives twice, a single bool takes the first value. That’s why the checkbox trick works. `ModelState` is valid: no errors.

### Test 2: a bad order

{{picture 19-030-0 | Test 2: a bad order. Real output - .NET SDK 10.0.114 - answered by FormsLab /bind; $ curl -X POST ../bind --data "Quantity=abc&Drink=beer&Email=nope"; What the form sent: Quantity = [abc]; Drink = [beer]; Email = [nope]; What model binding made of it: Name=null, Drink=beer, Size=null, Quantity=1, Extras=[], Takeaway=False; ModelState.IsValid: False; Name: Please tell us your name. Size: Please choose a size. Drink: Please choose a drink from the list. Email: That doesn't look like an email address. … The picture shows more.}}

Test two: a bad order. Quantity abc, Drink beer, and Email nope. No name, and no size. Model binding did its best. Drink became beer: binding doesn’t judge values, it just copies them. Quantity stayed at one, its default, because abc can’t become a number. Name and Size are null: nothing was sent. Then validation found five problems, each with the property’s name, and our messages. Name: please tell us your name. Size: please choose a size. Drink: please choose a drink from the list, from allowed values. Email: that doesn’t look like an email address.

And Quantity: the value abc is not valid for Quantity. That one isn’t from our rules. It’s from model binding itself, when it couldn’t convert the text. Remember Chapter 17, where abc silently became zero? That still happens to the value, but now model state records the problem, so your action can’t miss it, as long as it checks `ModelState.IsValid`.

### Test 3: nothing at all

{{picture 19-031-0 | Test 3: nothing at all. Real output - .NET SDK 10.0.114 - answered by FormsLab /bind; $ curl -X POST ../bind --data ""; What the form sent: What model binding made of it: Name=null, Drink=beer, Size=null, Quantity=1, Extras=[], Takeaway=False; ModelState.IsValid: False; Name: Please tell us your name. Size: Please choose a size. Drink: Please choose a drink. Drink: Please choose a drink from the list.}}

Test three: an empty form. No fields at all. Model binding still created an Order, with its defaults: quantity one, no extras, take away false. Validation found the missing name and size, and Drink got two messages: please choose a drink, from required, and please choose a drink from the list, from allowed values. Allowed values doesn’t accept null either. So a missing drink produces two errors. That’s a small detail worth knowing when you combine rules.

### A rule about two fields: IValidatableObject

{{code 19/FormsLab/Models/Order.cs 37-46}}

Some rules involve more than one field, so they can’t be an attribute on a single property. For example, at Sunny Café, hot chocolate doesn’t come with an extra shot of coffee. For rules like that, the model implements an interface called `IValidatableObject`, with one method: Validate. Line 40: if the drink is chocolate, and the extras contain extra shot. Lines 42 and 43: yield return a validation result, with a message, and the name of the property it belongs to, Extras, so the message can appear next to the extras checkboxes. Yield return lets the method give back several problems, one at a time, if there are several.

One detail from the documentation: Validate only runs when all the attributes have passed. So a visitor first sees the simple messages, like a missing name, and then the cross-field ones. And this rule exists only on the server: there’s no browser version.

### Test 4: chocolate with an extra shot

{{picture 19-033-0 | Test 4: chocolate with an extra shot. Real output - .NET SDK 10.0.114 - answered by FormsLab /bind; $ curl -X POST ../bind --data "Name=Ana&Drink=chocolate&Size=smaLl; &Extras=extra+shot&Extras=cinnamon"; What the form sent: Name = [Ana]; Drink = [chocolate]; Size = [small]; Extras = [extra shot, cinnamon]; What model binding made of it: Name=Ana, Drink=chocolate, Size=small, Quantity=1, Extras=[extra shot, cinnamon], Takeaway=False; ModelState.IsValid: False; Extras: Hot chocolate doesn't come with an extra shot.}}

Test four: a complete, correct order, except that it’s hot chocolate with an extra shot. Every attribute passed, so Validate ran, and found the problem: Extras, hot chocolate doesn’t come with an extra shot. `ModelState` is not valid. The message is attached to Extras, exactly as the code asked.

### Model binding rules, from the tests

{{picture 19-034-0 | Model binding rules, from the tests. The form sends... a field with the property's name; nothing for a property; text that can't be converted; the same name several times; names in any case: name, NAME; a value that breaks no conversion; The property gets... its value, converted to the property's type; its default: null, 0, false, or the value you set; its default, plus an error in ModelState; a list gets all values; a single value gets the first the same property (case doesn't matter); copied, even if silly: Drink = beer}}

Here’s what those three tests teach, as rules. A field with the property’s name gives the property its value, converted to the right type. If nothing is sent, the property keeps its default. If the text can’t be converted, the property keeps its default, and model state records an error. A repeated name fills a list with every value, or a single property with the first. Names are matched without caring about capital letters. And binding never judges a value: that’s validation’s job. Which is why validation attributes, and checking model state, are not optional.

## Bigger forms {: data-t="1584" }

### A bigger order: nested objects and lists

{{code 19/FormsLab/Models/Nested.cs 6-22}}

Real forms are often bigger than one flat class. FormsLab has a bigger order: a Customer object, with a name and a phone, and a list of order lines, each with a drink and a quantity. Can model binding fill objects inside objects, and lists of objects? Yes, if the fields are named the right way. Lines 6 to 10: `BigOrder` has a Customer, and a list of Lines. Lines 12 to 16: Customer. Lines 18 to 22: `OrderLine`, with a range rule on the quantity, without an error message, on purpose, so you can see the default.

### Test 5: dots and square brackets

{{picture 19-036-0 | Test 5: dots and square brackets. Real output - .NET SDK 10.0.114 - answered by FormsLab /bind/nested; $ curl -X POST ../bind/nested --data "Customer.Name=Ana&Customer .Phone=0123; &Lines[0].Drink=tea&Lines[0].Quantity=2&Lines[1]; Customer: Ana, phone 0123; Lines[0]: 2 x tea; Lines[1]: 11 x coffee; ModelState.IsValid: False; Lines[1].Quantity: The field Quantity must be between 1 and 10.}}

Here’s the naming pattern. A dot goes inside an object: `Customer.Name`. Square brackets with a number pick an item in a list: Lines, opening bracket, zero, close bracket, `.Drink`. I sent two lines: two teas, and 11 coffees. The real result: customer Ana, phone 0123. Lines 0: two times tea. Lines 1: 11 times coffee. Model binding built the whole structure. And validation checked every level: Lines, one, `.Quantity`, the field Quantity must be between one and ten.

The error’s name tells you exactly which line is wrong. `asp-for` writes these names for you when you use it inside a for loop, with an index, like `asp-for="Lines[i].Drink"`.

### Test 6: what the visitor typed is kept

{{picture 19-037-0 | Test 6: what the visitor typed is kept. Real output .NET SDK 10.0.114 - answered by FormsLab /bind/attempted; $ curl -X POST ../bind/attempted --data "Quantity=abc"; order.Quantity = 1; ModelState["Quantity"].AttemptedValue = abc; Errors: The value 'abc' is not valid for Quantity.}}

One more detail about failed conversions. When abc can’t become a number, the property keeps its default, one. But model state also keeps what the visitor actually typed, called the attempted value: abc. Why does that matter? When the form is shown again, `asp-for` uses the attempted value, not the property’s value. So the visitor sees their own typing, abc, next to the message, rather than a mysterious one. It’s one more way the form respects what the visitor did.

### Everything ModelState knows

{{picture 19-038-0 | Everything ModelState knows. Real output - .NET SDK 10.0.114 - answered by FormsLab /bind/state; $ curl -X POST ../bind/state --data; Drink attempted: tea state: Valid; Extras attempted: cinnamon state: Valid; Name attempted: Ana state: Valid; Quantity attempted: abc state: Invalid; Size attempted: (none) state: Invalid}}

Model state is more than a list of errors. It has an entry for every field that was bound, with what was attempted, and whether it’s valid. Here’s the real list for a small order with a bad quantity. Drink, Extras, and Name: valid. Quantity: attempted abc, invalid. And Size: nothing was attempted, and it’s invalid, because it’s required. Is valid is true only when every entry is valid. That’s all `ModelState.IsValid` checks.

### Looking inside ModelState yourself

{{picture 19-039-0 | Looking inside ModelState yourself. Put a breakpoint on 'if in the POST action; Run with the debugger (F5 in VS Code, Chapter 10); Send the form, then look at ModelState in the Variables panel; Open an entry: AttemptedValue, Errors, ValidationState; Or write the errors to the log, as the bind tool does}}

You won’t have a bind tool in every project, so here’s how to look inside model state yourself, with the debugger from Chapter 10. Put a breakpoint on the line that checks `ModelState.IsValid`, in your POST action. Start the app with the debugger, F5 in VS Code. Send the form. When the breakpoint stops, find model state in the variables panel. Open an entry, like Title. You’ll see the same things the bind tool printed: the attempted value, the errors, and the validation state. Or, if a problem only happens on a server, write the errors to the log, with the logger from Chapter 16. Either way, you’re no longer guessing why a form won’t save: `ModelState` tells you.

### Spaces count as nothing

{{picture 19-040-0 | Spaces count as nothing. Real output - .NET SDK 10.0.114 - answered by FormsLab /bind; $ curl -X POST ../bind --data; What the form sent: Name = [ ]; Drink = [tea]; Size = [small]; What model binding made of it: Name=null, Drink=beer, Size=null, Quantity=1, Extras=[], Takeaway=False; ModelState.IsValid: False; Name: Please tell us your name.}}

And one last binding detail. I sent a name of three spaces, written as plus signs, which is how forms encode spaces. The form sent three spaces. But model binding turned them into null: by default, it converts empty, and whitespace-only, text into null. So required said: please tell us your name. That’s why TaskFlow’s title of two spaces was refused too. If you ever need to keep spaces, there’s a setting for it, but for almost every form, this is exactly what you want.

### Test 7: a decimal, two ways

{{picture 19-041-0 | Test 7: a decimal, two ways. Real output - .NET SDK 10.0.114 - answered by FormsLab /bind/tip; $ curl -X POST ../bind/tip --data "tip=2.50"; tip = 2.50 True; $ curl -X POST ../bind/tip --data "tip=2,50"; tip = 250 valid: True}}

And a test that surprised me. The tip action takes a decimal, like a tip in euros. First, 2.50, with a dot. 2.50, valid. Good. Then two comma five oh, with a comma, which is how most of Europe writes two euros 50. The result: 250. Valid. No error at all. The server read the comma as a thousands separator, and quietly multiplied the tip by a hundred. This happened because this server reads numbers in a neutral, invariant format, where the comma groups thousands.

A server set to a French or German culture would read it differently. Either way, the lesson is serious: free text for numbers is risky. Use input type number, which always sends a dot, whatever the visitor’s language. `asp-for` writes it for int properties, like Quantity, with the `__Invariant` field you saw. But, as the next test shows, not for decimals: there, write `type="number"` yourself. And add a range rule, which would have caught 250.

### Which <input type> does asp-for choose?

{{picture 19-042-0 | Which <input type> does asp-for choose? Property; string; int; decimal double; bool; DateTime DateOnly DateOnly + [DataType(Date)] TimeOnly [EmailAddress] [Phone]; [Url]; [DataType(Password)]; type= text number text; text checkbox datetime-local text; date; text; email; tel; url; password; Value for a new object; (empty); 0.00; true 0001-01-01T00:00:00.000 01/01/0001 0001-01-01 00:00 (empty) (empty) (empty); (empty)}}

That made me curious: which input type does `asp-for` choose, for each kind of property? FormsLab has a page, `/inputs`, with one property of each kind. Here’s the real HTML, summed up. String: text. Int: number. Good. But decimal and double: text, not number, with a browser rule saying it must be a number. That’s why the tip test mattered. For money, write type number yourself, with a step, like `step="0.01"`. Bool: checkbox. Date time: `DateTime` local, a date and time picker. Date only: text, with the value written month first, the surprise you’ll meet in TaskFlow. With `DataType` date: a proper date input, year first. Time only: text as well.

And the attributes choose types too: `EmailAddress` gives email, phone gives tel, URL gives url, and data type password gives password, which also never writes the value back into the page, for safety. Keep this table. When a field doesn’t behave as you expect, check its type first.
