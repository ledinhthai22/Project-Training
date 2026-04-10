using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestPJ.Controllers;
using TestPJ.Dashboard;

namespace TestPJ.Web.Controllers
{
    [AbpMvcAuthorize]
    public class DashboardController : TestPJControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<JsonResult> GetBookStatistics()
        {
            var data = await _dashboardService.GetBookStatistics();
            return Json(data);
        }

        public async Task<JsonResult> GetReturnStatistics(string period)
        {
            var data = await _dashboardService.GetReturnStatistics(period);
            return Json(data);
        }
        public async Task<JsonResult> GetCountObject()
        {
            var data = await _dashboardService.CountObject();
            return Json(data);
        }
    }
}