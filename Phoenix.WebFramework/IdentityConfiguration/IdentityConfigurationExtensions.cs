using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using Phoenix.Entities;
using Microsoft.AspNetCore.Identity;
using Phoenix.Data;
using Microsoft.Extensions.Options;
using Phoenix.Common.Helpers;
using Phoenix.Common;

namespace Phoenix.WebFramework.IdentityConfiguration
{
    public static class IdentityConfigurationExtensions
    {
        public static void AddCustomIdentityConfig(this IServiceCollection services, IdentitySettings settings)
        {

            services.AddIdentityCore<User>(identityOptions =>
            {
                //Password Settings
                identityOptions.Password.RequireDigit = settings.PasswordRequireDigit;
                identityOptions.Password.RequiredLength = settings.PasswordRequiredLength;
                identityOptions.Password.RequireNonAlphanumeric = settings.PasswordRequireNonAlphanumic; //#@!
                identityOptions.Password.RequireUppercase = settings.PasswordRequireUppercase;
                identityOptions.Password.RequireLowercase = settings.PasswordRequireLowercase;

                //UserName Settings
                //  identityOptions.User.RequireUniqueEmail = settings.RequireUniqueEmail;

                //Singin Settings
                //identityOptions.SignIn.RequireConfirmedEmail = false;
                //identityOptions.SignIn.RequireConfirmedPhoneNumber = false;

                //Lockout Settings
                //identityOptions.Lockout.MaxFailedAccessAttempts = 5;
                //identityOptions.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                //identityOptions.Lockout.AllowedForNewUsers = false;
            })
                    .AddRoles<Role>()
                    .AddEntityFrameworkStores<ApplicationDbContext>()
                    .AddErrorDescriber<CustomIdentityErrorDescriber>()
                    //.AddPasswordValidator<UserPasswordValidator>()
                    ;
        }
    }
}
