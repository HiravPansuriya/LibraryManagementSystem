
using LibraryManagementSystem.API.DTOs.Dashboard;

namespace LibraryManagementSystem.API.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDto> GetSummaryAsync();

        Task<DashboardAnalyticsDto> GetAnalyticsAsync();

        Task<DashboardRecentActivitiesDto> GetRecentActivitiesAsync();

        Task<MemberDashboardDto?> GetMemberDashboardAsync(string email);
    }
}
