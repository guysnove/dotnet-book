using Microsoft.AspNetCore.Mvc;
using FormsLab.Models;

namespace FormsLab.Controllers;

[Route("inputs")]
public class InputsController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View(new InputTypes());
}
