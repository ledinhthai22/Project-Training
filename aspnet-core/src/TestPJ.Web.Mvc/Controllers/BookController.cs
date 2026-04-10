﻿using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TestPJ.Book;
using TestPJ.Controllers;
using TestPJ.Excel;
using System.IO;

namespace TestPJ.Web.Controllers
{
    public class BookController : TestPJControllerBase
    {
        private readonly IBookService _bookService;
        private readonly IExcelHelper _excelHelper;

        public BookController(IBookService bookService, IExcelHelper excelHelper)
        {
            _bookService = bookService;
            _excelHelper = excelHelper;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> ExportExcel(string filter)
        {
            var fileBytes = await _bookService.ExportBooks(filter);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Books.xlsx");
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
                    var (success, message, errors) = await _bookService.ImportBooksFromExcelBytes(excelBytes);
                    return Json(new { success = success > 0, message, errors });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = "Lỗi khi nhập file: " + ex.Message });
            }
        }
    }
}
