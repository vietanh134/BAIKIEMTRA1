using DPS.Data;
using DPS.Models;
using Microsoft.EntityFrameworkCore;

namespace DPS.Services
{
    public interface IStatisticsService
    {
        Task<List<(Member Member, int CompletedCount)>> GetTop3HeroesAsync();
        Task<List<(Member Member, int QuittedCount)>> GetTop3BombsAsync();
        Task<int> GetTotalTasksAsync();
        Task<int> GetCompletedTasksAsync();
        Task<double> GetCompletionRateAsync();
    }

    public class StatisticsService : IStatisticsService
    {
        private readonly DPSContext _context;

        public StatisticsService(DPSContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Top 3 "Gánh team" - Hoàn thành nhiều task nhất
        /// </summary>
        public async Task<List<(Member Member, int CompletedCount)>> GetTop3HeroesAsync()
        {
            var heroes = await _context.Members
                .Include(m => m.Assignments)
                .Select(m => new
                {
                    Member = m,
                    CompletedCount = m.Assignments
                        .Where(a => a.Status == 2) // Status = 2 (Đã nộp)
                        .Count()
                })
                .OrderByDescending(x => x.CompletedCount)
                .Take(3)
                .ToListAsync();

            return heroes.Select(h => (h.Member, h.CompletedCount)).ToList();
        }

        /// <summary>
        /// Top 3 "Bom mìn" - Bỏ cuộc nhiều nhất
        /// </summary>
        public async Task<List<(Member Member, int QuittedCount)>> GetTop3BombsAsync()
        {
            var bombs = await _context.Members
                .Include(m => m.Assignments)
                .Select(m => new
                {
                    Member = m,
                    QuittedCount = m.Assignments
                        .Where(a => a.Status == 3) // Status = 3 (Bỏ cuộc)
                        .Count()
                })
                .OrderByDescending(x => x.QuittedCount)
                .Take(3)
                .ToListAsync();

            return bombs.Select(b => (b.Member, b.QuittedCount)).ToList();
        }

        public async Task<int> GetTotalTasksAsync()
        {
            return await _context.Assignments.CountAsync();
        }

        public async Task<int> GetCompletedTasksAsync()
        {
            return await _context.Assignments
                .Where(a => a.Status == 2)
                .CountAsync();
        }

        public async Task<double> GetCompletionRateAsync()
        {
            var total = await GetTotalTasksAsync();
            if (total == 0) return 0;

            var completed = await GetCompletedTasksAsync();
            return (double)completed / total * 100;
        }
    }
}
