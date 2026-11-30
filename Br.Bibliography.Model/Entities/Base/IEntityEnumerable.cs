namespace Br.Bibliography.Model.Entities.Base
{
    public interface IEntityEnumerable<TEntity> : IEntity<TEntity> where TEntity : class, IEntityEnumerable<TEntity>
    {
    }
}
