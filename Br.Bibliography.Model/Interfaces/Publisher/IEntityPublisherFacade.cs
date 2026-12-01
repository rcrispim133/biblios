using Br.Bibliography.Model.Interfaces.City;
using Br.Bibliography.Model.Interfaces.Title;

namespace Br.Bibliography.Model.Interfaces.Publisher
{
    public interface IEntityPublisherFacade :
        IEntityPublisherKey,
        IEntityPublisherText,
        IEntityCityCompose,
        IEntityTitleEnumerable
    { }
}
