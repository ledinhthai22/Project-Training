using Abp.Localization;
using TestPJ;
using TestPJ.Persons;

namespace TestPJ.Web.Models.PhoneBook
{
    public class PhoneRowInPersonListViewModel
    {
        public PhoneInPersonListDto Phone { get; set; }

        public PhoneRowInPersonListViewModel(PhoneInPersonListDto phone)
        {
            Phone = phone;
        }

        public string GetPhoneTypeAsString()
        {
            var key = "PhoneType_" + Phone.Type;
            return LocalizationHelper.GetString(TestPJConsts.LocalizationSourceName, key);
        }
    }
}
