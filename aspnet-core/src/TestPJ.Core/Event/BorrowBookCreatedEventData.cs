using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPJ.Event
{
    public class BorrowBookCreatedEventData :Abp.Events.Bus.EventData
    {
        public int BorrowBookId { get; set; }
        public int BookId { get; set; }
    }
}
