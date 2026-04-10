using Abp.Application.Services;
using TestPJ.MultiTenancy.Dto;

namespace TestPJ.MultiTenancy;

public interface ITenantAppService : IAsyncCrudAppService<TenantDto, int, PagedTenantResultRequestDto, CreateTenantDto, TenantDto>
{
}

