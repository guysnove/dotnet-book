using System.ComponentModel.DataAnnotations;

namespace FormsLab.Models;

// Independent practice A: Sunny Café's contact form.
public class ContactMessage
{
    [Required(ErrorMessage = "Please tell us your name.")]
    [StringLength(40)]
    public string? Name { get; set; }

    [Required(ErrorMessage = "We need an email address to reply to.")]
    [EmailAddress(ErrorMessage = "That doesn't look like an email address.")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Please choose a topic.")]
    [AllowedValues("bookings", "allergies", "other", ErrorMessage = "Please choose a topic from the list.")]
    public string? Topic { get; set; }

    [Required(ErrorMessage = "Please write a message.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Messages need 10 to 1000 characters.")]
    public string? Message { get; set; }

    // Must be ticked. Checked in the controller: a [Range] rule on a bool
    // blocked the form in the browser even when it was ticked (tested).
    [Display(Name = "You may reply to me by email")]
    public bool Consent { get; set; }
}
