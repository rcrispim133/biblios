using Br.Bibliography.Model.Interfaces.City;
using Br.Bibliography.Model.Interfaces.Country;

namespace Br.Bibliography.Model.Interfaces.State
{
    public interface IEntityStateFacade :
        IEntityStateKey,
        IEntityStateText,
        IEntityCountryCompose,
        IEntityCityEnumerable
    { }
}
