using Br.Bibliography.Model.Interfaces.State;

namespace Br.Bibliography.Model.Interfaces.Country
{
    public interface IEntityCountryFacade :
        IEntityCountryKey,
        IEntityCountryText,
        IEntityStateEnumerable
    { }
}
