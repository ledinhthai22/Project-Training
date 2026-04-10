using Abp.Modules;
using Abp.Reflection.Extensions;
using TestPJ.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace TestPJ.Web.Host.Startup
{
    [DependsOn(
       typeof(TestPJWebCoreModule))]
    public class TestPJWebHostModule : AbpModule
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public TestPJWebHostModule(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.GetAppConfiguration();
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(TestPJWebHostModule).GetAssembly());
        }
    }
}
