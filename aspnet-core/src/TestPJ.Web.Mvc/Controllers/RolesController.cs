using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
//using LibrarySystem.Authorization;
using TestPJ.Controllers;
using TestPJ.Web.Models.Roles;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TestPJ.Roles;

namespace TestPJ.Web.Controllers;

//[AbpMvcAuthorize(PermissionNames.Pages_Roles)]
public class RolesController : TestPJControllerBase
{
    private readonly IRoleAppService _roleAppService;

    public RolesController(IRoleAppService roleAppService)
    {
        _roleAppService = roleAppService;
    }

    public async Task<IActionResult> Index()
    {
        var permissions = (await _roleAppService.GetAllPermissions()).Items;
        var model = new RoleListViewModel
        {
            Permissions = permissions
        };

        return View(model);
    }

    public async Task<ActionResult> EditModal(int roleId)
    {
        var output = await _roleAppService.GetRoleForEdit(new EntityDto(roleId));
        var model = ObjectMapper.Map<EditRoleModalViewModel>(output);

        return PartialView("_EditModal", model);
    }
}
