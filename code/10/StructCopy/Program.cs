// StructCopy: a struct is a value type, so = copies it.
PointS a = new PointS { X = 1, Y = 2 };
PointS b = a;
b.X = 99;
Console.WriteLine($"struct: a.X = {a.X}, b.X = {b.X}");

PointC c = new PointC { X = 1, Y = 2 };
PointC d = c;
d.X = 99;
Console.WriteLine($"class:  c.X = {c.X}, d.X = {d.X}");

struct PointS
{
    public int X { get; set; }
    public int Y { get; set; }
}

class PointC
{
    public int X { get; set; }
    public int Y { get; set; }
}
