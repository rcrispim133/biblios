namespace Br.Bibliography.Model.Base
{
    public interface IEntityKey<TEntity> : IEntity<TEntity> where TEntity : class, IEntityKey<TEntity>
    {
        int? Key { get; set; }
    }
}
