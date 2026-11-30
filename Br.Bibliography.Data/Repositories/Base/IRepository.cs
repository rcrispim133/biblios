using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Exceptions.Base;
using Br.Bibliography.Model.Entities.Base;

namespace Br.Bibliography.Data.Repositories.Base
{
    public interface IRepository<TEntity> where TEntity : class, IEntity<TEntity>
    {
        #region CONTEXT

        IContext<TEntity> Context { get; init; }

        #endregion

        #region EXCEPTION

        Exception<TEntity> Exception<TRepository>(TEntity? entity, string? message) where TRepository : IRepository<TEntity>;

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
