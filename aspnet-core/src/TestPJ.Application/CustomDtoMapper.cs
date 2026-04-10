using AutoMapper;
using TestPJ.Book;
using TestPJ.BorrowBook;
using TestPJ.Core.Entities;
using TestPJ.Entities;
using TestPJ.Persons;
namespace TestPJ
{
    public static class CustomDtoMapper
    {
        public static void CreateMappings(IMapperConfigurationExpression configuration)
        {
            configuration.CreateMap<Person, PersonListDto>();
            configuration.CreateMap<CreatePersonInput, Person>();
            configuration.CreateMap<Phone, PhoneInPersonListDto>();
            configuration.CreateMap<AddPhoneInput, Phone>();
            configuration.CreateMap<Person, GetPersonForEditOutput>();
            configuration.CreateMap<Borrowbooks, BorrowBookListDto>()
                .ForMember(d => d.OriginalBookName, opt => opt.MapFrom(s => s.Book == null ? null : s.Book.BookName))
                .ForMember(d => d.OriginalAuthorName, opt => opt.MapFrom(s => s.Book == null || s.Book.Author == null ? null : s.Book.Author.AuthorName))
                .ForMember(d => d.OriginalAuthorAge, opt => opt.MapFrom(s => s.Book == null || s.Book.Author == null ? (int?)null : s.Book.Author.Age))
                .ForMember(d => d.OriginalAuthorSex, opt => opt.MapFrom(s => s.Book == null || s.Book.Author == null ? (bool?)null : s.Book.Author.Sex))
                .ForMember(d => d.OriginalAuthorAddress, opt => opt.MapFrom(s => s.Book == null || s.Book.Author == null ? null : s.Book.Author.Address))
                .ForMember(d => d.OriginalCategoryName, opt => opt.MapFrom(s => s.Book == null || s.Book.Category == null ? null : s.Book.Category.CategoryName))
                .ForMember(d => d.OriginalCategoryDescription, opt => opt.Ignore())
                .ForMember(d => d.UserId, opt => opt.MapFrom(s => s.BorrowerId))
                .ForMember(d => d.RequestStatus, opt => opt.MapFrom(s => s.RequestStatus));

            configuration.CreateMap<AddBorrowBookInput, Borrowbooks>();
            
            // Approval request Borrow
            configuration.CreateMap<BorrowApprovalRequest, BorrowApprovalRequestDto>();
            configuration.CreateMap<BorrowApprovalRequestDto, BorrowApprovalRequest>();
            //Book
            configuration.CreateMap<Books, BookListDto>();
            configuration.CreateMap<BorrowHistoryLog, BorrowHistoryDto>();
            configuration.CreateMap<Author,AuthorDtos.AuthorDto>()
                .ForMember(d => d.Age, opt => opt.MapFrom(s => s.Age));
            configuration.CreateMap<AuthorDtos.AuthorDto, Author>()
                .ForMember(d => d.Age, opt => opt.MapFrom(s => s.Age));
            configuration.CreateMap<Categories, Categorying.CategoryDto>();
        }
    }
}

