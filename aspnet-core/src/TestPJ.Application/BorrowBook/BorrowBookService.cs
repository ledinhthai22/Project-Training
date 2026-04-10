using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.Events.Bus;
using Abp.Net.Mail;
using Abp.Timing;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MimeKit;
using TestPJ.Entities;
using TestPJ.Event;
using TestPJ.Excel;
using TestPJ.Validation;
namespace TestPJ.BorrowBook
{

    [Authorize(Roles = "Admin")]
    public class BorrowBookService : ApplicationService, IBorrowBookService
    {
        private readonly IRepository<Borrowbooks, int> _borrowBookRepository;
        private readonly IRepository<BorrowApprovalRequest, int> _approvalRequestRepository;
        private readonly IRepository<BorrowHistoryLog, int> _historyRepository;
        private readonly IRepository<Books, int> _bookRepository;
        private readonly IRepository<Person, int> _personRepository;
        private readonly IExcelHelper _excelHelper;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _configuration;
        private readonly IEventBus _eventBus;

        private string GetCurrentUserId() => AbpSession.UserId?.ToString() ?? "anonymous";
        private void LogHistory(string action, Dictionary<string, object> payload)
        {
            var sb = new StringBuilder();
            sb.Append("BorrowHistory ");
            sb.Append("user=").Append(GetCurrentUserId()).Append(' ');
            sb.Append("action=").Append(action).Append(' ');
            if (payload != null)
            {
                foreach (var kv in payload)
                {
                    sb.Append(kv.Key).Append('=').Append(kv.Value).Append(' ');
                }
            }
            Logger.Info(sb.ToString().Trim());

            var entity = new BorrowHistoryLog
            {
                Action = action,
                Type = payload != null && payload.TryGetValue("Type", out var t) ? t?.ToString() : null,
                BookName = payload != null && payload.TryGetValue("BookName", out var b) ? b?.ToString() : null,
                RequestId = payload != null && payload.TryGetValue("RequestId", out var r) && int.TryParse(r?.ToString(), out var rid) ? rid : null,
                BorrowBookId = payload != null && payload.TryGetValue("BorrowBookId", out var bb) && int.TryParse(bb?.ToString(), out var bid) ? bid : null,
                Data = payload != null ? JsonSerializer.Serialize(payload) : null
            };
            _historyRepository.Insert(entity);
        }

        public BorrowBookService(
                    IRepository<Borrowbooks, int> borrowBookRepository,
                    IRepository<BorrowApprovalRequest, int> approvalRequestRepository,
                    IRepository<BorrowHistoryLog, int> historyRepository,
                    IRepository<Books, int> bookRepository,
                    IExcelHelper excelHelper,
                    IEmailSender emailSender,
                    IConfiguration configuration,
                    IEventBus eventBus,
                    IRepository<Person, int> personRepository)
        {
            _borrowBookRepository = borrowBookRepository;
            _approvalRequestRepository = approvalRequestRepository;
            _historyRepository = historyRepository;
            _bookRepository = bookRepository;
            _excelHelper = excelHelper;
            _emailSender = emailSender;
            _configuration = configuration;
            _eventBus = eventBus;
            _personRepository = personRepository;

        }

        public ListResultDto<BorrowBookListDto> GetListBorrowBook(GetBorrowInput input)
        {
            var borrowbooks = _borrowBookRepository
                .GetAll()
                .Include(p => p.Book)
                    .ThenInclude(b => b.Author)
                .Include(p => p.Book)
                    .ThenInclude(b => b.Category)
                .OrderBy(p => p.Id)
                .ToList();

            var mapped = ObjectMapper.Map<List<BorrowBookListDto>>(borrowbooks);
            return new ListResultDto<BorrowBookListDto>(mapped);
        }

        private async Task NotifyDashboardUpdate()
        {
            await _eventBus.TriggerAsync(new DashboardDataChangedEventData());
        }

        private async Task NotifyDataTableUpdate()
        {
            await _eventBus.TriggerAsync(new DataTableChangedEventData());
        }

        public async Task<BorrowBookListDto> CreateBorrowBook(AddBorrowBookInput input)
        {
            if (input.BorrowerId.HasValue && input.BorrowerId.Value > 0)
            {
                var person = await _personRepository.FirstOrDefaultAsync(input.BorrowerId.Value);
                if (person == null)
                    throw new Abp.UI.UserFriendlyException("Không tìm thấy người mượn.");

                if (input.BookId.HasValue && input.BookId.Value > 0)
                {
                    var book = await _bookRepository.FirstOrDefaultAsync(input.BookId.Value);
                    if (book != null)
                    {
                        var required = book.Price * input.Quanlity;
                        if (person.Balance < required)
                            throw new Abp.UI.UserFriendlyException(
                                $"Số dư không đủ. Cần {required:N0} VNĐ, hiện có {person.Balance:N0} VNĐ.");
                    }
                }
                else
                {
                    if (person.Balance <= 0)
                        throw new Abp.UI.UserFriendlyException(
                            $"Số dư tài khoản không đủ (hiện có {person.Balance:N0} VNĐ).");
                }
            }
            var borrowBook = new Borrowbooks();
            if (input.BookId.HasValue && input.BookId.Value > 0)
            {
                var book = await _bookRepository.GetAllIncluding(x => x.Author, x => x.Category)
                    .FirstOrDefaultAsync(x => x.Id == input.BookId.Value);
                if (book != null)
                {
                    borrowBook.BookId = book.Id;
                    borrowBook.BookName = book.BookName;
                    borrowBook.Author = book.Author?.AuthorName ?? input.Author;
                    borrowBook.Category = book.Category?.CategoryName ?? input.Category;
                }
                else
                {
                    borrowBook.BookName = input.BookName;
                    borrowBook.Author = input.Author;
                    borrowBook.Category = input.Category;
                }
            }
            else
            {
                borrowBook.BookName = input.BookName;
                borrowBook.Author = input.Author;
                borrowBook.Category = input.Category;
            }


            borrowBook.BorrowDate = input.BorrowDate;
            borrowBook.ReturnDate = null;
            borrowBook.DueDate = input.DueDate ?? input.BorrowDate.AddDays(14);
            borrowBook.BorrowName = input.BorrowName;
            borrowBook.BorrowerId = input.BorrowerId;
            borrowBook.Status = false;
            borrowBook.Version = input.Version;
            borrowBook.Quanlity = input.Quanlity;
            var request = (input.RequestStatus);
            borrowBook.RequestStatus = request;

            var created = await _borrowBookRepository.InsertAsync(borrowBook);
            await CurrentUnitOfWork.SaveChangesAsync();
            await NotifyDashboardUpdate();
            await _eventBus.TriggerAsync(new BorrowBookCreatedEventData
            {
                BookId = created.BookId ?? 0,
                BorrowBookId = created.Id
            });
            LogHistory("CreateDirect", new Dictionary<string, object>
            {
                { "BorrowBookId", created.Id },
                { "BookName", created.BookName },
                {"Author",created.Author },
                {"BorrowName",created.BorrowName },
                {"Quanlity",created.Quanlity },
                {"BorrowDate",created.BorrowDate },
                {"DueDate",created.DueDate }
            });

            return ObjectMapper.Map<BorrowBookListDto>(created);
        }

