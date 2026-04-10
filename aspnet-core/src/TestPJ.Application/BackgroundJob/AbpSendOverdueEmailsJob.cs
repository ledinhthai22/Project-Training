﻿using System;
using System.Linq;
using System.Threading.Tasks;
using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Timing;
using TestPJ.BorrowBook;
using TestPJ.Entities;

namespace TestPJ.BackgroundJob
{
    public class AbpSendOverdueEmailsArgs
    {
    }

    public class AbpSendOverdueEmailsJob : BackgroundJob<AbpSendOverdueEmailsArgs>, ITransientDependency
    {
        private readonly IRepository<Borrowbooks> _borrowBookRepository;
        private readonly IUnitOfWorkManager _uowManager;
        private readonly IBorrowBookService _borrowBookService;

        public AbpSendOverdueEmailsJob(
            IRepository<Borrowbooks> borrowBookRepository,
            IUnitOfWorkManager uowManager,
            IBorrowBookService borrowBookService)
        {
            _borrowBookRepository = borrowBookRepository;
            _uowManager = uowManager;
            _borrowBookService = borrowBookService;
        }

        public override void Execute(AbpSendOverdueEmailsArgs args)
        {
            try
            {
                using (var uow = _uowManager.Begin())
                using (_uowManager.Current.DisableFilter(
                    AbpDataFilters.MayHaveTenant,
                    AbpDataFilters.MustHaveTenant))
                {
                    var today = Clock.Now.Date;
                    var overdueIds = _borrowBookRepository
                        .GetAll()
                        .Where(x => x.Status == false && x.DueDate.HasValue &&
                                   (today > x.DueDate.Value.Date ||
                                   (x.ReturnDate.HasValue && x.ReturnDate.Value.Date > x.DueDate.Value.Date)))
                        .Select(x => x.Id)
                        .ToList();

                    Logger.Info($"[SendOverdue] Overdue count: {overdueIds.Count}");

                    if (overdueIds.Any())
                    {
                        
                        _borrowBookService
                            .SendOverdueEmailsByIds(overdueIds)
                            .GetAwaiter()
                            .GetResult();
                    }

                    uow.Complete();
                    Logger.Info($"[SendOverdue] Completed successfully");
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"[SendOverdue] FAILED: {ex.Message}", ex);
                if (ex.InnerException != null)
                    Logger.Error($"[SendOverdue] Inner: {ex.InnerException.Message}", ex.InnerException);
                throw;
            }
        }
    }
}