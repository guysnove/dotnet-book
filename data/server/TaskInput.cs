using System.ComponentModel.DataAnnotations;

// What the add and edit forms send: only the fields that a visitor may change.
public class TaskInput
{
    [Required(ErrorMessage = "Please give the task a title.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "A title needs 3 to 80 characters.")]
    public string? Title { get; set; }

    [Required]
    [AllowedValues("High", "Medium", "Low", ErrorMessage = "Please choose High, Medium or Low.")]
    public string Priority { get; set; } = "Medium";

    [DataType(DataType.Date)]
    public DateOnly? Due { get; set; }

    [StringLength(500, ErrorMessage = "Notes can be at most 500 characters.")]
    public string? Notes { get; set; }

    public static TaskInput From(TaskItem task) => new()
    {
        Title = task.Title, Priority = task.Priority, Due = task.Due, Notes = task.Notes,
    };
}
