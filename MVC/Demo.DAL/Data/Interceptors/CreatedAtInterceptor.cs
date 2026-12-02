using Demo.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Demo.DAL.Data.Interceptors
{
    public class CreatedAtInterceptor : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            Apply(eventData.Context);
            return result;
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            Apply(eventData.Context);
            return ValueTask.FromResult(result);
        }

        #region Added Entity Timestamps
        private static void Apply(DbContext? context)
        {
            if (context is null) return;
            foreach (var entry in context.ChangeTracker.Entries<BaseEntity>().Where(entry => entry.State == EntityState.Added))
                entry.Entity.CreatedAt = DateTime.UtcNow;
        }
        #endregion
    }
}
