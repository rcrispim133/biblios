namespace Br.Bibliography.Model.Base
{
    public interface IEntityDesc<TEntity> : IEntity<TEntity> where TEntity : class, IEntityDesc<TEntity>
    {
        string? Desc { get; set; }
    }
}
