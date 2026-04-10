using Abp.Events.Bus;
using Abp.Modules;
using Abp.Reflection.Extensions;
using TestPJ.Configuration;
using TestPJ.EntityFrameworkCore;
using TestPJ.Migrator.DependencyInjection;
using Castle.MicroKernel.Registration;
using Microsoft.Extensions.Configuration;

namespace TestPJ.Migrator;

[DependsOn(typeof(TestPJEntityFrameworkModule))]
public class TestPJMigratorModule : AbpModule
{
    private readonly IConfigurationRoot _appConfiguration;

    public TestPJMigratorModule(TestPJEntityFrameworkModule abpProjectNameEntityFrameworkModule)
    {
        abpProjectNameEntityFrameworkModule.SkipDbSeed = true;

        _appConfiguration = AppConfigurations.Get(
            typeof(TestPJMigratorModule).GetAssembly().GetDirectoryPathOrNull()
        );
    }

    public override void PreInitialize()
    {
        Configuration.DefaultNameOrConnectionString = _appConfiguration.GetConnectionString(
            TestPJConsts.ConnectionStringName
        );

        Configuration.BackgroundJobs.IsJobExecutionEnabled = false;
        Configuration.ReplaceService(
            typeof(IEventBus),
            () => IocManager.IocContainer.Register(
                Component.For<IEventBus>().Instance(NullEventBus.Instance)
            )
        );
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(TestPJMigratorModule).GetAssembly());
        ServiceCollectionRegistrar.Register(IocManager);
    }
}
