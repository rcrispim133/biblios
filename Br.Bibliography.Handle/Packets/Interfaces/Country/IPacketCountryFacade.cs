using Br.Bibliography.Handle.Packets.Interfaces.State;

namespace Br.Bibliography.Handle.Packets.Interfaces.Country
{
    public interface IPacketCountryFacade :
        IPacketCountryKey,
        IPacketCountryText,
        IPacketStateEnumerable
    { }
}
