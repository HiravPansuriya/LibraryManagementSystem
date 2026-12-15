
using System.Net.Http.Json;
using LibraryManagementSystem.Web.Models.Members;

namespace LibraryManagementSystem.Web.Services
{
    public class MemberApiService
    {
        private readonly HttpClient _httpClient;

        public MemberApiService(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("LibraryApi");
        }

        // GET: All Members
        public async Task<List<MemberDto>> GetMembersAsync(string? searchTerm = null, bool? isActive = null, DateTime? membershipFrom = null, DateTime? membershipTo = null)
        {
            var parameters = new List<string>();

            if(!string.IsNullOrWhiteSpace(searchTerm))
            {
                parameters.Add($"searchTerm={Uri.EscapeDataString(searchTerm.Trim())}");
            }

            if(isActive.HasValue)
            {
                parameters.Add($"isActive={isActive.Value.ToString().ToLowerInvariant()}");
            }

            if(membershipFrom.HasValue)
            {
                parameters.Add($"membershipFrom={membershipFrom.Value:yyyy-MM-dd}");
            }

            if(membershipTo.HasValue)
            {
                parameters.Add($"membershipTo={membershipTo.Value:yyyy-MM-dd}");
            }

            var url = "api/members";

            if(parameters.Count > 0)
            {
                url += "?" + string.Join("&", parameters);
            }

            return await _httpClient.GetFromJsonAsync<List<MemberDto>>(url) ?? new List<MemberDto>();
        }

        // GET: Member By ID
        public async Task<MemberDto?> GetMemberByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<MemberDto>($"api/members/{id}");
        }

        // POST: Register Member
        public async Task CreateMemberAsync(MemberFormModel member)
        {
            var response = await _httpClient.PostAsJsonAsync("api/members", member);

            response.EnsureSuccessStatusCode();
        }

        // PUT: Update Member
        public async Task UpdateMemberAsync(int id, MemberFormModel member)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/members/{id}", member);

            response.EnsureSuccessStatusCode();
        }

        // PATCH: Deactivate Member
        public async Task DeactivateMemberAsync(int id)
        {
            var response = await _httpClient.PatchAsync($"api/members/{id}/deactivate", null);

            response.EnsureSuccessStatusCode();
        }

        // PATCH: Activate Member
        public async Task ActivateMemberAsync(int id)
        {
            var response = await _httpClient.PatchAsync($"api/members/{id}/activate", null);

            response.EnsureSuccessStatusCode();
        }
    }
}
