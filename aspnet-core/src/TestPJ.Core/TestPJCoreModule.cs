using Abp.Localization;
using Abp.Localization.Dictionaries; // Thêm cái này
using Abp.Localization.Dictionaries.Xml; // Thêm cái này
using Abp.Modules;
using Abp.Reflection.Extensions;
using TestPJ.Configuration;

namespace TestPJ;

public class TestPJCoreModule : AbpModule
{
    public override void PreInitialize()
    {
        Configuration.Auditing.IsEnabledForAnonymousUsers = true;

        Configuration.Settings.Providers.Add<AppSettingProvider>();
        Configuration.Localization.Languages.Add(new LanguageInfo("vi", "Tiếng Việt", "famfamfam-flags vn", true));
        Configuration.Localization.Languages.Add(new LanguageInfo("en", "English", "famfamfam-flags gb"));

        Configuration.Localization.Sources.Add(
            new DictionaryBasedLocalizationSource(
                TestPJConst.LocalizationSourceName,
                new XmlEmbeddedFileLocalizationDictionaryProvider(
                    typeof(TestPJCoreModule).GetAssembly(),
                    "TestPJ.Localization.SourceFiles"
                )
            )
        );

    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(TestPJCoreModule).GetAssembly());
    }

}