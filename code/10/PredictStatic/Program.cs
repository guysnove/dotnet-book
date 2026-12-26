// PredictStatic: predict the output before running it.
Ticket a = new Ticket("Ana");
Ticket b = new Ticket("Ben");
Ticket c = new Ticket("Carla");

Console.WriteLine(a);
Console.WriteLine(c);
Console.WriteLine($"Issued: {Ticket.Issued}");

class Ticket
{
    public static int Issued { get; private set; }

    public int Number { get; }
    public string Name { get; }

    public Ticket(string name)
    {
        Issued++;
        Number = 100 + Issued;
        Name = name;
    }

    public override string ToString() => $"Ticket {Number} for {Name}";
}
