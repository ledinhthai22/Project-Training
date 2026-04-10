using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System.Threading.Tasks;

namespace TestPJ.Book
{
    public interface IBookService : IApplicationService
    {
        Task<ListResultDto<BookListDto>> GetAll(string filter);
        Task<BookListDto> Get(EntityDto<int> input);
        Task<BookListDto> Create(CreateBookInput input);
        Task<BookListDto> Update(UpdateBookInput input);
        Task Delete(EntityDto<int> input);

        // Export Excel
        Task<byte[]> ExportBooks(string filter);

        // Import Excel
        Task<int> ImportBooks(List<CreateBookInput> books);
        Task<(int success, string message, List<string> errors)> ImportBooksFromExcelBytes(byte[] excelBytes);
    }
}
