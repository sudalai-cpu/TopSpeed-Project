using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TopSpeed.Application.Contracts.Presistence;
using TopSpeed.Domain.Models;
using TopSpeed.Infrastructure.Comman;
using TopSpeed.Infrastructure.Repositories;

namespace TopSpeed.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        protected readonly ApplicationDbContext _DbContext;
        protected readonly UserManager<IdentityUser> _userManager;
        protected readonly IHttpContextAccessor _httpContextAccessor;


        public UnitOfWork(ApplicationDbContext dbContext, UserManager<IdentityUser> userManager, IHttpContextAccessor httpContextAccessor)
        {
            _DbContext = dbContext;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;

            _DbContext = dbContext;
            Brand = new BrandRepository(_DbContext);
            VehicleType = new VehicleTypeRepository(_DbContext);
            Post = new PostRepository(_DbContext);

        }



        public IBrandRepository Brand { get; private set; }
        public IVehicleTypeRepository VehicleType { get; private set; }

        public IPostRepository Post { get; private set; }

        public void Dispose()
        {
            _DbContext.Dispose();
        }

        public async Task SaveAsync()
        {
            _DbContext.SaveCommonFields(_userManager,_httpContextAccessor);
            await _DbContext.SaveChangesAsync();
        }
    }
}
