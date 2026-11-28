using Br.Bibliography.Data.Exceptions.Base.Interfaces;

namespace Br.Bibliography.Data.Exceptions.Base.Impl
{
    public abstract class ExceptionText<TEntity> : ExceptionBase<TEntity>, IExceptionBase<TEntity> where TEntity : class, IExceptionBase<TEntity>, new()
    {
        #region Constructor

        protected ExceptionText(TEntity? entity, string? message) : base(entity, message)
        {
        }

        #endregion
    }
}
