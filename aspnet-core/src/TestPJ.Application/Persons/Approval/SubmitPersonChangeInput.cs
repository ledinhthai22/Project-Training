using System.ComponentModel.DataAnnotations;

namespace TestPJ.Persons.Approval
{
    public class SubmitPersonChangeInput
    {
        [Range(1, int.MaxValue)]
        public int PersonId { get; set; }

        [Required]
        [MaxLength(PersonConsts.MaxNameLength)]
        public string Name { get; set; }

        [Required]
        [MaxLength(PersonConsts.MaxSurnameLength)]
        public string Surname { get; set; }

        [MaxLength(PersonConsts.MaxEmailAddressLength)]
        [EmailAddress]
        public string EmailAddress { get; set; }
    }
}
