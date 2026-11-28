using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Br.Bibliography.Data.Contexts.Base
{
    public interface IContextBase<TEntity> where TEntity : class
    {
        DbSet<TEntity> DbSet { get; init; }

        DatabaseFacade Database { get; init; }

        Func<int> SaveChanges { get; init; }
    }
}
