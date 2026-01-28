using Microsoft.AspNetCore.Mvc;
using DPS.Models;
using DPS.Services;

namespace DPS.Controllers
{
    public class AssignmentController : Controller
    {
        private readonly IDeadlineService _deadlineService;
        private readonly IMemberService _memberService;
        private readonly IAssignmentService _assignmentService;
        private readonly ILogger<AssignmentController> _logger;

        public AssignmentController(
            IDeadlineService deadlineService,
            IMemberService memberService,
            IAssignmentService assignmentService,
            ILogger<AssignmentController> logger)
        {
            _deadlineService = deadlineService;
            _memberService = memberService;
            _assignmentService = assignmentService;
            _logger = logger;
        }

        // GET: Assignment
        public async Task<IActionResult> Index()
        {
            try
            {
                _logger.LogInformation("AssignmentController.Index called");
                var deadlines = await _deadlineService.GetAllDeadlinesAsync();
                _logger.LogInformation("Loaded {Count} deadlines with assignments", deadlines?.Count ?? 0);
                return View(deadlines);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading assignments");
                return StatusCode(500, "Lỗi khi tải danh sách phân công");
            }
        }

        // POST: Assignment/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int assignmentId, int status, int deadlineId)
        {
            try
            {
                var assignment = await _assignmentService.GetAssignmentByIdAsync(assignmentId);
                if (assignment == null)
                    return NotFound();

                assignment.Status = status;
                await _assignmentService.UpdateAssignmentAsync(assignment);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating assignment status");
                return StatusCode(500, "Lỗi khi cập nhật trạng thái phân công");
            }
        }

        // POST: Assignment/RemoveAssignment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveAssignment(int assignmentId, int deadlineId)
        {
            try
            {
                await _assignmentService.DeleteAssignmentAsync(assignmentId);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing assignment");
                return StatusCode(500, "Lỗi khi xóa phân công");
            }
        }
    }
}
