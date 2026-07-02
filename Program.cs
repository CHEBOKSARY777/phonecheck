using System.Net.Http.Json;
using System.Threading.Tasks;

string KEY = "3120a67fa7b126483f6aff35e2e5a1c6";

using HttpClient client = new();

Console.WriteLine("=== ПРОВЕРКА ТЕЛЕФОНА ===\n");

Console.WriteLine("1. Номер: +7 909 123 45 67");
var result1 = await client.GetFromJsonAsync<PhoneInfo>(
    $"http://apilayer.net/api/validate?access_key={KEY}&number=79091234567"
);

if (result1 != null && result1.Valid)
{
    Console.WriteLine($"КОРРЕКТНЫЙ");
    Console.WriteLine($"   Оператор: {result1.Carrier ?? "неизвестен"}");
}
else
{
    Console.WriteLine($" НЕКОРРЕКТНЫЙ");
}

await Task.Delay(1500);

Console.WriteLine("\n2. Номер: +7 705 111 89 98");
var result2 = await client.GetFromJsonAsync<PhoneInfo>(
    $"http://apilayer.net/api/validate?access_key={KEY}&number=77051118998"
);

if (result2 != null && result2.Valid)
{
    Console.WriteLine($" КОРРЕКТНЫЙ");
    Console.WriteLine($"   Оператор: {result2.Carrier ?? "неизвестен"}");
}
else
{
    Console.WriteLine($" НЕКОРРЕКТНЫЙ");
}

Console.WriteLine("\n3. Введите свой номер:");
Console.Write("Введите номер (без +): ");
string? userInput = Console.ReadLine();

if (!string.IsNullOrEmpty(userInput))
{
    var result3 = await client.GetFromJsonAsync<PhoneInfo>(
        $"http://apilayer.net/api/validate?access_key={KEY}&number={userInput}"
    );

    if (result3 != null && result3.Valid)
    {
        Console.WriteLine($" КОРРЕКТНЫЙ");
        Console.WriteLine($"   Оператор: {result3.Carrier ?? "неизвестен"}");
    }
    else
    {
        Console.WriteLine($" НЕКОРРЕКТНЫЙ");
    }
}
else
{
    Console.WriteLine("Номер не введен");
}

Console.WriteLine("\n=== ГОТОВО ===");
Console.WriteLine("Нажмите Enter для выхода...");
Console.ReadLine();

public class PhoneInfo
{
    public bool Valid { get; set; }
    public string? Carrier { get; set; }
}