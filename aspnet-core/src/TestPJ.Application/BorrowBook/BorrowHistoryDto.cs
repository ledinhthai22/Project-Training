using System;
using Abp.Application.Services.Dto;
using Abp.Domain.Entities.Auditing;

namespace TestPJ.BorrowBook
{
    public class BorrowHistoryDto : FullAuditedEntityDto
    {
        public string Action { get; set; }
        public int? RequestId { get; set; }
        public int? BorrowBookId { get; set; }
        public string Type { get; set; }
        public string BookName { get; set; }
        public string Data { get; set; }
    }

    public class GetBorrowLogsInput
    {
        public string Filter { get; set; }
        public int? BorrowBookId { get; set; }
        public int? RequestId { get; set; }
    }
}
