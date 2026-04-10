using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using TestPJ.Entities;
using Abp.UI;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace TestPJ.Persons.Approval
{
    public class PersonApprovalAppService : ApplicationService, IPersonApprovalAppService
    {
        private readonly IRepository<Person> _personRepository;
        private readonly IRepository<PersonChangeRequest> _changeRepository;

        private static string CompressToBase64(string plain)
        {
            if (string.IsNullOrWhiteSpace(plain)) return plain;
            var bytes = Encoding.UTF8.GetBytes(plain);
            using (var ms = new MemoryStream())
            {
                using (var gz = new GZipStream(ms, CompressionLevel.Optimal, leaveOpen: true))
                {
                    gz.Write(bytes, 0, bytes.Length);
                }
                return Convert.ToBase64String(ms.ToArray());
            }
        }

        private static bool TryDecompressFromBase64(string input, out string plain)
        {
            plain = null;
            if (string.IsNullOrWhiteSpace(input)) return false;
            try
            {
                var gzBytes = Convert.FromBase64String(input);
                using (var gzStream = new GZipStream(new MemoryStream(gzBytes), CompressionMode.Decompress))
                using (var outMs = new MemoryStream())
                {
                    gzStream.CopyTo(outMs);
                    plain = Encoding.UTF8.GetString(outMs.ToArray());
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public PersonApprovalAppService(
            IRepository<Person> personRepository,
            IRepository<PersonChangeRequest> changeRepository)
        {
            _personRepository = personRepository;
            _changeRepository = changeRepository;
        }

        public async Task<long> SubmitChange(SubmitPersonChangeInput input)
        {
            var payload = new
            {
                input.Name,
                input.Surname,
                input.EmailAddress
            };
            var jsonPlain = JsonSerializer.Serialize(payload);
            var json = CompressToBase64(jsonPlain);
            var req = new PersonChangeRequest
            {
                PersonId = input.PersonId,
                ProposedJson = json,
                Status = ChangeRequestStatus.Pending
            };
            await _changeRepository.InsertAsync(req);
            await CurrentUnitOfWork.SaveChangesAsync();
            return req.Id;
        }

        public async Task<ListResultDto<ChangeRequestDto>> GetPending()
        {
            var q = await _changeRepository.GetAllListAsync(x => x.Status == ChangeRequestStatus.Pending);
            var list = q.Select(x => new ChangeRequestDto
            {
                Id = x.Id,
                PersonId = x.PersonId,
                Status = x.Status,
                CreationTime = x.CreationTime
            }).ToList();
            return new ListResultDto<ChangeRequestDto>(list);
        }

        public async Task<ChangeDetailOutput> GetDetail(EntityDto<int> input)
        {
            var req = await _changeRepository.GetAsync(input.Id);
            var person = await _personRepository.GetAsync(req.PersonId);
            string jsonPlain;
            if (!TryDecompressFromBase64(req.ProposedJson, out jsonPlain))
            {
                jsonPlain = req.ProposedJson;
            }
            var proposed = JsonSerializer.Deserialize<SubmitPersonChangeInput>(jsonPlain);
            return new ChangeDetailOutput
            {
                Id = req.Id,
                PersonId = req.PersonId,
                CurrentName = person.Name,
                CurrentSurname = person.Surname,
                CurrentEmail = person.EmailAddress,
                ProposedName = proposed?.Name,
                ProposedSurname = proposed?.Surname,
                ProposedEmail = proposed?.EmailAddress,
                Status = req.Status,
                CreationTime = req.CreationTime
            };
        }

        public async Task Approve(EntityDto<int> input)
        {
            var req = await _changeRepository.FirstOrDefaultAsync(input.Id);
            if (req == null)
            {
                throw new UserFriendlyException("Approval request not found.");
            }
            if (req.Status != ChangeRequestStatus.Pending) return;
            var person = await _personRepository.GetAsync(req.PersonId);
            string jsonPlain;
            if (!TryDecompressFromBase64(req.ProposedJson, out jsonPlain))
            {
                jsonPlain = req.ProposedJson;
            }
            var proposed = JsonSerializer.Deserialize<SubmitPersonChangeInput>(jsonPlain);
            if (proposed == null)
            {
                throw new UserFriendlyException("Invalid proposed data.");
            }
            person.Name = proposed?.Name ?? person.Name;
            person.Surname = proposed?.Surname ?? person.Surname;
            person.EmailAddress = proposed?.EmailAddress ?? person.EmailAddress;
            await _personRepository.UpdateAsync(person);

            req.Status = ChangeRequestStatus.Approved;
            req.ReviewedAt = DateTime.Now;
            req.ReviewedByUserId = AbpSession.UserId;
            await _changeRepository.UpdateAsync(req);
        }

        public async Task Reject(RejectChangeInput input)
        {
            var req = await _changeRepository.FirstOrDefaultAsync(input.Id);
            if (req == null)
            {
                throw new UserFriendlyException("Approval request not found.");
            }
            if (req.Status != ChangeRequestStatus.Pending) return;
            req.Status = ChangeRequestStatus.Rejected;
            req.ReviewComment = input.Reason;
            req.ReviewedAt = DateTime.Now;
            req.ReviewedByUserId = AbpSession.UserId;
            await _changeRepository.UpdateAsync(req);
        }
    }
}
