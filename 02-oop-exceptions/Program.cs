using System.Globalization;
using System.Text;

namespace BankAccounts;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        List<BankAccount> accounts = new()
        {
            new SavingsAccount("Олена Коваль", 5000, 1000),
            new CheckingAccount("Андрій Мельник", 1500, 2000),
            new SavingsAccount("Ірина Бондар", 12000, 3000),
            new CheckingAccount("Тарас Шевчук", 800, 500)
        };

        bool isRunning = true;
        while (isRunning)
        {
            Console.WriteLine("\n=== Банківські рахунки ===");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("1. Додати рахунок");
            Console.WriteLine("2. Поповнити рахунок");
            Console.WriteLine("3. Зняти кошти з рахунка");
            Console.WriteLine("4. Показати рахунки за спаданням балансу");
            int choice = ReadInt("Ваш вибір: ", 0, 4);

            isRunning = choice switch
            {
                1 => HandleAddAccount(accounts),
                2 => HandleDeposit(accounts),
                3 => HandleWithdraw(accounts),
                4 => HandleShowSorted(accounts),
                _ => false
            };
        }

        Console.WriteLine("Роботу завершено.");
    }

    static bool HandleAddAccount(List<BankAccount> accounts)
    {
        int type = ReadInt("Тип рахунку (1 - ощадний, 2 - поточний): ", 1, 2);
        string owner = ReadLine("Власник: ");
        double balance = ReadMoney("Початковий баланс, грн: ");
        string limitPrompt = type == 1
            ? "Мінімальний залишок, грн: "
            : "Ліміт овердрафту, грн: ";
        double limit = ReadMoney(limitPrompt);

        // Допустимість значень перевіряють самі класи рахунків
        try
        {
            BankAccount account = type == 1
                ? new SavingsAccount(owner, balance, limit)
                : new CheckingAccount(owner, balance, limit);
            accounts.Add(account);
            Console.WriteLine($"Додано: {account.GetInfo()}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Рахунок не створено. {ex.Message}");
        }
        return true;
    }

    static bool HandleDeposit(List<BankAccount> accounts)
    {
        BankAccount account = ChooseAccount(accounts);
        double amount = ReadMoney("Сума поповнення, грн: ");

        try
        {
            account.Deposit(amount);
            Console.WriteLine($"Рахунок поповнено. {account.GetInfo()}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Некоректна сума. {ex.Message}");
        }
        return true;
    }

    static bool HandleWithdraw(List<BankAccount> accounts)
    {
        BankAccount account = ChooseAccount(accounts);
        double amount = ReadMoney("Сума зняття, грн: ");

        try
        {
            account.Withdraw(amount);
            Console.WriteLine($"Кошти знято. {account.GetInfo()}");
        }
        catch (InsufficientFundsException ex)
        {
            Console.WriteLine($"Операцію відхилено. {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Некоректна сума. {ex.Message}");
        }
        return true;
    }

    static bool HandleShowSorted(List<BankAccount> accounts)
    {
        // Сортується копія, щоб номери рахунків у списку вибору не змінювалися
        List<BankAccount> sorted = new(accounts);
        sorted.Sort((a, b) => b.CompareTo(a));

        Console.WriteLine("\n--- Рахунки за спаданням балансу ---");
        foreach (BankAccount account in sorted)
        {
            Console.WriteLine(account.GetInfo());
        }
        return true;
    }

    static BankAccount ChooseAccount(List<BankAccount> accounts)
    {
        Console.WriteLine();
        for (int i = 0; i < accounts.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {accounts[i].GetInfo()}");
        }
        return accounts[ReadInt("Номер рахунку: ", 1, accounts.Count) - 1];
    }

    static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? throw new EndOfStreamException("Введення завершено.");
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
    static double ReadMoney(string prompt)
    {
        while (true)
        {
            string input = ReadLine(prompt).Replace(',', '.');
            bool isNumber = double.TryParse(
                input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value);
            if (isNumber && double.IsFinite(value) && Math.Round(value, 2) == value)
            {
                return value;
            }
            Console.WriteLine("Некоректне значення. Введіть суму, наприклад 250 або 99,50.");
        }
    }
}
