namespace Br.Bibliography.Model.Entities.Base
{
    public interface IEntityDesc<TEntity> : IEntity<TEntity> where TEntity : class, IEntityDesc<TEntity>
    {
    }
}
