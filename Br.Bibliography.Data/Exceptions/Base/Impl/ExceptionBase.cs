using Br.Bibliography.Data.Exceptions.Base;
using Br.Bibliography.Data.Exceptions.Base.Interfaces;

namespace Br.Bibliography.Data.Exceptions.Base.Impl
{
    public abstract class ExceptionBase<TEntity> : Exception, IExceptionBase<TEntity> where TEntity : class, IExceptionBase<TEntity>, new()
    {
        #region Constructor

        protected ExceptionBase(TEntity? entity, string? message) : base(message)
        {
            Entity = entity;
        }

        #endregion

        #region Entity

        public virtual TEntity? Entity { get; init; }

        #endregion
    }
}
