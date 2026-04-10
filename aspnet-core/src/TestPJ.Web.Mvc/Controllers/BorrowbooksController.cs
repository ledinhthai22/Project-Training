using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestPJ.BorrowBook;
using TestPJ.Controllers;
using TestPJ.Excel;
using TestPJ.Web.Models.BorrowBook;

namespace TestPJ.Web.Controllers
{


    public class BorrowbooksController : TestPJControllerBase
    {
        private readonly IBorrowBookService _borrowBookService;
        private readonly IExcelHelper _excelHelper;

        public BorrowbooksController(IBorrowBookService borrowBookService, IExcelHelper excelHelper)
        {
            _borrowBookService = borrowBookService;
            _excelHelper = excelHelper;
        }

        public IActionResult Index(GetBorrowInput input)
        {
            var output = _borrowBookService.GetBorrowBooks(input);

            var model = ObjectMapper.Map<IndexViewModel>(output);

            model.Filter = input.Filter;

            return View(model);
        }
        [Authorize(Roles = "Admin")]
        public PartialViewResult CreateBorrowModal()
        {
            return PartialView("_CreateBorrowModal");
        }

        [Authorize(Roles = "Admin")]
        public async Task<PartialViewResult> EditBorrowModal(int id)
        {
            var borrowBook = await _borrowBookService.GetBorrowBookForEdit(new Abp.Application.Services.Dto.EntityDto<int>(id));
            return PartialView("_EditBorrowModal", borrowBook);
        }

        public IActionResult BorrowList(GetBorrowInput input)
        {
            var output = _borrowBookService.GetBorrowBooks(input);
            var model = ObjectMapper.Map<IndexViewModel>(output);
            model.Filter = input.Filter;
            return PartialView("_BorrowList", model);
        }


        [HttpGet]
        public IActionResult GetBorrowDataTable(
            string filter,
            string bookName,
            string author,
            string category,
            string borrowName,
            bool? version,
            bool? status,
            string overdue,
            string borrowDateFrom,
            string borrowDateTo,
            string returnDateFrom,
            string returnDateTo)
        {
            var input = new GetBorrowInput
            {
                Filter = filter ?? string.Empty,
                BookName = bookName,
                Author = author,
                Category = category,
                BorrowName = borrowName,
                Version = version,
                Status = status,
                OverDue = overdue,
                BorrowDateFrom = DateTime.TryParse(borrowDateFrom, out var bdf) ? bdf : null,
                BorrowDateTo = DateTime.TryParse(borrowDateTo, out var bdt) ? bdt : null,
                ReturnDateFrom = DateTime.TryParse(returnDateFrom, out var rdf) ? rdf : null,
                ReturnDateTo = DateTime.TryParse(returnDateTo, out var rdt) ? rdt : null
            };
            var output = _borrowBookService.GetBorrowBooks(input);

            return Json(new
            {
                data = output.Items
            });
        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult GetApprovalDataTable(string filter)
        {
            var output = _borrowBookService.GetPendingApprovalRequests();

            var items = output.Items.AsEnumerable();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(filter))
            {
                var searchFilter = filter.ToLower();
                items = items.Where(p =>
                    (p.BookName != null && p.BookName.ToLower().Contains(searchFilter))
                );
            }

            return Json(new
            {
                data = items.ToList()
            });
        }


        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteMultiple([FromBody] List<int> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                return Json(new { success = false, message = "No items selected" });
            }

            await _borrowBookService.DeleteMultipleBorrowBooks(ids);
            return Json(new { success = true, message = "Deleted successfully" });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> UpdateMultipleStatuses([FromBody] List<int> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                return Json(new { success = false, message = "No items selected" });
            }
            await _borrowBookService.UpdateMultipleBorrowBooksStatus(ids, true);
            return Json(new { success = true, message = "Updated status to Returned for selected records" });
        }


        //[Authorize(Roles = "Admin")]
        //public async Task<IActionResult> DeleteNotReturned()
        //{
        //    await _borrowBookService.DeleteNotReturnedBooks();
        //    return Json(new { success = true, message = "Deleted successfully" });
        //}


        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateDeleteApprovalRequest([FromBody] CreateApprovalRequestInput input)
        {
            var result = await _borrowBookService.CreateDeleteApprovalRequest(input);
            return Json(new { success = true, message = "Delete request has been sent and is pending approval", data = result });
        }


        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateUpdateApprovalRequest([FromBody] CreateApprovalRequestInput input)
        {
            var result = await _borrowBookService.CreateUpdateApprovalRequest(input);
            return Json(new { success = true, message = "Update request has been sent and is pending approval", data = result });
        }

