using Br.Bibliography.Model.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Br.Bibliography.Data.Contexts.Base
{
    public interface IContext<TEntity> where TEntity : class, IEntity<TEntity>
    {
        DbSet<TEntity> DbSet { get; init; }

        DatabaseFacade Database { get; init; }

        Func<int> SaveChanges { get; init; }
    }
}
