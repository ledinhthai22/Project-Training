using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using TestPJ.BorrowBook;
using TestPJ.Persons;
namespace TestPJ.Web.Models.BorrowBook
{
    [AutoMapFrom(typeof(ListResultDto<BorrowBookListDto>))]
    public class IndexViewModel : ListResultDto<BorrowBookListDto>
    {
            public string Filter { get; set; }
    }
}
