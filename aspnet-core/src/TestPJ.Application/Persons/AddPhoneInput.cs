using System.ComponentModel.DataAnnotations;
using TestPJ;
using TestPJ.Entities;

public class AddPhoneInput
{
    [Range(1, int.MaxValue)]
    public int PersonId { get; set; }

    [Required]
    public PhoneType Type { get; set; }

    [Required]
    [MaxLength(PhoneConsts.MaxNumberLength)]
    [RegularExpression(@"^\d+$")]
    public string Number { get; set; }
}
