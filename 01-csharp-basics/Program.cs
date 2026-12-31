using System.Text;

namespace GuessNumber;

class Program
{
    const int MinNumber = 1;
    const int MaxNumber = 1000;
    const int MaxAttempts = 10;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // Результати партій за сеанс: кількість спроб або null, якщо партію програно
        List<int?> results = new();

        bool isRunning = true;
        while (isRunning)
        {
            Console.WriteLine("\n=== Гра «Вгадай число» ===");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("1. Нова гра");
            Console.WriteLine("2. Показати статистику за сеанс");
            int choice = ReadInt("Ваш вибір: ", 0, 2);

            isRunning = choice switch
            {
                1 => HandleNewGame(results),
                2 => HandleShowStatistics(results),
                _ => false
            };
        }

        Console.WriteLine("Роботу завершено.");
    }

    static bool HandleNewGame(List<int?> results)
    {
        results.Add(PlayGame(MaxAttempts));
        return true;
    }

    static bool HandleShowStatistics(List<int?> results)
    {
        Console.WriteLine("\n--- Статистика за сеанс ---");
        if (results.Count == 0)
        {
            Console.WriteLine("Ще не зіграно жодної партії.");
            return true;
        }

        int wins = CountWins(results);
        Console.WriteLine($"Зіграно партій: {results.Count}");
        Console.WriteLine($"Виграно: {wins}, програно: {results.Count - wins}");

        if (wins == 0)
        {
            Console.WriteLine("Виграних партій немає, тому результати спроб не обчислюються.");
            return true;
        }

        Console.WriteLine($"Найкращий результат (спроб): {FindBestResult(results)}");
        double average = CalculateAverage(results);
        Console.WriteLine($"Середня кількість спроб у виграних партіях: {average:F2}");
        return true;
    }

    // Проводить одну партію. Повертає кількість використаних спроб або null у разі програшу
    static int? PlayGame(int maxAttempts)
    {
        int secret = Random.Shared.Next(MinNumber, MaxNumber + 1);
        Console.WriteLine($"\nЗагадано число від {MinNumber} до {MaxNumber}.");
        Console.WriteLine($"Кількість спроб: {maxAttempts}.");

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            int guess = ReadInt($"Спроба {attempt}: ", MinNumber, MaxNumber);
            if (guess == secret)
            {
                Console.WriteLine($"Вітаємо! Число вгадано. Використано спроб: {attempt}.");
                return attempt;
            }

            string hint = secret > guess ? "більше" : "менше";
            int left = maxAttempts - attempt;
            Console.WriteLine($"Загадане число {hint}. Залишилось спроб: {left}.");
        }

        Console.WriteLine($"Спроби вичерпано. Було загадано число {secret}.");
        return null;
    }

    static int CountWins(List<int?> results)
    {
        int count = 0;
        foreach (int? attempts in results)
        {
            if (attempts != null)
            {
                count++;
            }
        }
        return count;
    }

    // Мінімум серед виграних партій. Порівняння з null хибне, тому програші пропускаються
    static int FindBestResult(List<int?> results)
    {
        int best = MaxAttempts;
        foreach (int? attempts in results)
        {
            if (attempts < best)
            {
                best = attempts.Value;
            }
        }
        return best;
    }

    // Середнє лише за виграними партіями; якщо їх немає, повертає 0
    static double CalculateAverage(List<int?> results)
    {
        int sum = 0;
        int wins = 0;
        foreach (int? attempts in results)
        {
            if (attempts != null)
            {
                sum += attempts.Value;
                wins++;
            }
        }
        return wins == 0 ? 0 : (double)sum / wins;
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine()
                ?? throw new EndOfStreamException("Введення завершено.");
            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }
            Console.WriteLine($"Некоректне значення. Введіть ціле число від {min} до {max}.");
        }
    }
}
