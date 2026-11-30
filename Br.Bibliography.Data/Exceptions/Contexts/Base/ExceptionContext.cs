using Br.Bibliography.Data.Exceptions.Base;
using Br.Bibliography.Model.Entities.Base;

namespace Br.Bibliography.Data.Exceptions.Contexts.Base
{
    public class ExceptionContext<TEntity> : Exception<TEntity>, IExceptionContext<TEntity> where TEntity : class, IEntity<TEntity>
    {
        #region CONSTRUCTOR

        protected ExceptionContext(TEntity? entity, string? message) : base(entity, message)
        {
        }

        #endregion
    }
}
