using Abp.AspNetCore.Mvc.Controllers;
using Abp.IdentityFramework;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Identity;

namespace TestPJ.Controllers
{
    public abstract class TestPJControllerBase : AbpController
    {
        protected TestPJControllerBase()
        {
            LocalizationSourceName = TestPJConsts.LocalizationSourceName;
        }

        protected void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
