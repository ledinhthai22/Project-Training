using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Domain.Entities;
using Abp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using TestPJ.AuthorDtos;
using TestPJ.Core.Entities;
using TestPJ.Entities;
using TestPJ.Excel;
namespace TestPJ.Authoring
{
    public class AuthorService : ApplicationService, IAuthorService
    {
        private readonly IRepository<Author> _authorRepository;
        private readonly IExcelHelper _excelHelper;

        public AuthorService(IRepository<Author> authorRepository, IExcelHelper excelHelper)
        {
            _authorRepository = authorRepository;
            _excelHelper = excelHelper;
        }

        public async Task<ListResultDto<AuthorDto>> GetAll(string filter)
        {
            var query = _authorRepository.GetAll();
            if (!string.IsNullOrWhiteSpace(filter))
            {
                var f = filter.ToLower();
                query = query.Where(x => x.AuthorName.ToLower().Contains(f) || x.Address.ToLower().Contains(f));
            }

            var items = await query.OrderByDescending(x => x.CreationTime).ToListAsync();
            var mapped = ObjectMapper.Map<AuthorDto[]>(items);
            return new ListResultDto<AuthorDto>(mapped);
        }

        public async Task<AuthorDto> Get(EntityDto<int> input)
        {
            var entity = await _authorRepository.GetAsync(input.Id);
            return ObjectMapper.Map<AuthorDto>(entity);
        }

        public async Task<AuthorDto> Create(CreateAuthorInput input)
        {
            var entity = new Author
            {
                AuthorName = input.AuthorName,
                Age = input.Age,
                Sex = input.Sex,
                Address = input.Address
            };
            entity = await _authorRepository.InsertAsync(entity);
            await CurrentUnitOfWork.SaveChangesAsync();
            return ObjectMapper.Map<AuthorDto>(entity);
        }

        public async Task<AuthorDto> Update(UpdateAuthorInput input)
        {
            var entity = await _authorRepository.GetAsync(input.Id);
            entity.AuthorName = input.AuthorName;
            entity.Age = input.Age;
            entity.Sex = input.Sex;
            entity.Address = input.Address;
            await CurrentUnitOfWork.SaveChangesAsync();
            return ObjectMapper.Map<AuthorDto>(entity);
        }

        public async Task Delete(EntityDto<int> input)
        {
            await _authorRepository.DeleteAsync(input.Id);
        }

        public async Task<byte[]> ExportAuthors(string filter)
        {
            var authors = await GetAll(filter ?? "");
            var data = authors.Items.Select(a => new
            {
                a.Id,
                a.AuthorName,
                a.Age,
                Sex = a.Sex ? "Nam" : "Nữ",
                a.Address
            }).ToList();

            var columnMappings = new Dictionary<string, string>
            {
                { "ID", "Id" },
                { "Tên tác giả", "AuthorName" },
                { "Tuổi", "Age" },
                { "Giới tính", "Sex" },
                { "Địa chỉ", "Address" }
            };

            return _excelHelper.ExportToExcel(data, "Authors", columnMappings);
        }

        public async Task<(int success, string message, List<string> errors)> ImportAuthorsFromExcelBytes(byte[] excelBytes)
        {
            if (excelBytes == null || excelBytes.Length == 0)
                return (0, "File rỗng", new List<string> { "Không có dữ liệu" });

            var data = _excelHelper.ImportFromExcel(new MemoryStream(excelBytes));
            var authors = new List<CreateAuthorInput>();
            var errors = new List<string>();
            int rowIndex = 1;

            foreach (var row in data)
            {
                rowIndex++;
                var author = new CreateAuthorInput
                {
                    AuthorName = row.GetValueOrDefault("Tên tác giả") ?? row.GetValueOrDefault("AuthorName") ?? row.GetValueOrDefault("name") ?? row.GetValueOrDefault("Name") ?? "",
                    Age = int.TryParse(row.GetValueOrDefault("Tuổi") ?? row.GetValueOrDefault("Age") ?? row.GetValueOrDefault("age")?.ToString(), out var age) ? age : 0,
                    Sex = row.GetValueOrDefault("Giới tính")?.ToString()?.ToLower() == "nam" || row.GetValueOrDefault("Sex")?.ToString()?.ToLower() == "male" || row.GetValueOrDefault("sex")?.ToString()?.ToLower() == "male",
                    Address = row.GetValueOrDefault("Địa chỉ") ?? row.GetValueOrDefault("Address") ?? row.GetValueOrDefault("address") ?? ""
                };

                if (string.IsNullOrWhiteSpace(author.AuthorName))
                {
                    errors.Add($"Dòng {rowIndex}: Thiếu tên tác giả");
                    continue;
                }

                authors.Add(author);
            }

            int count = await ImportAuthors(authors);
            var message = $"Đã nhập {count} tác giả thành công.";
            if (errors.Count > 0)
                message += $" Bỏ qua {errors.Count} dòng lỗi.";

            return (count, message, errors);
        }

        public async Task<int> ImportAuthors(List<CreateAuthorInput> authors)
        {
            int count = 0;
            foreach (var author in authors)
            {
                try
                {
                    var entity = new Author
                    {
                        AuthorName = author.AuthorName,
                        Age = author.Age,
                        Sex = author.Sex,
                        Address = author.Address
                    };
                    await _authorRepository.InsertAsync(entity);
                    count++;
                }
                catch
                {
                    // Bỏ qua bản ghi lỗi
                }
            }
            await CurrentUnitOfWork.SaveChangesAsync();
            return count;
        }
    }
}
