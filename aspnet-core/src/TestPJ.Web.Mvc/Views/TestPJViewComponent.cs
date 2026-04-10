using Abp.AspNetCore.Mvc.ViewComponents;

namespace TestPJ.Web.Views;

public abstract class TestPJViewComponent : AbpViewComponent
{
    protected TestPJViewComponent()
    {
        LocalizationSourceName = TestPJConst.LocalizationSourceName;
    }
}
