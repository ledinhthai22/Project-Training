using Abp.Application.Services.Dto;
using TestPJ.Entities;

namespace TestPJ.BorrowBook
{
    public class BorrowApprovalRequestDto : FullAuditedEntityDto
    {
        public ApprovalRequestType RequestType { get; set; }
        public ApprovalStatus Status { get; set; }

        // Old data for update requests (stored as JSON)
        public string OldData { get; set; }

        // New data for update requests (stored as JSON)
        public string NewData { get; set; }

        // For delete requests - store book name for display
        public string BookName { get; set; }

        // Rejection reason
        public string RejectionReason { get; set; }

        // Computed property for display
        public string RequestTypeDisplay => RequestType switch
        {
            ApprovalRequestType.Create => "Tạo mới",
            ApprovalRequestType.Delete => "Xóa",
            ApprovalRequestType.Update => "Cập nhật",
            _ => "Không xác định"
        };
        public string StatusDisplay => Status switch
        {
            ApprovalStatus.Pending => "Chờ duyệt",
            ApprovalStatus.Approved => "Đã duyệt",
            ApprovalStatus.Rejected => "Từ chối",
            ApprovalStatus.Submitted => "Đã gửi",
            _ => "Không xác định"
        };

        // Original info for display during approval
        public string OriginalAuthorName { get; set; }
        public string OriginalCategoryName { get; set; }
    }

    public class CreateApprovalRequestInput
    {
        public int BorrowBookId { get; set; }
        public ApprovalRequestType RequestType { get; set; }
        public string OldData { get; set; }
        public string NewData { get; set; }
        public string BookName { get; set; }
    }

    public class ApprovalActionInput
    {
        public int RequestId { get; set; }
        public string RejectionReason { get; set; }
    }
}

