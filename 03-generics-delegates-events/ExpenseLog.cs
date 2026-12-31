namespace ExpenseTracker;

class ExpenseLog<T> where T : IHasAmount
{
    private readonly List<T> _items = new();
    private readonly decimal _budget;
    private Func<T, string>? _grouping; // null: групування не задано

    public event EventHandler<BudgetExceededEventArgs<T>>? BudgetExceeded;

    public ExpenseLog(decimal budget)
    {
        _budget = budget;
    }

    public void SetGrouping(Func<T, string>? grouping) => _grouping = grouping;

    public void Add(T item)
    {
        _items.Add(item);

        decimal total = GetTotal();
        if (total > _budget)
        {
            OnBudgetExceeded(new BudgetExceededEventArgs<T>(item, total, _budget));
        }
    }

    public decimal GetTotal()
    {
        decimal total = 0;
        foreach (T item in _items)
        {
            total += item.Amount;
        }
        return total;
    }

    // Назва групи -> сума. Без групування всі записи потрапляють у рядок «Усього»
    public Dictionary<string, decimal> GetReport()
    {
        Dictionary<string, decimal> report = new();
        foreach (T item in _items)
        {
            string group = _grouping?.Invoke(item) ?? "Усього";
            report[group] = report.GetValueOrDefault(group) + item.Amount;
        }
        return report;
    }

    public void ForEach(Action<T> action)
    {
        foreach (T item in _items)
        {
            action(item);
        }
    }

    protected virtual void OnBudgetExceeded(BudgetExceededEventArgs<T> e) =>
        BudgetExceeded?.Invoke(this, e);
}