        public async Task DeleteBorrowBook(EntityDto<int> input)
        {
            await _borrowBookRepository.DeleteAsync(input.Id);
            await CurrentUnitOfWork.SaveChangesAsync();
            await NotifyDashboardUpdate();
            LogHistory("DeleteDirect", new Dictionary<string, object>
            {
                { "BorrowBookId", input.Id }
            });
        }

        public async Task<BorrowBookListDto> GetBorrowBookForEdit(EntityDto<int> input)
        {
            var borrowBook = await _borrowBookRepository.GetAllIncluding(p => p.Book)
                .Include(p => p.Book.Author)
                .Include(p => p.Book.Category)
                .FirstOrDefaultAsync(p => p.Id == input.Id);
            return ObjectMapper.Map<BorrowBookListDto>(borrowBook);
        }

        public async Task<BorrowBookListDto> EditBorrowBook(EditBorrowBook input)
        {
            if (!input.Id.HasValue)
            {
                throw new Exception("Borrow book ID is required for editing");
            }

            var borrowBook = await _borrowBookRepository.GetAllIncluding(p => p.Book)
                .Include(p => p.Book.Author)
                .Include(p => p.Book.Category)
                .FirstOrDefaultAsync(p => p.Id == input.Id.Value);
            if (borrowBook == null)
            {
                throw new Exception("Borrow book not found");
            }



            borrowBook.BookName = input.BookName;
            borrowBook.Author = input.Author;
            borrowBook.Category = input.Category;
            borrowBook.BorrowDate = input.BorrowDate;
            borrowBook.ReturnDate = input.ReturnDate;
            borrowBook.DueDate = input.DueDate ?? input.BorrowDate.AddDays(14);
            borrowBook.BorrowName = input.BorrowName;
            borrowBook.BorrowerId = input.BorrowerId;
            if (borrowBook.Status == false && input.Status == true)
            {
                var book = await _bookRepository.FirstOrDefaultAsync(borrowBook.BookId.Value);
                if (book != null)
                {
                    book.Quanlity += borrowBook.Quanlity;
                    await _bookRepository.UpdateAsync(book);
                }
            }
            borrowBook.Status = input.Status;


            if (borrowBook.Status && !borrowBook.ReturnDate.HasValue)
            {
                borrowBook.ReturnDate = Clock.Now.Date;
            }

            await CurrentUnitOfWork.SaveChangesAsync();
            await NotifyDashboardUpdate();

            LogHistory("EditDirect", new Dictionary<string, object>
            {
                { "BorrowBookId", borrowBook.Id },
                { "BookName", borrowBook.BookName },
                {"Author",borrowBook.Author },
                {"BorrowName",borrowBook.BorrowName },
                {"Quanlity",borrowBook.Quanlity },
                {"BorrowDate",borrowBook.BorrowDate },
                {"DueDate",borrowBook.DueDate }
            });

            return ObjectMapper.Map<BorrowBookListDto>(borrowBook);
        }

        public ListResultDto<BorrowBookListDto> GetBorrowBooks(GetBorrowInput input)
        {
            var query = _borrowBookRepository.GetAll()
                .Include(p => p.Book)
                    .ThenInclude(b => b.Author)
                .Include(p => p.Book)
                    .ThenInclude(b => b.Category)
                .AsQueryable();


            if (!string.IsNullOrWhiteSpace(input.Filter))
            {
                var filter = input.Filter.ToLower();
                query = query.Where(p =>
                    p.BookName.ToLower().Contains(filter) ||
                    p.Author.ToLower().Contains(filter) ||
                    p.Category.ToLower().Contains(filter) ||
                    p.BorrowName.ToLower().Contains(filter)
                );
            }


            if (!string.IsNullOrWhiteSpace(input.BookName))
            {
                var bookNameFilter = input.BookName.ToLower().Trim();
                query = query.Where(p => p.BookName.ToLower().Contains(bookNameFilter));
            }

            if (!string.IsNullOrWhiteSpace(input.Author))
            {
                var authorFilter = input.Author.ToLower().Trim();
                query = query.Where(p => p.Author.ToLower().Contains(authorFilter));
            }

            if (!string.IsNullOrWhiteSpace(input.Category))
            {
                var categoryFilter = input.Category.ToLower().Trim();
                query = query.Where(p => p.Category.ToLower().Contains(categoryFilter));
            }

            if (!string.IsNullOrWhiteSpace(input.BorrowName))
            {
                var borrowNameFilter = input.BorrowName.ToLower().Trim();
                query = query.Where(p => p.BorrowName.ToLower().Contains(borrowNameFilter));
            }


            if (input.Version.HasValue)
            {
                query = query.Where(p => p.Version == input.Version.Value);
            }


            if (input.Status.HasValue)
            {
                query = query.Where(p => p.Status == input.Status.Value);
            }

            var borrowbooks = query.OrderByDescending(p => p.CreationTime).ToList();


            var filteredList = borrowbooks;


            var mapped = ObjectMapper.Map<List<BorrowBookListDto>>(filteredList);
            return new ListResultDto<BorrowBookListDto>(mapped);
        }

