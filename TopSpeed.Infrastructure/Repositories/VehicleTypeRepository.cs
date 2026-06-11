using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using TopSpeed.Application.Contracts.Presistence;
using TopSpeed.Domain.Models;
using TopSpeed.Infrastructure.Comman;
using TopSpeed.Infrastructure.Migrations;

namespace TopSpeed.Infrastructure.Repositories
{
    public class VehicleTypeRepository : GenericRepository<VehicleType>, IVehicleTypeRepository
    {
        public VehicleTypeRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task Update(VehicleType vehicleType)
        {
            var objFromDb = await _DbContext.VehicleType.FirstOrDefaultAsync(x => x.ID == vehicleType.ID);

            if (objFromDb != null)
            {
                objFromDb.Name = vehicleType.Name;

            }

            _DbContext.Update(objFromDb);
        }  
    }

}
