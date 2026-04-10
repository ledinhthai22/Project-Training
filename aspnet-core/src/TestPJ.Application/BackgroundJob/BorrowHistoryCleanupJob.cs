using System;
using System.Linq;
using System.Threading.Tasks;
using Abp.Configuration;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Timing;
using TestPJ.Configuration;
using TestPJ.Entities;

namespace TestPJ.BackgroundJob
{
    public class BorrowHistoryCleanupJob : ITransientDependency
    {
        private readonly IRepository<BorrowHistoryLog> _BorrowHistoryLog;
        private readonly IUnitOfWorkManager _uowManager;
        private readonly ISettingManager _settingManager;

        public BorrowHistoryCleanupJob(
            IRepository<BorrowHistoryLog> borrowHistoryLog,
            IUnitOfWorkManager uowManager,
            ISettingManager settingManager)
        {
            _BorrowHistoryLog = borrowHistoryLog;
            _uowManager = uowManager;
            _settingManager = settingManager;
        }

        public async Task Execute()
        {
            // lấy số ngày giữ lịch sử
            int retentionDays = 6;
            // tính ngày cutoff
            var cutoff = Clock.Now.AddDays(-retentionDays);

            using (var uow = _uowManager.Begin())
            {
                await _BorrowHistoryLog.DeleteAsync(x => x.CreationTime <= cutoff);

                await uow.CompleteAsync();
            }
        }
    }
}