using Br.Bibliography.Model.Interfaces.Publisher;
using Br.Bibliography.Model.Interfaces.State;

namespace Br.Bibliography.Model.Interfaces.City
{
    public interface IEntityCityFacade :
        IEntityCityKey,
        IEntityCityText,
        IEntityStateCompose,
        IEntityPublisherEnumerable
    { }
}
