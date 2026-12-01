using Br.Bibliography.Web.Packets.Interfaces.State;

namespace Br.Bibliography.Web.Packets.Interfaces
{
    public interface IPacketCountryFacade :
        IPacketCountryKey,
        IPacketCountryText,
        IPacketStateEnumerable
    { }
}
