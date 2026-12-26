using Microsoft.AspNetCore.Mvc;
using FormsLab.Models;

namespace FormsLab.Controllers;

// Shows exactly what model binding did with a posted form. (No anti-forgery check: a test tool only.)
[Route("bind")]
public class BindController : Controller
{
    [HttpPost("")]
    public IActionResult Show(Order order)
    {
        var lines = new List<string> { "What the form sent:" };
        foreach (var field in Request.Form)
        {
            lines.Add($"  {field.Key} = [{string.Join(", ", field.Value.ToArray())}]");
        }
        lines.Add("What model binding made of it:");
        lines.Add($"  Name={order.Name ?? "null"}, Drink={order.Drink ?? "null"}, Size={order.Size ?? "null"}, " +
                  $"Quantity={order.Quantity}, Extras=[{string.Join(", ", order.Extras)}], Takeaway={order.Takeaway}");
        lines.Add($"ModelState.IsValid: {ModelState.IsValid}");
        foreach (var entry in ModelState.Where(e => e.Value!.Errors.Count > 0))
        {
            foreach (var error in entry.Value!.Errors)
            {
                lines.Add($"  {entry.Key}: {error.ErrorMessage}");
            }
        }
        return Content(string.Join("\n", lines));
    }

    // Nested objects and lists: Customer.Name, Lines[0].Drink, …
    [HttpPost("nested")]
    public IActionResult Nested(BigOrder order)
    {
        var lines = new List<string> { $"Customer: {order.Customer.Name ?? "null"}, phone {order.Customer.Phone ?? "null"}" };
        for (int i = 0; i < order.Lines.Count; i++)
        {
            lines.Add($"Lines[{i}]: {order.Lines[i].Quantity} × {order.Lines[i].Drink ?? "null"}");
        }
        lines.Add($"ModelState.IsValid: {ModelState.IsValid}");
        foreach (var entry in ModelState.Where(e => e.Value!.Errors.Count > 0))
        {
            lines.Add($"  {entry.Key}: {entry.Value!.Errors[0].ErrorMessage}");
        }
        return Content(string.Join("\n", lines));
    }

    // What the visitor typed is kept, even when it can't be converted.
    [HttpPost("attempted")]
    public IActionResult Attempted(Order order)
    {
        var entry = ModelState["Quantity"];
        return Content($"order.Quantity = {order.Quantity}\n" +
                       $"ModelState[\"Quantity\"].AttemptedValue = {entry?.AttemptedValue}\n" +
                       $"Errors: {string.Join("; ", entry?.Errors.Select(e => e.ErrorMessage) ?? [])}");
    }

    // [Bind] lists the only properties binding may fill.
    [HttpPost("account")]
    public IActionResult AccountAll(Account account) =>
        Content($"Without [Bind]: Id={account.Id}, Name={account.Name}, IsAdmin={account.IsAdmin}");

    [HttpPost("account-safe")]
    public IActionResult AccountSafe([Bind("Name")] Account account) =>
        Content($"With [Bind(\"Name\")]: Id={account.Id}, Name={account.Name}, IsAdmin={account.IsAdmin}");

    // Decimals: how is "2.50" or "2,50" read?
    [HttpPost("tip")]
    public IActionResult Tip([FromForm] decimal tip) =>
        Content($"tip = {tip}   valid: {ModelState.IsValid}" +
                (ModelState.IsValid ? "" : $"   ({ModelState["tip"]!.Errors[0].ErrorMessage})"));

    // Everything ModelState knows: one entry per field, valid or not.
    [HttpPost("state")]
    public IActionResult State(Order order)
    {
        var lines = ModelState.OrderBy(e => e.Key).Select(e =>
            $"{e.Key,-10} attempted: {e.Value!.AttemptedValue ?? "(none)",-12} state: {e.Value.ValidationState}");
        return Content(string.Join("\n", lines));
    }
}
