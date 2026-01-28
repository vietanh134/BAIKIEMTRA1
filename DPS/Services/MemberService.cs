using DPS.Data;
using DPS.Models;
using Microsoft.EntityFrameworkCore;

namespace DPS.Services
{
    public interface IMemberService
    {
        Task<List<Member>> GetAllMembersAsync();
        Task<Member> GetMemberByIdAsync(int id);
        Task<Member> CreateMemberAsync(Member member);
        Task<Member> UpdateMemberAsync(Member member);
        Task<bool> DeleteMemberAsync(int id);
        Task<List<Member>> GetMembersWithPanicLevelAsync(int maxPanicLevel);
        Task<bool> EmailExistsAsync(string email);
    }

    public class MemberService : IMemberService
    {
        private readonly DPSContext _context;
        private readonly ILogger<MemberService> _logger;

        public MemberService(DPSContext context, ILogger<MemberService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Member>> GetAllMembersAsync()
        {
            return await _context.Members.ToListAsync();
        }

        public async Task<Member> GetMemberByIdAsync(int id)
        {
            return await _context.Members.FindAsync(id);
        }

        public async Task<Member> CreateMemberAsync(Member member)
        {
            try
            {
                _logger?.LogInformation("Creating member: {FullName} Email:{Email} Role:{Role} PanicLevel:{PanicLevel}", member.FullName, member.Email, member.Role, member.PanicLevel);
                _context.Members.Add(member);
                var saved = await _context.SaveChangesAsync();
                _logger?.LogInformation("SaveChangesAsync returned {Count}, Member Id after save: {Id}", saved, member.Id);
                return member;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error in CreateMemberAsync for {FullName}", member?.FullName);
                throw;
            }
        }

        public async Task<Member> UpdateMemberAsync(Member member)
        {
            try
            {
                _context.Members.Update(member);
                await _context.SaveChangesAsync();
                return member;
            }
            catch (DbUpdateConcurrencyException)
            {
                // Handle concurrency conflict - reload from database and retry
                var existingMember = await _context.Members.FindAsync(member.Id);
                if (existingMember == null)
                    throw new InvalidOperationException($"Member with ID {member.Id} not found");
                
                // Update the existing member with new values
                existingMember.FullName = member.FullName;
                existingMember.Email = member.Email;
                existingMember.PanicLevel = member.PanicLevel;
                existingMember.Role = member.Role;
                
                _context.Members.Update(existingMember);
                await _context.SaveChangesAsync();
                return existingMember;
            }
        }

        public async Task<bool> DeleteMemberAsync(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null) return false;

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Member>> GetMembersWithPanicLevelAsync(int maxPanicLevel)
        {
            return await _context.Members
                .Where(m => m.PanicLevel < maxPanicLevel)
                .ToListAsync();
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Members
                .AnyAsync(m => m.Email == email);
        }
    }
}
