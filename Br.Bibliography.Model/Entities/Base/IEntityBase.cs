namespace Br.Bibliography.Model.Entities.Base
{
    public interface IEntityBase<TEntity> : IEntity<TEntity> where TEntity : class, IEntityBase<TEntity>
    {
    }
}
