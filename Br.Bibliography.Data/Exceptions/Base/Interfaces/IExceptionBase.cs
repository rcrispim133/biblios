using Br.Bibliography.Data.Exceptions.Base;

namespace Br.Bibliography.Data.Exceptions.Base.Interfaces
{
    public interface IExceptionBase<TEntity> : IException where TEntity : class, IExceptionBase<TEntity>, new()
    {
        #region Impl

        #region Composition

        TEntity? Entity { get; init; }

        #endregion

        #endregion
    }
}
