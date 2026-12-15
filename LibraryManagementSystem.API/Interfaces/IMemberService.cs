using LibraryManagementSystem.API.DTOs.Members;

namespace LibraryManagementSystem.API.Interfaces
{
    public interface IMemberService
    {
        Task<List<MemberResponseDto>> GetAllMembersAsync();

        Task<MemberResponseDto?> GetMemberByIdAsync(int id);

        Task<MemberResponseDto> CreateMemberAsync(CreateMemberDto dto);

        Task<MemberResponseDto?> UpdateMemberAsync(int id, UpdateMemberDto dto);

        Task<bool> SetMemberStatusAsync(int id, bool isActive);

        Task<List<MemberResponseDto>> SearchMembersAsync(MemberSearchDto filter);
    }
}
