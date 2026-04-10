using System;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Abp.AspNetCore;
using Abp.AspNetCore.Mvc.Antiforgery;
using Abp.AspNetCore.SignalR.Hubs;
using Abp.Castle.Logging.Log4Net;
using Abp.EntityFrameworkCore;
using Abp.Hangfire;
using Castle.Facilities.Logging;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.WebEncoders;
using Microsoft.OpenApi.Models;
using TestPJ.Authentication;
using TestPJ.Authentication.JwtBearer;
using TestPJ.Authorization;
using TestPJ.BackgroundJob;
using TestPJ.Configuration;
using TestPJ.EntityFrameworkCore;
using TestPJ.Identity;
using TestPJ.Web.Core.SignalR;
using TestPJ.Web.Resources;

namespace TestPJ.Web.Startup;

public class Startup
{
    private readonly IWebHostEnvironment _hostingEnvironment;
    private readonly IConfigurationRoot _appConfiguration;

    public Startup(IWebHostEnvironment env)
    {
        _hostingEnvironment = env;
        _appConfiguration = env.GetAppConfiguration();
    }

    public void ConfigureServices(IServiceCollection services)
    {
        // Data Protection
        services.AddDataProtection()
            .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(_hostingEnvironment.ContentRootPath, "DataProtection-Keys")))
            .SetApplicationName("TestPJ");

        // Antiforgery
        services.AddAntiforgery(options =>
        {
            options.Cookie.Name = ".TestPJ.Antiforgery";
            options.HeaderName = "X-XSRF-TOKEN-TESTPJ";
        });

        // 1. Cấu hình Authentication & Schemes
        //services.AddAuthentication()
        //    .AddScheme<AuthenticationSchemeOptions, TestPJ.Authentication.Basic.BasicAuthenticationHandler>(
        //        "BasicAuthScheme", null);

        // 2. Cấu hình Authorization Policy (Dùng để ép buộc dùng đúng scheme)
        //services.AddAuthorization(options =>
        //{
        //    options.AddPolicy("BasicAuthOnly", policy =>
        //    {
        //        policy.AddAuthenticationSchemes("BasicAuthScheme");
        //        policy.RequireAuthenticatedUser();
        //    });
        //});

        services.AddHttpClient();

        services.AddControllersWithViews(options =>
        {
            options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            options.Filters.Add(new AbpAutoValidateAntiforgeryTokenAttribute());
        })
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        });

        services.AddAbpDbContext<TestPJDbContext>(options =>
        {
            TestPJ.EntityFrameworkCore.TestPJDbContextConfigurer.Configure(
                options.DbContextOptions,
                _appConfiguration.GetConnectionString("Default")
            );
        });

        IdentityRegistrar.Register(services);
        //AuthConfigurer.Configure(services, _appConfiguration);

        services.Configure<WebEncoderOptions>(options =>
        {
            options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
        });

        // Hangfire
        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(_appConfiguration.GetConnectionString("Default"))
        );

        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = ".TestPJ.Auth";
            options.ExpireTimeSpan = TimeSpan.FromHours(4);
            options.LoginPath = "/Account/Login";
        });

        services.AddDistributedMemoryCache();
        services.AddSession(options =>
        {
            options.Cookie.Name = ".TestPJ.Session";
            options.IdleTimeout = TimeSpan.FromMinutes(30);
        });

        services.AddScoped<IWebResourceManager, WebResourceManager>();
        services.AddHangfireServer();
        services.AddTransient<SendOverdueJobScheduler>();
        services.AddTransient<BorrowHistoryJobScheduler>();
        services.AddTransient<SendOverdueEnqueueTrigger>();

        services.AddSignalR();

        services.AddEndpointsApiExplorer();

        // 3. Swagger tách riêng logic
        ConfigureSwagger(services);

        services.AddAbpWithoutCreatingServiceProvider<TestPJWebMvcModule>(
            options => options.IocManager.IocContainer.AddFacility<LoggingFacility>(
                f => f.UseAbpLog4Net().WithConfig(_hostingEnvironment.IsDevelopment() ? "log4net.config" : "log4net.Production.config")
            )
        );
    }

    private void ConfigureSwagger(IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "TestPJ API", Version = "v1" });

            // Định nghĩa Bearer
            //c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            //{
            //    Name = "Authorization",
            //    Type = SecuritySchemeType.ApiKey,
            //    Scheme = "Bearer",
            //    In = ParameterLocation.Header,
            //    Description = "Nhập: Bearer {token}"
            //});

            // Định nghĩa Basic
            c.AddSecurityDefinition("BasicAuth", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "basic",
                Description = "Xác thực bằng Username:Password"
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                    },
                    Array.Empty<string>()
                },
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "BasicAuth" }
                    },
                    Array.Empty<string>()
                }
            });
        });
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "TestPJ API V1");
            });
        }
        else
        {
            app.UseExceptionHandler("/Error");
        }

        app.UseAbp();
        app.UseStaticFiles();
        app.UseWebSockets();
        app.UseSession();

        app.UseRouting(); // Bắt buộc nằm trước Auth

        app.UseAuthentication(); // 1. Xác thực danh tính
        //app.UseJwtTokenMiddleware(); // 2. ABP JWT 
        app.UseAuthorization(); // 3. Kiểm tra quyền (Policy)

        app.UseHangfireDashboard("/hangfire");

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapHub<LibrarySystemHub>("/library-system");
            endpoints.MapControllerRoute("default", "{controller=DashBoard}/{action=Index}/{id?}");
        });
    }
}