using Day1.Models;
using Microsoft.EntityFrameworkCore;
using RepositoryPattern.Models;
using RepositoryPattern.Repositories.Abstraction;

namespace RepositoryPattern.Repositories.Implementation
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        DepiContext depiContext;
        public GenericRepository(DepiContext depiContext)
        {
            this.depiContext = depiContext;
        }

        public void Save()
        {
            depiContext.SaveChanges();
        }
        public List<TEntity> GetAll()
        {
            return depiContext.Set<TEntity>().AsNoTracking().ToList();
        }
        public TEntity? GetById(int id)
        {
            return depiContext.Set<TEntity>().Find(id);
        }

        public void Add(TEntity entity)
        {
            depiContext.Set<TEntity>().Add(entity);
        }

        public void Update(int id, TEntity entity)
        {
            depiContext.Entry<TEntity>(entity).State = EntityState.Modified;
        }

        public void Delete(int id)
        {
            var originalEntity = depiContext.Set<TEntity>().Find(id);
            if (originalEntity is null)
            {
                throw new Exception("id may be wrong or it may be deleted");
            }

            depiContext.Entry<TEntity>(originalEntity).State = EntityState.Deleted;
        }
    }
}
