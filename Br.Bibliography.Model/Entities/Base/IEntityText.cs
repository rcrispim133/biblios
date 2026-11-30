namespace Br.Bibliography.Model.Entities.Base
{
    public interface IEntityText<TEntity> : IEntity<TEntity> where TEntity : class, IEntityText<TEntity>
    {
    }
    public interface IEntityDesc<TEntity> : IEntity<TEntity> where TEntity : class, IEntityDesc<TEntity>
    {
    }
    public interface IEntityName<TEntity> : IEntity<TEntity> where TEntity : class, IEntityName<TEntity>
    {
    }
    public interface IEntityKey<TEntity> : IEntity<TEntity> where TEntity : class, IEntityKey<TEntity>
    {
    }
    public interface IEntityId<TEntity> : IEntity<TEntity> where TEntity : class, IEntityId<TEntity>
    {
    }
}
