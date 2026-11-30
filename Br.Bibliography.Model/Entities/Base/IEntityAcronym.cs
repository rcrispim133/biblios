namespace Br.Bibliography.Model.Entities.Base
{
    public interface IEntityAcronym<TEntity> : IEntity<TEntity> where TEntity : class, IEntityAcronym<TEntity>
    {
        string? Acronym { get; set; }
    }
}
