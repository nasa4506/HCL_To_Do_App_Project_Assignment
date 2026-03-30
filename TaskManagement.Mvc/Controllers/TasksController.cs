using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TaskManagement.Mvc.Models;

namespace TaskManagement.Mvc.Controllers
{
    public class TasksController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public TasksController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost:7137/api/tasks");
            var client = _clientFactory.CreateClient();

            try 
            {
                var response = await client.SendAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    using var responseStream = await response.Content.ReadAsStreamAsync();
                    var tasks = await JsonSerializer.DeserializeAsync<IEnumerable<TaskItemViewModel>>(
                        responseStream, 
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    );
                    return View(tasks);
                }
            } 
            catch(Exception ex) 
            {
                ViewBag.Error = "Make sure the API is running on https://localhost:5001. " + ex.Message;
            }

            return View(new List<TaskItemViewModel>());
        }
    }
}
