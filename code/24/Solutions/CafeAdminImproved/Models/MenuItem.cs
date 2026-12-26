using System.ComponentModel.DataAnnotations;

namespace CafeAdmin.Models;

// One item on the café's menu. Prices in cents, as in Chapter 22.
public class MenuItem
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = "";

    [Required, StringLength(20)]
    public string Category { get; set; } = "";

    [Display(Name = "Price (cents)")]
    [Range(1, 100000)]
    public int PriceCents { get; set; }

    // Practice B: the price for people, e.g. 220 cents -> "2.20".
    public string PriceText => (PriceCents / 100m).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);

    // Only staff should change this: whether the item is on today's menu.
    public bool Available { get; set; } = true;
}
