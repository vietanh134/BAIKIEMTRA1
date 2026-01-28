using DPS.Data;
using DPS.Models;
using Microsoft.EntityFrameworkCore;

namespace DPS.Services
{
    public interface IDeadlineService
    {
        Task<List<Deadline>> GetAllDeadlinesAsync();
        Task<Deadline> GetDeadlineByIdAsync(int id);
        Task<Deadline> CreateDeadlineAsync(Deadline deadline);
        Task<Deadline> UpdateDeadlineAsync(Deadline deadline);
        Task<bool> DeleteDeadlineAsync(int id);
        Task<Deadline> GetDeadlineWithAssignmentsAsync(int id);
        Task<List<Deadline>> GetDeadlinesByComplexityAsync(int complexity);
        Task<List<Deadline>> GetOverdueDeadlinesAsync();
    }

    public class DeadlineService : IDeadlineService
    {
        private readonly DPSContext _context;
        private readonly ILogger<DeadlineService> _logger;

        public DeadlineService(DPSContext context, ILogger<DeadlineService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Deadline>> GetAllDeadlinesAsync()
        {
            return await _context.Deadlines
                .Include(d => d.Assignments)
                    .ThenInclude(a => a.Member)
                .OrderBy(d => d.DueDate)
                .ToListAsync();
        }

        public async Task<Deadline> GetDeadlineByIdAsync(int id)
        {
            return await _context.Deadlines
                .Include(d => d.Assignments)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Deadline> CreateDeadlineAsync(Deadline deadline)
        {
            if (deadline.DueDate < DateTime.Now)
            {
                throw new ArgumentException("Đừng sống trong quá khứ nữa, hãy chọn ngày tương lai!");
            }

            try
            {
                _logger?.LogInformation("Creating deadline: {TaskName} Due:{DueDate} Complexity:{Complexity}", deadline.TaskName, deadline.DueDate, deadline.Complexity);
                _context.Deadlines.Add(deadline);
                var saved = await _context.SaveChangesAsync();
                _logger?.LogInformation("SaveChangesAsync returned {Count}, Deadline Id after save: {Id}", saved, deadline.Id);

                // Nếu Complexity = 5, gọi SuggestHero
                if (deadline.Complexity == 5)
                {
                    await SuggestHeroAsync(deadline.Id);
                }

                return deadline;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error in CreateDeadlineAsync");
                throw;
            }
        }

        public async Task<Deadline> UpdateDeadlineAsync(Deadline deadline)
        {
            if (deadline.DueDate < DateTime.Now)
            {
                throw new ArgumentException("Đừng sống trong quá khứ nữa, hãy chọn ngày tương lai!");
            }

            try
            {
                _context.Deadlines.Update(deadline);
                await _context.SaveChangesAsync();
                return deadline;
            }
            catch (DbUpdateConcurrencyException)
            {
                // Handle concurrency conflict - reload from database and retry
                var existingDeadline = await _context.Deadlines.FindAsync(deadline.Id);
                if (existingDeadline == null)
                    throw new InvalidOperationException($"Deadline with ID {deadline.Id} not found");
                
                // Update the existing deadline with new values
                existingDeadline.TaskName = deadline.TaskName;
                existingDeadline.Description = deadline.Description;
                existingDeadline.DueDate = deadline.DueDate;
                existingDeadline.Complexity = deadline.Complexity;
                
                _context.Deadlines.Update(existingDeadline);
                await _context.SaveChangesAsync();
                return existingDeadline;
            }
        }

        public async Task<bool> DeleteDeadlineAsync(int id)
        {
            var deadline = await _context.Deadlines.FindAsync(id);
            if (deadline == null) return false;

            _context.Deadlines.Remove(deadline);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Deadline> GetDeadlineWithAssignmentsAsync(int id)
        {
            return await _context.Deadlines
                .Include(d => d.Assignments)
                    .ThenInclude(a => a.Member)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<List<Deadline>> GetDeadlinesByComplexityAsync(int complexity)
        {
            return await _context.Deadlines
                .Where(d => d.Complexity == complexity)
                .OrderBy(d => d.DueDate)
                .ToListAsync();
        }

        public async Task<List<Deadline>> GetOverdueDeadlinesAsync()
        {
            return await _context.Deadlines
                .Where(d => d.DueDate < DateTime.Now)
                .OrderBy(d => d.DueDate)
                .ToListAsync();
        }

        /// <summary>
        /// CHỨC NĂNG HẠI: SuggestHero - Tìm người "gánh team"
        /// Logic: Khi Deadline có Complexity = 5
        /// - Tìm thành viên có PanicLevel < 30
        /// - Lấy người có ít task nhất
        /// - Tự động gán vào Assignments
        /// </summary>
        public async Task SuggestHeroAsync(int deadlineId)
        {
            var deadline = await _context.Deadlines.FindAsync(deadlineId);
            if (deadline == null || deadline.Complexity != 5)
                return;

            // Lấy danh sách thành viên còn bình tĩnh (PanicLevel < 30)
            var calmMembers = await _context.Members
                .Where(m => m.PanicLevel < 30)
                .ToListAsync();

            if (!calmMembers.Any())
                return;

            // Tìm người có ít task nhất
            // Sử dụng Include để load Assignments, tránh N+1 query
            var membersWithTaskCount = await _context.Members
                .Where(m => m.PanicLevel < 30)
                .Include(m => m.Assignments)
                .ToListAsync();

            var hero = membersWithTaskCount
                .OrderBy(m => m.Assignments.Count)
                .FirstOrDefault();

            if (hero != null)
            {
                var assignment = new Assignment
                {
                    MemberId = hero.Id,
                    DeadlineId = deadlineId,
                    Status = 0, // Chưa làm
                    Comment = "🦸 Được chọn làm người gánh team!"
                };

                _context.Assignments.Add(assignment);
                await _context.SaveChangesAsync();
            }
        }
    }
}
