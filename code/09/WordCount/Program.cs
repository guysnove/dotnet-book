// WordCount: Practice B - how often does each word appear?
string text = "the cat sat on the mat and the cat slept";
Dictionary<string, int> counts = new Dictionary<string, int>();

foreach (string word in text.Split(' '))
{
    if (counts.ContainsKey(word))
    {
        counts[word]++;
    }
    else
    {
        counts[word] = 1;
    }
}

foreach (KeyValuePair<string, int> pair in counts.OrderByDescending(p => p.Value))
{
    Console.WriteLine($"{pair.Key,-6} {new string('*', pair.Value)} {pair.Value}");
}
