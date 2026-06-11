using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using TopSpeed.Application.ApplicationConstants;
using TopSpeed.Domain.Models;

namespace TopSpeed.Infrastructure.Comman
{
    public class SeedData
    {
        public static async Task SeedRole(IServiceProvider serviceProvider)
        {
            var scope = serviceProvider.CreateScope();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            var roles = new List<IdentityRole>
            {
                new IdentityRole {Name = CustomRole.MasterAdmin, NormalizedName = CustomRole.MasterAdmin},
                new IdentityRole {Name = CustomRole.Admin, NormalizedName = CustomRole.Admin},
                new IdentityRole {Name = CustomRole.Customer, NormalizedName = CustomRole.Customer},
            };

            foreach (var role in roles)
            {
                if(!await roleManager.RoleExistsAsync(role.Name))
                {
                    await roleManager.CreateAsync(role);
                }
            }
        }



        public static async Task SeedDataAsync(ApplicationDbContext _DbContext)
        {
            if(!_DbContext.VehicleType.Any())
            {
                await _DbContext.VehicleType.AddRangeAsync(

                    new VehicleType
                    {
                        Name = "Motorcycle"
                    },

                    new VehicleType
                    {
                        Name = "Car"
                    },

                    new VehicleType
                    {
                        Name = "SUV "
                    },

                    new VehicleType
                    {
                        Name = "Van"
                    },

                    new VehicleType
                    {
                        Name = "Sedan"
                    },

                    new VehicleType
                    {
                        Name = "Truck"
                    });

                await _DbContext.SaveChangesAsync();
            }
        }
    }
}
