namespace TestPJ.BackgroundJob
{
    public class ScheduleDto
    {
        public string JobId { get; set; }

        public System.Collections.Generic.List<string> JobIds { get; set; }

        public string Cron { get; set; }

        public string Time { get; set; }

        public string ScheduleType { get; set; }

        public int? DayOfWeek { get; set; }

        public int? DayOfMonth { get; set; }

        public bool? Enabled { get; set; }

        public string CronSeconds { get; set; }

        public string CronMinutes { get; set; }

        public string CronHours { get; set; }

        public string CronDayOfMonth { get; set; }

        public string CronMonth { get; set; }

        public string CronDayOfWeek { get; set; }
    }
}