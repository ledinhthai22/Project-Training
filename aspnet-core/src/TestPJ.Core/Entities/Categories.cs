using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Domain.Entities.Auditing;

namespace TestPJ.Entities
{
    public class Categories : FullAuditedEntity
    {
        public virtual string CategoryName { get; set; }
        public virtual ICollection<Books> Books { get; set; }
    }
}
