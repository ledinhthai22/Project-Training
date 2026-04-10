using System;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;

namespace TestPJ.Entities
{
    public enum ChangeRequestStatus : byte
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2
    }

    [Table("PbPersonChangeRequests")]
    public class PersonChangeRequest : FullAuditedEntity
    {
        public virtual int PersonId { get; set; }

        public virtual string ProposedJson { get; set; }

        public virtual ChangeRequestStatus Status { get; set; } = ChangeRequestStatus.Pending;

        public virtual long? ReviewedByUserId { get; set; }

        public virtual DateTime? ReviewedAt { get; set; }

        public virtual string ReviewComment { get; set; }
    }
}
