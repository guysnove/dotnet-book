// CharsLoop: foreach visits every character of a string.
string word = "Sunny Cafe";
int vowels = 0;

foreach (char c in word)
{
    if ("aeiouAEIOU".Contains(c))
    {
        vowels++;
    }
}
Console.WriteLine($"\"{word}\" has {word.Length} characters and {vowels} vowels.");

for (int i = word.Length - 1; i >= 0; i--)
{
    Console.Write(word[i]);
}
Console.WriteLine();
