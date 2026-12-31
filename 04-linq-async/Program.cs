using System.Diagnostics;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace ParcelTracking;

class Program
{
    const string InTransit = "В дорозі";
    const string AtBranch = "У відділенні";
    const string Received = "Отримано";
    const string UnknownStatus = "статус невідомий";
    const string ReportFile = "report.json";

    static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    static List<Parcel> _parcels = new();

    // Номерів SP-999 і EX-404 немає в жодній службі доставки
    static readonly List<Order> _orders = new()
    {
        new("З-001", "Олена Коваль", "SP-101"),
        new("З-002", "Андрій Мельник", "EX-201"),
        new("З-003", "Олена Коваль", "PS-303"),
        new("З-004", "Ірина Бондар", "SP-104"),
        new("З-005", "Тарас Шевчук", "EX-205"),
        new("З-006", "Олена Коваль", "SP-999"),
        new("З-007", "Андрій Мельник", "PS-306"),
        new("З-008", "Марія Ткачук", "SP-107"),
        new("З-009", "Ірина Бондар", "EX-404"),
        new("З-010", "Тарас Шевчук", "PS-301"),
        new("З-011", "Марія Ткачук", "EX-207")
    };

    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        bool isRunning = true;
        while (isRunning)
        {
            Console.WriteLine("\n=== Відстеження посилок ===");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("1. Завантажити дані служб доставки (одночасно)");
            Console.WriteLine("2. Завантажити дані служб доставки (послідовно)");
            Console.WriteLine("3. Статистика за службами");
            Console.WriteLine("4. Середній термін доставки");
            Console.WriteLine("5. Затримані посилки");
            Console.WriteLine("6. Замовлення клієнта");
            Console.WriteLine("7. Зберегти звіт у файл");
            int choice = ReadInt("Ваш вибір: ", 0, 7);

            isRunning = choice switch
            {
                1 => await HandleLoadAsync(parallel: true),
                2 => await HandleLoadAsync(parallel: false),
                3 => HandleCarrierStatistics(),
                4 => HandleAverageDeliveryTime(),
                5 => HandleDelayedParcels(),
                6 => HandleCustomerOrders(),
                7 => await HandleSaveReportAsync(),
                _ => false
            };
        }

