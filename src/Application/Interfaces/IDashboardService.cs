using AppStoreAnalytics.Application.DTOs;

namespace AppStoreAnalytics.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardAsync(int appId, int days = 30, CancellationToken ct = default);
    Task<IReadOnlyList<ReviewDto>> GetReviewsAsync(int appId, int page = 1, int pageSize = 20, CancellationToken ct = default);
}
