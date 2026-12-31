namespace BankAccounts;

class SavingsAccount : BankAccount
{
    private double _minimumBalance;

    public double MinimumBalance
    {
        get => _minimumBalance;
        set => _minimumBalance = value >= 0
            ? value
            : throw new ArgumentException("Мінімальний залишок не може бути від'ємним.");
    }

    public SavingsAccount(string owner, double balance, double minimumBalance)
        : base(owner, balance)
    {
        MinimumBalance = minimumBalance;
        if (balance < minimumBalance)
        {
            throw new ArgumentException(
                "Початковий баланс не може бути меншим за мінімальний залишок.");
        }
    }

    public override void Withdraw(double amount)
    {
        // Округлення прибирає похибку double, щоб зняття рівно до межі було дозволене
        double newBalance = Math.Round(Balance - amount, 2);
        if (newBalance < MinimumBalance)
        {
            throw new InsufficientFundsException(
                $"Після зняття залишиться {newBalance:F2} грн, "
                + $"а мінімальний залишок: {MinimumBalance:F2} грн.");
        }

        base.Withdraw(amount);
    }

    public override string GetInfo() =>
        $"[Ощадний]  {base.GetInfo()}, мінімальний залишок {MinimumBalance:F2} грн";
}
