// ProgressBar: building a string inside a loop.
int done = 7;
int total = 20;

string bar = "";
for (int i = 1; i <= total; i++)
{
    bar += i <= done ? "#" : ".";
}
Console.WriteLine($"[{bar}] {done}/{total} tasks ({done * 100 / total}%)");
