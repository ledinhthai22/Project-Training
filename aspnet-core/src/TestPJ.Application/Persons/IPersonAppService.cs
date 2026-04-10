using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
namespace TestPJ.Persons
{
    public interface IPersonAppService : IApplicationService
    {
        ListResultDto<PersonListDto> GetPeople(GetPeopleInput input);
        Task CreatePerson(CreatePersonInput input);
        Task DeletePerson(EntityDto<int> input);
        Task DeletePhone(EntityDto<long> input);
        Task<PhoneInPersonListDto> AddPhone(AddPhoneInput input);
        Task<GetPersonForEditOutput> GetPersonForEdit(EntityDto<int> input);
        Task EditPerson(EditPersonInput input);
        //Task CheckBalance();
    }
}
