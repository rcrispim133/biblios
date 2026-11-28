namespace Br.Bibliography.Data.Repositories.Base.Interfaces
{
    public interface IRepositoryRaw<TEntity> : IRepositoryText<TEntity> where TEntity : class
    {
        #region CREATE

        new TEntity? Create(TEntity entity);

        #endregion

        #region READ

        new TEntity? Read(int? key);

        #endregion

        #region UPDATE

        new TEntity? Update(int? key, TEntity? entity);

        #endregion

        #region DELETE

        new TEntity? Delete(int? key);

        #endregion

        #region SINGLE

        new TEntity Single(int? entity);

        #endregion

        #region ENUMERABLE

        new IEnumerable<TEntity>? Enumerable();

        #endregion
    }
}
