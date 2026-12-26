// LoopSpeed: how fast is a loop?
var timer = System.Diagnostics.Stopwatch.StartNew();
long sum = 0;
for (int i = 0; i < 100_000_000; i++)
{
    sum += i;
}
timer.Stop();
Console.WriteLine($"Added 100 million numbers: {sum}");
Console.WriteLine($"Time: {timer.ElapsedMilliseconds} ms");
