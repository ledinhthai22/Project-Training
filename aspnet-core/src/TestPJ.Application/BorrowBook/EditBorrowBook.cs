using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPJ.BorrowBook
{
    public class EditBorrowBook
    {
        public int? Id { get; set; }
        public int? BookId { get; set; }
        public int? BorrowerId { get; set; }
        
        [StringLength(200)]
        public string BookName { get; set; }

        [StringLength(200)]
        public string Author { get; set; }
        
        [StringLength(100)]
        public string Category { get; set; }

        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public DateTime? DueDate { get; set; }
        
        [StringLength(200)]
        public string BorrowName { get; set; }
        public bool Status { get; set; }
        public bool Version { get; set; }
        
        // Remove Range validation, handle default value in service
        public int Quanlity { get; set; } = 1;
        public bool RequestStatus { get; set; } = false;
    }
}

