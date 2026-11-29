using Br.Bibliography.Data.Exceptions.Base;
using Br.Bibliography.Model.Entities.Base;

namespace Br.Bibliography.Data.Exceptions.Testing.Base
{
    public interface IExceptionTesting<TEntity> : IException<TEntity> where TEntity : class, IEntity<TEntity>
    {
    }
}
