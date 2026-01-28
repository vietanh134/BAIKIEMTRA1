using Microsoft.AspNetCore.Mvc;
using DPS.Services;

namespace DPS.Controllers
{
    public class StatisticsController : Controller
    {
        private readonly IStatisticsService _statisticsService;
        private readonly ILogger<StatisticsController> _logger;

        public StatisticsController(IStatisticsService statisticsService, ILogger<StatisticsController> logger)
        {
            _statisticsService = statisticsService;
            _logger = logger;
        }

        // GET: Statistics
        public async Task<IActionResult> Index()
        {
            try
            {
                var heroes = await _statisticsService.GetTop3HeroesAsync();
                var bombs = await _statisticsService.GetTop3BombsAsync();
                var totalTasks = await _statisticsService.GetTotalTasksAsync();
                var completedTasks = await _statisticsService.GetCompletedTasksAsync();
                var completionRate = await _statisticsService.GetCompletionRateAsync();

                ViewBag.Heroes = heroes;
                ViewBag.Bombs = bombs;
                ViewBag.TotalTasks = totalTasks;
                ViewBag.CompletedTasks = completedTasks;
                ViewBag.CompletionRate = completionRate.ToString("F2");

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading statistics");
                return StatusCode(500, "Lỗi khi tải thống kê");
            }
        }
    }
}
