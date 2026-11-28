using Br.Bibliography.Data.Contexts.Base;

namespace Br.Bibliography.Data.Repositories.Base.Interfaces
{
    public interface IRepositoryBase<TEntity> where TEntity : class
    {
        #region PROPERTIES

        IContextBase<TEntity> Context { get; init; }

        #endregion

        #region CREATE

        TEntity? Create(TEntity? entity);

        #endregion

        #region READ

        TEntity? Read(int? key);

        #endregion

        #region UPDATE

        TEntity? Update(int? key, TEntity? entity);

        #endregion

        #region DELETE

        TEntity? Delete(int? key);

        #endregion

        #region SINGLE

        TEntity Single(int? key);

        #endregion

        #region ENUMERABLE

        IEnumerable<TEntity>? Enumerable();

        #endregion
    }
}
