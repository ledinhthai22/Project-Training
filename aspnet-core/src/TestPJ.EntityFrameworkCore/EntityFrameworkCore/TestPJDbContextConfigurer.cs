using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace TestPJ.EntityFrameworkCore;

public static class TestPJDbContextConfigurer
{
    public static void Configure(DbContextOptionsBuilder<TestPJDbContext> builder, string connectionString)
    {
        builder.UseSqlServer(connectionString);
    }

    public static void Configure(DbContextOptionsBuilder<TestPJDbContext> builder, DbConnection connection)
    {
        builder.UseSqlServer(connection);
    }
}
