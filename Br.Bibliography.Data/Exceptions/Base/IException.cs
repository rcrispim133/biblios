using Br.Bibliography.Model.Entities.Base;

namespace Br.Bibliography.Data.Exceptions.Base
{
    public interface IException<TEntity> where TEntity : class, IEntity<TEntity>
    {
        TEntity? Entity { get; init; }
    }
}
