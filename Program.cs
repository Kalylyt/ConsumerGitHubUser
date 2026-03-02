using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        string url = "https://api.github.com/users/1";

        using (HttpClient client = new HttpClient())
        {
            client.DefaultRequestHeaders.Add("User-Agent", "CSharpApp");

            try
            {
                HttpResponseMessage response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();

                    GitHubUser user = JsonSerializer.Deserialize<GitHubUser>(json);

                    Console.WriteLine("Nome: " + user.name);
                    Console.WriteLine("Empresa: " + user.company);
                    Console.WriteLine("Localização: " + user.location);
                    Console.WriteLine("Login: " + user.login);
                }
                else
                {
                    Console.WriteLine("Erro ao consumir API: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro: " + ex.Message);
            }
        }

        Console.ReadLine();
    }
}

public class GitHubUser
{
    public string login { get; set; }
    public string name { get; set; }
    public string company { get; set; }
    public string location { get; set; }
}