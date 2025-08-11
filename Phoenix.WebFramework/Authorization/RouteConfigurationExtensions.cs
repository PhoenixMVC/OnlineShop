using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using Phoenix.Entities;
using Phoenix.Common;
using Microsoft.AspNetCore.Identity;
using Phoenix.Data;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Phoenix.Authorization
{
    public static class RouteConfigurationExtensions
    {
        public static void AddCustomAuthorizationConfig(this IServiceCollection services)
        {
            services.AddScoped<IRouteAuthorizationEvaluvator, RouteAuthorizationEvaluvator<ApplicationDbContext>>();
            services.AddScoped<IAuthorizationHandler, RouteAuthorizationHandler>();

            services.Configure<MvcOptions>(options =>
            {
                var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(new RouteAuthorizationRequirement())
                .Build();
                options.Filters.Add(new AuthorizeFilter(policy));
            });


        }
    }
}
