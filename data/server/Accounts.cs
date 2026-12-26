using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

// TaskFlow's account classes, as in the lessons, but the users are kept in a list.
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public bool IsAdmin { get; set; }
    public int FailedSignIns { get; set; }
    public DateTimeOffset? LockedUntil { get; set; }
}

public enum SignInCheck { Success, Failed, LockedOut }

public class Users : List<User>
{
    public User? ByEmail(string? email) => Find(u => u.Email.Equals(email?.Trim(), StringComparison.OrdinalIgnoreCase));
}

public interface ICurrentUser
{
    bool IsSignedIn { get; }
    int Id { get; }          // throws if nobody is signed in
}

// The id comes from the sign-in cookie, never from the form.
public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;
    public bool IsSignedIn => Principal?.Identity?.IsAuthenticated == true;
    public int Id => int.TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out int id) ? id : throw new InvalidOperationException("No user is signed in.");
}

// A clock that you can turn forward.
public class TestClock : TimeProvider
{
    public DateTimeOffset Now { get; set; } = new(2026, 11, 8, 9, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => Now;
}

public class SignInInput
{
    [Required] public string? Email { get; set; }
    [Required] public string? Password { get; set; }
}

public class ProfileInput
{
    [Required(ErrorMessage = "Please type your name.")]
    [StringLength(40, MinimumLength = 2, ErrorMessage = "A name needs 2 to 40 characters.")]
    public string? DisplayName { get; set; }
}

public class ChangePasswordInput
{
    [Required] public string? CurrentPassword { get; set; }
    [Required]
    [StringLength(100, MinimumLength = 10, ErrorMessage = "Use at least 10 characters.")]
    public string? NewPassword { get; set; }
    [Compare(nameof(NewPassword), ErrorMessage = "The two passwords don't match.")]
    public string? NewPasswordAgain { get; set; }
}
