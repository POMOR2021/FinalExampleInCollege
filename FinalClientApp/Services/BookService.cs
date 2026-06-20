using FinalDataLayerLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace FinalClientApp.Services
{
    public class BookService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://localhost:7237/api/Book";

        public BookService()
        {
            _httpClient = new HttpClient();
        }

 
        public async Task<List<FinalBook>> GetBooksAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<FinalBook>>(BaseUrl);
        }

       
    }
}
