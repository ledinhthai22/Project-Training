using System;
using System.Linq;
using Abp.Configuration;
using Hangfire;
using Hangfire.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestPJ.BackgroundJob;
using TestPJ.Controllers;

namespace TestPJ.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class JobsettingController : TestPJControllerBase
    {
        private readonly SendOverdueJobScheduler _sendOverdueScheduler;
        private readonly BorrowHistoryJobScheduler _borrowHistoryScheduler;
        private readonly ISettingManager _settingManager;

        public JobsettingController(
            SendOverdueJobScheduler sendOverdueScheduler,
            BorrowHistoryJobScheduler borrowHistoryScheduler,
            ISettingManager settingManager)
        {
            _sendOverdueScheduler = sendOverdueScheduler;
            _borrowHistoryScheduler = borrowHistoryScheduler;
            _settingManager = settingManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetJobs()
        {
            var connection = JobStorage.Current.GetConnection();
            var recurringJobs = connection.GetRecurringJobs();

            var managedJobs = new[]
            {
                new { id = "send-overdue-emails", name = "Send Overdue Emails", description = "Gửi email nhắc nhở trả sách quá hạn hàng ngày" },
                new { id = "borrow-history-cleanup", name = "Borrow History Cleanup", description = "Dọn dẹp lịch sử mượn sách cũ định kỳ" }
            };

            var items = managedJobs.Select(m =>
            {
                var job = recurringJobs.FirstOrDefault(j => j.Id == m.id);
                if (job != null)
                {
                    return new
                    {
                        id = job.Id,
                        name = m.name,
                        description = m.description,
                        cron = job.Cron,
                        lastExecution = job.LastExecution,
                        nextExecution = job.NextExecution,
                        lastState = job.LastJobState
                    };
                }


                ScheduleDto s = null;
                if (m.id == "send-overdue-emails") s = _sendOverdueScheduler.LoadSchedule();
                else if (m.id == "borrow-history-cleanup") s = _borrowHistoryScheduler.LoadSchedule();

                return new
                {
                    id = m.id,
                    name = m.name,
                    description = m.description,
                    cron = s?.Enabled == true ? (s.Cron ?? BuildCron(s)) : null,
                    lastExecution = (DateTime?)null,
                    nextExecution = (DateTime?)null,
                    lastState = s?.Enabled == true ? "Active" : "Disabled"
                };
            }).ToList();


            var otherJobs = recurringJobs
                .Where(j => !managedJobs.Any(m => m.id == j.Id))
                .Select(j => new
                {
                    id = j.Id,
                    name = j.Id,
                    description = "",
                    cron = j.Cron,
                    lastExecution = j.LastExecution,
                    nextExecution = j.NextExecution,
                    lastState = j.LastJobState
                });

            items.AddRange(otherJobs);

            return Json(new { data = items });
        }

        [HttpGet]
        public IActionResult GetJobCron(string jobId)
        {
            if (string.IsNullOrWhiteSpace(jobId))
                return BadRequest("jobId required");

            if (jobId == "send-overdue-emails")
            {
                var s = _sendOverdueScheduler.LoadSchedule();
                return Json(new { cron = s.Cron ?? BuildCron(s), enabled = s.Enabled });
            }

            if (jobId == "borrow-history-cleanup")
            {
                var s = _borrowHistoryScheduler.LoadSchedule();
                return Json(new { cron = s.Cron ?? BuildCron(s), enabled = s.Enabled });
            }

            var job = JobStorage.Current
                .GetConnection()
                .GetRecurringJobs()
                .FirstOrDefault(x => x.Id == jobId);

            if (job == null)
                return NotFound();

            return Json(new { cron = job.Cron });
        }


        [HttpPost]
        public IActionResult UpdateCron([FromBody] ScheduleDto input)
        {
            if (input == null)
                return BadRequest();

            var jobIds = input.JobIds ?? new System.Collections.Generic.List<string>();
            if (!string.IsNullOrEmpty(input.JobId)) jobIds.Add(input.JobId);

            foreach (var id in jobIds)
            {
                if (id == "send-overdue-emails")
                {
                    _sendOverdueScheduler.ApplySchedule(input);
                }
                else if (id == "borrow-history-cleanup")
                {
                    _borrowHistoryScheduler.ApplySchedule(input);
                }
                else
                {

                    if (input.Enabled == true)
                    {
                        var cron = input.Cron ?? BuildCron(input);
                        RecurringJob.AddOrUpdate(id, () => Console.WriteLine("Run custom job: " + id), cron);
                    }
                    else
                    {
                        RecurringJob.RemoveIfExists(id);
                    }
                }
            }

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult Trigger([FromBody] ScheduleDto input)
        {
            var jobId = input?.JobId;
            if (string.IsNullOrEmpty(jobId))
                return BadRequest();

            RecurringJob.TriggerJob(jobId);

            return Json(new { success = true, log = jobId });
        }

        [HttpPost]
        public IActionResult TriggerMany([FromBody] ScheduleDto input)
        {
            if (input?.JobIds == null) return BadRequest();

            foreach (var id in input.JobIds)
            {
                RecurringJob.TriggerJob(id);
            }

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult DisableMany([FromBody] ScheduleDto input)
        {
            if (input?.JobIds == null) return BadRequest();

            foreach (var id in input.JobIds)
            {
                if (id == "send-overdue-emails")
                {
                    _sendOverdueScheduler.ApplySchedule(new ScheduleDto { Enabled = false });
                }
                else if (id == "borrow-history-cleanup")
                {
                    _borrowHistoryScheduler.ApplySchedule(new ScheduleDto { Enabled = false });
                }
                else
                {
                    RecurringJob.RemoveIfExists(id);
                }
            }

            return Json(new { success = true });
        }

        private string BuildCron(ScheduleDto input)
        {
            if (!string.IsNullOrEmpty(input.CronSeconds))
            {
                return string.Join(" ",
                    input.CronSeconds ?? "0",
                    input.CronMinutes ?? "*",
                    input.CronHours ?? "*",
                    input.CronDayOfMonth ?? "*",
                    input.CronMonth ?? "*",
                    input.CronDayOfWeek ?? "*");
            }

            if (!string.IsNullOrEmpty(input.Cron))
                return input.Cron;

            var parts = (input.Time ?? "08:00").Split(':');

            var hour = parts[0];
            var minute = parts.Length > 1 ? parts[1] : "0";

            var dom = "*";
            var dow = "*";

            if (input.ScheduleType == "Weekly" && input.DayOfWeek.HasValue)
                dow = input.DayOfWeek.Value.ToString();

            if (input.ScheduleType == "Monthly" && input.DayOfMonth.HasValue)
                dom = input.DayOfMonth.Value.ToString();

            return $"0 {minute} {hour} {dom} * {dow}";
        }

        private bool IsEnabled(string settingName)
        {
            var val = _settingManager.GetSettingValue(settingName) ?? "true";
            return val.ToLower() == "true";
        }
    }
}