// Calculator: Practice B.
Console.Write("First number: ");
double a = double.Parse(Console.ReadLine() ?? "0");
Console.Write("Operator (+ - * /): ");
string op = (Console.ReadLine() ?? "").Trim();
Console.Write("Second number: ");
double b = double.Parse(Console.ReadLine() ?? "0");

if (op == "/" && b == 0)
{
    Console.WriteLine("You can't divide by zero.");
    return;
}

string result = op switch
{
    "+" => $"{a + b}",
    "-" => $"{a - b}",
    "*" => $"{a * b}",
    "/" => $"{a / b:F4}",
    _ => "unknown operator"
};

Console.WriteLine($"{a} {op} {b} = {result}");
