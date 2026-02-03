using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        var client = new HttpClient();
        client.BaseAddress = new Uri("https://localhost:7022/"); 

        var data = new { A = 10, B = 2 }; 

        var response = await client.PostAsJsonAsync("api/calculator/multiply", data);
        var result = await response.Content.ReadAsStringAsync();

        Console.WriteLine($"Результат умножения: {result}");
        Console.ReadLine(); 
    }
}