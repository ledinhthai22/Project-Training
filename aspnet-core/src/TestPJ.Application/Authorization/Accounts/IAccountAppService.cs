using Abp.Application.Services;
using TestPJ.Authorization.Accounts.Dto;
using System.Threading.Tasks;

namespace TestPJ.Authorization.Accounts;

public interface IAccountAppService : IApplicationService
{
    Task<IsTenantAvailableOutput> IsTenantAvailable(IsTenantAvailableInput input);

    Task<RegisterOutput> Register(RegisterInput input);
}