        public async Task DeleteMultipleBorrowBooks(List<int> ids)
        {
            foreach (var id in ids)
            {
                await _borrowBookRepository.DeleteAsync(id);
            }
            LogHistory("DeleteMultipleDirect", new Dictionary<string, object>
            {
                { "Count", ids.Count }
            });
        }




        public async Task<BorrowApprovalRequestDto> CreateApprovalRequest(AddBorrowBookInput input)
        {

            if (input.BorrowerId.HasValue && input.BorrowerId.Value > 0)
            {
                var person = await _personRepository.FirstOrDefaultAsync(input.BorrowerId.Value);
                if (person == null)
                    throw new Abp.UI.UserFriendlyException("Không tìm thấy người mượn.");

                if (input.BookId.HasValue && input.BookId.Value > 0)
                {
                    var book = await _bookRepository.FirstOrDefaultAsync(input.BookId.Value);
                    if (book != null)
                    {
                        var required = book.Price * input.Quanlity;
                        if (person.Balance < required)
                            throw new Abp.UI.UserFriendlyException(
                                $"Số dư không đủ. Cần {required:N0} VNĐ, hiện có {person.Balance:N0} VNĐ.");
                    }
                }
                else
                {

                    if (person.Balance <= 0)
                        throw new Abp.UI.UserFriendlyException(
                            $"Số dư tài khoản không đủ để mượn sách (hiện có {person.Balance:N0} VNĐ).");
                }
            }

            var data = new Dictionary<string, string>();
            if (input.BookId.HasValue && input.BookId.Value > 0)
            {
                var book = await _bookRepository.GetAllIncluding(x => x.Author, x => x.Category)
                    .FirstOrDefaultAsync(x => x.Id == input.BookId.Value);
                if (book != null)
                {
                    data["BookId"] = book.Id.ToString();
                    data["BookName"] = book.BookName;
                    data["Author"] = book.Author?.AuthorName ?? input.Author;
                    data["Category"] = book.Category?.CategoryName ?? input.Category;
                }
            }
            if (input.BorrowerId.HasValue && input.BorrowerId.Value > 0)
            {
                data["BorrowerId"] = input.BorrowerId.Value.ToString();
            }
            if (!data.ContainsKey("BookName")) data["BookName"] = input.BookName;
            if (!data.ContainsKey("Author")) data["Author"] = input.Author;
            if (!data.ContainsKey("Category")) data["Category"] = input.Category;
            data["BorrowName"] = input.BorrowName;
            data["BorrowDate"] = input.BorrowDate.ToString("o");
            if (input.ReturnDate.HasValue)
            {
                data["ReturnDate"] = input.ReturnDate.Value.ToString("o");
            }
            var dueValue = input.DueDate ?? input.BorrowDate.AddDays(14);
            data["DueDate"] = dueValue.ToString("o");
            data["Status"] = input.Status.ToString();
            data["Version"] = input.Version.ToString();
            data["Quanlity"] = input.Quanlity.ToString();

            var approvalRequest = new BorrowApprovalRequest
            {
                BorrowBookId = 0,
                RequestType = ApprovalRequestType.Create,
                Status = ApprovalStatus.Pending,
                OldData = null,
                NewData = JsonSerializer.Serialize(data),
                BookName = input.BookName
            };

            var created = await _approvalRequestRepository.InsertAsync(approvalRequest);
            await CurrentUnitOfWork.SaveChangesAsync();
            await NotifyDataTableUpdate();

            LogHistory("CreateRequest", new Dictionary<string, object>
            {
                { "RequestId", created.Id },
                { "Type", "Create" },
                { "BookName", input.BookName },
                {"Author",input.Author },
                {"BorrowName",input.BorrowName }

            });

            return ObjectMapper.Map<BorrowApprovalRequestDto>(created);
        }

        /// <inheritdoc/>
        public async Task<BorrowApprovalRequestDto> CreateDeleteApprovalRequest(CreateApprovalRequestInput input)
        {
            var borrowBook = await _borrowBookRepository.FirstOrDefaultAsync(input.BorrowBookId);
            if (borrowBook != null)
            {
                borrowBook.RequestStatus = false;
                await _borrowBookRepository.UpdateAsync(borrowBook);
            }

            var approvalRequest = new BorrowApprovalRequest
            {
                BorrowBookId = input.BorrowBookId,
                RequestType = ApprovalRequestType.Delete,
                Status = ApprovalStatus.Pending,
                BookName = input.BookName,
                OldData = null,
                NewData = null
            };

            var created = await _approvalRequestRepository.InsertAsync(approvalRequest);
            await CurrentUnitOfWork.SaveChangesAsync();
            await NotifyDataTableUpdate();

            LogHistory("CreateRequest", new Dictionary<string, object>
            {
                { "RequestId", created.Id },
                { "Type", "Delete" },
                { "BorrowBookId", input.BorrowBookId },
                { "BookName", input.BookName }
            });

            return ObjectMapper.Map<BorrowApprovalRequestDto>(created);
        }

