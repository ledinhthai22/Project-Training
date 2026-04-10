using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPJ.BorrowBook
{
    public class GetBorrowInput
    {
        // General search filter
        public string Filter { get; set; }

        // Text search filters
        public string BookName { get; set; }
        public string Author { get; set; }
        public string Category { get; set; }
        public string BorrowName { get; set; }

        // Dropdown filters
        public bool? Version { get; set; } // null = all, true = Soft, false = Hard
        public bool? Status { get; set; } // null = all, true = Returned, false = Not Returned
        public string OverDue { get; set; } // null = all, "overdue" = overdue, "ontime" = on time

        // Date range filters
        public DateTime? BorrowDateFrom { get; set; }
        public DateTime? BorrowDateTo { get; set; }
        public DateTime? ReturnDateFrom { get; set; }
        public DateTime? ReturnDateTo { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
