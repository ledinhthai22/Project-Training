using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using TestPJ.Authorization;
using TestPJ.Authorization;
using TestPJ.Excel;

namespace TestPJ;

[DependsOn(
    typeof(TestPJCoreModule),
    typeof(AbpAutoMapperModule))]
public class TestPJApplicationModule : AbpModule
{
    public override void PreInitialize()
    {
        Configuration.Authorization.Providers.Add<TestPJAuthorizationProvider>();
        Configuration.Modules.AbpAutoMapper().Configurators.Add(CustomDtoMapper.CreateMappings);
    }

    public override void Initialize()
    {
        var thisAssembly = typeof(TestPJApplicationModule).GetAssembly();

        IocManager.RegisterAssemblyByConvention(thisAssembly);
        
        // Register ExcelHelper
        IocManager.Register<IExcelHelper, ExcelHelper>();

        Configuration.Modules.AbpAutoMapper().Configurators.Add(
            // Scan the assembly for classes which inherit from AutoMapper.Profile
            cfg => cfg.AddMaps(thisAssembly)
        );
    }
}
