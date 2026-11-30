namespace Br.Bibliography.Model.Entities.Base
{
    public interface IEntityId<TEntity> : IEntity<TEntity> where TEntity : class, IEntityId<TEntity>
    {
    }
}
