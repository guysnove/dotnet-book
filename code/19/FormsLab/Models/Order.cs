using System.ComponentModel.DataAnnotations;

namespace FormsLab.Models;

// Sunny Café's order form, as a model with validation rules.
public class Order : IValidatableObject
{
    [Required(ErrorMessage = "Please tell us your name.")]
    [StringLength(40, ErrorMessage = "Names can be at most 40 characters.")]
    [Display(Name = "Your name")]
    public string? Name { get; set; }

    [EmailAddress(ErrorMessage = "That doesn't look like an email address.")]
    [Display(Name = "Email (optional)")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Please choose a drink.")]
    [AllowedValues("coffee", "tea", "chocolate", ErrorMessage = "Please choose a drink from the list.")]
    public string? Drink { get; set; }

    [Required(ErrorMessage = "Please choose a size.")]
    public string? Size { get; set; }

    [Range(1, 10, ErrorMessage = "You can order between 1 and 10.")]
    public int Quantity { get; set; } = 1;

    // Several checkboxes with the same name arrive as a list.
    public List<string> Extras { get; set; } = new();

    [Display(Name = "Take away")]
    public bool Takeaway { get; set; }

    [Display(Name = "Notes for the barista")]
    [StringLength(200, ErrorMessage = "Notes can be at most 200 characters.")]
    public string? Notes { get; set; }

    // A rule that involves two fields at once: checked after the attributes pass.
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Drink == "chocolate" && Extras.Contains("extra shot"))
        {
            yield return new ValidationResult("Hot chocolate doesn't come with an extra shot.",
                                              [nameof(Extras)]);
        }
    }
}
