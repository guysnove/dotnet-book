namespace MvcBasics.Models;

// A model: plain C# data that the controller hands to the view.
public class Greeting
{
    public string Name { get; set; } = "";
    public int Times { get; set; } = 1;
}
