// IndexRanges: counting from the end, and taking slices.
string[] queue = { "Ana", "Ben", "Carla", "Dave", "Eva" };

Console.WriteLine($"First: {queue[0]}   Last: {queue[^1]}   Second to last: {queue[^2]}");
Console.WriteLine($"Positions 1 to 3: {string.Join(", ", queue[1..4])}");
Console.WriteLine($"The first two: {string.Join(", ", queue[..2])}");
Console.WriteLine($"From position 3: {string.Join(", ", queue[3..])}");
