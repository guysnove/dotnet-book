// Chars: a char is a number underneath.
char letter = 'A';
int code = letter;
Console.WriteLine($"'{letter}' is stored as {code}");

char next = (char)(letter + 1);
Console.WriteLine($"The next letter is '{next}'");

string word = "Hi";
Console.WriteLine($"The first char of \"{word}\" is '{word[0]}'");
Console.WriteLine($"Is '7' a digit? {char.IsDigit('7')}");