        Console.WriteLine("Роботу завершено.");
    }

    // === Джерела даних: імітація звернення до серверів служб доставки ===

    static async Task<List<Parcel>> LoadShvydkoPoshtaAsync()
    {
        await Task.Delay(2000);
        const string carrier = "ШвидкоПошта";
        return new List<Parcel>
        {
            new("SP-101", carrier, "Вінниця", Received, 1.2, 2),
            new("SP-102", carrier, "Київ", InTransit, 3.5, 6),
            new("SP-103", carrier, "Львів", AtBranch, 0.8, 3),
            new("SP-104", carrier, "Одеса", InTransit, 5.0, 9),
            new("SP-105", carrier, "Харків", Received, 2.4, 3),
            new("SP-106", carrier, "Вінниця", InTransit, 0.5, 1),
            new("SP-107", carrier, "Житомир", AtBranch, 7.1, 4),
            new("SP-108", carrier, "Полтава", Received, 1.9, 2)
        };
    }

    static async Task<List<Parcel>> LoadExpressDostavkaAsync()
    {
        await Task.Delay(1500);
        const string carrier = "ЕкспресДоставка";
        return new List<Parcel>
        {
            new("EX-201", carrier, "Вінниця", InTransit, 2.2, 6),
            new("EX-202", carrier, "Дніпро", Received, 4.3, 4),
            new("EX-203", carrier, "Київ", Received, 0.9, 5),
            new("EX-204", carrier, "Тернопіль", AtBranch, 1.1, 3),
            new("EX-205", carrier, "Хмельницький", Received, 6.4, 3),
            new("EX-206", carrier, "Луцьк", InTransit, 3.0, 2),
            new("EX-207", carrier, "Черкаси", AtBranch, 2.7, 5)
        };
    }

    static async Task<List<Parcel>> LoadPosylka24Async()
    {
        await Task.Delay(1000);
        const string carrier = "Посилка24";
        return new List<Parcel>
        {
            new("PS-301", carrier, "Київ", InTransit, 10.5, 12),
            new("PS-302", carrier, "Рівне", Received, 1.6, 7),
            new("PS-303", carrier, "Вінниця", AtBranch, 0.4, 5),
            new("PS-304", carrier, "Суми", Received, 2.8, 5),
            new("PS-305", carrier, "Чернівці", InTransit, 3.3, 4),
            new("PS-306", carrier, "Ужгород", Received, 5.7, 6),
            new("PS-307", carrier, "Миколаїв", InTransit, 1.3, 6),
            new("PS-308", carrier, "Вінниця", AtBranch, 0.7, 2)
        };
    }

    // === Пункти меню ===

    static async Task<bool> HandleLoadAsync(bool parallel)
    {
        Console.WriteLine("Завантаження...");
        Stopwatch stopwatch = Stopwatch.StartNew();
        List<Parcel>[] parts;
        if (parallel)
        {
            // Усі запити стартують одразу, загальний час визначає найповільніша служба
            parts = await Task.WhenAll(
                LoadShvydkoPoshtaAsync(), LoadExpressDostavkaAsync(), LoadPosylka24Async());
        }
        else
        {
            // Кожен наступний запит стартує після завершення попереднього
            parts = new[]
            {
                await LoadShvydkoPoshtaAsync(),
                await LoadExpressDostavkaAsync(),
                await LoadPosylka24Async()
            };
        }
        stopwatch.Stop();

        _parcels = parts.SelectMany(p => p).ToList();
        string mode = parallel ? "одночасно" : "послідовно";
        Console.WriteLine($"Завантажено {mode}. Посилок: {_parcels.Count}, "
            + $"час: {stopwatch.ElapsedMilliseconds} мс.");
        return true;
    }

    static bool HandleCarrierStatistics()
    {
        if (!HasData())
        {
            return true;
        }

        var statistics = _parcels
            .GroupBy(p => p.Carrier)
            .Select(g => new
            {
                Carrier = g.Key,
                InTransitCount = g.Count(p => p.Status == InTransit),
                AtBranchCount = g.Count(p => p.Status == AtBranch),
                ReceivedCount = g.Count(p => p.Status == Received),
                TotalWeight = g.Sum(p => p.WeightKg)
            })
            .OrderBy(s => s.Carrier);

        Console.WriteLine("\n--- Статистика за службами ---");
        foreach (var s in statistics)
        {
            Console.WriteLine($"{s.Carrier}: в дорозі {s.InTransitCount}, "
                + $"у відділенні {s.AtBranchCount}, отримано {s.ReceivedCount}, "
                + $"загальна вага {s.TotalWeight:F1} кг");
        }
        return true;
    }

    static bool HandleAverageDeliveryTime()
    {
        if (!HasData())
        {
            return true;
        }

        var averages = _parcels
            .Where(p => p.Status == Received)
            .GroupBy(p => p.Carrier)
            .Select(g => new { Carrier = g.Key, AverageDays = g.Average(p => p.DaysInTransit) })
            .OrderBy(a => a.AverageDays);

        Console.WriteLine("\n--- Середній термін доставки отриманих посилок ---");
        foreach (var a in averages)
        {
            Console.WriteLine($"{a.Carrier}: {a.AverageDays:F1} дн.");
        }
        return true;
    }

    static bool HandleDelayedParcels()
    {
        if (!HasData())
        {
            return true;
        }

        int days = ReadInt("Більше скількох днів у дорозі: ", 1, int.MaxValue);
        var delayed =
            (from p in _parcels
             where p.Status == InTransit && p.DaysInTransit > days
             orderby p.DaysInTransit descending, p.Carrier
             select new { p.TrackingNumber, p.Carrier, p.City, p.DaysInTransit })
            .ToList();

        if (!delayed.Any())
        {
            Console.WriteLine("Затриманих посилок немає.");
            return true;
        }

        foreach (var p in delayed)
        {
            Console.WriteLine(
                $"{p.DaysInTransit} дн. | {p.Carrier} | {p.TrackingNumber} | {p.City}");
        }
        return true;
    }

    static bool HandleCustomerOrders()
    {
        if (!HasData())
        {
            return true;
        }

        string customer = ReadLine("Ім'я клієнта: ").Trim();
        List<Order> customerOrders = _orders
            .Where(o => o.Customer.Equals(customer, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (!customerOrders.Any())
        {
            Console.WriteLine("Замовлень не знайдено.");
            return true;
        }

        // GroupJoin залишає замовлення, для яких посилку не знайдено
        var result = customerOrders.GroupJoin(
            _parcels,
            o => o.TrackingNumber,
            p => p.TrackingNumber,
            (o, matches) => new
            {
                o.OrderId,
                o.TrackingNumber,
                Parcel = matches.FirstOrDefault()
            });

        foreach (var r in result)
        {
            string status = r.Parcel?.Status ?? UnknownStatus;
            string city = r.Parcel?.City ?? "місто невідоме";
            Console.WriteLine($"{r.OrderId} | {r.TrackingNumber} | {status} | {city}");
        }
        return true;
    }

    static async Task<bool> HandleSaveReportAsync()
    {
        if (!HasData())
        {
            return true;
        }

        var report = _orders.GroupJoin(
            _parcels,
            o => o.TrackingNumber,
            p => p.TrackingNumber,
            (o, matches) => new
            {
                o.OrderId,
                o.Customer,
                o.TrackingNumber,
                Status = matches.FirstOrDefault()?.Status ?? UnknownStatus
            });
        string json = JsonSerializer.Serialize(report, _jsonOptions);

        try
        {
            await File.WriteAllTextAsync(ReportFile, json);
            Console.WriteLine($"Звіт збережено у файл {ReportFile}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Не вдалося зберегти звіт: {ex.Message}");
        }
        return true;
    }

    // === Допоміжні методи ===

    static bool HasData()
    {
        if (_parcels.Any())
        {
            return true;
        }
        Console.WriteLine("Немає даних. Спочатку завантажте їх (пункт 1 або 2).");
        return false;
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
}
