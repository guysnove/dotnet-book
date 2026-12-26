using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Models;

// Practice A: changing your name.
public class ProfileInput
{
    [Required(ErrorMessage = "Please tell us what to call you.")]
    [StringLength(60)]
    [Display(Name = "Your name")]
    public string? DisplayName { get; set; }
}

// Practice B: changing your password.
public class ChangePasswordInput
{
    [Required(ErrorMessage = "Please enter your current password.")]
    [DataType(DataType.Password)]
    [Display(Name = "Current password")]
    public string? CurrentPassword { get; set; }

    [Required(ErrorMessage = "Please choose a new password.")]
    [StringLength(100, MinimumLength = 10, ErrorMessage = "Use at least 10 characters.")]
    [DataType(DataType.Password)]
    [Display(Name = "New password")]
    public string? NewPassword { get; set; }

    [Compare(nameof(NewPassword), ErrorMessage = "The two new passwords don't match.")]
    [DataType(DataType.Password)]
    [Display(Name = "New password again")]
    public string? ConfirmNewPassword { get; set; }
}
