using Demo.DAL.Data;

namespace Demo.BLL.Implementations
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly ApplicationDbContext DbContext;
        protected readonly DbSet<TEntity> DbSet;

        public GenericRepository(ApplicationDbContext dbContext)
        {
            DbContext = dbContext;
            DbSet = dbContext.Set<TEntity>();
        }

        #region Generic Repository Operations
        public virtual async Task<TEntity?> GetAsync(int id)
            => await DbSet.FindAsync(id);

        public virtual async Task<IEnumerable<TEntity>> GetAllAsync()
            => await DbSet.AsNoTracking().ToListAsync();

        public virtual async Task CreateAsync(TEntity entity)
            => await DbSet.AddAsync(entity);

        public virtual void Update(TEntity entity)
            => DbSet.Update(entity);

        public virtual void Delete(TEntity entity)
            => DbSet.Remove(entity);
        #endregion
    }
}
