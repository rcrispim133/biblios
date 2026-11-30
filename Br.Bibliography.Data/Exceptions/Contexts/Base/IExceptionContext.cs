using Br.Bibliography.Data.Exceptions.Base;
using Br.Bibliography.Model.Base;

namespace Br.Bibliography.Data.Exceptions.Contexts.Base
{
    public interface IExceptionContext<TEntity> : IException<TEntity> where TEntity : class, IEntity<TEntity>
    {
    }
}
