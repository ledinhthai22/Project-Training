using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using TestPJ.AuthorDtos;

namespace TestPJ.Authoring
{
    public interface IAuthorService : IApplicationService
    {
        Task<(int success, string message, List<string> errors)> ImportAuthorsFromExcelBytes(byte[] excelBytes);

        Task<ListResultDto<AuthorDto>> GetAll(string filter);
        Task<AuthorDto> Get(EntityDto<int> input);
        Task<AuthorDto> Create(CreateAuthorInput input);
        Task<AuthorDto> Update(UpdateAuthorInput input);
        Task Delete(EntityDto<int> input);
        
        // Export Excel
        Task<byte[]> ExportAuthors(string filter);
        
        // Import Excel
        Task<int> ImportAuthors(List<CreateAuthorInput> authors);
    }
}
