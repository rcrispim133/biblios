using Br.Bibliography.Model.Base;

namespace Br.Bibliography.Data.Exceptions.Base
{
    public interface IException<TEntity> where TEntity : class, IEntity<TEntity>
    {
        TEntity? Entity { get; init; }
    }
}
