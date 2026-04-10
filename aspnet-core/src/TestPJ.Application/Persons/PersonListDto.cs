using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace TestPJ.Persons
{
    public class PersonListDto : FullAuditedEntityDto
    {
        public string Name { get; set; }

        public string Surname { get; set; }

        public string EmailAddress { get; set; }
        public decimal Balance { get; set; }
        public List<PhoneInPersonListDto> Phones { get; set; }
    }
    public class PhoneInPersonListDto : CreationAuditedEntityDto<long>
    {
        public PhoneType Type { get; set; }

        public string Number { get; set; }
    }
}
