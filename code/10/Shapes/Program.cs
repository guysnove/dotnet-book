// Shapes: Practice A - an interface with two implementations.
List<IShape> shapes = new List<IShape> { new Rectangle(4, 2.5), new Circle(1), new Rectangle(3, 3) };

foreach (IShape s in shapes)
{
    Console.WriteLine($"{s.Name,-10} area {s.Area(),7:F2}");
}
Console.WriteLine($"Total area: {shapes.Sum(s => s.Area()):F2}");

interface IShape
{
    string Name { get; }
    double Area();
}

class Rectangle : IShape
{
    public double Width { get; }
    public double Height { get; }
    public Rectangle(double width, double height) { Width = width; Height = height; }
    public string Name => Width == Height ? "Square" : "Rectangle";
    public double Area() => Width * Height;
}

class Circle : IShape
{
    public double Radius { get; }
    public Circle(double radius) { Radius = radius; }
    public string Name => "Circle";
    public double Area() => Math.PI * Radius * Radius;
}
