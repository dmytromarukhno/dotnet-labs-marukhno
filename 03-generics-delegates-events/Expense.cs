namespace ExpenseTracker;

class Expense : IHasAmount
{
    public string Category { get; }
    public string Shop { get; }
    public decimal Amount { get; }
    public DateTime Date { get; }

    public Expense(string category, string shop, decimal amount, DateTime date)
    {
        Category = category;
        Shop = shop;
        Amount = amount;
        Date = date;
    }
}
