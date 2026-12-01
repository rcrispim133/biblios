using Br.Bibliography.Handle.Handlers.Interfaces.State;

namespace Br.Bibliography.Handle.Handlers.Interfaces.Country
{
    public interface IHandlerCountryFacade :
        IHandlerCountryKey,
        IHandlerCountryText,
        IHandlerStateEnumerable
    { }
}
