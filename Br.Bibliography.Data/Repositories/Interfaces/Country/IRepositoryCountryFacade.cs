using Br.Bibliography.Data.Repositories.Interfaces.State;

namespace Br.Bibliography.Data.Repositories.Interfaces.Country
{
    public interface IRepositoryCountryFacade :
        IRepositoryCountryKey,
        IRepositoryCountryText,
        IRepositoryStateEnumerable
    { }
}

