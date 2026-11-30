namespace Br.Bibliography.Model.Entities.Base
{
    public interface IEntityText<TEntity> : IEntity<TEntity> where TEntity : class, IEntityText<TEntity>
    {
        string? Text { get; }
    }
}
