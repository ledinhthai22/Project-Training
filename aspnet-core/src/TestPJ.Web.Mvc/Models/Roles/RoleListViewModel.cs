using TestPJ.Roles.Dto;
using System.Collections.Generic;

namespace TestPJ.Web.Models.Roles;

public class RoleListViewModel
{
    public IReadOnlyList<PermissionDto> Permissions { get; set; }
}
