// TimeSplitter: seconds to hours, minutes and seconds (Exercise 2).
Console.Write("Number of seconds: ");
int total = int.Parse(Console.ReadLine() ?? "0");

int hours = total / 3600;
int minutes = total % 3600 / 60;
int seconds = total % 60;

Console.WriteLine($"{total} s = {hours} h {minutes} min {seconds} s");
