using Br.Bibliography.Data.Exceptions.Interfaces.State;

namespace Br.Bibliography.Data.Exceptions.Interfaces.Country
{
    public interface IExceptionCountryFacade :
        IExceptionCountryKey,
        IExceptionCountryText,
        IExceptionStateEnumerable
    { }    
}
