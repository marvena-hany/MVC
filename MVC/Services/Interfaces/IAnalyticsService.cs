using MVC.ViewModels.IAnalyticsViewModel;
namespace MVC.Services.Interfaces
{
    public interface IAnalyticsService
    {
        Task<AnalyticsViewModel> GetData(CancellationToken ct = default);
    }
}
