using System.Text.Json;

namespace ChuckNorris
{

    internal class Program
    {
        static async Task Main(string[] args)
        {
            HttpClient client = new HttpClient();

            string apiUrl = "https://api.chucknorris.io/jokes/random";

            Console.WriteLine("Fetching a random joke...");

            var response = await client.GetAsync(apiUrl);

            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();

            var joke = JsonSerializer.Deserialize<Joke>(json);

            Console.WriteLine(joke.value);



        }
    }
}
