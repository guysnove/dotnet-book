namespace CafeMvc.Models;

public class MenuItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Size { get; set; } = "";
    public decimal Price { get; set; }
    public bool Vegetarian { get; set; }
}
