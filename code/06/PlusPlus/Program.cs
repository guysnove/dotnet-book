// PlusPlus: x++ and ++x differ only when used inside an expression.
int a = 5;
int b = a++;
Console.WriteLine($"a = {a}, b = {b}");

int c = 5;
int d = ++c;
Console.WriteLine($"c = {c}, d = {d}");
