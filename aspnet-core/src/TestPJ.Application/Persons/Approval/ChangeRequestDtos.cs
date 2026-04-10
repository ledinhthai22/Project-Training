using System;
using Abp.Application.Services.Dto;
using TestPJ.Entities;
using Abp.Domain.Entities;
namespace TestPJ.Persons.Approval
{
    public class ChangeRequestDto : EntityDto
    {
        public int PersonId { get; set; }
        public ChangeRequestStatus Status { get; set; }
        public DateTime CreationTime { get; set; }
    }

    public class ChangeDetailOutput : EntityDto
    {
        public int PersonId { get; set; }
        public string CurrentName { get; set; }
        public string CurrentSurname { get; set; }
        public string CurrentEmail { get; set; }

        public string ProposedName { get; set; }
        public string ProposedSurname { get; set; }
        public string ProposedEmail { get; set; }

        public ChangeRequestStatus Status { get; set; }
        public DateTime CreationTime { get; set; }
    }

    public class RejectChangeInput : Entity
    {
        public string Reason { get; set; }
    }
}
