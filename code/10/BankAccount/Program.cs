// BankAccount: Exercise 2 - encapsulation with checks.
BankAccount account = new BankAccount("Ana");
account.Deposit(100m);
account.Withdraw(30m);
Console.WriteLine($"{account.Owner}: balance {account.Balance:F2}, {account.TransactionCount} transactions");

try { account.Withdraw(500m); }
catch (InvalidOperationException ex) { Console.WriteLine($"Refused: {ex.Message}"); }

try { account.Deposit(-5m); }
catch (ArgumentException ex) { Console.WriteLine($"Refused: {ex.Message}"); }

Console.WriteLine($"Balance is still {account.Balance:F2}");

class BankAccount
{
    public string Owner { get; }
    public decimal Balance { get; private set; }
    public int TransactionCount { get; private set; }

    public BankAccount(string owner) { Owner = owner; }

    public void Deposit(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("A deposit must be more than zero.");
        Balance += amount;
        TransactionCount++;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("A withdrawal must be more than zero.");
        if (amount > Balance) throw new InvalidOperationException($"Not enough money: balance is {Balance:F2}.");
        Balance -= amount;
        TransactionCount++;
    }
}
