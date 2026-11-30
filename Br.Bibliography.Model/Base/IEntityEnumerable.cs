namespace Br.Bibliography.Model.Base
{
    public interface IEntityEnumerable<TEntity> : IEntity<TEntity> where TEntity : class, IEntityEnumerable<TEntity>
    {
    }
}
