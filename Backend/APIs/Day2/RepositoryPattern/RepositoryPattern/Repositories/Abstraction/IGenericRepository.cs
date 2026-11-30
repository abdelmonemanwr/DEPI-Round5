using RepositoryPattern.Models;

namespace RepositoryPattern.Repositories.Abstraction
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        public void Save();
        public List<TEntity> GetAll();
        public TEntity? GetById(int id);
        public void Add(TEntity entity);
        public void Update(int id, TEntity entity);
        public void Delete(int id);
    }
}
