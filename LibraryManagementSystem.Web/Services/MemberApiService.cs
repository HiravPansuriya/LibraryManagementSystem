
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
        public async Task<List<MemberDto>> GetMembersAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<MemberDto>>("api/members") ?? new List<MemberDto>();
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
