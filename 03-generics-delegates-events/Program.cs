using System.Globalization;
using System.Text;

namespace ExpenseTracker;

class Program
{
    const decimal Budget = 2000;
    const decimal MaxAmount = 1_000_000;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        ExpenseLog<Expense> log = new(Budget);
        List<Expense> overBudget = new();

        // Підписник 1: іменований метод, підписник 2: лямбда-вираз
        log.BudgetExceeded += PrintBudgetWarning;
        log.BudgetExceeded += (sender, e) => overBudget.Add(e.Item);

        log.Add(new Expense("Їжа", "АТБ", 400, new DateTime(2026, 11, 12)));
        log.Add(new Expense("Транспорт", "Укрзалізниця", 600, new DateTime(2026, 11, 20)));
        log.Add(new Expense("Їжа", "Сільпо", 500, new DateTime(2026, 12, 5)));

        bool isRunning = true;
        while (isRunning)
        {
            Console.WriteLine($"\n=== Облік витрат (бюджет: {Budget:0.##} грн) ===");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("1. Додати витрату");
            Console.WriteLine("2. Показати всі витрати");
            Console.WriteLine("3. Показати звіт за поточним групуванням");
            Console.WriteLine("4. Обрати групування");
            Console.WriteLine("5. Показати покупки понад бюджет");
            int choice = ReadInt("Ваш вибір: ", 0, 5);

            isRunning = choice switch
            {
                1 => HandleAdd(log),
                2 => HandleShowAll(log),
                3 => HandleShowReport(log),
                4 => HandleChooseGrouping(log),
                5 => HandleShowOverBudget(overBudget),
                _ => false
            };
        }

        Console.WriteLine("Роботу завершено.");
    }

    static void PrintBudgetWarning(object? sender, BudgetExceededEventArgs<Expense> e)
    {
        Console.WriteLine($"Увага! Витрачено {e.Total:0.##} грн із бюджету {e.Budget:0.##} грн");
    }

    static bool HandleAdd(ExpenseLog<Expense> log)
    {
        string category = ReadNonEmpty("Категорія: ");
        string shop = ReadNonEmpty("Магазин: ");
        decimal amount = ReadAmount("Сума, грн: ");

        log.Add(new Expense(category, shop, amount, DateTime.Now));
        Console.WriteLine("Витрату додано.");
        return true;
    }

    static bool HandleShowAll(ExpenseLog<Expense> log)
    {
        Console.WriteLine("\n--- Усі витрати ---");
        log.ForEach(e => Console.WriteLine(Format(e)));
        Console.WriteLine($"Загальна сума: {log.GetTotal():0.##} грн");
        return true;
    }

    static bool HandleShowReport(ExpenseLog<Expense> log)
    {
        Console.WriteLine("\n--- Звіт ---");
        foreach ((string group, decimal sum) in log.GetReport())
        {
            Console.WriteLine($"{group}: {sum:0.##} грн");
        }
        return true;
    }

    static bool HandleChooseGrouping(ExpenseLog<Expense> log)
    {
        Console.WriteLine(
            "0 - без групування, 1 - за категорією, 2 - за магазином, 3 - за місяцем");
        Func<Expense, string>? grouping = ReadInt("Групування: ", 0, 3) switch
        {
            1 => e => e.Category,
            2 => e => e.Shop,
            3 => e => e.Date.ToString("yyyy-MM"),
            _ => null
        };

        log.SetGrouping(grouping);
        Console.WriteLine("Групування змінено.");
        return true;
    }

    static bool HandleShowOverBudget(List<Expense> overBudget)
    {
        Console.WriteLine("\n--- Покупки понад бюджет ---");
        if (overBudget.Count == 0)
        {
            Console.WriteLine("Таких покупок немає.");
            return true;
        }

        overBudget.ForEach(e => Console.WriteLine(Format(e)));
        return true;
    }

    static string Format(Expense e) =>
        $"{e.Date:dd.MM.yyyy} | {e.Category} | {e.Shop} | {e.Amount:0.##} грн";

    static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? throw new EndOfStreamException("Введення завершено.");
    }

    static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            string input = ReadLine(prompt).Trim();
            if (input != "")
            {
                return input;
            }
            Console.WriteLine("Значення не може бути порожнім.");
        }
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            if (int.TryParse(ReadLine(prompt), out int value) && value >= min && value <= max)
            {
                return value;
            }
            Console.WriteLine($"Некоректне значення. Введіть ціле число від {min} до {max}.");
        }
    }

    // Приймає і кому, і крапку як десятковий роздільник, не більше двох знаків після нього
    static decimal ReadAmount(string prompt)
    {
        while (true)
        {
            string input = ReadLine(prompt).Replace(',', '.');
            bool isNumber = decimal.TryParse(
                input, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal value);
            if (isNumber && value > 0 && value <= MaxAmount && decimal.Round(value, 2) == value)
            {
                return value;
            }
            Console.WriteLine(
                $"Некоректне значення. Введіть суму від 0,01 до {MaxAmount:0} грн.");
        }
    }
}
