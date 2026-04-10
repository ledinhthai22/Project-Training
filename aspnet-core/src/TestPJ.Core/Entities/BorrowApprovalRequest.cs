using System;
using Abp.Application.Services.Dto;
using Abp.Domain.Entities.Auditing;
namespace TestPJ.Entities
{
    public enum ApprovalRequestType
    {
        Create = 0,
        Delete = 1,
        Update = 2
    }

    public enum ApprovalStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2,
        Submitted = 3
    }

    public class BorrowApprovalRequest : FullAuditedEntity
    {
        public virtual int BorrowBookId { get; set; }
        public virtual ApprovalRequestType RequestType { get; set; }
        public virtual ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;
        
        // Old data for update requests (stored as JSON)
        public virtual string OldData { get; set; }
        
        // New data for update requests (stored as JSON)
        public virtual string NewData { get; set; }
        
        // For delete requests - store book name for display
        public virtual string BookName { get; set; }
        
        // Rejection reason
        public virtual string RejectionReason { get; set; }
    }
}

