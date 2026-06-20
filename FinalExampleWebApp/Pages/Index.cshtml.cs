using FinalDataLayerLibrary.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace FinalExampleWebApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public IndexModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public IEnumerable<FinalBook> Products { get; set; }
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync() // Метод получения данных с сервера 
        {
            try
            {
                var response = await _httpClient.GetAsync("https://localhost:7237/api/Book");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    Products = JsonSerializer.Deserialize<IEnumerable<FinalBook>>(json, options);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Произошла ошибка при обработке данных: {ex}.";
            }
        }

        public IActionResult OnPostOrder(string title, string price) // Метод записи сообщения на вспомогательню страницу
        {
            TempData["OrderMessage"] = $"Товар \"{title}\" добавлен в заказ.";

            return RedirectToPage();
        }
    }
}
