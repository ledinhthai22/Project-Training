using Abp.Application.Services.Dto;

namespace TestPJ.Persons
{
    public class GetPersonForEditOutput : IEntityDto<int>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }

        public string EmailAddress { get; set; }
        public decimal Balance { get; set; }
    }
}
