using Br.Bibliography.Data.Exceptions.Base;
using Br.Bibliography.Model.Entities.Base;

namespace Br.Bibliography.Data.Exceptions.Repositories.Base
{
    public abstract class ExceptionRepository<TEntity> : Exception<TEntity>, IExceptionRepository<TEntity> where TEntity : class, IEntity<TEntity>
    {
        #region CONSTRUCTOR

        protected ExceptionRepository(TEntity? entity) : base(entity)
        {
        }

        #endregion
    }
}
