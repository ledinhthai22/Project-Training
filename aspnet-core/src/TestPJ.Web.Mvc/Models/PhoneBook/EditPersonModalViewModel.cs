using Abp.AutoMapper;
using TestPJ.Persons;

namespace TestPJ.Web.Models.PhoneBook
{
    [AutoMapFrom(typeof(GetPersonForEditOutput))]
    public class EditPersonModalViewModel : GetPersonForEditOutput
    {
    }
}
