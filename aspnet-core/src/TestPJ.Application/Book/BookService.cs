using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using TestPJ.Core.Entities;
using TestPJ.Entities;
using TestPJ.Excel;

namespace TestPJ.Book
{
    [Authorize]
    public class BookService : ApplicationService, IBookService
    {
        private readonly IRepository<Books> _bookRepository;
        private readonly IRepository<Author> _authorRepository;
        private readonly IRepository<Categories> _categoryRepository;
        private readonly IExcelHelper _excelHelper;

        public BookService(
            IRepository<Books> bookRepository,
            IRepository<Author> authorRepository,
            IRepository<Categories> categoryRepository,
            IExcelHelper excelHelper)
        {
            _bookRepository = bookRepository;
            _authorRepository = authorRepository;
            _categoryRepository = categoryRepository;
            _excelHelper = excelHelper;
        }

        public async Task<ListResultDto<BookListDto>> GetAll(string filter)
        {
            var query = _bookRepository.GetAll()
            .Include(b => b.Author)
            .Include(b => b.Category);
            if (!string.IsNullOrWhiteSpace(filter))
            {
                var f = filter.ToLower();
                query.Where(b =>
                    b.BookName.ToLower().Contains(f) ||
                    (b.Author != null && b.Author.AuthorName.ToLower().Contains(f)) ||
                    (b.Category != null && b.Category.CategoryName.ToLower().Contains(f)));
            }
            var list = await query.OrderByDescending(x => x.CreationTime).ToListAsync();
            var result = list.Select(b => new BookListDto
            {
                Id = b.Id,
                CreationTime = b.CreationTime,
                Name = b.BookName,
                Description = b.Description,
                Price = b.Price,
                Quanlity = b.Quanlity,
                status = b.status,
                AuthorName = b.Author?.AuthorName,
                AuthorId = b.AuthorId,
                CategoryId = b.CategoryId,
                CategoryName = b.Category?.CategoryName
            }).ToList();
            return new ListResultDto<BookListDto>(result);
        }

        public async Task<BookListDto> Get(EntityDto<int> input)
        {
            var b = await _bookRepository.GetAll().Include(x => x.Author).Include(x => x.Category).FirstOrDefaultAsync(x => x.Id == input.Id);
            return new BookListDto
            {
                Id = b.Id,
                CreationTime = b.CreationTime,
                Name = b.BookName,
                Description = b.Description,
                Price = b.Price,
                Quanlity = b.Quanlity,
                status = b.status,
                AuthorName = b.Author?.AuthorName,
                AuthorId = b.AuthorId,
                CategoryId = b.CategoryId,
                CategoryName = b.Category?.CategoryName
            };
        }

        public async Task<BookListDto> Create(CreateBookInput input)
        {
            if (input.AuthorId <= 0 || !await _authorRepository.GetAll().AnyAsync(a => a.Id == input.AuthorId))
            {
                throw new UserFriendlyException("Tác giả không tồn tại. Vui lòng chọn lại.");
            }
            if (input.CategoryId <= 0 || !await _categoryRepository.GetAll().AnyAsync(c => c.Id == input.CategoryId))
            {
                throw new UserFriendlyException("Thể loại không tồn tại. Vui lòng chọn lại.");
            }
            var entity = new Books
            {
                BookName = input.Name,
                Description = input.Description,
                Price = input.Price,
                Quanlity = input.Quanlity,
                status = input.status,
                AuthorId = input.AuthorId,
                CategoryId = input.CategoryId
            };
            try
            {
                entity = await _bookRepository.InsertAsync(entity);
                await CurrentUnitOfWork.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                throw new UserFriendlyException("Không thể lưu Book. Vui lòng kiểm tra tác giả và thể loại còn tồn tại.");
            }
            return await Get(new EntityDto<int>(entity.Id));
        }

        public async Task<BookListDto> Update(UpdateBookInput input)
        {
            if (input.AuthorId <= 0 || !await _authorRepository.GetAll().AnyAsync(a => a.Id == input.AuthorId))
            {
                throw new UserFriendlyException("Tác giả không tồn tại. Vui lòng chọn lại.");
            }
            if (input.CategoryId <= 0 || !await _categoryRepository.GetAll().AnyAsync(c => c.Id == input.CategoryId))
            {
                throw new UserFriendlyException("Thể loại không tồn tại. Vui lòng chọn lại.");
            }
            var b = await _bookRepository.GetAsync(input.Id);
            b.BookName = input.Name;
            b.Description = input.Description;
            b.Price = input.Price;
            b.Quanlity = input.Quanlity;
            b.status = input.status;
            b.AuthorId = input.AuthorId;
            b.CategoryId = input.CategoryId;
            try
            {
                await _bookRepository.UpdateAsync(b);
                await CurrentUnitOfWork.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                throw new UserFriendlyException("Không thể cập nhật Book. Vui lòng kiểm tra tác giả và thể loại còn tồn tại.");
            }
            return await Get(new EntityDto<int>(b.Id));
        }

