using Abp.Domain.Repositories;
using Abp.Events.Bus.Handlers;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TestPJ.Entities;
using TestPJ.Event;
using TestPJ.Web.Core.SignalR;
using System.Linq;
namespace TestPJ.Web.Host.Handlers
{
    public class BorrowBookCreatedHandler
        : IAsyncEventHandler<BorrowBookCreatedEventData>
    {
        private readonly IHubContext<LibrarySystemHub> _hubContext;
        private readonly IRepository<Books> _book;
        private readonly IRepository<Borrowbooks> _borrowBook;
        public BorrowBookCreatedHandler(IHubContext<LibrarySystemHub> hubContext , IRepository<Books> book, IRepository<Borrowbooks> borrowBook)
        {
            _hubContext = hubContext;
            _book = book;
            _borrowBook = borrowBook;
        }

        public async Task HandleEventAsync(BorrowBookCreatedEventData eventData)
        {
            var availableBooks = await _book.GetAll()
                .SumAsync(b => (int?)b.Quanlity) ?? 0;

            var borrowedBooks = await _borrowBook.GetAll()
                .Where(b => b.Status == false)
                .SumAsync(b => (int?)b.Quanlity) ?? 0;
            await _hubContext.Clients.All.SendAsync(
                "refreshBookChart",
                new
                {
                    total = availableBooks + borrowedBooks,
                    available = availableBooks,
                    borrowed = borrowedBooks
                }
            );
        }
    }
}