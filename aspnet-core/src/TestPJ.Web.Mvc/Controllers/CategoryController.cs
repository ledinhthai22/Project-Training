using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestPJ.Categorying;
using TestPJ.Controllers;
using TestPJ.Excel;

namespace TestPJ.Web.Controllers
{

    [Authorize(Roles = "Admin")]
    public class CategoryController : TestPJControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IExcelHelper _excelHelper;

        public CategoryController(ICategoryService categoryService, IExcelHelper excelHelper)
        {
            _categoryService = categoryService;
            _excelHelper = excelHelper;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> ExportExcel(string filter)
        {
            var fileBytes = await _categoryService.ExportCategories(filter);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Categories.xlsx");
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
                    var (success, message, errors) = await _categoryService.ImportCategoriesFromExcelBytes(excelBytes);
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
