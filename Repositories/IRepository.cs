using System.Collections.Generic;
using pg_findar.Entities;

namespace pg_findar.Repositories
{
    /// <summary>Contract every repository fulfils - full CRUD for one entity type.</summary>
    public interface IRepository<T> where T : BaseEntity
    {
        List<T> GetAll();
        T GetById(int id);
        int Insert(T entity);
        bool Update(T entity);
        bool Delete(int id);
        int Count();
    }
}
