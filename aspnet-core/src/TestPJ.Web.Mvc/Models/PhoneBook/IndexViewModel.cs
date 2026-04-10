using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using TestPJ.Persons;

namespace TestPJ.Web.Models.PhoneBook
{
    [AutoMapFrom(typeof(ListResultDto<PersonListDto>))]
    public class IndexViewModel : ListResultDto<PersonListDto>
    {
        public string Filter { get; set; }
    }

}