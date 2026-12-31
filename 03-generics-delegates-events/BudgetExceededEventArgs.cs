namespace ExpenseTracker;

class BudgetExceededEventArgs<T> : EventArgs
{
    public T Item { get; }
    public decimal Total { get; }
    public decimal Budget { get; }

    public BudgetExceededEventArgs(T item, decimal total, decimal budget)
    {
        Item = item;
        Total = total;
        Budget = budget;
    }
}
