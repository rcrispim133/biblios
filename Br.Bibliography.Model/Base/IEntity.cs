namespace Br.Bibliography.Model.Base
{
    public interface IEntity<TEntity> where TEntity : class, IEntity<TEntity>
    {
    }
}
