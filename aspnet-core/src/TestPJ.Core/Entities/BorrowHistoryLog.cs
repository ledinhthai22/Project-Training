using System;
using Abp.Application.Services.Dto;
using Abp.Domain.Entities.Auditing;

namespace TestPJ.Entities
{
    public class BorrowHistoryLog : FullAuditedEntity
    {
        public virtual string Action { get; set; }
        public virtual int? RequestId { get; set; }
        public virtual int? BorrowBookId { get; set; }
        public virtual string Type { get; set; }
        public virtual string BookName { get; set; }
        public virtual string Data { get; set; }
    }
}
