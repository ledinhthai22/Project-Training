using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Runtime.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using TestPJ.Authentication.Basic;

namespace TestPJ.Web.Host.Startup
{
    public static class AuthConfigurer
    {
        public static void Configure(IServiceCollection services, IConfiguration configuration)
        {
            var authBuilder = services.AddAuthentication(options =>
            {
                // ── Dùng policy scheme để tự động chọn đúng scheme ────────
                options.DefaultAuthenticateScheme = "SmartScheme";
                options.DefaultChallengeScheme = "SmartScheme";
            })
            // ── Smart Scheme: tự động chọn Basic hoặc JWT ─────────────────
            .AddPolicyScheme("SmartScheme", "Smart Auth", options =>
            {
                options.ForwardDefaultSelector = context =>
                {
                    var authHeader = context.Request.Headers["Authorization"].ToString();

                    if (authHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
                        return "BasicAuthentication";

                    return "JwtBearer";
                };
            })
            // ── Basic Auth scheme ──────────────────────────────────────────
            .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>(
                "BasicAuthentication", null
            );

            if (bool.Parse(configuration["Authentication:JwtBearer:IsEnabled"]))
            {
                authBuilder.AddJwtBearer("JwtBearer", options =>
                {
                    options.Audience = configuration["Authentication:JwtBearer:Audience"];
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.ASCII.GetBytes(
                                configuration["Authentication:JwtBearer:SecurityKey"]
                            )
                        ),
                        ValidateIssuer = true,
                        ValidIssuer = configuration["Authentication:JwtBearer:Issuer"],
                        ValidateAudience = true,
                        ValidAudience = configuration["Authentication:JwtBearer:Audience"],
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = QueryStringTokenResolver
                    };
                });
            }
            else
            {
                authBuilder.AddJwtBearer("JwtBearer", options =>
                {
                    options.RequireHttpsMetadata = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = false,
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = false,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.ASCII.GetBytes("DummyKeyOnlyForAbpInternal!")
                        )
                    };
                });
            }
        }

        private static Task QueryStringTokenResolver(MessageReceivedContext context)
        {
            if (!context.HttpContext.Request.Path.HasValue ||
                !context.HttpContext.Request.Path.Value.StartsWith("/signalr"))
            {
                return Task.CompletedTask;
            }

            var qsAuthToken = context.HttpContext.Request.Query["enc_auth_token"]
                .FirstOrDefault();

            if (qsAuthToken == null)
                return Task.CompletedTask;

            context.Token = SimpleStringCipher.Instance.Decrypt(qsAuthToken);
            return Task.CompletedTask;
        }
    }
}