using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Task.Run(async () => {
            string apiKey = "AIzaSyBZ5UZLrDx4AXgcVykfMjHMMXMvNa11bIE"; // Default API key
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key={apiKey}";
            
            using (HttpClient client = new HttpClient())
            {
                string jsonPayload = @"{
                    ""contents"": [{
                        ""parts"":[{
                            ""text"": ""Xin chào, bạn là ai?""
                        }]
                    }]
                }";
                
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                var response = await client.PostAsync(url, content);
                string responseString = await response.Content.ReadAsStringAsync();
                Console.WriteLine(responseString);
            }
        }).Wait();
    }
}
