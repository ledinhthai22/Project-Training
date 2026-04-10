using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;

namespace TestPJ.Web.Core.SignalR
{
    public class LibrarySystemHub : Hub
    {
        public async Task Register()
        {
            await Task.CompletedTask;
        }
    }
}
