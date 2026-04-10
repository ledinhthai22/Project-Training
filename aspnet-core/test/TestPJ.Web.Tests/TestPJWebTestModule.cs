using Abp.AspNetCore;
using Abp.AspNetCore.TestBase;
using Abp.Modules;
using Abp.Reflection.Extensions;
using TestPJ.EntityFrameworkCore;
using TestPJ.Web.Startup;
using Microsoft.AspNetCore.Mvc.ApplicationParts;

namespace TestPJ.Web.Tests;

[DependsOn(
    typeof(TestPJWebMvcModule),
    typeof(AbpAspNetCoreTestBaseModule)
)]
public class TestPJWebTestModule : AbpModule
{
    public TestPJWebTestModule(TestPJEntityFrameworkModule abpProjectNameEntityFrameworkModule)
    {
        abpProjectNameEntityFrameworkModule.SkipDbContextRegistration = true;
    }

    public override void PreInitialize()
    {
        Configuration.UnitOfWork.IsTransactional = false; //EF Core InMemory DB does not support transactions.
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(TestPJWebTestModule).GetAssembly());
    }

    public override void PostInitialize()
    {
        IocManager.Resolve<ApplicationPartManager>()
            .AddApplicationPartsIfNotAddedBefore(typeof(TestPJWebMvcModule).Assembly);
    }
}