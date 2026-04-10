using Abp.Authorization;
using TestPJ.Authorization.Users;
using TestPJ.Authorization.Roles;

namespace TestPJ.Authorization;

public class PermissionChecker : PermissionChecker<Role, User>
{
    public PermissionChecker(UserManager userManager)
        : base(userManager)
    {
    }
}
