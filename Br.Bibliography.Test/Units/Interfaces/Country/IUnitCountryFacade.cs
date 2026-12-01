using Br.Bibliography.Test.Units.Interfaces.State;

namespace Br.Bibliography.Test.Units.Interfaces.Country
{
    public interface IUnitCountryFacade :
        IUnitCountryKey,
        IUnitCountryText,
        IUnitStateEnumerable
    { }
}
