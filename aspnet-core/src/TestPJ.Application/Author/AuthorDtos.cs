using Abp.Application.Services.Dto;
using Abp.Domain.Entities.Auditing;

namespace TestPJ.AuthorDtos
{
    public class AuthorDto : FullAuditedEntityDto
    {
        public string AuthorName { get; set; }
        public int Age { get; set; }
        public bool Sex { get; set; }
        public string Address { get; set; }
    }

    public class CreateAuthorInput
    {
        public string AuthorName { get; set; }
        public int Age { get; set; }
        public bool Sex { get; set; }
        public string Address { get; set; }
    }

    public class UpdateAuthorInput : CreateAuthorInput
    {
        public int Id { get; set; }
    }
}
