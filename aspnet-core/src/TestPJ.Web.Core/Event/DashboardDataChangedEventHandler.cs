using Abp.Dependency;
using Abp.Events.Bus.Handlers;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using TestPJ.Dashboard;
using TestPJ.Web.Core.SignalR;
using TestPJ.Event;
using Abp.Domain.Uow;

namespace TestPJ.Web.Core.Event
{
    public class DashboardDataChangedEventHandler : IAsyncEventHandler<DashboardDataChangedEventData>, ITransientDependency
    {
        private readonly IHubContext<LibrarySystemHub> _hubContext;
        private readonly IDashboardService _dashboardService;
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        public DashboardDataChangedEventHandler(
            IHubContext<LibrarySystemHub> hubContext,
            IDashboardService dashboardService,
            IUnitOfWorkManager unitOfWorkManager)
        {
            _hubContext = hubContext;
            _dashboardService = dashboardService;
            _unitOfWorkManager = unitOfWorkManager;
        }

        public async Task HandleEventAsync(DashboardDataChangedEventData eventData)
        {
            try
            {
                using (var uow = _unitOfWorkManager.Begin())
                {
                    // Lấy dữ liệu thống kê mới nhất
                    var stats = await _dashboardService.GetBookStatistics();

                    await _hubContext.Clients.All.SendAsync("refreshDashboardUpdate", new
                    {
                        available = stats.Available,
                        borrowed = stats.Borrowed
                    });
                    
                    await uow.CompleteAsync();
                }
            }
            catch (System.Exception ex)
            {
                // Logger.Error("Error while handling DashboardDataChangedEvent", ex);
            }
        }
    }
}
