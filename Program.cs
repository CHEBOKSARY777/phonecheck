using System.Net.Http.Json;
using System.Threading.Tasks;


Console.Title = "PhoneCheck - проверка телефонов"; 


    string KEY = "3120a67fa7b126483f6aff35e2e5a1c6";

try
{
    using HttpClient client = new();

    Console.WriteLine("=== ПРОВЕРКА ТЕЛЕФОНА ===\n");

    Console.WriteLine("1. Номер: +7 909 123 45 67");
    var result1 = await client.GetFromJsonAsync<PhoneInfo>(
        $"http://apilayer.net/api/validate?access_key={KEY}&number=79091234567"
    );
    ShowResult(result1);

    await Task.Delay(1500);

    Console.WriteLine("\n2. Номер: +7 705 111 89 98");
    var result2 = await client.GetFromJsonAsync<PhoneInfo>(
        $"http://apilayer.net/api/validate?access_key={KEY}&number=77051118998"
    );
    ShowResult(result2);

    Console.WriteLine("\n3. Введите свой номер:");
    Console.Write("Введите номер (без +): ");
    string? userInput = Console.ReadLine();

    if (!string.IsNullOrEmpty(userInput))
    {
        var result3 = await client.GetFromJsonAsync<PhoneInfo>(
            $"http://apilayer.net/api/validate?access_key={KEY}&number={userInput}"
        );
        Console.WriteLine("\nРезультат:");
        ShowResult(result3);
    }
    else
    {
        Console.WriteLine("Номер не введен");
    }

    Console.WriteLine("\n=== ГОТОВО ===");
    Console.ReadLine();
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"\n❌ Ошибка сети: {ex.Message}");
    Console.ReadLine();
}
catch (Exception ex)
{
    Console.WriteLine($"\n❌ Ошибка: {ex.Message}");
    Console.ReadLine();
}

void ShowResult(PhoneInfo? info)
{
    if (info == null)
    {
        Console.WriteLine("Ошибка запроса");
        return;
    }

    if (info.Valid)
    {
        Console.WriteLine($"КОРРЕКТНЫЙ");
        Console.WriteLine($"Оператор: {info.Carrier ?? "неизвестен"}");
    }
    else
    {
        Console.WriteLine($"НЕКОРРЕКТНЫЙ");
    }
}

public class PhoneInfo
{
    public bool Valid { get; set; }
    public string? Carrier { get; set; }
}