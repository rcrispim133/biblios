namespace Br.Bibliography.Model.Entities.Base
{
    public interface IEntityKey<TEntity> : IEntity<TEntity> where TEntity : class, IEntityKey<TEntity>
    {
        int? Key { get; set; }
    }
}
