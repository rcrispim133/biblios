using Br.Bibliography.Data.Exceptions.Base;
using Br.Bibliography.Model.Entities.Base;

namespace Br.Bibliography.Data.Exceptions.Repositories.Base
{
    public interface IExceptionRepository<TEntity> : IException<TEntity> where TEntity : class, IEntity<TEntity>
    {
    }
}