        public async Task<BorrowApprovalRequestDto> CreateUpdateApprovalRequest(CreateApprovalRequestInput input)
        {
            var borrowBook = await _borrowBookRepository.FirstOrDefaultAsync(input.BorrowBookId);
            if (borrowBook != null)
            {
                borrowBook.RequestStatus = false;
                await _borrowBookRepository.UpdateAsync(borrowBook);
            }

            var approvalRequest = new BorrowApprovalRequest
            {
                BorrowBookId = input.BorrowBookId,
                RequestType = ApprovalRequestType.Update,
                Status = ApprovalStatus.Pending,
                OldData = input.OldData,
                NewData = input.NewData,
                BookName = input.BookName
            };

            var created = await _approvalRequestRepository.InsertAsync(approvalRequest);
            await CurrentUnitOfWork.SaveChangesAsync();
            await NotifyDataTableUpdate();

            LogHistory("CreateRequest", new Dictionary<string, object>
            {
                { "RequestId", created.Id },
                { "Type", "Update" },
                { "BorrowBookId", input.BorrowBookId },
                { "BookName", input.BookName }
            });

            return ObjectMapper.Map<BorrowApprovalRequestDto>(created);
        }

        public ListResultDto<BorrowApprovalRequestDto> GetPendingApprovalRequests()
        {
            var requests = _approvalRequestRepository
                .GetAll()
                .Where(p => p.Status == ApprovalStatus.Pending)
                .OrderByDescending(p => p.CreationTime)
                .ToList();

            var mapped = ObjectMapper.Map<List<BorrowApprovalRequestDto>>(requests);


            foreach (var req in mapped)
            {
                if (req.RequestType == ApprovalRequestType.Update || req.RequestType == ApprovalRequestType.Delete)
                {
                    var borrowBook = _borrowBookRepository.GetAllIncluding(x => x.Book)
                        .Include(x => x.Book.Author)
                        .Include(x => x.Book.Category);

                }
                else if (req.RequestType == ApprovalRequestType.Create && !string.IsNullOrEmpty(req.NewData))
                {
                    try
                    {
                        var data = JsonSerializer.Deserialize<Dictionary<string, string>>(req.NewData);
                        if (data.TryGetValue("BookId", out var bookIdStr) && int.TryParse(bookIdStr, out var bid) && bid > 0)
                        {
                            var book = _bookRepository.GetAllIncluding(x => x.Author, x => x.Category)
                                .FirstOrDefault(x => x.Id == bid);
                            if (book != null)
                            {
                                req.OriginalAuthorName = book.Author?.AuthorName;
                                req.OriginalCategoryName = book.Category?.CategoryName;
                            }
                        }
                    }
                    catch
                    {

                    }
                }
            }

            return new ListResultDto<BorrowApprovalRequestDto>(mapped);
        }

        public ListResultDto<BorrowHistoryDto> GetBorrowLogs(GetBorrowLogsInput input)
        {

            var query = _historyRepository.GetAll();
            if (input.BorrowBookId.HasValue)
            {
                var id = input.BorrowBookId.Value;
                query = query.Where(x => x.BorrowBookId == id);
            }

            if (!string.IsNullOrWhiteSpace(input.Filter))
            {
                var f = input.Filter.ToLower();
                query = query.Where(x =>
                    (x.Action != null && x.Action.ToLower().Contains(f)) ||
                    (x.Type != null && x.Type.ToLower().Contains(f)) ||
                    (x.BookName != null && x.BookName.ToLower().Contains(f)) ||
                    (x.Data != null && x.Data.ToLower().Contains(f))
                ).OrderByDescending(x => x.CreationTime);
            }
            var items = query.OrderByDescending(x => x.RequestId).ToList();
            var mapped = ObjectMapper.Map<List<BorrowHistoryDto>>(items);
            return new ListResultDto<BorrowHistoryDto>(mapped);
        }

