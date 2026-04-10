using Abp.Application.Services;
using System.Threading.Tasks;
using TestPJ.Dashboard.Dto;

namespace TestPJ.Dashboard
{
    public interface IDashboardService : IApplicationService
    {
        Task<BookStatisticsDto> GetBookStatistics();
        Task<object> GetReturnStatistics(string period);
        Task<object> CountObject();
    }
}