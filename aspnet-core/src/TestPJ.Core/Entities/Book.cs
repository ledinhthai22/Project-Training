using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Domain.Entities.Auditing;
using TestPJ.Core.Entities;

namespace TestPJ.Entities
{
    public class Books : FullAuditedEntity
    {
        public virtual string BookName { get; set; }
        public virtual string Description { get; set; }
        [Required]
        public virtual decimal Price { get; set; }
        public virtual int Quanlity { get; set; }
        public virtual bool status { get; set; }
        // Author FK
        public virtual int AuthorId { get; set; }
        public virtual Author Author { get; set; }

        // Category FK
        public virtual int CategoryId { get; set; }
        public virtual Categories Category { get; set; }

        public virtual ICollection<Borrowbooks> Borrowbooks { get; set; }
    }
}
