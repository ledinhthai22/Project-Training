using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestPJ.Controllers;
using TestPJ.Persons;
using TestPJ.Persons.Approval;
using TestPJ.Web.Models.PhoneBook;

namespace TestPJ.Web.Controllers
{
    public class PhoneBookController : TestPJControllerBase
    {
        private readonly IPersonAppService _personAppService;
        private readonly IPersonApprovalAppService _approvalAppService;

        public PhoneBookController(IPersonAppService personAppService, IPersonApprovalAppService approvalAppService)
        {
            _personAppService = personAppService;
            _approvalAppService = approvalAppService;
        }

        public ActionResult Index(GetPeopleInput input)
        {
            var output = _personAppService.GetPeople(input);

            var model = ObjectMapper.Map<IndexViewModel>(output);

            model.Filter = input.Filter;

            return View(model);
        }

        public PartialViewResult CreatePersonModal()
        {
            return PartialView("_CreatePersonModal");
        }

        [HttpGet]
        public JsonResult PeopleData(string filter)
        {
            var output = _personAppService.GetPeople(new GetPeopleInput { Filter = filter });
            return Json(new { data = output.Items });
        }
        [HttpGet]
        public PartialViewResult PersonPhones(int id)
        {
            // Reuse GetPeople to obtain phones; acceptable for UI load
            var all = _personAppService.GetPeople(new GetPeopleInput());
            var found = all.Items.FirstOrDefault(p => p.Id == id);
            var vm = new PersonPhonesViewModel
            {
                PersonId = id,
                Phones = found?.Phones ?? new System.Collections.Generic.List<PhoneInPersonListDto>()
            };
            return PartialView("_PhonesTableForPerson", vm);
        }

        //[AbpAuthorize(Permission.Pages_Tenant_PhoneBook_Approve)]
        public PartialViewResult ApprovalsModal()
        {
            return PartialView("_ApprovalsModal");
        }

        [HttpGet]
        //[AbpAuthorize(PermissionNames.Pages_Tenant_PhoneBook_Approve)]
        public async System.Threading.Tasks.Task<JsonResult> ApprovalsData()
        {
            var pending = await _approvalAppService.GetPending();
            return Json(new { data = pending.Items });
        }

        [HttpGet]
        //[AbpAuthorize(PermissionNames.Pages_Tenant_PhoneBook_Approve)]
        public async System.Threading.Tasks.Task<JsonResult> ApprovalDetail(int id)
        {
            var detail = await _approvalAppService.GetDetail(new Abp.Application.Services.Dto.EntityDto<int>(id));
            return Json(detail);
        }

        [HttpPost]
        //[AbpAuthorize(PermissionNames.Pages_Tenant_PhoneBook_Approve)]
        public async System.Threading.Tasks.Task<JsonResult> ApproveRequest([FromBody] Abp.Application.Services.Dto.EntityDto<int> input)
        {
            await _approvalAppService.Approve(input);
            return Json(new { success = true });
        }

        [HttpPost]
        //[AbpAuthorize(PermissionNames.Pages_Tenant_PhoneBook_Approve)]
        public async System.Threading.Tasks.Task<JsonResult> RejectRequest([FromBody] TestPJ.Persons.Approval.RejectChangeInput input)
        {
            await _approvalAppService.Reject(input);
            return Json(new { success = true });
        }
        [HttpPost]
        public async Task<PartialViewResult> AddPhone([FromBody] AddPhoneInput input)
        {
            var phone = await _personAppService.AddPhone(input);
            var model = new PhoneRowInPersonListViewModel(phone);

            return PartialView("_PhoneRowInPersonList", model);
        }

        public async Task<PartialViewResult> EditPersonModal(int id)
        {
            var output = await _personAppService.GetPersonForEdit(new EntityDto<int>(id));
            var vm = ObjectMapper.Map<EditPersonModalViewModel>(output);
            return PartialView("_EditPersonModal", vm);
        }
    }
}
