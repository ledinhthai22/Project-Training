using Abp.AspNetCore.Mvc.Authorization;
using TestPJ.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace TestPJ.Web.Controllers;

[AbpMvcAuthorize]
public class AboutController : TestPJControllerBase
{
    //public ActionResult Index()
    //{
    //    return View();
    //}
}
