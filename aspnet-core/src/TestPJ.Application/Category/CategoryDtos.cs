using Abp.Application.Services.Dto;
using Abp.Domain.Entities.Auditing;

namespace TestPJ.Categorying
{
    public class CategoryDto : FullAuditedEntityDto
    {
        public string CategoryName { get; set; }
    }

    public class CreateCategoryInput
    {
        public string CategoryName { get; set; }
    }

    public class UpdateCategoryInput : CreateCategoryInput
    {
        public int Id { get; set; }
    }
}
