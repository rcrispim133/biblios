using Br.Bibliography.Test.Records.Interfaces.State;

namespace Br.Bibliography.Test.Records.Interfaces.Country
{

    public interface IRecordCountryFacade :
        IRecordCountryKey,
        IRecordCountryText,
        IRecordStateEnumerable
    { }
}
