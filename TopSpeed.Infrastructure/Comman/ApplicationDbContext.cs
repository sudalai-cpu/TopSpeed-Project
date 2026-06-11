using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TopSpeed.Domain.Comman;
using TopSpeed.Domain.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace TopSpeed.Infrastructure.Comman
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Brand> Brand { get; set; }
        public DbSet<VehicleType> VehicleType { get; set; }

        public DbSet<Post> Post { get; set;  }

        internal async Task AddAsyc<T>(T entity) where T : BaseModel
        {
            throw new NotImplementedException();
        }
    }
}
