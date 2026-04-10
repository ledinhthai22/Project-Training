using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TestPJ.Persons.Approval
{
    public interface IPersonApprovalAppService : IApplicationService
    {   
        Task<long> SubmitChange(SubmitPersonChangeInput input);
        Task<ListResultDto<ChangeRequestDto>> GetPending();
        Task<ChangeDetailOutput> GetDetail(EntityDto<int> input);
        Task Approve(EntityDto<int> input);
        Task Reject(RejectChangeInput input);
    }
}