        public async Task<BorrowApprovalRequestDto> ApproveRequest(ApprovalActionInput input)
        {
            var request = await _approvalRequestRepository.GetAsync(input.RequestId);
            if (request == null)
            {
                throw new Exception("Approval request not found");
            }

            if (request.RequestType == ApprovalRequestType.Delete)
            {

                await _borrowBookRepository.DeleteAsync(request.BorrowBookId);
            }
            else if (request.RequestType == ApprovalRequestType.Update)
            {

                var borrowBook = await _borrowBookRepository.GetAsync(request.BorrowBookId);
                if (borrowBook != null && !string.IsNullOrEmpty(request.NewData))
                {
                    var newData = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(request.NewData);
                    bool TryGetInt(JsonElement e, out int v)
                    {
                        v = 0;
                        if (e.ValueKind == JsonValueKind.String) return int.TryParse(e.GetString(), out v);
                        if (e.ValueKind == JsonValueKind.Number) return e.TryGetInt32(out v);
                        return false;
                    }
                    bool TryGetBool(JsonElement e, out bool v)
                    {
                        v = false;
                        if (e.ValueKind == JsonValueKind.String) return bool.TryParse(e.GetString(), out v);
                        if (e.ValueKind == JsonValueKind.True) { v = true; return true; }
                        if (e.ValueKind == JsonValueKind.False) { v = false; return true; }
                        if (e.ValueKind == JsonValueKind.Number) { if (e.TryGetInt32(out var i)) { v = i != 0; return true; } }
                        return false;
                    }
                    bool TryGetDate(JsonElement e, out DateTime v)
                    {
                        v = default;
                        if (e.ValueKind == JsonValueKind.String) return DateTime.TryParse(e.GetString(), out v);
                        return false;
                    }
                    string GetString(JsonElement e)
                    {
                        return e.ValueKind == JsonValueKind.String ? e.GetString() : e.ToString();
                    }
                    if (newData.TryGetValue("BookId", out var bookIdEl) && TryGetInt(bookIdEl, out var newBookId) && newBookId > 0)
                    {
                        var book = await _bookRepository.GetAllIncluding(x => x.Author, x => x.Category)
                            .FirstOrDefaultAsync(x => x.Id == newBookId);
                        if (book != null)
                        {
                            borrowBook.BookId = book.Id;
                            borrowBook.BookName = book.BookName;
                            borrowBook.Author = book.Author?.AuthorName ?? borrowBook.Author;
                            borrowBook.Category = book.Category?.CategoryName ?? borrowBook.Category;
                        }
                    }

                    if (newData.TryGetValue("BorrowerId", out var borrowerIdEl) && TryGetInt(borrowerIdEl, out var newBorrowerId) && newBorrowerId > 0)
                    {
                        borrowBook.BorrowerId = newBorrowerId;
                    }

                    if (newData.TryGetValue("BookName", out var bookNameEl))
                        borrowBook.BookName = GetString(bookNameEl);
                    if (newData.TryGetValue("Author", out var authorEl))
                        borrowBook.Author = GetString(authorEl);
                    if (newData.TryGetValue("Category", out var categoryEl))
                        borrowBook.Category = GetString(categoryEl);
                    if (newData.TryGetValue("BorrowName", out var borrowNameEl))
                        borrowBook.BorrowName = GetString(borrowNameEl);
                    if (newData.TryGetValue("BorrowDate", out var borrowDateEl) && TryGetDate(borrowDateEl, out var borrowDate))
                        borrowBook.BorrowDate = borrowDate;
                    if (newData.TryGetValue("ReturnDate", out var returnDateEl) && TryGetDate(returnDateEl, out var returnDate))
                        borrowBook.ReturnDate = returnDate;
                    if (newData.TryGetValue("DueDate", out var dueDateEl) && TryGetDate(dueDateEl, out var dueDate))
                        borrowBook.DueDate = dueDate;
                    if (newData.TryGetValue("Status", out var statusEl) && TryGetBool(statusEl, out var status))
                    {
                        if (borrowBook.Status == false && status == true)
                        {
                            var book = await _bookRepository.FirstOrDefaultAsync(borrowBook.BookId.Value);
                            if (book != null)
                            {
                                book.Quanlity += borrowBook.Quanlity;
                                await _bookRepository.UpdateAsync(book);
                            }
                        }
                        borrowBook.Status = status;
                        if (status && !borrowBook.ReturnDate.HasValue)
                        {
                            borrowBook.ReturnDate = Clock.Now.Date;
                        }
                    }
                    if (newData.TryGetValue("Version", out var versionEl) && TryGetBool(versionEl, out var version))
                        borrowBook.Version = version;
                    if (newData.TryGetValue("Quanlity", out var qtyEl) && TryGetInt(qtyEl, out var qty))
                        borrowBook.Quanlity = qty;

                    borrowBook.RequestStatus = true;

                    await CurrentUnitOfWork.SaveChangesAsync();
                }
            }
            else if (request.RequestType == ApprovalRequestType.Create)
            {
                if (!string.IsNullOrEmpty(request.NewData))
                {
                    var newData = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(request.NewData);
                    var borrowBook = new Borrowbooks();

                    bool TryGetInt2(JsonElement e, out int v)
                    {
                        v = 0;
                        if (e.ValueKind == JsonValueKind.String) return int.TryParse(e.GetString(), out v);
                        if (e.ValueKind == JsonValueKind.Number) return e.TryGetInt32(out v);
                        return false;
                    }
                    bool TryGetBool2(JsonElement e, out bool v)
                    {
                        v = false;
                        if (e.ValueKind == JsonValueKind.String) return bool.TryParse(e.GetString(), out v);
                        if (e.ValueKind == JsonValueKind.True) { v = true; return true; }
                        if (e.ValueKind == JsonValueKind.False) { v = false; return true; }
                        if (e.ValueKind == JsonValueKind.Number) { if (e.TryGetInt32(out var i)) { v = i != 0; return true; } }
                        return false;
                    }
                    bool TryGetDate2(JsonElement e, out DateTime v)
                    {
                        v = default;
                        if (e.ValueKind == JsonValueKind.String) return DateTime.TryParse(e.GetString(), out v);
                        return false;
                    }
                    string GetString2(JsonElement e)
                    {
                        return e.ValueKind == JsonValueKind.String ? e.GetString() : e.ToString();
                    }
                    if (newData.TryGetValue("BookId", out var bookIdEl2) && TryGetInt2(bookIdEl2, out var createBookId) && createBookId > 0)
                    {
                        var book = await _bookRepository.GetAllIncluding(x => x.Author, x => x.Category)
                            .FirstOrDefaultAsync(x => x.Id == createBookId);
                        if (book != null)
                        {
                            if (newData.TryGetValue("Quanlity", out var qtyEl) && TryGetInt2(qtyEl, out var qty))
                            {
                                if (book.Quanlity >= qty)
                                {
                                    book.Quanlity -= qty;
                                    await _bookRepository.UpdateAsync(book);
                                }
                                else
                                {
                                    throw new Exception("Book is out of stock");
                                }
                            }
                            borrowBook.BookId = book.Id;
                            borrowBook.BookName = book.BookName;
                            borrowBook.Author = book.Author?.AuthorName ?? borrowBook.Author;
                            borrowBook.Category = book.Category?.CategoryName ?? borrowBook.Category;
                        }
                    }

                    if (newData.TryGetValue("BorrowerId", out var borrowerIdEl2) && TryGetInt2(borrowerIdEl2, out var createBorrowerId) && createBorrowerId > 0)
                    {
                        borrowBook.BorrowerId = createBorrowerId;
                    }

                    if (newData.TryGetValue("BookName", out var bookNameEl2) && !string.IsNullOrEmpty(GetString2(bookNameEl2)))
                        borrowBook.BookName = GetString2(bookNameEl2);
                    if (newData.TryGetValue("Author", out var authorEl2) && !string.IsNullOrEmpty(GetString2(authorEl2)))
                        borrowBook.Author = GetString2(authorEl2);
                    if (newData.TryGetValue("Category", out var categoryEl2) && !string.IsNullOrEmpty(GetString2(categoryEl2)))
                        borrowBook.Category = GetString2(categoryEl2);
                    if (newData.TryGetValue("BorrowName", out var borrowNameEl2) && !string.IsNullOrEmpty(GetString2(borrowNameEl2)))
                        borrowBook.BorrowName = GetString2(borrowNameEl2);
                    if (newData.TryGetValue("BorrowDate", out var borrowDateEl2) && TryGetDate2(borrowDateEl2, out var borrowDate))
                        borrowBook.BorrowDate = borrowDate;
                    if (newData.TryGetValue("ReturnDate", out var returnDateEl2) && TryGetDate2(returnDateEl2, out var returnDate2) && returnDate2 != default)
                        borrowBook.ReturnDate = returnDate2;
                    else
                        borrowBook.ReturnDate = null;
                    if (newData.TryGetValue("DueDate", out var dueDateEl2) && TryGetDate2(dueDateEl2, out var dueDate))
                        borrowBook.DueDate = dueDate;
                    if (borrowBook.DueDate == default)
                    {
                        borrowBook.DueDate = borrowBook.BorrowDate.AddDays(14);
                    }
                    borrowBook.Status = false;
                    if (newData.TryGetValue("Version", out var versionEl2) && TryGetBool2(versionEl2, out var version))
                        borrowBook.Version = version;
                    if (newData.TryGetValue("Quanlity", out var qtyEl2) && TryGetInt2(qtyEl2, out var borrowQuanlity))
                        borrowBook.Quanlity = borrowQuanlity;


                    if (string.IsNullOrEmpty(borrowBook.BookName)) borrowBook.BookName = "Unknown Book";
                    if (string.IsNullOrEmpty(borrowBook.Author)) borrowBook.Author = "Unknown Author";
                    if (string.IsNullOrEmpty(borrowBook.Category)) borrowBook.Category = "General";
                    if (string.IsNullOrEmpty(borrowBook.BorrowName)) borrowBook.BorrowName = "Anonymous";
                    if (borrowBook.BorrowDate == default) borrowBook.BorrowDate = DateTime.Now;
                    if (borrowBook.Quanlity <= 0) borrowBook.Quanlity = 1;

                    borrowBook.RequestStatus = true;
                    var created = await _borrowBookRepository.InsertAsync(borrowBook);
                    await CurrentUnitOfWork.SaveChangesAsync();
                    request.BorrowBookId = created.Id;
                    request.BookName = created.BookName;
                }
            }

            request.Status = ApprovalStatus.Submitted;
            await _approvalRequestRepository.UpdateAsync(request);
            await CurrentUnitOfWork.SaveChangesAsync();
            await NotifyDashboardUpdate();
            await NotifyDataTableUpdate();

            LogHistory("ApproveRequest", new Dictionary<string, object>
            {
                { "RequestId", request.Id },
                { "Type", request.RequestType.ToString() },
                { "BorrowBookId", request.BorrowBookId }
            });

            return ObjectMapper.Map<BorrowApprovalRequestDto>(request);
        }

