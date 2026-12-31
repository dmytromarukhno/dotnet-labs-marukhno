namespace BankAccounts;

class CheckingAccount : BankAccount
{
    private double _overdraftLimit;

    public double OverdraftLimit
    {
        get => _overdraftLimit;
        set => _overdraftLimit = value >= 0
            ? value
            : throw new ArgumentException("Ліміт овердрафту не може бути від'ємним.");
    }

    public CheckingAccount(string owner, double balance, double overdraftLimit)
        : base(owner, balance)
    {
        OverdraftLimit = overdraftLimit;
    }

    // Базова реалізація не викликається: поточний рахунок може мати від'ємний баланс
    public override void Withdraw(double amount)
    {
        CheckAmount(amount);
        double newBalance = Math.Round(Balance - amount, 2);
        if (newBalance < -OverdraftLimit)
        {
            throw new InsufficientFundsException(
                $"Після зняття баланс становитиме {newBalance:F2} грн, "
                + $"а ліміт овердрафту: {OverdraftLimit:F2} грн.");
        }

        Balance = newBalance;
    }

    public override string GetInfo() =>
        $"[Поточний] {base.GetInfo()}, ліміт овердрафту {OverdraftLimit:F2} грн";
}
