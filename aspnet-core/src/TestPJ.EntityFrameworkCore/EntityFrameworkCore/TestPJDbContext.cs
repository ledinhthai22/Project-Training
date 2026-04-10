using Abp.Zero.EntityFrameworkCore;
using TestPJ.Authorization.Roles;
using TestPJ.Authorization.Users;
using TestPJ.Entities;
using TestPJ.MultiTenancy;
using Microsoft.EntityFrameworkCore;
using TestPJ.Core.Entities;

namespace TestPJ.EntityFrameworkCore;

public class TestPJDbContext : AbpZeroDbContext<Tenant, Role, User, TestPJDbContext>
{
    public virtual DbSet<Books> Books { get; set; }
    public virtual DbSet<Author> Authors { get; set; }
    public virtual DbSet<Categories> Categories { get; set; }
    public virtual DbSet<BorrowApprovalRequest> BorrowBooksApprovalRequest { get; set; }
    public virtual DbSet<Borrowbooks> Borrowbooks { get; set; }
    public virtual DbSet<BorrowHistoryLog> BorrowHistoryLogs { get; set; }
    public virtual DbSet<Person> Persons { get; set; }
    public virtual DbSet<PersonChangeRequest> PersonChangeRequests { get; set; }
    public virtual DbSet<Phone> Phones { get; set; }

    public TestPJDbContext(DbContextOptions<TestPJDbContext> options)
        : base(options)
    {
    }
}