        public async Task Delete(EntityDto<int> input)
        {
            await _bookRepository.DeleteAsync(input.Id);
        }

        public async Task<byte[]> ExportBooks(string filter)
        {
            var books = await GetAll(filter ?? "");
            var data = books.Items.Select(b => new
            {
                b.Id,
                b.Name,
                b.Description,
                b.Price,
                b.Quanlity,
                Status = b.status ? "Hoạt động" : "Không hoạt động",
                b.AuthorName,
                b.CategoryName
            }).ToList();

            var columnMappings = new Dictionary<string, string>
            {
                { "ID", "Id" },
                { "Tên sách", "Name" },
                { "Mô tả", "Description" },
                { "Giá", "Price" },
                { "Số lượng", "Quanlity" },
                { "Trạng thái", "Status" },
                { "Tác giả", "AuthorName" },
                { "Thể loại", "CategoryName" }
            };

            return _excelHelper.ExportToExcel(data, "Books", columnMappings);
        }

        public async Task<(int success, string message, List<string> errors)> ImportBooksFromExcelBytes(byte[] excelBytes)
        {
            if (excelBytes == null || excelBytes.Length == 0)
                return (0, "File rỗng", new List<string> {"Không có dữ liệu"});

            var data = _excelHelper.ImportFromExcel(new MemoryStream(excelBytes));
            var books = new List<CreateBookInput>();
            var errors = new List<string>();
            int rowIndex = 1;

            foreach (var row in data)
            {
                rowIndex++;
                var book = new CreateBookInput
                {
                    Name = row.GetValueOrDefault("Tên sách") ?? row.GetValueOrDefault("Name") ?? "",
                    Description = row.GetValueOrDefault("Mô tả") ?? row.GetValueOrDefault("Description") ?? "",
                    Price = decimal.TryParse(row.GetValueOrDefault("Giá") ?? row.GetValueOrDefault("Price")?.ToString(), out var price) ? price : 0,
                    Quanlity = int.TryParse(row.GetValueOrDefault("Số lượng") ?? row.GetValueOrDefault("Quanlity")?.ToString(), out var qty) ? qty : 0,
                    status = row.GetValueOrDefault("Trạng thái")?.ToString()?.ToLower() == "hoạt động" || row.GetValueOrDefault("Status")?.ToString()?.ToLower() == "active",
                    AuthorId = int.TryParse(row.GetValueOrDefault("AuthorId") ?? row.GetValueOrDefault("Tác giả ID")?.ToString(), out var authorId) ? authorId : 0,
                    CategoryId = int.TryParse(row.GetValueOrDefault("CategoryId") ?? row.GetValueOrDefault("Thể loại ID")?.ToString(), out var categoryId) ? categoryId : 0
                };

                if (string.IsNullOrWhiteSpace(book.Name))
                {
                    errors.Add($"Dòng {rowIndex}: Thiếu tên sách");
                    continue;
                }

                if (book.AuthorId <= 0)
                    errors.Add($"Dòng {rowIndex}: AuthorId không hợp lệ");

                if (book.CategoryId <= 0)
                    errors.Add($"Dòng {rowIndex}: CategoryId không hợp lệ");

                books.Add(book);
            }

            int count = await ImportBooks(books);
            var message = $"Đã nhập {count} sách thành công.";
            if (errors.Count > 0)
                message += $" Bỏ qua {errors.Count} dòng lỗi.";

            return (count, message, errors);
        }

        public async Task<int> ImportBooks(List<CreateBookInput> books)
        {
            int count = 0;
            foreach (var book in books)
            {
                try
                {
                    // Kiểm tra Author tồn tại
                    if (book.AuthorId <= 0 || !await _authorRepository.GetAll().AnyAsync(a => a.Id == book.AuthorId))
                        continue;

                    // Kiểm tra Category tồn tại
                    if (book.CategoryId <= 0 || !await _categoryRepository.GetAll().AnyAsync(c => c.Id == book.CategoryId))
                        continue;

                    var entity = new Books
                    {
                        BookName = book.Name,
                        Description = book.Description,
                        Price = book.Price,
                        Quanlity = book.Quanlity,
                        status = book.status,
                        AuthorId = book.AuthorId,
                        CategoryId = book.CategoryId
                    };
                    await _bookRepository.InsertAsync(entity);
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
