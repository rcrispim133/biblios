namespace Br.Bibliography.Model.Entities.Base
{
    public interface IEntity<TEntity> where TEntity : class, IEntity<TEntity>
    {
    }
}
