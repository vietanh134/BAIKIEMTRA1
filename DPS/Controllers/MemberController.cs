using Microsoft.AspNetCore.Mvc;
using DPS.Models;
using DPS.Services;
using Microsoft.EntityFrameworkCore;

namespace DPS.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly ILogger<MemberController> _logger;

        public MemberController(IMemberService memberService, ILogger<MemberController> logger)
        {
            _memberService = memberService;
            _logger = logger;
        }

        // GET: Member
        public async Task<IActionResult> Index()
        {
            try
            {
                var members = await _memberService.GetAllMembersAsync();
                return View(members);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading members");
                return StatusCode(500, "Lỗi khi tải danh sách thành viên");
            }
        }

        // GET: Member/Create
        public IActionResult Create()
        {
            var vm = new DPS.Models.MemberCreateViewModel
            {
                PanicLevel = 30,
                Role = "Member"
            };
            return View(vm);
        }

        // POST: Member/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DPS.Models.MemberCreateViewModel vm)
        {
            try
            {
                _logger.LogInformation("Create POST received. ModelState.IsValid={IsValid}. FullName={FullName}, Email={Email}, PanicLevel={PanicLevel}, Role={Role}", ModelState.IsValid, vm?.FullName, vm?.Email, vm?.PanicLevel, vm?.Role);
                
                if (vm == null)
                {
                    ModelState.AddModelError("", "Dữ liệu thành viên không hợp lệ");
                    return View(vm);
                }

                // Log ModelState errors
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors);
                    foreach (var error in errors)
                    {
                        _logger.LogError($"ModelState Error: {error.ErrorMessage}");
                    }
                    return View(vm);
                }

                // Validate Email is not empty
                if (string.IsNullOrWhiteSpace(vm.Email))
                {
                    ModelState.AddModelError("Email", "Email không được để trống");
                    return View(vm);
                }

                // Check if email already exists
                var emailExists = await _memberService.EmailExistsAsync(vm.Email);
                if (emailExists)
                {
                    ModelState.AddModelError("Email", "Email này đã tồn tại trong hệ thống");
                    return View(vm);
                }

                // Create the Member entity from ViewModel
                var member = new Member
                {
                    FullName = vm.FullName,
                    Email = vm.Email,
                    PanicLevel = vm.PanicLevel,
                    Role = vm.Role ?? "Member"
                };

                await _memberService.CreateMemberAsync(member);
                _logger.LogInformation("Member created successfully, redirecting to Index. New Id={Id}", member.Id);
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error creating member");
                ModelState.AddModelError("", $"Lỗi cơ sở dữ liệu: {ex.InnerException?.Message ?? ex.Message}");
                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating member");
                ModelState.AddModelError("", $"Lỗi khi tạo thành viên: {ex.Message}");
                return View(vm);
            }
        }

        // GET: Member/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var member = await _memberService.GetMemberByIdAsync(id.Value);
            if (member == null)
                return NotFound();

            return View(member);
        }

        // POST: Member/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Email,PanicLevel,Role,RowVersion")] Member member)
        {
            if (id != member.Id)
                return NotFound();

            try
            {
                // Log ModelState errors
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors);
                    foreach (var error in errors)
                    {
                        _logger.LogError($"ModelState Error: {error.ErrorMessage}");
                    }
                    return View(member);
                }

                await _memberService.UpdateMemberAsync(member);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating member: {Message}", ex.Message);
                ModelState.AddModelError("", $"Lỗi khi cập nhật thành viên: {ex.InnerException?.Message ?? ex.Message}");
                return View(member);
            }
        }

        // GET: Member/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var member = await _memberService.GetMemberByIdAsync(id.Value);
            if (member == null)
                return NotFound();

            return View(member);
        }

        // POST: Member/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _memberService.DeleteMemberAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting member");
                return StatusCode(500, "Lỗi khi xóa thành viên");
            }
        }

        // GET: Member/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var member = await _memberService.GetMemberByIdAsync(id.Value);
            if (member == null)
                return NotFound();

            return View(member);
        }
    }
}
