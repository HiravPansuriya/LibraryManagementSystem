using LibraryManagementSystem.API.Data;
using LibraryManagementSystem.API.DTOs.Members;
using LibraryManagementSystem.API.Interfaces;
using LibraryManagementSystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.API.Services
{
    public class MemberService : IMemberService
    {
        private readonly LibraryDbContext _context;

        public MemberService(LibraryDbContext context)
        {
            _context = context;
        }

        // GET: All Members
        public async Task<List<MemberResponseDto>> GetAllMembersAsync()
        {
            return await _context.Members
                .AsNoTracking()
                .OrderBy(m => m.FullName)
                .Select(m => new MemberResponseDto
                {
                    Id = m.Id,
                    FullName = m.FullName,
                    Email = m.Email,
                    PhoneNumber = m.PhoneNumber,
                    Address = m.Address,
                    MembershipDate = m.MembershipDate,
                    IsActive = m.IsActive
                })
                .ToListAsync();
        }

        // GET: Member By ID
        public async Task<MemberResponseDto?> GetMemberByIdAsync(int id)
        {
            return await _context.Members
                .AsNoTracking()
                .Where(m => m.Id == id)
                .Select(m => new MemberResponseDto
                {
                    Id = m.Id,
                    FullName = m.FullName,
                    Email = m.Email,
                    PhoneNumber = m.PhoneNumber,
                    Address = m.Address,
                    MembershipDate = m.MembershipDate,
                    IsActive = m.IsActive
                })
                .FirstOrDefaultAsync();
        }

        // POST: Create Member
        public async Task<MemberResponseDto> CreateMemberAsync(CreateMemberDto dto)
        {
            var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

            bool emailExists = await _context.Members.AnyAsync(m => m.Email == normalizedEmail);

            if(emailExists)
            {
                throw new InvalidOperationException("A member with this email already exists.");
            }

            var member = new Member
            {
                FullName = dto.FullName.Trim(),
                Email = normalizedEmail,
                PhoneNumber = dto.PhoneNumber?.Trim(),
                Address = dto.Address?.Trim(),
                MembershipDate = DateTime.UtcNow,
                IsActive = true
            };

            _context.Members.Add(member);

            await _context.SaveChangesAsync();

            return MapToResponse(member);
        }

        // PUT: Update Member
        public async Task<MemberResponseDto?> UpdateMemberAsync(int id, UpdateMemberDto dto)
        {
            var member = await _context.Members.FirstOrDefaultAsync(m => m.Id == id);

            if(member == null)
            {
                return null;
            }

            var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

            bool emailExists = await _context.Members
                .AnyAsync(m => m.Email == normalizedEmail && m.Id != id);

            if(emailExists)
            {
                throw new InvalidOperationException("Another member already uses this email.");
            }

            member.FullName = dto.FullName.Trim();
            member.Email = normalizedEmail;
            member.PhoneNumber = dto.PhoneNumber?.Trim();
            member.Address = dto.Address?.Trim();

            await _context.SaveChangesAsync();

            return MapToResponse(member);
        }

        // PATCH: Activate / Deactivate Member
        public async Task<bool> SetMemberStatusAsync(int id, bool isActive)
        {
            var member = await _context.Members.FirstOrDefaultAsync(m => m.Id == id);

            if(member == null)
            {
                return false;
            }

            member.IsActive = isActive;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<MemberResponseDto>> SearchMembersAsync(MemberSearchDto filter)
        {
            var query = _context.Members.AsNoTracking();

            // Search: Full Name and Email
            if(!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim();

                query = query.Where(m => m.FullName.Contains(term) || m.Email.Contains(term));
            }

            // Filter: Active / Inactive
            if(filter.IsActive.HasValue)
            {
                query = query.Where(m => m.IsActive == filter.IsActive.Value);
            }

            // Filter: Membership From Date
            if(filter.MembershipFrom.HasValue)
            {
                var fromDate = filter.MembershipFrom.Value.Date;

                query = query.Where(m => m.MembershipDate >= fromDate);
            }

            // Filter: Membership To Date
            if(filter.MembershipTo.HasValue)
            {
                var toDate = filter.MembershipTo.Value.Date.AddDays(1);

                query = query.Where(m => m.MembershipDate < toDate);
            }

            var orderedQuery = filter.SortBy?.Trim().ToLowerInvariant() switch
            {
                "newest" => query.OrderByDescending(m => m.MembershipDate),
                "oldest" => query.OrderBy(m => m.MembershipDate),
                _ => query.OrderBy(m => m.FullName)
            };

            return await orderedQuery
                .Select(m => new MemberResponseDto
                {
                    Id = m.Id,
                    FullName = m.FullName,
                    Email = m.Email,
                    PhoneNumber = m.PhoneNumber,
                    Address = m.Address,
                    MembershipDate = m.MembershipDate,
                    IsActive = m.IsActive
                })
                .ToListAsync();
        }


        // Entity to DTO Mapping
        private static MemberResponseDto MapToResponse(Member member)
        {
            return new MemberResponseDto
            {
                Id = member.Id,
                FullName = member.FullName,
                Email = member.Email,
                PhoneNumber = member.PhoneNumber,
                Address = member.Address,
                MembershipDate = member.MembershipDate,
                IsActive = member.IsActive
            };
        }
    }
}
