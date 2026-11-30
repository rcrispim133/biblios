namespace Br.Bibliography.Model.Entities.Base
{
    public interface IEntityCompose<TEntity> : IEntity<TEntity> where TEntity : class, IEntityCompose<TEntity>
    {
    }
}
