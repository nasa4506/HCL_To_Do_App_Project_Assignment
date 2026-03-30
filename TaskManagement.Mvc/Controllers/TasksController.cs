using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TaskManagement.Mvc.Models;

namespace TaskManagement.Mvc.Controllers
{
    public class TasksController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };
        private const string ApiBase = "https://localhost:7137/api/tasks";

        public TasksController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task<IActionResult> Index(string? filter, string? search)
        {
            var client = _clientFactory.CreateClient();

            // Load stats
            try
            {
                var statsResponse = await client.GetAsync($"{ApiBase}/stats");
                if (statsResponse.IsSuccessStatusCode)
                {
                    var statsStream = await statsResponse.Content.ReadAsStreamAsync();
                    var stats = await JsonSerializer.DeserializeAsync<TaskStatsViewModel>(statsStream, _jsonOptions);
                    ViewBag.Stats = stats;
                }
            }
            catch { /* Stats are optional, don't fail the page */ }

            // Load tasks based on filter/search
            string url = ApiBase;
            if (!string.IsNullOrWhiteSpace(search))
            {
                url = $"{ApiBase}/search?q={Uri.EscapeDataString(search)}";
                ViewBag.Search = search;
            }
            else if (!string.IsNullOrWhiteSpace(filter))
            {
                url = filter switch
                {
                    "completed" => $"{ApiBase}/completed",
                    "pending" => $"{ApiBase}/pending",
                    "high" => $"{ApiBase}/priority/2",
                    "medium" => $"{ApiBase}/priority/1",
                    "low" => $"{ApiBase}/priority/0",
                    _ => ApiBase
                };
            }

            ViewBag.ActiveFilter = filter ?? "all";

            try
            {
                var response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var stream = await response.Content.ReadAsStreamAsync();
                    var tasks = await JsonSerializer.DeserializeAsync<IEnumerable<TaskItemViewModel>>(stream, _jsonOptions);
                    return View(tasks);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Make sure the API is running on https://localhost:7137. " + ex.Message;
            }

            return View(new List<TaskItemViewModel>());
        }
    }
}
