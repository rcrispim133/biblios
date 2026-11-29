namespace Br.Bibliography.Model.Entities.Base
{
    public abstract class Entity<TEntity> : IEntity<TEntity> where TEntity : class, IEntity<TEntity>
    {
    }
}
