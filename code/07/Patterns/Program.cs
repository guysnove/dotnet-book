// Patterns: checking ranges and null with "is".
int score = 105;
Console.WriteLine($"{score} valid? {score is >= 0 and <= 100}");

score = 87;
Console.WriteLine($"{score} valid? {score is >= 0 and <= 100}");

string? nickname = null;
Console.WriteLine($"nickname is null: {nickname is null}");
Console.WriteLine($"nickname is not null: {nickname is not null}");

char c = 'e';
Console.WriteLine($"'{c}' is a vowel: {c is 'a' or 'e' or 'i' or 'o' or 'u'}");
