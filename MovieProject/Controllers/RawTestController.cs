using Microsoft.AspNetCore.Mvc;

namespace MovieApp.Controllers
{
    public class RawTestController : Controller
    {
        public async Task<IActionResult> Index()
        {
            try
            {
                // Your API key
                string apiKey = "ac00c19828c318c6d7b92a83853edfea";

                // Simple URL
                string url = $"https://api.themoviedb.org/3/trending/movie/day?api_key={apiKey}";

                // Create a simple HTTP client
                using var client = new HttpClient();

                // Make the request
                var response = await client.GetAsync(url);

                // Get the content
                string content = await response.Content.ReadAsStringAsync();

                // Return raw result
                return Content($"Status: {response.StatusCode}\n\nContent:\n{content}");
            }
            catch (Exception ex)
            {
                return Content($"Error: {ex.Message}");
            }
        }
    }
}