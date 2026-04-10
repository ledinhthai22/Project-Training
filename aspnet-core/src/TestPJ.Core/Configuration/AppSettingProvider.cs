using System.Collections.Generic;
using Abp.Configuration;

namespace TestPJ.Configuration;

public class AppSettingProvider : SettingProvider
{
    public override IEnumerable<SettingDefinition> GetSettingDefinitions(SettingDefinitionProviderContext context)
    {
        return new[]
        {
        new SettingDefinition(AppSettingNames.UiTheme, "red",
            scopes: SettingScopes.Application | SettingScopes.Tenant | SettingScopes.User,
            clientVisibilityProvider: new VisibleSettingClientVisibilityProvider()),

        new SettingDefinition(AppSettingNames.Job_SendOverdue_Cron,         "0 0 8 * * *"),
        new SettingDefinition(AppSettingNames.Job_SendOverdue_Time,         "08:00"),
        new SettingDefinition(AppSettingNames.Job_SendOverdue_ScheduleType, "Daily"),
        new SettingDefinition(AppSettingNames.Job_SendOverdue_Enable,       "true"),

        new SettingDefinition(AppSettingNames.Job_BorrowHistory_Cron,         "0 0 8 * * *"),
        new SettingDefinition(AppSettingNames.Job_BorrowHistory_Time,         "08:00"),
        new SettingDefinition(AppSettingNames.Job_BorrowHistory_ScheduleType, "Daily"),
        new SettingDefinition(AppSettingNames.Job_BorrowHistory_Enable,       "true"),
        new SettingDefinition(AppSettingNames.Job_BorrowHistory_DayOfWeek,    "1"),
        new SettingDefinition(AppSettingNames.Job_BorrowHistory_DayOfMonth,   "1"),
        };
    }
}