        public async Task<BorrowApprovalRequestDto> RejectRequest(ApprovalActionInput input)
        {
            var request = await _approvalRequestRepository.GetAsync(input.RequestId);
            if (request == null)
            {
                throw new Exception("Approval request not found");
            }


            if (request.RequestType == ApprovalRequestType.Delete || request.RequestType == ApprovalRequestType.Update)
            {
                var borrowBook = await _borrowBookRepository.FirstOrDefaultAsync(request.BorrowBookId);
                if (borrowBook != null)
                {
                    borrowBook.RequestStatus = true;
                    await _borrowBookRepository.UpdateAsync(borrowBook);
                }
            }

            request.Status = ApprovalStatus.Rejected;
            request.RejectionReason = input.RejectionReason;

            await _approvalRequestRepository.UpdateAsync(request);
            await CurrentUnitOfWork.SaveChangesAsync();
            await NotifyDataTableUpdate();

            LogHistory("RejectRequest", new Dictionary<string, object>
            {
                { "RequestId", request.Id },
                { "Type", request.RequestType.ToString() }
            });

            return ObjectMapper.Map<BorrowApprovalRequestDto>(request);
        }

        public async Task<BorrowApprovalRequestDto> GetApprovalRequestForEdit(EntityDto<int> input)
        {
            var request = await _approvalRequestRepository.GetAsync(input.Id);
            return ObjectMapper.Map<BorrowApprovalRequestDto>(request);
        }

        public async Task<BorrowApprovalRequestDto> DeleteApprovalRequest(ApprovalActionInput input)
        {
            var request = await _approvalRequestRepository.GetAsync(input.RequestId);
            if (request == null)
            {
                throw new Exception("Approval request not found");
            }

            await _approvalRequestRepository.DeleteAsync(request);
            await CurrentUnitOfWork.SaveChangesAsync();
            await NotifyDataTableUpdate();

            LogHistory("DeleteRequest", new Dictionary<string, object>
            {
                { "RequestId", request.Id },
                { "Type", request.RequestType.ToString() }
            });

            return ObjectMapper.Map<BorrowApprovalRequestDto>(request);
        }
        public async Task<BorrowApprovalRequestDto> AcceptApprovalResquest(ApprovalActionInput input)
        {
            return await ApproveRequest(input);
        }

