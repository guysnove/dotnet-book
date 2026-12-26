using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Models;

// Independent practice B: a custom validation attribute.
// Refuses text with no small letters at all, like "CALL SUPPLIER NOW".
public class NoShoutingAttribute : ValidationAttribute
{
    public NoShoutingAttribute()
        : base("Please don't write the whole {0} in capital letters.") { }

    public override bool IsValid(object? value)
    {
        if (value is not string text || string.IsNullOrWhiteSpace(text))
        {
            return true;   // empty is [Required]'s job, not ours
        }
        bool hasLetters = text.Any(char.IsLetter);
        bool hasSmallLetters = text.Any(char.IsLower);
        return !hasLetters || hasSmallLetters;
    }
}
