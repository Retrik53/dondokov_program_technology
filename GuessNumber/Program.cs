using GuessTheNumber.Interfaces;
using GuessTheNumber.Models;
using GuessTheNumber.Services;

class Program
{
    static Settings settings = new Settings();

    static void Main()
    {
        IStats stats = new Stats();

        while (true)
        {
            Console.WriteLine("\n=== УГАДАЙ ЧИСЛО ===");
            Console.WriteLine("1. Начать игру");
            Console.WriteLine("2. Настройки");
            Console.WriteLine("3. Статистика");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    StartGame(stats);
                    break;

                case "2":
                    ChangeSettings();
                    break;

                case "3":
                    ShowStats(stats);
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
        }
    }

    static void StartGame(IStats stats)
    {
        var generator = new RandomNumber();

        IGame game = new Game(settings, generator, stats);

        game.GameUpdated += (sender, e) =>
        {
            Console.WriteLine(e.Message);
        };

        game.Start();
    }

    static void ChangeSettings()
    {
        Console.WriteLine("\nВыберите сложность:");
        Console.WriteLine("1. Легкая (1-50, 10 попыток)");
        Console.WriteLine("2. Средняя (1-100, 7 попыток)");
        Console.WriteLine("3. Сложная (1-200, 5 попыток)");
        Console.WriteLine("4. Свои настройки");

        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                settings.MinNumber = 1;
                settings.MaxNumber = 50;
                settings.MaxAttempts = 10;
                break;

            case "2":
                settings.MinNumber = 1;
                settings.MaxNumber = 100;
                settings.MaxAttempts = 7;
                break;

            case "3":
                settings.MinNumber = 1;
                settings.MaxNumber = 200;
                settings.MaxAttempts = 5;
                break;

            case "4":
                Console.Write("Минимальное число: ");
                if (int.TryParse(Console.ReadLine(), out int min))
                    settings.MinNumber = min;

                Console.Write("Максимальное число: ");
                if (int.TryParse(Console.ReadLine(), out int max)
                    && max > settings.MinNumber)
                    settings.MaxNumber = max;

                Console.Write("Количество попыток: ");
                if (int.TryParse(Console.ReadLine(), out int attempts)
                    && attempts > 0)
                    settings.MaxAttempts = attempts;
                break;

            default:
                Console.WriteLine("Настройки не изменены.");
                return;
        }

        Console.WriteLine("Настройки успешно изменены.");
    }

    static void ShowStats(IStats stats)
    {
        var results = stats.GetAll();

        Console.WriteLine("\n=== СТАТИСТИКА ===");

        if (results.Count == 0)
        {
            Console.WriteLine("Пока нет сыгранных партий.");
            return;
        }

        Console.WriteLine($"Всего игр: {results.Count}");
        Console.WriteLine($"Побед: {results.Count(x => x.IsWin)}");
        Console.WriteLine($"Поражений: {results.Count(x => !x.IsWin)}");

        Console.WriteLine("\nИстория игр:");

        foreach (var result in results)
        {
            Console.WriteLine(
                $"{result.Date}: " +
                $"{(result.IsWin ? "Победа" : "Поражение")}, " +
                $"попыток: {result.Attempts}");
        }
    }
}