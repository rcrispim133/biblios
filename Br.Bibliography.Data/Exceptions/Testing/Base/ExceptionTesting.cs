using Br.Bibliography.Data.Exceptions.Repositories.Base;

namespace Br.Bibliography.Data.Exceptions.Testing.Base
{
    public abstract class ExceptionTesting<TEntity> : Exceptions.Base.Exception<TEntity>, IExceptionRepository<TEntity> where TEntity : class
    {
        #region Constructor

        protected ExceptionTesting(TEntity? entity) : base(entity)
        {
        }

        #endregion
    }
}
