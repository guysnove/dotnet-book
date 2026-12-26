Console.WriteLine("Start");
Console.WriteLine(Double(Add(2, 3)));
Say("Middle");
Console.WriteLine(Add(Double(1), Double(2)));
Console.WriteLine("End");

static int Add(int a, int b) => a + b;
static int Double(int n) => n * 2;
static void Say(string text) => Console.WriteLine($"[{text}]");
