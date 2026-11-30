namespace Br.Bibliography.Model.Base
{
    public interface IEntityBase<TEntity> : IEntity<TEntity> where TEntity : class, IEntityBase<TEntity>
    {
    }
}
