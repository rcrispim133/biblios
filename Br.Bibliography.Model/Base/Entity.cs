namespace Br.Bibliography.Model.Base
{
    public abstract class Entity<TEntity> : IEntity<TEntity> where TEntity : class, IEntity<TEntity>
    {
    }
}
