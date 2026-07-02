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
    Console.WriteLine($" КОРРЕКТНЫЙ");
    Console.WriteLine($"  Оператор: {result1.Carrier ?? "неизвестен"}");
}
else
{
    Console.WriteLine($" НЕКОРРЕКТНЫЙ");
}

public class PhoneInfo
{
    public bool Valid { get; set; }
    public string? Carrier { get; set; }
}