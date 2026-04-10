
using LibrarySystem.EntityFrameworkCore;
using LibrarySystem.EntityFrameworkCore.Seed.Host;

namespace TestPJ.EntityFrameworkCore.Seed.Host;

public class InitialHostDbBuilder
{
    private readonly TestPJDbContext _context;

    public InitialHostDbBuilder(TestPJDbContext context)
    {
        _context = context;
    }

    public void Create()
    {
        new DefaultEditionCreator(_context).Create();
        new DefaultLanguagesCreator(_context).Create();
        new HostRoleAndUserCreator(_context).Create();
        new DefaultSettingsCreator(_context).Create();
        //new InitialPeopleCreatorAndPhoneCreator(_context).Create();
        //new InitialBookDataCreator(_context).Create();

        _context.SaveChanges();
    }
}
