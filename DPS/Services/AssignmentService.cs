using DPS.Data;
using DPS.Models;
using Microsoft.EntityFrameworkCore;

namespace DPS.Services
{
    public interface IAssignmentService
    {
        Task<List<Assignment>> GetAllAssignmentsAsync();
        Task<Assignment> GetAssignmentByIdAsync(int id);
        Task<Assignment> CreateAssignmentAsync(Assignment assignment);
        Task<Assignment> UpdateAssignmentAsync(Assignment assignment);
        Task<bool> DeleteAssignmentAsync(int id);
        Task<List<Assignment>> GetAssignmentsByMemberAsync(int memberId);
        Task<List<Assignment>> GetAssignmentsByDeadlineAsync(int deadlineId);
    }

    public class AssignmentService : IAssignmentService
    {
        private readonly DPSContext _context;
        private readonly ILogger<AssignmentService> _logger;

        public AssignmentService(DPSContext context, ILogger<AssignmentService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Assignment>> GetAllAssignmentsAsync()
        {
            return await _context.Assignments
                .Include(a => a.Member)
                .Include(a => a.Deadline)
                .ToListAsync();
        }

        public async Task<Assignment> GetAssignmentByIdAsync(int id)
        {
            return await _context.Assignments
                .Include(a => a.Member)
                .Include(a => a.Deadline)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Assignment> CreateAssignmentAsync(Assignment assignment)
        {
            try
            {
                _logger?.LogInformation("Creating assignment: Member={MemberId}, Deadline={DeadlineId}, Status={Status}", assignment.MemberId, assignment.DeadlineId, assignment.Status);
                _context.Assignments.Add(assignment);
                var saved = await _context.SaveChangesAsync();
                _logger?.LogInformation("SaveChangesAsync returned {Count}, Assignment Id after save: {Id}", saved, assignment.Id);
                return assignment;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error in CreateAssignmentAsync for Member={MemberId}, Deadline={DeadlineId}", assignment?.MemberId, assignment?.DeadlineId);
                throw;
            }
        }

        public async Task<Assignment> UpdateAssignmentAsync(Assignment assignment)
        {
            _context.Assignments.Update(assignment);
            await _context.SaveChangesAsync();
            return assignment;
        }

        public async Task<bool> DeleteAssignmentAsync(int id)
        {
            var assignment = await _context.Assignments.FindAsync(id);
            if (assignment == null) return false;

            _context.Assignments.Remove(assignment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Assignment>> GetAssignmentsByMemberAsync(int memberId)
        {
            return await _context.Assignments
                .Where(a => a.MemberId == memberId)
                .Include(a => a.Deadline)
                .ToListAsync();
        }

        public async Task<List<Assignment>> GetAssignmentsByDeadlineAsync(int deadlineId)
        {
            return await _context.Assignments
                .Where(a => a.DeadlineId == deadlineId)
                .Include(a => a.Member)
                .ToListAsync();
        }
    }
}
