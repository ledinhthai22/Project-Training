using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using TestPJ.Entities;

namespace TestPJ.Core.Entities;

public class Author : FullAuditedEntity
{
    public string AuthorName { get; set; }
    public int Age { get; set; }
    public bool Sex { get; set; }
    public string Address { get; set; }
    public virtual ICollection<Borrowbooks> Borrowbooks { get; set; }
}

