namespace Br.Bibliography.Model.Base
{
    public interface IEntityCompose<TEntity> : IEntity<TEntity> where TEntity : class, IEntityCompose<TEntity>
    {
    }
}
