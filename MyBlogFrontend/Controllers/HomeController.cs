using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text.Json;
using MyBlogFrontend.Models;

namespace MyBlogFrontend.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public HomeController(IConfiguration configuration)
        {
            _configuration = configuration;
            _httpClient = new HttpClient();
        }

        public async Task<IActionResult> Index()
        {
            // ? Usa la clave correcta del appsettings.json
            var apiBaseUrl = _configuration["ApiSettings:BaseUrl"];

            // ? Llama al endpoint del backend
            var response = await _httpClient.GetAsync($"{apiBaseUrl}/api/posts");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();

                var posts = JsonSerializer.Deserialize<List<Post>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return View(posts);
            }

            // ?? Si el backend no responde o hay error
            ViewBag.Error = "No se pudo obtener los posts del backend.";
            return View(new List<Post>());
        }
    }
}


