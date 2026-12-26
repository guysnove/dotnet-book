using Microsoft.AspNetCore.Mvc;
using FormsLab.Models;

namespace FormsLab.Controllers;

[Route("contact")]
public class ContactController : Controller
{
    [HttpGet("")]
    public IActionResult Create() => View(new ContactMessage());

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    // Careful: don't call this parameter "message". The form has a field called Message,
    // and model binding would then treat that field as the whole object. (Tested: every field came back empty.)
    public IActionResult Create(ContactMessage contact)
    {
        if (!contact.Consent)
        {
            ModelState.AddModelError(nameof(contact.Consent), "Please agree, so that we can reply.");
        }
        if (!ModelState.IsValid)
        {
            return View(contact);
        }
        TempData["Sent"] = $"Thanks, {contact.Name}. We'll reply to {contact.Email}.";
        return RedirectToAction(nameof(Sent));
    }

    [HttpGet("sent")]
    public IActionResult Sent() => View();
}
