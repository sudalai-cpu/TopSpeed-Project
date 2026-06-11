using System;
using System.Collections.Generic;
using System.Text;
using TopSpeed.Domain.Models;

namespace TopSpeed.Application.Contracts.Presistence
{
    public interface IPostRepository : IGenericRepocitory<Post>
    {
        Task Update(Post post);

        Task<Post> GetPostById(Guid id);

        Task<List<Post>> GetAllPost();

        Task<List<Post>> GetAllPost(Guid? skipRecord, Guid? brandId);
        Task<List<Post>> GetAllPost(string searchName, Guid? brandId, Guid? vehicleTypeId);


    }
}
