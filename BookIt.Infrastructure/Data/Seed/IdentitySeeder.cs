using BookIt.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookIt.Infrastructure.Data.Seed
{
    public static class IdentitySeeder
    {
        public static async Task SeedRoleAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            string[] roles = ["Admin","Employee","Manager"];
            foreach(var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var resul = await roleManager.CreateAsync(new ApplicationRole { Name = role });
                    if(resul != null)
                    {
                        var errors = string.Join(", ", resul.Errors.Select(e => e.Description));
                        throw new Exception($"Failed to create role '{role}': {errors}");
                    }
                }
                continue;

            }
        }

    }
}
