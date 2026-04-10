using Abp.Application.Services;
using System.Threading.Tasks;
using TestPJ.Sessions.Dto;

namespace TestPJ.Sessions;

public interface ISessionAppService : IApplicationService
{
    Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
}
