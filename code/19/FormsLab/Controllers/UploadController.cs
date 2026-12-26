using Microsoft.AspNetCore.Mvc;

namespace FormsLab.Controllers;

// Uploading a file: an IFormFile parameter, and a form with enctype="multipart/form-data".
[Route("upload")]
public class UploadController : Controller
{
    private const long MaxBytes = 1_000_000;                     // 1 MB
    private static readonly string[] Allowed = [".jpg", ".jpeg", ".png"];

    [HttpGet("")]
    public IActionResult Create() => View();

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public IActionResult Create(IFormFile? photo)
    {
        if (photo is null || photo.Length == 0)
        {
            ModelState.AddModelError("photo", "Please choose a photo.");
        }
        else if (photo.Length > MaxBytes)
        {
            ModelState.AddModelError("photo", "Photos can be at most 1 MB.");
        }
        else if (!Allowed.Contains(Path.GetExtension(photo.FileName).ToLowerInvariant()))
        {
            ModelState.AddModelError("photo", "Please choose a .jpg or .png file.");
        }

        if (!ModelState.IsValid)
        {
            return View();
        }
        // A real app would now save it somewhere safe, under a name it chooses itself.
        ViewData["Received"] = $"Received {photo!.FileName}: {photo.Length:N0} bytes, {photo.ContentType}.";
        return View();
    }
}
