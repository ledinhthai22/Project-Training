using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;

namespace TestPJ.BorrowBook
{
    public interface IBorrowBookService : IApplicationService
    {
        //CRUD
        ListResultDto<BorrowBookListDto> GetListBorrowBook(GetBorrowInput input);
        ListResultDto<BorrowBookListDto> GetBorrowBooks(GetBorrowInput input);
        Task<BorrowBookListDto> CreateBorrowBook(AddBorrowBookInput input);
        Task DeleteBorrowBook(EntityDto<int> input);
        Task<BorrowBookListDto> GetBorrowBookForEdit(EntityDto<int> input);
        Task<BorrowBookListDto> EditBorrowBook(EditBorrowBook input);

        //Checkbox multiple
        Task DeleteMultipleBorrowBooks(List<int> ids);
        //Task DeleteNotReturnedBooks();
        Task UpdateMultipleBorrowBooksStatus(List<int> ids, bool status);
        //Approval Request
        Task<BorrowApprovalRequestDto> CreateApprovalRequest(AddBorrowBookInput input);
        Task<BorrowApprovalRequestDto> CreateDeleteApprovalRequest(CreateApprovalRequestInput input);
        Task<BorrowApprovalRequestDto> CreateUpdateApprovalRequest(CreateApprovalRequestInput input);
        ListResultDto<BorrowApprovalRequestDto> GetPendingApprovalRequests();
        Task<BorrowApprovalRequestDto> ApproveRequest(ApprovalActionInput input);
        Task<BorrowApprovalRequestDto> RejectRequest(ApprovalActionInput input);
        Task<BorrowApprovalRequestDto> GetApprovalRequestForEdit(EntityDto<int> input);
        Task<BorrowApprovalRequestDto> DeleteApprovalRequest(ApprovalActionInput input);
        Task<BorrowApprovalRequestDto> AcceptApprovalResquest(ApprovalActionInput input);
        Task<BorrowApprovalRequestDto> SubmitRequests(List<int> requestIds);
        //History log

        ListResultDto<BorrowHistoryDto> GetBorrowLogs(GetBorrowLogsInput input);
        //Import & Export file

        Task<byte[]> ExportBorrowBooks(GetBorrowInput input);
        Task<byte[]> ExportBorrowBooksByIds(List<int> ids);
        Task<int> ImportBorrowBooks(List<AddBorrowBookInput> borrowBooks);
        //Send mail
        Task<int> SendOverdueEmailsByIds(List<int> ids);

        // Excel Import - position-based like controller
        Task<(int success, string message, List<string> errors)> ImportBorrowBooksFromExcelPositionBytes(byte[] excelBytes);
    }
}