        public async Task<BorrowApprovalRequestDto> SubmitRequests(List<int> requestIds)
        {
            if (requestIds == null || requestIds.Count == 0)
            {
                throw new Exception("No requests selected");
            }

            foreach (var requestId in requestIds)
            {
                var request = await _approvalRequestRepository.GetAsync(requestId);
                if (request != null)
                {

                    request.Status = ApprovalStatus.Submitted;
                    await _approvalRequestRepository.UpdateAsync(request);

                    LogHistory("SubmitRequest", new Dictionary<string, object>
                    {
                        { "RequestId", request.Id },
                        { "Type", request.RequestType.ToString() }
                    });
                }
            }

            await CurrentUnitOfWork.SaveChangesAsync();

            return new BorrowApprovalRequestDto { Id = requestIds.Count };
        }

        public async Task UpdateMultipleBorrowBooksStatus(List<int> ids, bool status)
        {
            if (ids == null || ids.Count == 0)
                return;

            foreach (var id in ids)
            {
                var borrowBook = await _borrowBookRepository.FirstOrDefaultAsync(id);
                if (borrowBook == null)
                    continue;

                if (borrowBook.Status == false && status == true)
                {
                    var book = await _bookRepository.FirstOrDefaultAsync(borrowBook.BookId.Value);
                    if (book != null)
                    {
                        book.Quanlity += borrowBook.Quanlity;
                        await _bookRepository.UpdateAsync(book);
                    }
                }


                borrowBook.Status = status;
                if (status && !borrowBook.ReturnDate.HasValue)
                {
                    borrowBook.ReturnDate = Clock.Now.Date;
                }
                await _borrowBookRepository.UpdateAsync(borrowBook);
            }

            await CurrentUnitOfWork.SaveChangesAsync();
            await NotifyDashboardUpdate();
            await NotifyDataTableUpdate();

            LogHistory("UpdateMultipleStatus", new Dictionary<string, object>
            {
                { "Count", ids.Count },
                { "Status", status }
            });
        }

        public async Task<byte[]> ExportBorrowBooks(GetBorrowInput input)
        {
            var borrowBooks = GetBorrowBooks(input);
            var data = borrowBooks.Items.Select(b => new
            {
                b.Id,
                b.BookName,
                b.Author,
                b.Category,
                b.BorrowDate,
                b.DueDate,
                b.ReturnDate,
                b.BorrowName,
                Status = b.Status ? "Đã trả" : "Chưa trả",
                Quanlity = (int)b.Quanlity
            }).ToList();

            var columnMappings = new Dictionary<string, string>
            {
                { "ID", "Id" },
                { "Tên sách", "BookName" },
                { "Tác giả", "Author" },
                { "Thể loại", "Category" },
                { "Ngày mượn", "BorrowDate" },
                { "Hạn trả", "DueDate" },
                { "Ngày trả", "ReturnDate" },
                { "Tên người mượn", "BorrowName" },
                { "Trạng thái", "Status" },
                { "Số lượng", "Quanlity" }
            };

            return _excelHelper.ExportToExcel(data, "BorrowBooks", columnMappings);
        }

        public async Task<byte[]> ExportBorrowBooksByIds(List<int> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                return _excelHelper.ExportToExcel(new List<object>(), "BorrowBooks", new Dictionary<string, string>());
            }
            var items = await _borrowBookRepository.GetAllListAsync(x => ids.Contains(x.Id));
            var data = items.Select(b => new
            {
                b.Id,
                b.BookName,
                b.Author,
                b.Category,
                b.BorrowDate,
                b.ReturnDate,
                b.BorrowName,
                Status = b.Status ? "Đã trả" : "Chưa trả",
                Quanlity = (int)b.Quanlity
            }).ToList();

            var columnMappings = new Dictionary<string, string>
            {
                { "ID", "Id" },
                { "Tên sách", "BookName" },
                { "Tác giả", "Author" },
                { "Thể loại", "Category" },
                { "Ngày mượn", "BorrowDate" },
                { "Ngày trả", "ReturnDate" },
                { "Tên người mượn", "BorrowName" },
                { "Trạng thái", "Status" },
                { "Số lượng", "Quanlity" }
            };
            return _excelHelper.ExportToExcel(data, "BorrowBooks", columnMappings);
        }

