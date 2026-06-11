using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;
using TopSpeed.Application.Contracts.Presistence;
using TopSpeed.Domain.Models;
using TopSpeed.Infrastructure.Comman;

namespace TopSpeed.Infrastructure.Repositories
{
    public class PostRepository : GenericRepository<Post>, IPostRepository
    {
        public PostRepository(ApplicationDbContext dbContext):base(dbContext)
        {
            
        }

        public async Task Update(Post post)
        {
            var objFromDb = await _DbContext.Post.FirstOrDefaultAsync(x => x.ID == post.ID);

            if(objFromDb != null)
            {
                objFromDb.BrandID = post.BrandID;
                objFromDb.VehicleType = post.VehicleType;
                objFromDb.Name= post.Name;
                objFromDb.EngineAndFuelType = post.EngineAndFuelType;
                objFromDb.Transmisson = post.Transmisson;
                objFromDb.Engine = post.Engine;
                objFromDb.Range = post.Range;
                objFromDb.Ratings = post.Ratings;
                objFromDb.SeatingCapacity = post.SeatingCapacity;
                objFromDb.Mileage = post.Mileage;
                objFromDb.PriceFrom = post.PriceFrom;
                objFromDb.PriceTo = post.PriceTo;
                objFromDb.TopSpeed = post.TopSpeed;

                if(post.VehicleImage  != null)
                {
                    objFromDb.VehicleImage = post.VehicleImage;
                }

                _DbContext.Update(objFromDb);
            }

        }

        public async Task<Post> GetPostById(Guid id)
        {
            return await _DbContext.Post.Include(x => x.Brand).Include(x => x.VehicleType).FirstOrDefaultAsync((x => x.ID == id));
        }

        public async Task<List<Post>> GetAllPost()
        {
            return await _DbContext.Post.Include(x => x.Brand).Include(x => x.VehicleType).ToListAsync();
        }

        // Post Filter Functions

        public Task<List<Post>> GetAllPost(Guid? skipRecord, Guid? brandId)
        {
            throw new NotImplementedException();
        }


        public async Task<List<Post>> GetAllPost(string searchName, Guid? brandId, Guid? vehicleTypeId)
        {
            var query = _DbContext.Post.Include(x => x.Brand).Include(x => x.VehicleType).OrderByDescending(x => x.ModifiedOn);

            if (searchName != string.Empty || brandId != Guid.Empty || vehicleTypeId != Guid.Empty)
            {
                if (brandId != Guid.Empty)
                {
                    query = (IOrderedQueryable<Post>)query.Where(x => x.BrandID == brandId);
                }

                if (vehicleTypeId != Guid.Empty)
                {
                    query = (IOrderedQueryable<Post>)query.Where(x => x.VehicleTypeID == vehicleTypeId);
                }

                if (string.IsNullOrEmpty(searchName))
                {
                    query = (IOrderedQueryable<Post>)query.Where(x => x.Name.Contains(searchName));
                }

                return await query.ToListAsync();
            }

            return await query.ToListAsync();
        }
    }
}
