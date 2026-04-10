using System.Collections.Generic;
using TestPJ.Persons;

namespace TestPJ.Web.Models.PhoneBook
{
    public class PersonPhonesViewModel
    {
        public int PersonId { get; set; }
        public IReadOnlyList<PhoneInPersonListDto> Phones { get; set; }
    }
}
