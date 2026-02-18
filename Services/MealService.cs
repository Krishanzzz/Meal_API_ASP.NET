using MealDBWebApi.Models;
using System.Text.Json;

namespace MealDBWebApi.Services
{
    public class MealService
    {
        public HttpClient _httpclient;

        public MealService(HttpClient httpClient)
        {
            _httpclient = httpClient;
        }

        public async Task<MealResponse> SearchAsync(string query)
        {
            var response = await _httpclient.GetAsync(query);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            else
            {
                var json = await response.Content.ReadAsStringAsync();
                var meals = JsonSerializer.Deserialize<MealResponse>(json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                return meals ?? new MealResponse();
            }
        }
    }
}
