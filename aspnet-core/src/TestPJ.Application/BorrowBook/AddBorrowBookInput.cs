using System;
using System.ComponentModel.DataAnnotations;

namespace TestPJ.BorrowBook
{
    public class AddBorrowBookInput
    {
        //public int? Id { get; set; }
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
        public bool Status { get; set; } = false;
        public bool Version { get; set; }

        public int Quanlity { get; set; } = 1;
        public bool RequestStatus { get; set; } = false;


    }
}

