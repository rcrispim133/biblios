namespace Br.Bibliography.Model.Interfaces.Publisher
{
    public interface IEntityPublisherFacade :
        IEntityPublisher,
        IEntityPublisherBase,
        IEntityPublisherText,
        IEntityPublisherCompose,
        IEntityPublisherEnumerable,
        IEntityPublisherDesc,
        IEntityPublisherName,
        IEntityPublisherKey,
        IEntityPublisherId
    {
    }
}