        public async Task<(int success, string message, List<string> errors)> ImportBorrowBooksFromExcelPositionBytes(byte[] excelBytes)
        {
            if (excelBytes == null || excelBytes.Length == 0)
            {
                return (0, "File Excel rỗng", new List<string> { "Không có dữ liệu" });
            }

            var data = _excelHelper.ImportFromExcelByPosition(new MemoryStream(excelBytes));
            var borrowBooks = new List<AddBorrowBookInput>();
            var errors = new List<string>();
            int rowIndex = 1;

            foreach (var row in data)
            {
                rowIndex++;
                string bookName = row.Count > 0 ? row[0] : "";
                string author = row.Count > 1 ? row[1] : "";
                string category = row.Count > 2 ? row[2] : "";
                string borrower = row.Count > 3 ? row[3] : "";
                var borrowDateRaw = row.Count > 4 ? row[4] : null;
                var dueDateRaw = row.Count > 5 ? row[5] : null;
                var returnDateRaw = row.Count > 6 ? row[6] : null;
                var statusRaw = row.Count > 7 ? row[7] : null;
                var qtyRaw = row.Count > 8 ? row[8] : null;

                var rowErrors = new List<string>();
                if (string.IsNullOrWhiteSpace(bookName)) rowErrors.Add("Thiếu Tên sách");
                if (string.IsNullOrWhiteSpace(author)) rowErrors.Add("Thiếu Tác giả");
                if (string.IsNullOrWhiteSpace(category)) rowErrors.Add("Thiếu Thể loại");
                if (string.IsNullOrWhiteSpace(borrower)) rowErrors.Add("Thiếu Tên người mượn");

                DateTime borrowDate = DateTime.Now;
                if (!DateTime.TryParse(borrowDateRaw?.ToString(), out borrowDate))
                    rowErrors.Add("Ngày mượn không hợp lệ");

                DateTime? dueDate = null;
                if (!string.IsNullOrWhiteSpace(dueDateRaw?.ToString()))
                    if (DateTime.TryParse(dueDateRaw.ToString(), out var dd))
                        dueDate = dd;
                    else
                        rowErrors.Add("Hạn trả không hợp lệ");

                DateTime? returnDate = null;
                if (!string.IsNullOrWhiteSpace(returnDateRaw?.ToString()))
                    if (DateTime.TryParse(returnDateRaw.ToString(), out var rd))
                        returnDate = rd;
                    else
                        rowErrors.Add("Ngày trả không hợp lệ");

                int qty = 1;
                if (!string.IsNullOrWhiteSpace(qtyRaw?.ToString()) && !int.TryParse(qtyRaw.ToString(), out qty))
                    rowErrors.Add("Số lượng không hợp lệ");

                bool status = false;
                if (!string.IsNullOrWhiteSpace(statusRaw?.ToString()))
                    status = statusRaw.ToString().Trim().ToLower() == "đã trả" || statusRaw.ToString().Trim().ToLower() == "returned" || statusRaw.ToString().Trim().ToLower() == "true";

                if (rowErrors.Count > 0)
                {
                    errors.Add($"Dòng {rowIndex}: {string.Join("; ", rowErrors)}");
                    continue;
                }

                var input = new AddBorrowBookInput
                {
                    BookName = bookName,
                    Author = author,
                    Category = category,
                    BorrowName = borrower,
                    BorrowDate = borrowDate,
                    DueDate = dueDate,
                    ReturnDate = returnDate,
                    Status = status,
                    Version = false,
                    Quanlity = qty
                };
                borrowBooks.Add(input);
            }

            int count = 0;
            if (borrowBooks.Count > 0)
            {
                count = await ImportBorrowBooks(borrowBooks);
            }

            var message = $"Đã gửi {count} yêu cầu tạo mới.";
            if (errors.Count > 0)
                message += $" Bỏ qua {errors.Count} dòng lỗi.";
            return (count, message, errors);
        }

        public async Task<int> ImportBorrowBooks(List<AddBorrowBookInput> borrowBooks)
        {
            int count = 0;
            foreach (var input in borrowBooks)
            {
                try
                {
                    await CreateApprovalRequest(input);
                    count++;
                }
                catch { }
            }
            await CurrentUnitOfWork.SaveChangesAsync();
            return count;
        }

        private async Task SendMailAsync(string toEmail, string subject, string body)
        {
            var host = _configuration["Abp:Smtp:Host"];
            var portStr = _configuration["Abp:Smtp:Port"];
            var port = 587;
            int.TryParse(portStr, out port);
            var username = _configuration["Abp:Smtp:UserName"];
            var password = _configuration["Abp:Smtp:Password"];
            var fromAddr = _configuration["Abp:Smtp:DefaultFromAddress"];
            var fromName = _configuration["Abp:Smtp:DefaultFromDisplayName"] ?? "Notification";

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(fromName, fromAddr));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;
            message.Body = new BodyBuilder { HtmlBody = body }.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(host, port, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(username, password);
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }

        public async Task<int> SendOverdueEmailsByIds(List<int> ids)
        {
            if (ids == null || ids.Count == 0) return 0;

            var today = Clock.Now.Date;
            Logger.Info($"[SendOverdue] Service called with {ids.Count} IDs.");


            var items = await _borrowBookRepository.GetAll()
                .Include(x => x.Borrower)
                .Where(x => ids.Contains(x.Id) && x.Status == false)
                .ToListAsync();

            Logger.Info($"[SendOverdue] Found {items.Count} items.");

            var overdue = items.Where(x =>
                today >= x.DueDate.Value.Date ||
                (x.ReturnDate.HasValue && x.ReturnDate.Value.Date > x.DueDate.Value.Date)
            ).ToList();

            var sent = 0;
            foreach (var b in overdue)
            {
                if (b.Borrower == null)
                {
                    Logger.Warn($"Skipping {b.Id}: Borrower null");
                    continue;
                }
                var email = b.Borrower?.EmailAddress;
                if (string.IsNullOrWhiteSpace(email) || !ValidationHelper.IsEmail(email))
                {
                    Logger.Warn($"Skipping {b.Id}: Invalid email '{email}'");
                    continue;
                }

                var compareDate = b.ReturnDate.HasValue ? b.ReturnDate.Value.Date : today;
                var days = (compareDate - b.DueDate.Value.Date).Days;
                var subject = $"Nhắc quá hạn trả sách: {b.BookName}";
                var body = "<p>Xin chào " + b.BorrowName + ",</p>" +
                           "<p>Cuốn sách <strong>" + b.BookName + "</strong> đã quá hạn trả.</p>" +
                           "<p>Hạn trả: <strong>" + b.DueDate.Value.ToString("dd/MM/yyyy") +
                           "</strong> | Quá hạn: <strong>" + days + " ngày</strong>.</p>" +
                           "<p>Vui lòng sớm hoàn trả sách.<br/> Xin cảm ơn.</p>";
                try
                {
                    await SendMailAsync(email, subject, body);
                    sent++;
                    Logger.Info($"[SendOverdue] Sent email to {email}");
                }
                catch (Exception ex)
                {
                    Logger.Warn($"[SendOverdue] Failed to send to {email}: {ex.Message}", ex);
                }
            }

            Logger.Info($"[SendOverdue] Total sent: {sent}");
            return sent;
        }

    }
}