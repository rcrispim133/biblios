using Br.Bibliography.Data.Exceptions.Base;

namespace Br.Bibliography.Data.Exceptions.Repositories.Base
{
    public abstract class ExceptionRepository<TEntity> : Exception<TEntity>, IExceptionRepository<TEntity> where TEntity : class
    {
        #region CONSTRUCTOR

        protected ExceptionRepository(TEntity? entity) : base(entity)
        {
        }

        #endregion
    }
}
