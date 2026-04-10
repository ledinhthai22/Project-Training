using System;
using Abp.Configuration;
using Abp.Dependency;
using Hangfire;
using TestPJ.Configuration;

namespace TestPJ.BackgroundJob
{
    public class SendOverdueJobScheduler : ITransientDependency
    {
        private readonly ISettingManager _settingManager;
        private readonly IRecurringJobManager _recurringJobManager;

        public SendOverdueJobScheduler(
            ISettingManager settingManager,
            IRecurringJobManager recurringJobManager)
        {
            _settingManager = settingManager;
            _recurringJobManager = recurringJobManager;
        }

        public ScheduleDto LoadSchedule()
        {
            return new ScheduleDto
            {
                Cron = _settingManager.GetSettingValue(AppSettingNames.Job_SendOverdue_Cron),
                Time = _settingManager.GetSettingValue(AppSettingNames.Job_SendOverdue_Time),
                ScheduleType = _settingManager.GetSettingValue(AppSettingNames.Job_SendOverdue_ScheduleType),
                Enabled = _settingManager.GetSettingValue(AppSettingNames.Job_SendOverdue_Enable) == "true"
            };
        }

        public void ApplySchedule(ScheduleDto input)
        {
            var cron = BuildCron(input);

            const string jobId = "send-overdue-emails";

            if (input.Enabled == true)
            {
                _recurringJobManager.AddOrUpdate<SendOverdueEnqueueTrigger>(
                    jobId,
                    x => x.Enqueue(),
                    cron,
                    new RecurringJobOptions
                    {
                        TimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time")
                    });
            }
            else
            {
                _recurringJobManager.RemoveIfExists(jobId);
            }

            _settingManager.ChangeSettingForApplication(AppSettingNames.Job_SendOverdue_Cron, cron);
            _settingManager.ChangeSettingForApplication(AppSettingNames.Job_SendOverdue_Enable, input.Enabled == true ? "true" : "false");
        }

        public void RegisterOnStartup()
        {
            var s = LoadSchedule();

            if (s.Enabled != true)
                return;

            _recurringJobManager.AddOrUpdate<SendOverdueEnqueueTrigger>(
                "send-overdue-emails",
                x => x.Enqueue(),
                BuildCron(s),
                new RecurringJobOptions
                {
                    TimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time")
                });
        }

        private static string BuildCron(ScheduleDto input)
        {
            if (!string.IsNullOrEmpty(input.Cron))
                return input.Cron;

            var parts = (input.Time ?? "08:00").Split(':');

            var hour = parts[0];
            var minute = parts[1];

            return $"0 {minute} {hour} * * *";
        }
    }
}