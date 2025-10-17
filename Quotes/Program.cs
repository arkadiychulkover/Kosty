using System.Text.Json;

namespace Quotes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string API = "https://zenquotes.io/api/random";
            using HttpClient client = new HttpClient();
            var response = client.GetAsync(API).Result;

            if (response.IsSuccessStatusCode)
            {
                var doc = JsonDocument.Parse(response.Content.ReadAsStringAsync().Result);

                string quote = doc.RootElement[0].GetProperty("q").GetString();
                string author = doc.RootElement[0].GetProperty("a").GetString();

                Console.WriteLine($"{quote} - {author}");
            }
            else
            {
                Console.WriteLine($"Error: {response.StatusCode}");
            }
        }
    }
}
