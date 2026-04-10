using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace TestPJ.Categorying
{
    public interface ICategoryService : IApplicationService
    {
        Task<(int success, string message, List<string> errors)> ImportCategoriesFromExcelBytes(byte[] excelBytes);

        Task<ListResultDto<CategoryDto>> GetAll(string filter);
        Task<CategoryDto> Get(EntityDto<int> input);
        Task<CategoryDto> Create(CreateCategoryInput input);
        Task<CategoryDto> Update(UpdateCategoryInput input);
        Task Delete(EntityDto<int> input);
        
        // Export Excel
        Task<byte[]> ExportCategories(string filter);
        
        // Import Excel
        Task<int> ImportCategories(List<CreateCategoryInput> categories);
    }
}
