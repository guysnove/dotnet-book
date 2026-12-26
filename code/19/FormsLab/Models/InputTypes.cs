using System.ComponentModel.DataAnnotations;

namespace FormsLab.Models;

// Which <input type="…"> does asp-for choose for each kind of property?
public class InputTypes
{
    public string? PlainText { get; set; }
    public int WholeNumber { get; set; }
    public decimal Price { get; set; }
    public double Weight { get; set; }
    public bool Agree { get; set; }
    public DateTime Appointment { get; set; }
    public DateOnly Birthday { get; set; }
    [DataType(DataType.Date)] public DateOnly BirthdayWithDataType { get; set; }
    public TimeOnly PickupTime { get; set; }
    [EmailAddress] public string? Email { get; set; }
    [Phone] public string? Phone { get; set; }
    [Url] public string? Website { get; set; }
    [DataType(DataType.Password)] public string? Password { get; set; }
}
