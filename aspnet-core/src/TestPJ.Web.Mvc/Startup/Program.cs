using System;
using Abp.AspNetCore.Dependency;
using Abp.Dependency;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using OfficeOpenXml;

namespace TestPJ.Web.Startup;

public class Program
{
    public static void Main(string[] args)
    {
        // Set EPPlus License for Non-Commercial use (EPPlus 8+)
        ExcelPackage.License.SetNonCommercialPersonal("TestPJ");

        try
        {
            CreateHostBuilder(args).Build().Run();
        }
        catch (System.Reflection.ReflectionTypeLoadException ex)
        {
            foreach (var loaderException in ex.LoaderExceptions)
            {
                Console.WriteLine(loaderException.Message);
            }
            throw;
        }
    }

    internal static IHostBuilder CreateHostBuilder(string[] args) =>
          Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.UseStartup<Startup>();
            })
            .UseCastleWindsor(IocManager.Instance.IocContainer);
}
