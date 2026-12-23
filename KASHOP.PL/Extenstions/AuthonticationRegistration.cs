using KASHOP.BLL.Common;
using KASHOP.DAL.Data;
using KASHOP.DAL.Models;
using KASHOP.PL.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace KASHOP.PL.Extenstions
{
    public static class AuthonticationRegistration
    {
        public static IServiceCollection AddAuthonticationConfig(this IServiceCollection services, IConfiguration configuration)
        {
            AddIdentity(services);
            AddJwt(services, configuration);
            AddPolicies(services);
            return services;
        }
        public static void AddPolicies(IServiceCollection service)
        {
            service.AddAuthorization(options =>
            {
                options.AddPolicy(AppPolicies.AdminOnly, policy =>
                {
                    policy.RequireRole(AppRoles.Admin, AppRoles.SuperAdmin);
                });
                options.AddPolicy(AppPolicies.SuperAdminOnly, policy =>
                {
                    policy.RequireRole(AppRoles.SuperAdmin);
                });
            });
        }
        private static void AddIdentity(IServiceCollection services)
        {
            {
                services.AddIdentity<ApplictionUser, IdentityRole>(options =>
                {
                    options.Password.RequiredLength = 8;
                    options.Password.RequireDigit = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireNonAlphanumeric = true;
                    options.Password.RequiredUniqueChars = 1;
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                    options.Lockout.MaxFailedAccessAttempts = 5;
                    options.SignIn.RequireConfirmedEmail = true;
                    options.Lockout.AllowedForNewUsers = true;
                    options.User.RequireUniqueEmail = true;
                }).AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();

            }
        }
        private static void AddJwt(IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthentication(options =>
           {
               options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
               options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
           }).AddJwtBearer(options =>
           {
               options.TokenValidationParameters = new TokenValidationParameters
               {
                   ValidateIssuer = true,
                   ValidateAudience = true,
                   ValidateLifetime = true,
                   ValidateIssuerSigningKey = true,
                   ClockSkew = TimeSpan.Zero,
                   ValidIssuer = configuration["Jwt:Issuer"],
                   ValidAudience = configuration["Jwt:Audience"],
                   IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"]))
               };
           });


        }
    }
}
