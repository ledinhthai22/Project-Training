using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Domain.Entities.Auditing;
using TestPJ.Authorization.Users;

namespace TestPJ.Entities
{
    public class Borrowbooks : FullAuditedEntity
    {
        [Required]
        [MaxLength(BorrowBookConst.MaxLengthNameBook)]
        public virtual string BookName { get; set; }
        [Required]
        [MaxLength(BorrowBookConst.MaxLengthAuthor)]
        public virtual string Author { get; set; }
        [Required]
        [MaxLength(BorrowBookConst.MaxLengthCategory)]
        public virtual string Category { get; set; }
        public virtual DateTime BorrowDate { get; set; }
        public virtual DateTime ?DueDate { get; set; }
        public virtual DateTime? ReturnDate { get; set; }
        [Required]
        [MaxLength(BorrowBookConst.MaxLengthBorrowName)]
        public virtual string BorrowName { get; set; }
        private bool _status;
        public virtual bool Status
        {
            get => _status;
            set
            {
                _status = value;
                if (value && !ReturnDate.HasValue)
                {
                    ReturnDate = DateTime.Today;
                }
            }
        }
        public virtual bool Version { get; set; }
        [Range(1,1000)]
        public virtual int Quanlity { get; set; }

        public virtual int? BorrowerId { get; set; }
        public virtual Person Borrower { get; set; }
        public virtual int? BookId { get; set; }
        public virtual Books Book { get; set; }
        public virtual  bool RequestStatus { get; set; }
    }
}
