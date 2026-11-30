namespace Br.Bibliography.Model.Entities.Interfaces.Publisher
{
    public interface IEntityPublisherFacade :
        IEntityPublisher,
        IEntityPublisherBase,
        IEntityPublisherText,
        IEntityPublisherAcronym,
        IEntityPublisherCompose,
        IEntityPublisherEnumerable,
        IEntityPublisherDesc,
        IEntityPublisherName,
        IEntityPublisherKey,
        IEntityPublisherId
    {
    }
}
