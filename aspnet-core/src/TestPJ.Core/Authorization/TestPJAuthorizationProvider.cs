using Abp.Authorization;
using Abp.Localization;
using Abp.MultiTenancy;
using TestPJ.Authorization;
using TestPJ;

namespace TestPJ.Authorization;

public class TestPJAuthorizationProvider : AuthorizationProvider
{
    public override void SetPermissions(IPermissionDefinitionContext context)
    {
        context.CreatePermission(PermissionNames.Pages_Users, L("Users"));
        context.CreatePermission(PermissionNames.Pages_Users_Activation, L("UsersActivation"));
        context.CreatePermission(PermissionNames.Pages_Roles, L("Roles"));
        context.CreatePermission(PermissionNames.Pages_Tenants, L("Tenants"), multiTenancySides: MultiTenancySides.Host);
        context.CreatePermission(PermissionNames.Pages_Book, L("Books"));
        context.CreatePermission(PermissionNames.Pages_Author, L("Author"));
    }

    private static ILocalizableString L(string name)
    {
        return new LocalizableString(name, TestPJConsts.LocalizationSourceName);
    }
}
