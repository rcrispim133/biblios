namespace Br.Bibliography.Model.Base
{
    public interface IEntityText<TEntity> : IEntity<TEntity> where TEntity : class, IEntityText<TEntity>
    {
        string? Text { get; }
    }
}
