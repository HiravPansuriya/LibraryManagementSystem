
using LibraryManagementSystem.Web.Models.Members;

namespace LibraryManagementSystem.Web.Services
{
    public class MemberApiService
    {
        private readonly AuthenticatedApiClient _apiClient;

        public MemberApiService(AuthenticatedApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        // GET: All Members with search and filters.
        public async Task<List<MemberDto>> GetMembersAsync(
            string? searchTerm = null,
            bool? isActive = null,
            DateTime? membershipFrom = null,
            DateTime? membershipTo = null,
            string? sortBy = null)
        {
            var parameters = new List<string>();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                parameters.Add(
                    $"searchTerm={Uri.EscapeDataString(searchTerm.Trim())}");
            }

            if (isActive.HasValue)
            {
                parameters.Add(
                    $"isActive={isActive.Value.ToString().ToLowerInvariant()}");
            }

            if (membershipFrom.HasValue)
            {
                parameters.Add(
                    $"membershipFrom={membershipFrom.Value:yyyy-MM-dd}");
            }

            if (membershipTo.HasValue)
            {
                parameters.Add(
                    $"membershipTo={membershipTo.Value:yyyy-MM-dd}");
            }

            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                parameters.Add(
                    $"sortBy={Uri.EscapeDataString(sortBy)}");
            }

            var url = "api/members";

            if (parameters.Count > 0)
            {
                url += "?" + string.Join("&", parameters);
            }

            return await _apiClient.GetFromJsonAsync<List<MemberDto>>(url)
                   ?? new List<MemberDto>();
        }

        // GET: Member by ID.
        public async Task<MemberDto?> GetMemberByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid member ID.", nameof(id));

            return await _apiClient.GetFromJsonAsync<MemberDto>(
                $"api/members/{id}");
        }

        // POST: Register Member.
        public async Task CreateMemberAsync(MemberFormModel member)
        {
            await _apiClient.PostAsJsonAsync("api/members", member);
        }

        // PUT: Update Member.
        public async Task UpdateMemberAsync(
            int id,
            MemberFormModel member)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid member ID.", nameof(id));

            await _apiClient.PutAsJsonAsync(
                $"api/members/{id}",
                member);
        }

        // PATCH: Deactivate Member.
        public async Task DeactivateMemberAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid member ID.", nameof(id));

            await _apiClient.PatchAsync(
                $"api/members/{id}/deactivate");
        }

        // PATCH: Activate Member.
        public async Task ActivateMemberAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid member ID.", nameof(id));

            await _apiClient.PatchAsync(
                $"api/members/{id}/activate");
        }
    }
}
