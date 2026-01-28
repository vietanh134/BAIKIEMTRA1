using Microsoft.AspNetCore.Mvc;
using DPS.Models;
using DPS.Services;

namespace DPS.Controllers
{
    public class DeadlineController : Controller
    {
        private readonly IDeadlineService _deadlineService;
        private readonly IMemberService _memberService;
        private readonly IAssignmentService _assignmentService;
        private readonly ILogger<DeadlineController> _logger;

        public DeadlineController(
            IDeadlineService deadlineService,
            IMemberService memberService,
            IAssignmentService assignmentService,
            ILogger<DeadlineController> logger)
        {
            _deadlineService = deadlineService;
            _memberService = memberService;
            _assignmentService = assignmentService;
            _logger = logger;
        }

        // GET: Deadline
        public async Task<IActionResult> Index()
        {
            try
            {
                var deadlines = await _deadlineService.GetAllDeadlinesAsync();
                return View(deadlines);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading deadlines");
                return StatusCode(500, "Lỗi khi tải danh sách deadline");
            }
        }

        // GET: Deadline/Create
        public IActionResult Create()
        {
            var vm = new DPS.Models.DeadlineCreateViewModel
            {
                DueDate = DateTime.Now.AddDays(1).ToString("yyyy-MM-ddTHH:mm"),
                Complexity = 1
            };
            return View(vm);
        }

        // POST: Deadline/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DPS.Models.DeadlineCreateViewModel vm)
        {
            try
            {
                _logger.LogInformation("Create POST received. ModelState.IsValid={IsValid}. TaskName={TaskName}, DueDate={DueDate}, Complexity={Complexity}", ModelState.IsValid, vm?.TaskName, vm?.DueDate, vm?.Complexity);
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("ModelState invalid: {@ModelState}", ModelState);
                    return View(vm);
                }

                // Parse DueDate string (from datetime-local)
                if (!DateTime.TryParse(vm.DueDate, out var dueDate))
                {
                    ModelState.AddModelError("DueDate", "Định dạng ngày không hợp lệ");
                    return View(vm);
                }

                // Validate DueDate
                if (dueDate < DateTime.Now)
                {
                    ModelState.AddModelError("DueDate", "Đừng sống trong quá khứ nữa, hãy chọn ngày tương lai!");
                    return View(vm);
                }

                // Validate Complexity
                if (vm.Complexity < 1 || vm.Complexity > 5)
                {
                    ModelState.AddModelError("Complexity", "Độ phức tạp phải từ 1 đến 5");
                    return View(vm);
                }

                var deadline = new Deadline
                {
                    TaskName = vm.TaskName,
                    Description = vm.Description,
                    DueDate = dueDate,
                    Complexity = vm.Complexity
                };

                await _deadlineService.CreateDeadlineAsync(deadline);
                _logger.LogInformation("Deadline created, redirecting to Index. New Id={Id}", deadline.Id);
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating deadline");
                ModelState.AddModelError("", "Lỗi khi tạo deadline");
                return View(vm);
            }
        }

        // GET: Deadline/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var deadline = await _deadlineService.GetDeadlineByIdAsync(id.Value);
            if (deadline == null)
                return NotFound();

            return View(deadline);
        }

        // POST: Deadline/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TaskName,Description,DueDate,Complexity,CreatedDate,RowVersion")] Deadline deadline)
        {
            if (id != deadline.Id)
                return NotFound();

            try
            {
                if (!ModelState.IsValid)
                {
                    return View(deadline);
                }

                if (deadline.DueDate < DateTime.Now)
                {
                    ModelState.AddModelError("DueDate", "Đừng sống trong quá khứ nữa, hãy chọn ngày tương lai!");
                    return View(deadline);
                }

                await _deadlineService.UpdateDeadlineAsync(deadline);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating deadline");
                ModelState.AddModelError("", "Lỗi khi cập nhật deadline");
                return View(deadline);
            }
        }

        // GET: Deadline/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var deadline = await _deadlineService.GetDeadlineByIdAsync(id.Value);
            if (deadline == null)
                return NotFound();

            return View(deadline);
        }

        // POST: Deadline/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _deadlineService.DeleteDeadlineAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting deadline");
                return StatusCode(500, "Lỗi khi xóa deadline");
            }
        }

        // GET: Deadline/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var deadline = await _deadlineService.GetDeadlineWithAssignmentsAsync(id.Value);
            if (deadline == null)
                return NotFound();

            // Load all members for assignment dropdown
            var members = await _memberService.GetAllMembersAsync();
            _logger.LogInformation("Details page: Loaded {MemberCount} members for deadline {DeadlineId}", members?.Count ?? 0, id.Value);
            ViewBag.Members = members;

            return View(deadline);
        }

        // POST: Deadline/AssignMember
        [HttpPost]
        public async Task<IActionResult> AssignMember(int deadlineId, int memberId)
        {
            try
            {
                _logger.LogInformation("AssignMember POST: deadlineId={DeadlineId}, memberId={MemberId}", deadlineId, memberId);

                // Validate deadline exists
                var deadline = await _deadlineService.GetDeadlineByIdAsync(deadlineId);
                if (deadline == null)
                {
                    _logger.LogWarning("AssignMember: Deadline {DeadlineId} not found", deadlineId);
                    TempData["Error"] = "Deadline không tồn tại";
                    return RedirectToAction(nameof(Index));
                }

                // Validate member exists
                var member = await _memberService.GetMemberByIdAsync(memberId);
                if (member == null)
                {
                    _logger.LogWarning("AssignMember: Member {MemberId} not found", memberId);
                    TempData["Error"] = "Thành viên không tồn tại";
                    return RedirectToAction(nameof(Details), new { id = deadlineId });
                }

                // Check if assignment already exists
                var existingAssignments = await _assignmentService.GetAssignmentsByDeadlineAsync(deadlineId);
                if (existingAssignments.Any(a => a.MemberId == memberId))
                {
                    _logger.LogWarning("AssignMember: Member {MemberId} already assigned to deadline {DeadlineId}", memberId, deadlineId);
                    TempData["Error"] = "Thành viên này đã được gán cho deadline này rồi";
                    return RedirectToAction(nameof(Details), new { id = deadlineId });
                }

                var assignment = new Assignment
                {
                    DeadlineId = deadlineId,
                    MemberId = memberId,
                    Status = 0,
                    AssignedDate = DateTime.Now
                };

                await _assignmentService.CreateAssignmentAsync(assignment);
                _logger.LogInformation("AssignMember: Successfully assigned member {MemberId} to deadline {DeadlineId}, AssignmentId: {AssignmentId}", memberId, deadlineId, assignment.Id);
                TempData["Success"] = $"Đã gán thành viên {member.FullName} cho deadline này!";
                return RedirectToAction(nameof(Details), new { id = deadlineId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AssignMember Error: assigning member {MemberId} to deadline {DeadlineId}", memberId, deadlineId);
                TempData["Error"] = "Lỗi khi gán thành viên: " + ex.Message;
                return RedirectToAction(nameof(Details), new { id = deadlineId });
            }
        }

        // POST: Deadline/UpdateAssignmentStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAssignmentStatus(int assignmentId, int status, int deadlineId)
        {
            try
            {
                var assignment = await _assignmentService.GetAssignmentByIdAsync(assignmentId);
                if (assignment == null)
                    return NotFound();

                assignment.Status = status;
                await _assignmentService.UpdateAssignmentAsync(assignment);

                return RedirectToAction(nameof(Details), new { id = deadlineId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating assignment status");
                return StatusCode(500, "Lỗi khi cập nhật trạng thái");
            }
        }
    }
}
