using System;
using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Domain.Repositories;
using Abp.Timing;
using Microsoft.EntityFrameworkCore;
using TestPJ.Core.Entities;
using TestPJ.Dashboard.Dto;
using TestPJ.Entities;

namespace TestPJ.Dashboard
{
    public class DashboardService : ApplicationService, IDashboardService
    {
        private readonly IRepository<Books> _bookRepository;
        private readonly IRepository<Borrowbooks> _borrowBookRepository;
        private readonly IRepository<Author> _AuthorRepository;
        private readonly IRepository<Categories> _CategoriesRepository;

        public DashboardService(
            IRepository<Books> bookRepository,
            IRepository<Borrowbooks> borrowBookRepository,
            IRepository<Author> AuthorRepository,
            IRepository<Categories> CategoriesRepository)
        {
            _bookRepository = bookRepository;
            _borrowBookRepository = borrowBookRepository;
            _AuthorRepository = AuthorRepository;
            _CategoriesRepository = CategoriesRepository;
        }


        public async Task<BookStatisticsDto> GetBookStatistics()
        {
            var availableBooks = await _bookRepository.GetAll()
                .SumAsync(b => (int?)b.Quanlity) ?? 0;

            var borrowedBooks = await _borrowBookRepository.GetAll()
                .Where(b => b.Status == false)
                .SumAsync(b => (int?)b.Quanlity) ?? 0;

            return new BookStatisticsDto
            {
                Total = availableBooks + borrowedBooks,
                Available = availableBooks,
                Borrowed = borrowedBooks
            };
        }

        public async Task<object> CountObject()
        {
            var totalBooks = await _bookRepository.GetAll().Select(b => b.Id).Distinct().CountAsync();
            var totalBorrows = await _borrowBookRepository.GetAll().Where(b => b.Status == false).Select(b => b.Id).Distinct().CountAsync();
            var totalAuthors = await _AuthorRepository.GetAll().Select(b => b.AuthorName).Distinct().CountAsync();
            var totalCategories = await _CategoriesRepository.GetAll().Select(b => b.Id).Distinct().CountAsync();
            return new
            {
                totalBooks,
                totalBorrows,
                totalAuthors,
                totalCategories
            };
        }
        public async Task<object> GetReturnStatistics(string period)
        {
            var today = Clock.Now.Date;
            var tomorrow = today.AddDays(1);

            var query = _borrowBookRepository.GetAll()
                .Where(b => b.Status == true && b.ReturnDate.HasValue);
            switch (period)
            {
                case "day":
                    query = query.Where(b => b.ReturnDate.Value >= today
                                          && b.ReturnDate.Value < tomorrow);
                    break;

                case "week":
                    var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
                    var endOfWeek = startOfWeek.AddDays(7);

                    query = query.Where(b => b.ReturnDate.Value >= startOfWeek
                                          && b.ReturnDate.Value < endOfWeek);
                    break;

                case "month":
                    var startOfMonth = new DateTime(today.Year, today.Month, 1);
                    var endOfMonth = startOfMonth.AddMonths(1);

                    query = query.Where(b => b.ReturnDate.Value >= startOfMonth
                                          && b.ReturnDate.Value < endOfMonth);
                    break;

                case "quarter":
                    var quarter = (today.Month - 1) / 3;
                    var startOfQuarter = new DateTime(today.Year, quarter * 3 + 1, 1);
                    var endOfQuarter = startOfQuarter.AddMonths(3);

                    query = query.Where(b => b.ReturnDate.Value >= startOfQuarter
                                          && b.ReturnDate.Value < endOfQuarter);
                    break;

                case "year":
                    var startOfYear = new DateTime(today.Year, 1, 1);
                    var endOfYear = startOfYear.AddYears(1);

                    query = query.Where(b => b.ReturnDate.Value >= startOfYear
                                          && b.ReturnDate.Value < endOfYear);
                    break;

                case "4months":
                    var fourMonthsAgo = today.AddMonths(-4);

                    query = query.Where(b => b.ReturnDate.Value >= fourMonthsAgo
                                          && b.ReturnDate.Value < tomorrow);
                    break;
            }
            var result = await query
                        .Where(b => b.DueDate.HasValue && b.ReturnDate.HasValue)
                        .GroupBy(b => 1)
                        .Select(g => new
                        {
                            onTime = g.Count(x => x.ReturnDate.Value <= x.DueDate.Value),
                            overdue = g.Count(x => x.ReturnDate.Value > x.DueDate.Value)
                        })
                        .FirstOrDefaultAsync();

            return new
            {
                onTime = result?.onTime ?? 0,
                overdue = result?.overdue ?? 0,
                total = (result?.onTime ?? 0) + (result?.overdue ?? 0)
            };
        }
    }
}