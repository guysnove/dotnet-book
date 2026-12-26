// ObjectBase: every class quietly inherits from object.
Plain p = new Plain();
Named n = new Named();

Console.WriteLine(p.ToString());
Console.WriteLine(n.ToString());
Console.WriteLine(p.GetType().Name);
Console.WriteLine($"Is p an object? {p is object}");

class Plain
{
}

class Named
{
    public override string ToString() => "I chose my own ToString";
}
