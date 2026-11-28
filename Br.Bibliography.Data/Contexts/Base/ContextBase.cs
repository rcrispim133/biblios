using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Br.Bibliography.Data.Contexts.Base
{
    public abstract class ContextBase<TEntity> : IContextBase<TEntity> where TEntity : class
    {
        #region Context

        public abstract DbSet<TEntity> DbSet { get; init; }

        public abstract DatabaseFacade Database { get; init; }

        public abstract Func<int> SaveChanges { get; init; }

        #endregion
    }
}
