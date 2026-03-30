using Microsoft.AspNetCore.Mvc;
using TaskApi.Services;
using TaskApi.Models;

namespace TaskApi.Controllers;

public class HomeController : Controller
{
    private readonly ITaskService _taskService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(ITaskService taskService, ILogger<HomeController> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var tasks = new List<TaskItem>();
        try
        {
            var result = await _taskService.GetAllTasksAsync();
            tasks = result.ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load tasks from local service.");
        }

        return View(tasks);
    }
}
