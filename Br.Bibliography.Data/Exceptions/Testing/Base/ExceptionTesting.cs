using Br.Bibliography.Data.Exceptions.Repositories.Base;
using Br.Bibliography.Model.Entities.Base;

namespace Br.Bibliography.Data.Exceptions.Testing.Base
{
    public abstract class ExceptionTesting<TEntity> : Exceptions.Base.Exception<TEntity>, IExceptionRepository<TEntity> where TEntity : class, IEntity<TEntity>
    {
        #region Constructor

        protected ExceptionTesting(TEntity? entity, string? message) : base(entity, message)
        {
        }

        #endregion
    }
}
