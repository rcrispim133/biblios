namespace Br.Bibliography.Model.Base
{
    public interface IEntityName<TEntity> : IEntity<TEntity> where TEntity : class, IEntityName<TEntity>
    {
        string? Name { get; set; }
    }
}
