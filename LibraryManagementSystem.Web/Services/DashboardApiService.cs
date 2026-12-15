
using LibraryManagementSystem.Web.Models.Dashboard;

namespace LibraryManagementSystem.Web.Services
{
    public class DashboardApiService
    {
        private readonly AuthenticatedApiClient _apiClient;

        public DashboardApiService(AuthenticatedApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<DashboardSummaryDto?> GetSummaryAsync()
        {
            return await _apiClient.GetFromJsonAsync<DashboardSummaryDto>(
                "api/dashboard/summary");
        }

        public async Task<DashboardAnalyticsDto?> GetAnalyticsAsync()
        {
            return await _apiClient.GetFromJsonAsync<DashboardAnalyticsDto>(
                "api/dashboard/analytics");
        }

        public async Task<DashboardRecentActivitiesDto?> GetRecentActivitiesAsync()
        {
            return await _apiClient.GetFromJsonAsync<DashboardRecentActivitiesDto>(
                "api/dashboard/recent-activities");
        }

        public async Task<MemberDashboardDto?> GetMemberDashboardAsync()
        {
            return await _apiClient.GetFromJsonAsync<MemberDashboardDto>(
                "api/dashboard/member");
        }
    }
}
