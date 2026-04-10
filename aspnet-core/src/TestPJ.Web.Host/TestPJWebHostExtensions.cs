using Microsoft.Extensions.DependencyInjection;

namespace TestPJ.Web.Host
{
    public static class TestPJWebHostExtensions
    {
        public static IServiceCollection AddWebHostLayer(this IServiceCollection services)
        {
            return services;
        }
    }

}

