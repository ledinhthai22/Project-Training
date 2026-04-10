using TestPJ.Roles.Dto;
using System.Collections.Generic;

namespace TestPJ.Web.Models.Users;

public class UserListViewModel
{
    public IReadOnlyList<RoleDto> Roles { get; set; }
}
