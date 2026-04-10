using System.Threading.Tasks;
using Abp.Dependency;
using Abp.Domain.Uow;
using Abp.Events.Bus.Handlers;
using Microsoft.AspNetCore.SignalR;
using TestPJ.BorrowBook;
using TestPJ.Event;
using TestPJ.Web.Core.SignalR;


namespace TestPJ.Web.Core.Event
{
    public class DataTableChangedDataEventHandler : IAsyncEventHandler<DataTableChangedEventData>, ITransientDependency
    {
        private readonly IHubContext<LibrarySystemHub> _hubContext;
        private readonly IBorrowBookService _borrowBookService;
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        public DataTableChangedDataEventHandler(
            IHubContext<LibrarySystemHub> hubContext,
            IBorrowBookService borrowBookService,
            IUnitOfWorkManager unitOfWorkManager
            )

        {
            _hubContext = hubContext;
            _borrowBookService = borrowBookService;
            _unitOfWorkManager = unitOfWorkManager;
        }
        public async Task HandleEventAsync(DataTableChangedEventData eventData)
        {
            try
            {
                using (var uow = _unitOfWorkManager.Begin())
                {
                    // Lấy danh sách request
                    var approvalResult = _borrowBookService.GetPendingApprovalRequests();

                    // gửi toàn bộ list lên client
                    await _hubContext.Clients.All.SendAsync("ChangedDataTable", new
                    {
                        requests = approvalResult.Items
                    });

                    await uow.CompleteAsync();
                }
            }
            catch (System.Exception ex)
            {
                //Log error if logger is available, or at least don't crash the event bus
                // Logger.Error("Error handling DataTableChangedEventData", ex);
            }
        }
    }
}
