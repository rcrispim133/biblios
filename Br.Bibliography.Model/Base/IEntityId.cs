namespace Br.Bibliography.Model.Base
{
    public interface IEntityId<TEntity> : IEntity<TEntity> where TEntity : class, IEntityId<TEntity>
    {
    }
}
