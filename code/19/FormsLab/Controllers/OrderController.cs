using Microsoft.AspNetCore.Mvc;
using FormsLab.Models;

namespace FormsLab.Controllers;

[Route("order")]
public class OrderController : Controller
{
    // GET /order  the empty form
    [HttpGet("")]
    public IActionResult Create()
    {
        return View(new Order());
    }

    // POST /order  model binding fills one Order from the form's fields
    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Order order)
    {
        if (!ModelState.IsValid)
        {
            return View(order);   // show the form again, with the values and the messages
        }
        string extras = order.Extras.Count == 0 ? "no extras" : string.Join(", ", order.Extras);
        TempData["Summary"] = $"{order.Quantity} × {order.Size} {order.Drink} ({extras}), " +
                              $"{(order.Takeaway ? "to take away" : "to drink here")}, for {order.Name}.";
        return RedirectToAction(nameof(Thanks));
    }

    // GET /order/thanks
    [HttpGet("thanks")]
    public IActionResult Thanks()
    {
        return View();
    }
}
