using System;
using Abp.Configuration;
using Abp.Dependency;
using Hangfire;
using TestPJ.Configuration;

namespace TestPJ.BackgroundJob
{
    public class BorrowHistoryJobScheduler : ITransientDependency
    {
        private readonly ISettingManager _settingManager;
        private readonly IRecurringJobManager _recurringJobManager;

        public BorrowHistoryJobScheduler(ISettingManager settingManager, IRecurringJobManager recurringJobManager)
        {
            _settingManager = settingManager;
            _recurringJobManager = recurringJobManager;
        }

        public ScheduleDto LoadSchedule()
        {

            return new ScheduleDto
            {
                Time = _settingManager.GetSettingValue(AppSettingNames.Job_BorrowHistory_Time) ?? "02:00",
                ScheduleType = _settingManager.GetSettingValue(AppSettingNames.Job_BorrowHistory_ScheduleType) ?? "Daily",
                DayOfWeek = int.TryParse(_settingManager.GetSettingValue(AppSettingNames.Job_BorrowHistory_DayOfWeek), out var dw) ? dw : null,
                DayOfMonth = int.TryParse(_settingManager.GetSettingValue(AppSettingNames.Job_BorrowHistory_DayOfMonth), out var dm) ? dm : null,
                Enabled = _settingManager.GetSettingValue(AppSettingNames.Job_BorrowHistory_Enable) == "true"
            };

        }

        public void ApplySchedule(ScheduleDto input)
        {
            var cron = BuildCron(input);
            var enabled = input.Enabled ?? true;
            var jobId = "borrow-history-cleanup";

            if (enabled)
            {
                _recurringJobManager.AddOrUpdate<BorrowHistoryCleanupJob>(jobId, trigger => trigger.Execute(), cron,
                    new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time") });
            }
            else
            {
                RecurringJob.RemoveIfExists(jobId);
            }


            if (!string.IsNullOrEmpty(input.Time))
            {
                _settingManager.ChangeSettingForApplication(AppSettingNames.Job_BorrowHistory_Time, input.Time);
            }
            var stype = (input.ScheduleType ?? "Daily").Trim().ToLowerInvariant();
            _settingManager.ChangeSettingForApplication(AppSettingNames.Job_BorrowHistory_ScheduleType, stype == "weekly" ? "Weekly" : stype == "monthly" ? "Monthly" : "Daily");
            if (input.DayOfWeek.HasValue) _settingManager.ChangeSettingForApplication(AppSettingNames.Job_BorrowHistory_DayOfWeek, input.DayOfWeek.Value.ToString());
            if (input.DayOfMonth.HasValue) _settingManager.ChangeSettingForApplication(AppSettingNames.Job_BorrowHistory_DayOfMonth, input.DayOfMonth.Value.ToString());
            _settingManager.ChangeSettingForApplication(AppSettingNames.Job_BorrowHistory_Enable, enabled ? "true" : "false");
        }

        public void RegisterOnStartup()
        {
            var s = LoadSchedule();
            if (s.Enabled != true) return;
            var cron = BuildCron(s);
            _recurringJobManager.AddOrUpdate<BorrowHistoryCleanupJob>("borrow-history-cleanup", trigger => trigger.Execute(), cron,
                new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time") });
        }

        private string BuildCron(ScheduleDto input)
        {
            // Prioritize explicit cron fields
            if (!string.IsNullOrEmpty(input.CronSeconds) && !string.IsNullOrEmpty(input.CronHours))
            {
                return $"{input.CronSeconds} {input.CronMinutes ?? "*"} {input.CronHours} {input.CronDayOfMonth ?? "*"} {input.CronMonth ?? "*"} {input.CronDayOfWeek ?? "*"}";
            }

            // Fallback to Time + ScheduleType
            var parts = (input.Time ?? "0:0").Split(':', StringSplitOptions.RemoveEmptyEntries);
            var h = parts.Length > 0 && int.TryParse(parts[0], out var hh) ? hh.ToString() : "*";
            var m = parts.Length > 1 && int.TryParse(parts[1], out var mm) ? mm.ToString() : "*";

            var stype = (input.ScheduleType ?? "Daily").Trim().ToLowerInvariant();
            var dom = "*";
            var dow = "*";

            if (stype == "weekly" && input.DayOfWeek.HasValue)
            {
                dow = input.DayOfWeek.Value.ToString();
            }
            else if (stype == "monthly" && input.DayOfMonth.HasValue)
            {
                dom = input.DayOfMonth.Value.ToString();
            }

            return $"0 {m} {h} {dom} * {dow}";
        }
    }
}



