using Abp.Application.Navigation;
using Abp.Authorization;
using Abp.Localization;
using TestPJ.Authorization;

namespace TestPJ.Web.Startup;


public class TestPJNavigationProvider : NavigationProvider
{
    public override void SetNavigation(INavigationProviderContext context)
    {

        context.Manager.MainMenu
            .AddItem(new MenuItemDefinition(
                 PageNames.DashBoard,
                    L("DashBoard"),
                    url: "/DashBoard"
               //permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_DashBoard)
               )
            ).AddItem(
                new MenuItemDefinition(
                    PageNames.Tenants,
                    L("Tenants"),
                    url: "Tenants",
                    permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Tenants)
                )
            ).AddItem(
                new MenuItemDefinition(
                    PageNames.Users,
                    L("Users"),
                    url: "Users",
                    permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Users)
                )
            ).AddItem(
                new MenuItemDefinition(
                    PageNames.Roles,
                    L("Roles"),
                    url: "Roles",
                    permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Roles)
                )

            )
            .AddItem(new MenuItemDefinition(
                PageNames.PhoneBook,
                L("PhoneBook"),
                url: "PhoneBook"
                )
            )
            .AddItem(
                new MenuItemDefinition(
                    PageNames.Borrowbooks,
                    L("Borrowbooks"),
                    url: "Borrowbooks"
                //,
                //permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Borrowbooks)
                )
            )
            .AddItem(
                new MenuItemDefinition(
                    PageNames.Author,
                    L("Author"),
                    url: "Author"
                //,
                //permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Author)
                )

            )
            .AddItem(
                new MenuItemDefinition(
                    PageNames.Book,
                    L("Book"),
                    url: "Book"
                //,
                //permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Book)
                )
            )
            .AddItem(
                new MenuItemDefinition(
                    PageNames.Category,
                    L("Category"),
                    url: "Category"
                //,
                //permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Category)

                )
            )
            .AddItem(
                new MenuItemDefinition(
                    PageNames.Jobsetting,
                    L("Jobsetting"),
                    url: "Jobsetting"
                //,
                //permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Jobsetting)
                )
            );
    }

    private static ILocalizableString L(string name)
    {
        return new LocalizableString(name, TestPJConst.LocalizationSourceName);
    }
}
