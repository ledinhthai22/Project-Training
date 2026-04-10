using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Runtime.Security;
using Abp.Runtime.Validation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using TestPJ.Entities;
using TestPJ.Excel;

namespace TestPJ.Categorying
{

    [Authorize(Roles = "Admin")]
    public class CategoryService : ApplicationService, ICategoryService
    {
        private readonly IRepository<Categories> _categoryRepository;
        private readonly IExcelHelper _excelHelper;

        public CategoryService(IRepository<Categories> categoryRepository, IExcelHelper excelHelper)
        {
            _categoryRepository = categoryRepository;
            _excelHelper = excelHelper;
        }

        public async Task<ListResultDto<CategoryDto>> GetAll(string filter)
        {
            var query = _categoryRepository.GetAll();
            if (!string.IsNullOrWhiteSpace(filter))
            {
                var f = filter.ToLower();
                query = query.Where(x => x.CategoryName.ToLower().Contains(f));
            }
            var items = await query.OrderByDescending(x => x.CreationTime).ToListAsync();
            var mapped = ObjectMapper.Map<CategoryDto[]>(items);
            return new ListResultDto<CategoryDto>(mapped);
        }

        public async Task<CategoryDto> Get(EntityDto<int> input)
        {
            var entity = await _categoryRepository.GetAsync(input.Id);
            return ObjectMapper.Map<CategoryDto>(entity);
        }

        public async Task<CategoryDto> Create(CreateCategoryInput input)
        {
            var entity = new Categories
            {
                CategoryName = input.CategoryName
            };
            entity = await _categoryRepository.InsertAsync(entity);
            await CurrentUnitOfWork.SaveChangesAsync();
            return ObjectMapper.Map<CategoryDto>(entity);
        }

        public async Task<CategoryDto> Update(UpdateCategoryInput input)
        {
            var entity = await _categoryRepository.GetAsync(input.Id);
            entity.CategoryName = input.CategoryName;
            await CurrentUnitOfWork.SaveChangesAsync();
            return ObjectMapper.Map<CategoryDto>(entity);
        }

        public async Task Delete(EntityDto<int> input)
        {
            await _categoryRepository.DeleteAsync(input.Id);
        }

        public async Task<byte[]> ExportCategories(string filter)
        {
            var categories = await GetAll(filter ?? "");
            var data = categories.Items.Select(c => new
            {
                c.Id,
                c.CategoryName
            }).ToList();

            var columnMappings = new Dictionary<string, string>
            {
                { "ID", "Id" },
                { "Tên thể loại", "CategoryName" }
            };

            return _excelHelper.ExportToExcel(data, "Categories", columnMappings);
        }

        public async Task<(int success, string message, List<string> errors)> ImportCategoriesFromExcelBytes(byte[] excelBytes)
        {
            if (excelBytes == null || excelBytes.Length == 0)
                return (0, "File rỗng", new List<string> {"Không có dữ liệu"});

            var data = _excelHelper.ImportFromExcel(new MemoryStream(excelBytes));
            var categories = new List<CreateCategoryInput>();
            var errors = new List<string>();
            int rowIndex = 1;

            foreach (var row in data)
            {
                rowIndex++;
                var category = new CreateCategoryInput
                {
                    CategoryName = row.GetValueOrDefault("Tên thể loại") ?? row.GetValueOrDefault("CategoryName") ?? ""
                };

                if (string.IsNullOrWhiteSpace(category.CategoryName))
                {
                    errors.Add($"Dòng {rowIndex}: Thiếu tên thể loại");
                    continue;
                }

                categories.Add(category);
            }

            int count = await ImportCategories(categories);
            var message = $"Đã nhập {count} thể loại thành công.";
            if (errors.Count > 0)
                message += $" Bỏ qua {errors.Count} dòng lỗi.";

            return (count, message, errors);
        }

        public async Task<int> ImportCategories(List<CreateCategoryInput> categories)
        {
            int count = 0;
            foreach (var category in categories)
            {
                try
                {
                    var entity = new Categories
                    {
                        CategoryName = category.CategoryName
                    };
                    await _categoryRepository.InsertAsync(entity);
                    count++;
                }
                catch { }
            }
            await CurrentUnitOfWork.SaveChangesAsync();
            return count;
        }
    }
}
