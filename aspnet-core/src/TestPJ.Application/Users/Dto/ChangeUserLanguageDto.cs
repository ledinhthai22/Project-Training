using System.ComponentModel.DataAnnotations;

namespace TestPJ.Users.Dto;

public class ChangeUserLanguageDto
{
    [Required]
    public string LanguageName { get; set; }
}