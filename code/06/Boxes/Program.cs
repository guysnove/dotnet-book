// Boxes: declaring, assigning and changing variables.
int cups = 3;
Console.WriteLine($"Cups: {cups}");

cups = 5;
Console.WriteLine($"Cups now: {cups}");

cups = cups + 1;
Console.WriteLine($"After one more: {cups}");

int moreCups = cups;
cups = 0;
Console.WriteLine($"cups = {cups}, moreCups = {moreCups}");
