// Records: small types for data, with value equality built in.
MenuItem a = new MenuItem("Coffee", 2.20m);
MenuItem b = new MenuItem("Coffee", 2.20m);
Console.WriteLine(a);
Console.WriteLine($"a == b? {a == b}");

MenuItem dearer = a with { Price = 2.40m };
Console.WriteLine($"{dearer}  (a is still {a.Price:F2})");

record MenuItem(string Name, decimal Price);
