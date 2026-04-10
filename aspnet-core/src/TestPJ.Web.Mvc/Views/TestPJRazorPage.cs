using Abp.AspNetCore.Mvc.Views;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Mvc.Razor.Internal;

namespace TestPJ.Web.Views;

public abstract class TestPJRazorPage<TModel> : AbpRazorPage<TModel>
{
    [RazorInject]
    public IAbpSession AbpSession { get; set; }

    protected TestPJRazorPage()
    {
        LocalizationSourceName = TestPJConst.LocalizationSourceName;
    }
}
