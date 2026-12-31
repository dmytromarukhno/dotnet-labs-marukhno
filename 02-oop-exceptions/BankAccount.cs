namespace BankAccounts;

abstract class BankAccount : IComparable<BankAccount>
{
    private string _owner = "";

    public string Owner
    {
        get => _owner;
        set => _owner = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Ім'я власника не може бути порожнім.")
            : value.Trim();
    }

    public double Balance { get; protected set; }

    protected BankAccount(string owner, double balance)
    {
        if (balance < 0)
        {
            throw new ArgumentException("Початковий баланс не може бути від'ємним.");
        }

        Owner = owner;
        Balance = balance;
    }

    public void Deposit(double amount)
    {
        CheckAmount(amount);
        Balance = Math.Round(Balance + amount, 2);
    }

    // Базова реалізація забороняє зняти більше, ніж є на рахунку
    public virtual void Withdraw(double amount)
    {
        CheckAmount(amount);
        if (amount > Balance)
        {
            throw new InsufficientFundsException(
                $"Недостатньо коштів: на рахунку {Balance:F2} грн, запитано {amount:F2} грн.");
        }

        Balance = Math.Round(Balance - amount, 2);
    }

    public virtual string GetInfo() => $"{Owner}: баланс {Balance:F2} грн";

    // Природний порядок рахунків: від найменшого балансу до найбільшого
    public int CompareTo(BankAccount? other) =>
        other is null ? 1 : Balance.CompareTo(other.Balance);

    protected static void CheckAmount(double amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Сума операції має бути більшою за нуль.");
        }
    }
}
