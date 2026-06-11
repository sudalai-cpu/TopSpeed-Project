using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using TopSpeed.Domain.Comman;

namespace TopSpeed.Application.Contracts.Presistence
{
    public interface IGenericRepocitory<T> where T : BaseModel
    {
        Task Create(T entity);
        Task Delete(T entity);

        Task<List<T>> Get(Expression<Func<T,bool>> predicate);

        Task<List<T>> GetAllAsync();
        
        IEnumerable<T> Query(Expression<Func<T,bool>> predicate);

        IEnumerable<T> Query();

        Task<T> GetByIdAsync(Guid id);

        Task<bool> IsRecordExists(Expression<Func<T, bool>> predicate);
    }
}
