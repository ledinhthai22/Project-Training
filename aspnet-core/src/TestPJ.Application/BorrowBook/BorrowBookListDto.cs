using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Domain.Entities.Auditing;

namespace TestPJ.BorrowBook
{
    public class BorrowBookListDto : FullAuditedEntity
    {
        public string BookName { get; set; }
        public string Author { get; set; }
        public string Category { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime ?DueDate { get; set; }
        public DateTime ?ReturnDate { get; set; }
        public string BorrowName { get; set; }
        public bool Status { get; set; }
        public bool Version { get; set; }
        public int Quanlity { get; set; }
        //public BorrowStatus BorrowStatus { get; set; }
        public bool RequestStatus { get; set; }
        public int? UserId { get; set; }

        // Original Book Info
        public string OriginalBookName { get; set; }
        public int? BookId { get; set; }

        // Original Author Info
        public string OriginalAuthorName { get; set; }
        public int? OriginalAuthorAge { get; set; }
        public bool? OriginalAuthorSex { get; set; }
        public string OriginalAuthorAddress { get; set; }

        // Original Category Info
        public string OriginalCategoryName { get; set; }
        public string OriginalCategoryDescription { get; set; }
    }
}