        [HttpPost]

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateApprovalRequest([FromBody] AddBorrowBookInput input)
        {

            var result = await _borrowBookService.CreateApprovalRequest(input);

            return Json(new { success = true, message = "Create request has been sent and is pending approval", data = result });
        }


        public IActionResult GetPendingApprovalRequests()
        {
            var result = _borrowBookService.GetPendingApprovalRequests();
            return Json(new { success = true, data = result.Items });
        }


        public async Task<IActionResult> ApproveRequest([FromBody] ApprovalActionInput input)
        {
            var result = await _borrowBookService.ApproveRequest(input);
            return Json(new { success = true, message = "Approved successfully", data = result });
        }


        public async Task<IActionResult> RejectRequest([FromBody] ApprovalActionInput input)
        {
            var result = await _borrowBookService.RejectRequest(input);
            return Json(new { success = true, message = "Request rejected", data = result });
        }

        public async Task<IActionResult> DeleteApprovalRequest([FromBody] ApprovalActionInput input)
        {
            var result = await _borrowBookService.DeleteApprovalRequest(input);
            return Json(new { success = true, message = "Request deleted successfully", data = result });
        }


        public async Task<IActionResult> AcceptApprovalRequest([FromBody] ApprovalActionInput input)
        {
            // Use the same logic as ApproveRequest to perform the actual approval
            var result = await _borrowBookService.ApproveRequest(input);
            return Json(new { success = true, message = "Approved successfully", data = result });
        }

        [HttpPost]
        public async Task<IActionResult> SubmitRequests([FromBody] List<int> requestIds)
        {
            if (requestIds == null || requestIds.Count == 0)
            {
                return Json(new { success = false, message = "No requests selected" });
            }

            var result = await _borrowBookService.SubmitRequests(requestIds);
            return Json(new { success = true, message = $"Updated {requestIds.Count} requests to Submitted status", data = result });
        }


        public IActionResult ApprovalRequests()
        {
            var output = _borrowBookService.GetPendingApprovalRequests();
            var model = new IndexViewModel
            {
                Items = new List<BorrowBookListDto>()
            };
            ViewBag.PendingApprovals = output.Items;
            return View(model);
        }


        public IActionResult ApprovalList()
        {
            var output = _borrowBookService.GetPendingApprovalRequests();
            return PartialView("_ApprovalList", output.Items);
        }

        public IActionResult History()
        {
            return View("BorrowHistory");
        }

        [HttpGet]
        public IActionResult GetBorrowLogs(string filter, int? borrowBookId, int? requestId)
        {
            var input = new GetBorrowLogsInput
            {
                Filter = filter,
                BorrowBookId = borrowBookId,
                RequestId = requestId
            };
            var output = _borrowBookService.GetBorrowLogs(input);
            return Json(new { data = output.Items });
        }

        public async Task<IActionResult> ExportExcel(string filter)
        {
            var input = new GetBorrowInput { Filter = filter ?? string.Empty };
            var fileBytes = await _borrowBookService.ExportBorrowBooks(input);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "BorrowBooks.xlsx");
        }



        [HttpPost]
        public async Task<IActionResult> ImportExcel()
        {
            var file = Request.Form.Files[0];
            if (file == null || file.Length == 0)
            {
                return Json(new { success = false, message = "Vui lòng chọn file Excel" });
            }

            try
            {
                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    var excelBytes = stream.ToArray();
                    var (success, message, errors) = await _borrowBookService.ImportBorrowBooksFromExcelPositionBytes(excelBytes);
                    return Json(new { success = success > 0, message, errors });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = "Lỗi khi nhập file: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SendOverdueEmailsByIds([FromBody] List<int> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                return Json(new { success = false, message = "Không có bản ghi nào được chọn" });
            }
            var sent = await _borrowBookService.SendOverdueEmailsByIds(ids);
            return Json(new { success = sent > 0, sent, message = $"Đã gửi {sent} email quá hạn" });
        }

        [HttpGet]
        public async Task<IActionResult> ExportExcelByIds(string ids)
        {
            if (string.IsNullOrWhiteSpace(ids))
            {
                return BadRequest("No ids provided");
            }
            var list = ids.Split(',', StringSplitOptions.RemoveEmptyEntries)
                          .Select(s => s.Trim())
                          .Where(s => int.TryParse(s, out _))
                          .Select(int.Parse)
                          .Distinct()
                          .ToList();
            if (list.Count == 0)
            {
                return BadRequest("No valid ids");
            }
            var fileBytes = await _borrowBookService.ExportBorrowBooksByIds(list);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "BorrowBooks_Selected.xlsx");
        }
    }
}
