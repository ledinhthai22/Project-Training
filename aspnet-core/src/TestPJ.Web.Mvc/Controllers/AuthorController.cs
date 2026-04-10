using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TestPJ.Authoring;
using TestPJ.Controllers;
using TestPJ.Excel;
using System.IO;

namespace TestPJ.Web.Controllers
{
    public class AuthorController : TestPJControllerBase
    {
        private readonly IAuthorService _authorService;
        private readonly IExcelHelper _excelHelper;

        public AuthorController(IAuthorService authorService, IExcelHelper excelHelper)
        {
            _authorService = authorService;
            _excelHelper = excelHelper;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> ExportExcel(string filter)
        {
            var fileBytes = await _authorService.ExportAuthors(filter);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Authors.xlsx");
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
                    var (success, message, errors) = await _authorService.ImportAuthorsFromExcelBytes(excelBytes);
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
