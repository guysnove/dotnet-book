// Payments: an abstract base class, and checking an object's real type.
List<Payment> payments = new List<Payment>
{
    new CashPayment(20.00m, 25.00m),
    new CardPayment(14.10m, "4321")
};

foreach (Payment p in payments)
{
    Console.WriteLine(p.Describe());
    if (p is CashPayment cash)
    {
        Console.WriteLine($"  Give change: {cash.Change:F2}");
    }
}

abstract class Payment
{
    public decimal Amount { get; }
    protected Payment(decimal amount) { Amount = amount; }
    public abstract string Describe();
}

class CashPayment : Payment
{
    public decimal Given { get; }
    public decimal Change => Given - Amount;
    public CashPayment(decimal amount, decimal given) : base(amount) { Given = given; }
    public override string Describe() => $"Cash {Amount:F2} (given {Given:F2})";
}

class CardPayment : Payment
{
    public string LastFour { get; }
    public CardPayment(decimal amount, string lastFour) : base(amount) { LastFour = lastFour; }
    public override string Describe() => $"Card {Amount:F2} (card ending {LastFour})";
}
