using Br.Bibliography.Web.Controllers.Interfaces.State;

namespace Br.Bibliography.Web.Controllers.Interfaces.Country
{
    public interface IControllerCountryFacade :
        IControllerCountryKey,
        IControllerCountryText,
        IControllerStateEnumerable
    { }
}
