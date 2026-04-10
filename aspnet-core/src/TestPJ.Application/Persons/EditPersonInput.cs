using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;

namespace TestPJ.Persons
{
    public class EditPersonInput : IEntityDto<int>
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(PersonConsts.MaxNameLength)]
        public string Name { get; set; }

        [Required]
        [MaxLength(PersonConsts.MaxSurnameLength)]
        public string Surname { get; set; }

        [EmailAddress]
        [MaxLength(PersonConsts.MaxEmailAddressLength)]
        public string EmailAddress { get; set; }
        public decimal Balance { get; set; }
    }
}
