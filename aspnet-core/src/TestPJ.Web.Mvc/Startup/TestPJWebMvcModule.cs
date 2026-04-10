using System;
using Abp.AspNetCore.SignalR;
using Abp.Configuration.Startup;
using Abp.MailKit;
using Abp.Modules;
using Abp.Reflection.Extensions;
using MailKit.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using TestPJ.Configuration;
using TestPJ.EntityFrameworkCore;

namespace TestPJ.Web.Startup;

[DependsOn(typeof(AbpMailKitModule), typeof(TestPJWebCoreModule))]
[DependsOn(typeof(AbpAspNetCoreSignalRModule), typeof(TestPJWebCoreModule))]
[DependsOn(typeof(TestPJEntityFrameworkModule))]
public class TestPJWebMvcModule : AbpModule
{
    private readonly IWebHostEnvironment _env;
    private readonly IConfigurationRoot _appConfiguration;

    public TestPJWebMvcModule(IWebHostEnvironment env)
    {
        _env = env;
        _appConfiguration = env.GetAppConfiguration();
    }

    public override void PreInitialize()
    {
        Configuration.Navigation.Providers.Add<TestPJNavigationProvider>();
        Configuration.Modules.AbpMailKit().SecureSocketOption = SecureSocketOptions.StartTls;
        Configuration.Modules.AbpWebCommon().AntiForgery.TokenCookieName = "XSRF-TOKEN-TESTPJ";
        Configuration.Modules.AbpWebCommon().AntiForgery.TokenHeaderName= "X-XSRF-TOKEN-TESTPJ";
        Configuration.UnitOfWork.IsTransactional = false;
        Configuration.UnitOfWork.Timeout = TimeSpan.FromSeconds(30);
        //Configuration.Notifications.en = false;

    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(TestPJWebMvcModule).GetAssembly());
    }
}