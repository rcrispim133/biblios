namespace Br.Bibliography.Model.Entities.Base
{
    public interface IEntityName<TEntity> : IEntity<TEntity> where TEntity : class, IEntityName<TEntity>
    {
    }
}
